using LastEmber.Core;
using LastEmber.Gameplay;
using RD.Audio;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.UI
{
	/// <summary>
	/// Shows the session's <see cref="PlayerFormState"/> on the one player root: human and spirit presentations share
	/// the root's capsule, position and facing. A form change plays the one-shot transformation; load and respawn snap.
	/// Presentation only — capabilities and state stay in the session.
	/// </summary>
	[DefaultExecutionOrder(20)]
	public sealed class PlayerFormPresenter : MonoBehaviour
	{
 		private static readonly int SpeedId = Animator.StringToHash("Speed");
 		private static readonly int AttackId = Animator.StringToHash("Attack");
 		private static readonly int GatherId = Animator.StringToHash("Gather");
 		private static readonly int DodgeId = Animator.StringToHash("Dodge");
 		private static readonly int HurtId = Animator.StringToHash("Hurt");

		[SerializeField] private Transform _human;
		[SerializeField] private Transform _spirit;
		[SerializeField] private Animator _humanAnimator;
		[SerializeField] private EmberVisual _spiritVisual;
		[SerializeField] private ParticleSystem _wisps;
		[SerializeField] private ParticleSystem _ring;
		[SerializeField] private Light _flash;
		[SerializeField] private float _flashIntensity = 6f;
		[SerializeField] private AudioCue _transformCue;

		private GameSession _session;
		private AudioService _audio;
		private PlayerController _player;
		private Rigidbody _body;
		private Vector3 _humanScale = Vector3.one;
		private Vector3 _spiritScale = Vector3.one;
		private PlayerForm _shown;
		private float _time = -1f;

		public PlayerForm Shown => _shown;
		public bool IsPlaying => _time >= 0f;

		[Inject]
		public void Construct(GameSession session, AudioService audio, PlayerController player)
		{
			_session = session;
			_audio = audio;
			_player = player;
		}

		private void Awake()
		{
			_body = GetComponent<Rigidbody>();
			if (_human != null)
			{
				_humanScale = _human.localScale;
			}
			if (_spirit != null)
			{
				_spiritScale = _spirit.localScale;
			}
		}

		private void Start()
		{
			_session.Form.Changed += OnChanged;
			_session.Vitals.Damaged += OnDamaged;
			if (_player != null)
			{
				_player.WeaponAttackPerformed += TriggerAttack;
				_player.GatherPerformed += TriggerGather;
				_player.DodgePerformed += TriggerDodge;
			}
			Snap(_session.Form.Current);
		}

		private void OnDestroy()
		{
			if (_session != null)
			{
				_session.Form.Changed -= OnChanged;
				_session.Vitals.Damaged -= OnDamaged;
			}
			if (_player != null)
			{
				_player.WeaponAttackPerformed -= TriggerAttack;
				_player.GatherPerformed -= TriggerGather;
				_player.DodgePerformed -= TriggerDodge;
			}
		}

		/// <summary>Weapon swing on the human presentation; the spirit answers with its pulse instead.</summary>
		public void TriggerAttack() => TriggerHumanAction(AttackId);

		public void TriggerGather() => TriggerHumanAction(GatherId);

		public void TriggerDodge() => TriggerHumanAction(DodgeId);

		private void OnDamaged()
		{
			if (!_session.Vitals.IsDead)
			{
				TriggerHumanAction(HurtId);
			}
		}

		private void TriggerHumanAction(int parameter)
		{
			if (_shown == PlayerForm.Human && _humanAnimator != null && _humanAnimator.isActiveAndEnabled)
			{
				_humanAnimator.SetTrigger(parameter);
			}
		}

		private void OnChanged(PlayerForm form, bool animated)
		{
			if (!animated)
			{
				Snap(form);
				return;
			}
			_shown = form;
			_time = 0f;
			if (_wisps != null)
			{
				_wisps.Play(true);
			}
			if (_ring != null)
			{
				_ring.Play(true);
			}
			if (_transformCue != null)
			{
				_audio?.TryPlayAt(_transformCue, transform.position, out _);
			}
		}

		private void Snap(PlayerForm form)
		{
			_shown = form;
			_time = -1f;
			bool spirit = form == PlayerForm.Spirit;
			FormTransitionPose.Apply(_human, _humanScale, spirit ? 0f : 1f, 0f);
			FormTransitionPose.Apply(_spirit, _spiritScale, spirit ? 1f : 0f, 0f);
			if (_flash != null)
			{
				_flash.intensity = 0f;
			}
		}

		private void Update()
		{
			Vector3 velocity = _body != null ? _body.linearVelocity : Vector3.zero;
			velocity.y = 0f;
			if (_humanAnimator != null && _humanAnimator.isActiveAndEnabled)
			{
				_humanAnimator.SetFloat(SpeedId, velocity.magnitude, 0.1f, Time.deltaTime);
			}
			if (_time < 0f)
			{
				return;
			}
			_time += Time.deltaTime;
			float t = Mathf.Clamp01(_time / Mathf.Max(0.01f, _session.Form.TransitionSeconds));
			bool toSpirit = _shown == PlayerForm.Spirit;
			FormTransitionPose.Pose(_human, _humanScale, _spirit, _spiritScale, toSpirit, t, out float flash);
			if (_flash != null)
			{
				_flash.intensity = flash * _flashIntensity;
			}
			if (_spiritVisual != null && toSpirit && t > 0.35f)
			{
				_spiritVisual.TriggerPulse();
			}
			if (t >= 1f)
			{
				Snap(_shown);
			}
		}
	}

	/// <summary>The R01 transformation curve, shared by the ArtLab probe and the player form presenter.</summary>
	public static class FormTransitionPose
	{
		/// <summary>Outgoing form squashes and collapses (0..0.45), the incoming one rises with a small overshoot (0.35..1).</summary>
		public static void Pose(Transform human, Vector3 humanScale, Transform spirit, Vector3 spiritScale, bool toSpirit, float t,
			out float flash)
		{
			float outgoing = 1f - Smooth(Mathf.InverseLerp(0.05f, 0.45f, t));
			float incoming = Overshoot(Mathf.InverseLerp(0.35f, 1f, t));
			float squash = Mathf.Sin(Mathf.InverseLerp(0f, 0.45f, t) * Mathf.PI) * 0.35f;
			Apply(toSpirit ? human : spirit, toSpirit ? humanScale : spiritScale, outgoing, squash);
			Apply(toSpirit ? spirit : human, toSpirit ? spiritScale : humanScale, incoming, 0f);
			flash = Mathf.Max(0f, 1f - Mathf.Abs(t - 0.4f) / 0.4f);
		}

		public static void Apply(Transform target, Vector3 baseScale, float amount, float squash)
		{
			if (target == null)
			{
				return;
			}
			bool visible = amount > 0.001f;
			if (target.gameObject.activeSelf != visible)
			{
				target.gameObject.SetActive(visible);
			}
			if (!visible)
			{
				// A hidden form keeps its rest scale, so saved scenes and later Awake calls never capture zero.
				target.localScale = baseScale;
				return;
			}
			float width = amount * (1f + squash);
			float height = amount * (1f - squash);
			target.localScale = new Vector3(baseScale.x * width, baseScale.y * height, baseScale.z * width);
		}

		private static float Smooth(float x) => x * x * (3f - 2f * x);

		private static float Overshoot(float x)
		{
			if (x <= 0f)
			{
				return 0f;
			}
			const float c = 1.9f;
			float p = x - 1f;
			return 1f + (c + 1f) * p * p * p + c * p * p;
		}
	}
}
