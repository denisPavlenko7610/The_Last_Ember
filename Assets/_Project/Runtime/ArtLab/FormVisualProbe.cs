using LastEmber.Gameplay;
using LastEmber.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.ArtLab
{
	/// <summary>
	/// R01 visual experiment: one root, two presentations (human, spirit) and a one-shot transition on the spot.
	/// Presentation only — no gameplay state, input routing or save data. <see cref="Evaluate"/> poses the effect
	/// at a normalized time so editor captures are deterministic; in Play Mode T toggles the form.
	/// </summary>
	public sealed class FormVisualProbe : MonoBehaviour
	{
		[SerializeField] private Transform _human;
		[SerializeField] private Transform _spirit;
		[SerializeField] private EmberVisual _spiritVisual;
		[SerializeField] private ParticleSystem _wisps;
		[SerializeField] private ParticleSystem _ring;
		[SerializeField] private Light _flash;
		[SerializeField, Min(0.1f)] private float _seconds = 0.8f;
		[SerializeField] private bool _startAsSpirit;

		private Vector3 _humanScale = Vector3.one;
		private Vector3 _spiritScale = Vector3.one;
		private bool _scalesCaptured;
		private bool _isSpirit;
		private float _time = -1f;

		public bool IsSpirit => _isSpirit;
		public bool IsTransitioning => _time >= 0f;

		private void Awake()
		{
			CaptureScales();
			Snap(_startAsSpirit);
		}

		private void CaptureScales()
		{
			if (_scalesCaptured)
			{
				return;
			}
			_scalesCaptured = true;
			if (_human != null && _human.localScale.sqrMagnitude > 1e-6f)
			{
				_humanScale = _human.localScale;
			}
			if (_spirit != null && _spirit.localScale.sqrMagnitude > 1e-6f)
			{
				_spiritScale = _spirit.localScale;
			}
		}

		/// <summary>Show one form at rest, no effect.</summary>
		public void Snap(bool spirit)
		{
			CaptureScales();
			_isSpirit = spirit;
			_time = -1f;
			Apply(_human, _humanScale, spirit ? 0f : 1f, 0f);
			Apply(_spirit, _spiritScale, spirit ? 1f : 0f, 0f);
			if (_flash != null)
			{
				_flash.intensity = 0f;
			}
		}

		/// <summary>Start the transition to the other form; ignored while one is running.</summary>
		public void Toggle()
		{
			if (IsTransitioning)
			{
				return;
			}
			_time = 0f;
			_isSpirit = !_isSpirit;
			if (_wisps != null)
			{
				_wisps.Play(true);
			}
			if (_ring != null)
			{
				_ring.Play(true);
			}
		}

		/// <summary>Pose the transition into <paramref name="toSpirit"/> at normalized time 0..1 (edit-mode captures).</summary>
		public void Evaluate(bool toSpirit, float normalized)
		{
			CaptureScales();
			_isSpirit = toSpirit;
			Pose(Mathf.Clamp01(normalized));
			float seconds = normalized * _seconds;
			if (_wisps != null)
			{
				_wisps.Simulate(seconds, true, true);
			}
			if (_ring != null)
			{
				_ring.Simulate(seconds, true, true);
			}
		}

		private void Update()
		{
			Keyboard keyboard = Keyboard.current;
			if (keyboard != null && keyboard.tKey.wasPressedThisFrame)
			{
				Toggle();
			}
			if (!IsTransitioning)
			{
				return;
			}
			_time += Time.deltaTime;
			float t = Mathf.Clamp01(_time / _seconds);
			Pose(t);
			if (t >= 1f)
			{
				_time = -1f;
			}
		}

		private void Pose(float t)
		{
			FormTransitionPose.Pose(_human, _humanScale, _spirit, _spiritScale, _isSpirit, t, out float flash);
			if (_flash != null)
			{
				_flash.intensity = flash * 6f;
			}
			if (_spiritVisual != null && _isSpirit && t > 0.35f)
			{
				_spiritVisual.TriggerPulse();
			}
		}

		private static void Apply(Transform target, Vector3 baseScale, float amount, float squash) =>
			FormTransitionPose.Apply(target, baseScale, amount, squash);
	}
}
