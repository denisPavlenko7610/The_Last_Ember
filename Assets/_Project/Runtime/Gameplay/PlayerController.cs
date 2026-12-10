using System;
using System.Collections.Generic;
using LastEmber.Core;
using RD.TopDownCharacter;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The one player root: camera-relative movement through the TopDownCharacter motor, warmth/HP ticking,
	/// context interaction (E), attack (LMB), heat pulse (Space), death and respawn at the checkpoint.
	/// Every action passes the shared form check (<see cref="PlayerFormState"/>) before it starts.
	/// </summary>
	[RequireComponent(typeof(TopDownCharacter))]
	public sealed class PlayerController : MonoBehaviour
	{
		private readonly Collider[] _hits = new Collider[24];

		[SerializeField] private Camera _camera;
		[SerializeField] private EmberVisual _visual;
		[SerializeField] private LootBag _lootBagPrefab;
		[SerializeField] private ParticleSystem _pulseBurst;
		[SerializeField] private Vector2 _zoomLimits = new(4.5f, 9f);

		private GameSession _session;
		private EmberText _text;
		private PauseService _pause;
		private IObjectResolver _resolver;
		private TopDownCharacter _character;
		private Rigidbody _body;
		private BuildController _build;
		private IInteractable _focus;
		private bool _focusAllowed;
		private IInteractable _pending;
		private float _pendingRemaining;
		private float _pendingTotal;
		private float _attackCooldown;
		private float _pulseCooldown;
		private float _pulseRemaining;
		private HeatSource _pulseSource;

		public EmberInput Input { get; private set; }
		public string FocusPrompt { get; private set; }
		public float PendingProgress => _pending == null ? 0f : 1f - _pendingRemaining / Mathf.Max(0.01f, _pendingTotal);
		public float PulseCooldownRemaining => _pulseCooldown;
		public Camera ViewCamera => _camera;
		public bool InventoryOpen { get; private set; }
		public event Action WeaponAttackPerformed;

		[Inject]
		public void Construct(GameSession session, PauseService pause, IObjectResolver resolver, EmberText text)
		{
			_session = session;
			_text = text;
			_pause = pause;
			_resolver = resolver;
		}

		private void Awake()
		{
			_character = GetComponent<TopDownCharacter>();
			_body = GetComponent<Rigidbody>();
			_build = GetComponent<BuildController>();
			Input = new EmberInput();
		}

		private void Start()
		{
			_session.Progress.Checkpoint = transform.position;
			_session.Form.Changed += OnFormChanged;
		}

		private void OnDestroy()
		{
			if (_session != null)
			{
				_session.Form.Changed -= OnFormChanged;
			}
			Input?.Dispose();
		}

		/// <summary>True when the current form may do this now; otherwise tells the player why (GDD §3.2, §3.5).</summary>
		public bool Permit(PlayerAction action)
		{
			FormCheck check = _session.Form.Check(action);
			if (check == FormCheck.Allowed)
			{
				return true;
			}
			_session.Notify(DeniedText(action, check));
			return false;
		}

		private string DeniedText(PlayerAction action, FormCheck check)
		{
			if (check == FormCheck.Transforming)
			{
				return _text.Get("form.denied.transforming");
			}
			if (action == PlayerAction.RememberTrace)
			{
				return _text.Get("ui.error.spirit_required");
			}
			return FormRules.Allows(_session.Form.Rules, PlayerForm.Human, action)
				? _text.Get("form.denied.human")
				: _text.Get("form.denied.spirit");
		}

		private void OnFormChanged(PlayerForm form, bool animated)
		{
			// A started-but-unfinished interaction is dropped without spending anything (GDD §3.5).
			_pending = null;
			if (_build != null && !_session.Form.Allows(PlayerAction.Build))
			{
				_build.Cancel();
			}
		}

		private void Update()
		{
			if (Input.Consume(Input.Pause))
			{
				_build?.Cancel();
				_pause.Toggle();
			}
			if (_pause.IsPaused)
			{
				Input.ClearPresses();
				_character.SetMoveInput(Vector2.zero);
				return;
			}

			float dt = Time.deltaTime;
			UpdateMovement();
			UpdateZoom();
			if (Input.Consume(Input.Inventory))
			{
				InventoryOpen = !InventoryOpen;
			}

			Vector2 xz = WorldXZ.Of(transform.position);
			_session.Vitals.Tick(dt, _session.Heat.SampleStationary(xz), _session.Heat.SamplePermanent(xz),
				_session.IsStorm, _session.ActiveProfile, _session.Tuning.Heat);
			if (_session.Vitals.IsDead)
			{
				Die();
				return;
			}

			_attackCooldown = Mathf.Max(0f, _attackCooldown - dt);
			_pulseCooldown = Mathf.Max(0f, _pulseCooldown - dt);
			UpdatePulse(dt);
			UpdateInteraction(dt);

			bool building = _build != null && _build.IsActive;
			if (!building && Input.Consume(Input.Attack))
			{
				TryAttack();
			}
			if (Input.Consume(Input.Pulse))
			{
				TryPulse();
			}
			if (_visual != null)
			{
				_visual.SetWarmth(_session.Vitals.Warmth / _session.Vitals.MaxWarmth);
				_visual.SetVelocity(_body.linearVelocity);
			}
		}

		private void UpdateMovement()
		{
			Vector2 raw = Input.Move.ReadValue<Vector2>();
			float yaw = _camera != null ? _camera.transform.eulerAngles.y : 0f;
			Vector3 world = Quaternion.Euler(0f, yaw, 0f) * new Vector3(raw.x, 0f, raw.y);
			_character.SetMoveInput(new Vector2(world.x, world.z));
			if (_camera != null && TryGetPointerGround(out Vector3 point))
			{
				_character.AimAt(point);
			}
		}

		private void UpdateZoom()
		{
			float scroll = EmberInput.Scroll;
			if (_camera != null && _camera.orthographic && Mathf.Abs(scroll) > 0.01f)
			{
				_camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize - Mathf.Sign(scroll) * 0.5f,
					_zoomLimits.x, _zoomLimits.y);
			}
		}

		public bool TryGetPointerGround(out Vector3 point)
		{
			point = default;
			if (_camera == null)
			{
				return false;
			}
			Ray ray = _camera.ScreenPointToRay(EmberInput.PointerPosition);
			var plane = new Plane(Vector3.up, Vector3.zero);
			if (!plane.Raycast(ray, out float distance))
			{
				return false;
			}
			point = ray.GetPoint(distance);
			return true;
		}

		private void UpdateInteraction(float dt)
		{
			_focus = FindFocus(out string prompt);
			FocusPrompt = prompt;
			if (_pending != null)
			{
				bool moved = Input.Move.ReadValue<Vector2>().sqrMagnitude > 0.01f;
				if (moved || _pending != _focus)
				{
					_pending = null;
				}
				else
				{
					_pendingRemaining -= dt;
					if (_pendingRemaining <= 0f)
					{
						IInteractable done = _pending;
						_pending = null;
						if (Permit(done.Action))
						{
							done.Interact();
						}
					}
				}
			}
			if (Input.Consume(Input.Alternate) && _pending == null && _focus is IAlternateInteractable alternate
				&& alternate.TryGetAlternatePrompt(out _) && Permit(alternate.AlternateAction))
			{
				alternate.InteractAlternate();
			}
			bool interact = Input.Consume(Input.Interact);
			if (_pending == null && _focus != null && interact && Permit(_focus.Action))
			{
				if (_focus.InteractSeconds <= 0f)
				{
					_focus.Interact();
				}
				else
				{
					_pending = _focus;
					_pendingTotal = _pendingRemaining = _focus.InteractSeconds;
				}
			}
		}

		private IInteractable FindFocus(out string prompt)
		{
			prompt = null;
			float reach = _session.Tuning.Player.InteractionDistanceMeters;
			int count = Physics.OverlapSphereNonAlloc(transform.position, reach + 1.5f, _hits, ~0, QueryTriggerInteraction.Collide);
			IInteractable best = null;
			float bestDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider hit = _hits[i];
				if (hit.attachedRigidbody == _body)
				{
					continue;
				}
				IInteractable candidate = hit.GetComponentInParent<IInteractable>();
				if (candidate == null)
				{
					continue;
				}
				Vector3 closest = hit.ClosestPoint(transform.position);
				closest.y = transform.position.y;
				float distance = Vector3.Distance(closest, transform.position);
				if (distance > reach || distance >= bestDistance || !candidate.TryGetPrompt(out string text))
				{
					continue;
				}
				best = candidate;
				bestDistance = distance;
				prompt = text;
			}
			_focusAllowed = best == null || _session.Form.Allows(best.Action);
			if (!_focusAllowed)
			{
				prompt = _text.Get(FormRules.Allows(_session.Form.Rules, PlayerForm.Human, best.Action)
					? "form.prompt.human"
					: "form.prompt.spirit", prompt);
			}
			if (best is IAlternateInteractable alternate && alternate.TryGetAlternatePrompt(out string second))
			{
				prompt = string.IsNullOrEmpty(prompt) ? second : prompt + "\n" + second;
			}
			return best;
		}

		private void TryAttack()
		{
			if (_attackCooldown > 0f || !Permit(PlayerAction.WeaponAttack))
			{
				return;
			}
			PlayerTuning tuning = _session.Tuning.Player;
			_attackCooldown = tuning.AttackCooldownSeconds;
			Vector3 aim = transform.forward;
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				Vector3 offset = mote.transform.position - transform.position;
				offset.y = 0f;
				if (offset.magnitude > tuning.AttackRangeMeters + 0.4f
					|| Vector3.Angle(aim, offset) > tuning.AttackConeDegrees * 0.5f)
				{
					continue;
				}
				mote.TakeDamage(tuning.AttackDamage, transform.position);
			}
			if (WeaponAttackPerformed != null)
			{
				WeaponAttackPerformed.Invoke();
			}
			else
			{
				_visual?.TriggerAttack();
			}
		}

		private void TryPulse()
		{
			PlayerTuning tuning = _session.Tuning.Player;
			if (_pulseCooldown > 0f || !Permit(PlayerAction.Pulse))
			{
				return;
			}
			if (!_session.Vitals.TrySpendWarmth(tuning.ImpulseCostWarmth))
			{
				_session.Notify(_text.Get("interaction.pulse.cold"));
				return;
			}
			_pulseCooldown = tuning.ImpulseCooldownSeconds;
			_pulseRemaining = tuning.ImpulseDurationSeconds;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _session.Heat.AddSource(WorldXZ.Of(transform.position), tuning.ImpulseRadiusMeters, HeatSourceFlags.Pulse);
			_visual?.TriggerPulse();
			if (_pulseBurst != null)
			{
				_pulseBurst.Play();
			}
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				if (Vector3.Distance(mote.transform.position, transform.position) <= tuning.ImpulseRadiusMeters + 1.5f)
				{
					mote.WarmWithPulse(transform.position);
				}
			}
		}

		private void UpdatePulse(float dt)
		{
			if (_pulseSource == null)
			{
				return;
			}
			_pulseRemaining -= dt;
			if (_pulseRemaining <= 0f)
			{
				_session.Heat.RemoveSource(_pulseSource);
				_pulseSource = null;
			}
		}

		internal bool CanSpawnLoot => _lootBagPrefab != null;

		internal LootBag SpawnLoot(Vector3 position, IEnumerable<ItemStack> stacks)
		{
			LootBag bag = _resolver.Instantiate(_lootBagPrefab, position, Quaternion.identity);
			bag.SetContents(stacks);
			return bag;
		}

		internal void CaptureMotion(PlayerSnapshot snapshot)
		{
			snapshot.Position = _body.position;
			snapshot.Yaw = transform.eulerAngles.y;
			snapshot.PulseCooldown = _pulseCooldown;
			snapshot.PulseRemaining = _pulseSource == null ? 0f : _pulseRemaining;
			snapshot.PulseCenter = _pulseSource == null ? Vector2.zero : _pulseSource.Center;
			snapshot.AttackCooldown = _attackCooldown;
		}

		internal void RestoreMotion(PlayerSnapshot snapshot)
		{
			_build?.Cancel();
			_focus = null;
			_pending = null;
			FocusPrompt = null;
			InventoryOpen = false;
			Input.ClearPresses();
			_character.ResetMotion();
			_body.position = snapshot.Position;
			_body.rotation = Quaternion.Euler(0f, snapshot.Yaw, 0f);
			transform.SetPositionAndRotation(_body.position, _body.rotation);
			_pulseCooldown = snapshot.PulseCooldown;
			_attackCooldown = snapshot.AttackCooldown;
			_pulseRemaining = snapshot.PulseRemaining;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _pulseRemaining > 0f
				? _session.Heat.AddSource(snapshot.PulseCenter, _session.Tuning.Player.ImpulseRadiusMeters, HeatSourceFlags.Pulse)
				: null;
		}

		private void Die()
		{
			_build?.Cancel();
			_pending = null;
			List<ItemStack> dropped = _session.Inventory.TakeFraction(_session.Tuning.DeathDropFraction, ItemIds.IsOrdinary);
			if (dropped.Count > 0 && _lootBagPrefab != null)
			{
				SpawnLoot(new Vector3(transform.position.x, 0f, transform.position.z), dropped);
			}
			Vector3 checkpoint = _session.Progress.Checkpoint;
			_body.position = checkpoint;
			transform.position = checkpoint;
			_character.ResetMotion();
			_session.Vitals.Restore();
			// Respawn decides the form from clock and place, without replaying the transformation (GDD §3.5).
			_session.Forms?.RequestResolve();
			_session.Notify(dropped.Count > 0
				? _text.Get("event.death.drop", _text.Stacks(dropped))
				: _text.Get("event.death"));
		}
	}
}
