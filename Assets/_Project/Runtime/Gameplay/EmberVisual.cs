using UnityEngine;

namespace LastEmber.Gameplay
{
	/// <summary>Visual-only animation of the ember child: bob, squash, tilt, blink, warmth glow, pulse/attack flashes.</summary>
	public sealed class EmberVisual : MonoBehaviour
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
		private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

		[SerializeField] private Renderer _body;
		[SerializeField] private Transform[] _eyes;
		[SerializeField] private Light _glow;
		[SerializeField] private Color _warmCore = new(1f, 0.62f, 0.2f);
		[SerializeField] private Color _coldCore = new(0.45f, 0.6f, 0.9f);
		[SerializeField, Range(0f, 1f)] private float _bodyAlpha = 1f;

		private MaterialPropertyBlock _block;
		private Vector3 _baseScale;
		private Vector3 _eyeScale;
		private Vector3 _velocity;
		private float _warmth = 1f;
		private float _blinkTimer = 2f;
		private float _blink;
		private float _pulse;
		private float _attack;

		private void Awake()
		{
			_block = new MaterialPropertyBlock();
			_baseScale = transform.localScale;
			_eyeScale = _eyes != null && _eyes.Length > 0 ? _eyes[0].localScale : Vector3.one;
		}

		public void SetWarmth(float ratio) => _warmth = Mathf.Clamp01(ratio);
		public void SetVelocity(Vector3 velocity) => _velocity = velocity;
		public void TriggerPulse() => _pulse = 1f;
		public void TriggerAttack() => _attack = 1f;

		private void Update()
		{
			float dt = Time.deltaTime;
			float t = Time.time;
			_pulse = Mathf.Max(0f, _pulse - dt * 2.5f);
			_attack = Mathf.Max(0f, _attack - dt * 5f);

			float speed = new Vector2(_velocity.x, _velocity.z).magnitude;
			float stretch = 1f + Mathf.Sin(t * 3.1f) * 0.035f + Mathf.Min(speed, 4f) * 0.012f + _pulse * 0.12f;
			float squash = 1f / Mathf.Sqrt(stretch);
			transform.localScale = new Vector3(_baseScale.x * squash, _baseScale.y * stretch, _baseScale.z * squash);
			transform.localPosition = new Vector3(0f, Mathf.Sin(t * 2.2f) * 0.03f, _attack * 0.25f);
			float tilt = Mathf.Clamp(speed * 2.5f, 0f, 10f);
			transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);

			_blinkTimer -= dt;
			if (_blinkTimer <= 0f)
			{
				_blink = 0.12f;
				_blinkTimer = Random.Range(2.2f, 4.5f);
			}
			_blink = Mathf.Max(0f, _blink - dt);
			if (_eyes != null)
			{
				float open = _blink > 0f ? 0.1f : 1f;
				foreach (Transform eye in _eyes)
				{
					eye.localScale = new Vector3(_eyeScale.x, _eyeScale.y * open, _eyeScale.z);
				}
			}

			Color core = Color.Lerp(_coldCore, _warmCore, _warmth);
			float flicker = 0.9f + 0.1f * Mathf.Sin(t * 11f) * Mathf.Sin(t * 4.3f);
			float intensity = Mathf.Lerp(0.22f, 3.4f, _warmth) * flicker + _pulse * 4f;
			if (_body != null)
			{
				_body.GetPropertyBlock(_block);
				Color body = Color.Lerp(core, Color.white, 0.12f);
				body.a = _bodyAlpha;
				_block.SetColor(BaseColorId, body);
				_block.SetColor(EmissionId, core * intensity);
				_body.SetPropertyBlock(_block);
			}
			if (_glow != null)
			{
				_glow.color = core;
				_glow.intensity = 0.35f + _warmth * 1.05f + _pulse * 6f;
				_glow.range = Mathf.Lerp(1.3f, 2.8f, _warmth) + _pulse * 3f;
			}
		}
	}
}
