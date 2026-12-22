using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Cold creature that strikes exposed players, raids fuel at warm edges and thaws into a drifting spirit.
	/// </summary>
	[RequireComponent(typeof(Rigidbody))]
	public sealed class FrostMote : MonoBehaviour
	{
		private enum State
		{
			Idle,
			Chase,
			Telegraph,
			Recover,
			Retreat,
			Raid,
			Spirit
		}

		private static readonly List<FrostMote> ActiveMotes = new();
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
		private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

		[SerializeField] private Transform _visual;
		[SerializeField] private Renderer _body;
		[SerializeField] private Transform _telegraphRing;

		private GameSession _session;
		private EmberText _text;
		private PlayerController _player;
		private Rigidbody _rigidbody;
		private MaterialPropertyBlock _block;
		private State _state;
		private float _timer;
		private float _hp;
		private float _hurtFlash;
		private Vector3 _home;
		private Vector3 _wanderTarget;
		private Vector3 _threat;
		private HeatEmitter _raidTarget;
		private float _nextRaidScan;
		private Vector3 _spiritDestination;

		public static IReadOnlyList<FrostMote> Active => ActiveMotes;
		public bool IsAttacking => _state is State.Chase or State.Telegraph;

		[Inject]
		public void Construct(GameSession session, PlayerController player, EmberText text)
		{
			_session = session;
			_text = text;
			_player = player;
		}

		private void Awake()
		{
			_rigidbody = GetComponent<Rigidbody>();
			_block = new MaterialPropertyBlock();
		}

		private void OnEnable() => ActiveMotes.Add(this);
		private void OnDisable() => ActiveMotes.Remove(this);

		private void Start()
		{
			_hp = _session.Tuning.Enemy.Hp;
			_home = transform.position;
			_wanderTarget = _home;
			if (_telegraphRing != null)
			{
				_telegraphRing.gameObject.SetActive(false);
			}
		}

		private void Update()
		{
			float dt = Time.deltaTime;
			if (dt <= 0f)
			{
				return;
			}
			if (_state == State.Spirit)
			{
				UpdateSpirit(dt);
				return;
			}
			EnemyTuning tuning = _session.Tuning.Enemy;
			Vector3 toPlayer = _player.transform.position - transform.position;
			toPlayer.y = 0f;
			float distance = toPlayer.magnitude;
			float playerHeat = _session.Heat.SampleStationary(WorldXZ.Of(_player.transform.position));
			bool playerSheltered = playerHeat >= _session.Tuning.Heat.EnterWarmAt;
			_timer -= dt;
			Vector3 desired = Vector3.zero;
			if (_state is not (State.Retreat or State.Raid) && IsWarm(transform.position, _session.Tuning.Heat.ExitWarmAt))
			{
				// Heat appeared around the mote (new fire, hearth): leave instead of fighting inside it.
				_threat = transform.position - ColdestDirection();
				_state = State.Retreat;
				_timer = 1.5f;
			}

			switch (_state)
			{
				case State.Idle:
					if ((_wanderTarget - transform.position).sqrMagnitude < 0.3f || _timer <= 0f)
					{
						Vector2 offset = Random.insideUnitCircle * 3f;
						_wanderTarget = _home + new Vector3(offset.x, 0f, offset.y);
						_timer = Random.Range(2f, 4f);
					}
					desired = (_wanderTarget - transform.position).normalized * 0.4f;
					if (distance < tuning.DetectionMeters && !playerSheltered && CountAttackers() < tuning.MaxActiveAttackers)
					{
						_state = State.Chase;
					}
					else if (Time.time >= _nextRaidScan)
					{
						_nextRaidScan = Time.time + 1f;
						_raidTarget = FindFireToRaid(tuning.DetectionMeters * 2f);
						if (_raidTarget != null)
						{
							_state = State.Raid;
							_timer = 7f;
						}
					}
					break;
				case State.Chase:
					if (playerSheltered || distance > tuning.DetectionMeters * 1.8f)
					{
						_state = State.Idle;
						break;
					}
					if (distance <= tuning.HitRangeMeters * 0.9f)
					{
						_state = State.Telegraph;
						_timer = tuning.TelegraphSeconds;
						break;
					}
					desired = toPlayer.normalized;
					break;
				case State.Telegraph:
					if (_timer <= 0f)
					{
						if (distance <= tuning.HitRangeMeters + 0.35f && !playerSheltered && !_session.Vitals.IsDead)
						{
							_session.Vitals.ApplyDamage(tuning.Damage);
						}
						_state = State.Recover;
						_timer = tuning.RecoverySeconds;
					}
					break;
				case State.Recover:
					desired = -toPlayer.normalized * 0.5f;
					if (_timer <= 0f)
					{
						_state = State.Chase;
					}
					break;
				case State.Raid:
					desired = UpdateRaid(dt, tuning);
					if (_state == State.Spirit)
					{
						return;
					}
					break;
				case State.Retreat:
					Vector3 away = transform.position - _threat;
					away.y = 0f;
					desired = away.normalized * 1.3f;
					if (_timer <= 0f)
					{
						_state = State.Idle;
					}
					break;
			}

			Vector3 velocity = desired * tuning.SpeedMps;
			Vector3 next = transform.position + velocity * 0.4f;
			if (_state is not (State.Retreat or State.Raid)
				&& _session.Heat.SampleStationary(WorldXZ.Of(next)) >= _session.Tuning.Heat.ExitWarmAt)
			{
				velocity = Vector3.zero;
			}
			_rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y, velocity.z);
			if (velocity.sqrMagnitude > 0.01f || _state == State.Telegraph)
			{
				Vector3 face = _state == State.Telegraph ? toPlayer : velocity;
				if (face.sqrMagnitude > 0.001f)
				{
					_rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, Quaternion.LookRotation(face), dt * 8f));
				}
			}
			Animate(dt);
		}

		private HeatEmitter FindFireToRaid(float range)
		{
			HeatEmitter closest = null;
			foreach (HeatEmitter source in FindObjectsByType<HeatEmitter>())
			{
				if (source.gameObject.scene != gameObject.scene || !source.IsFueled || !source.IsLit
					|| (!source.RecentlyLit && Vector3.Distance(source.transform.position, _player.transform.position) <= 6f))
				{
					continue;
				}
				float distance = Vector3.Distance(transform.position, source.transform.position);
				if (distance < range)
				{
					range = distance;
					closest = source;
				}
			}
			return closest;
		}

		private Vector3 UpdateRaid(float dt, EnemyTuning tuning)
		{
			if (_raidTarget == null || !_raidTarget.IsLit || _timer <= 0f
				|| (!_raidTarget.RecentlyLit && Vector3.Distance(_raidTarget.transform.position, _player.transform.position) <= 6f))
			{
				Vector3 threat = _raidTarget != null ? _raidTarget.transform.position : transform.position - ColdestDirection();
				Scare(threat);
				_nextRaidScan = Time.time + 5f;
				return Vector3.zero;
			}
			Vector3 towardFire = _raidTarget.transform.position - transform.position;
			towardFire.y = 0f;
			if (towardFire.magnitude > _raidTarget.HeatRadius)
			{
				return towardFire.normalized;
			}
			_raidTarget.DrainFuel(tuning.RaidFuelPerSecond * dt);
			_hp -= tuning.RaidWarmthPerSecond * dt;
			if (_hp <= 0f)
			{
				Thaw();
			}
			return Vector3.zero;
		}

		private void Animate(float dt)
		{
			_hurtFlash = Mathf.Max(0f, _hurtFlash - dt * 4f);
			float telegraph = _state == State.Telegraph
				? 1f - Mathf.Clamp01(_timer / _session.Tuning.Enemy.TelegraphSeconds)
				: 0f;
			if (_visual != null)
			{
				float t = Time.time * 4f + GetHashCode() % 10;
				float swell = 1f + telegraph * 0.25f;
				_visual.localScale = new Vector3(swell, (1f + Mathf.Sin(t) * 0.05f) / Mathf.Sqrt(swell), swell);
				_visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(t)) * 0.08f, 0f);
			}
			if (_telegraphRing != null)
			{
				_telegraphRing.gameObject.SetActive(_state == State.Telegraph);
				_telegraphRing.localScale = Vector3.one * Mathf.Lerp(0.6f, _session.Tuning.Enemy.HitRangeMeters * 2f, telegraph);
			}
			if (_body != null)
			{
				Color baseColor = Color.Lerp(new Color(0.82f, 0.92f, 1f), Color.white, _hurtFlash);
				Color glow = Color.Lerp(new Color(0.2f, 0.55f, 0.9f), new Color(0.6f, 0.95f, 1f), telegraph) * (0.6f + telegraph * 3f + _hurtFlash * 2f);
				_body.GetPropertyBlock(_block);
				_block.SetColor(BaseColorId, baseColor);
				_block.SetColor(EmissionId, glow);
				_body.SetPropertyBlock(_block);
			}
		}

		private bool IsWarm(Vector3 position, float threshold)
		{
			return _session.Heat.SampleStationary(WorldXZ.Of(position)) >= threshold;
		}

		private Vector3 ColdestDirection()
		{
			Vector3 best = Vector3.forward;
			float lowest = float.MaxValue;
			for (int i = 0; i < 8; i++)
			{
				Vector3 direction = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
				float heat = _session.Heat.SampleStationary(WorldXZ.Of(transform.position + direction * 3f));
				if (heat < lowest)
				{
					lowest = heat;
					best = direction;
				}
			}
			return best;
		}

		private static int CountAttackers()
		{
			int count = 0;
			foreach (FrostMote mote in ActiveMotes)
			{
				if (mote.IsAttacking)
				{
					count++;
				}
			}
			return count;
		}

		public void WarmWithPulse(Vector3 from)
		{
			if (_state == State.Spirit)
			{
				return;
			}
			TakeDamage(_session.Tuning.Enemy.PulseMoteWarmth, from);
			Scare(from);
		}

		public void Scare(Vector3 from)
		{
			if (_state == State.Spirit)
			{
				return;
			}
			_raidTarget = null;
			_nextRaidScan = Time.time + _session.Tuning.Enemy.RetreatSeconds;
			_threat = from;
			_state = State.Retreat;
			_timer = _session.Tuning.Enemy.RetreatSeconds;
		}

		public void TakeDamage(float amount, Vector3 from)
		{
			if (_state == State.Spirit)
			{
				return;
			}
			_hp -= amount;
			_hurtFlash = 1f;
			Vector3 push = transform.position - from;
			push.y = 0f;
			_rigidbody.AddForce(push.normalized * 4f, ForceMode.VelocityChange);
			if (_hp > 0f)
			{
				if (_state == State.Telegraph)
				{
					_state = State.Recover;
					_timer = _session.Tuning.Enemy.RecoverySeconds;
				}
				return;
			}
			Thaw();
		}

		private void Thaw()
		{
			_state = State.Spirit;
			_timer = 4f;
			ActiveMotes.Remove(this);
			_rigidbody.linearVelocity = Vector3.zero;
			_rigidbody.isKinematic = true;
			foreach (Collider shape in GetComponentsInChildren<Collider>())
			{
				shape.enabled = false;
			}
			if (_telegraphRing != null)
			{
				_telegraphRing.gameObject.SetActive(false);
			}
			AncientHearth hearth = FindAnyObjectByType<AncientHearth>();
			_spiritDestination = hearth != null ? hearth.transform.position + Vector3.up * 2f : transform.position + Vector3.up * 4f;
			if (_visual != null)
			{
				_visual.localScale = Vector3.one * 0.42f;
			}
			if (_body != null)
			{
				_body.GetPropertyBlock(_block);
				_block.SetColor(BaseColorId, new Color(0.9f, 0.97f, 1f));
				_block.SetColor(EmissionId, new Color(0.58f, 0.88f, 1f) * 2f);
				_body.SetPropertyBlock(_block);
			}
			_session.Notify(_text.Get("event.mote"));
		}

		private void UpdateSpirit(float dt)
		{
			_timer -= dt;
			transform.position = Vector3.MoveTowards(transform.position, _spiritDestination, 3f * dt) + Vector3.up * (0.4f * dt);
			if (_timer <= 0f || Vector3.Distance(transform.position, _spiritDestination) < 0.6f)
			{
				Destroy(gameObject);
			}
		}
	}
}
