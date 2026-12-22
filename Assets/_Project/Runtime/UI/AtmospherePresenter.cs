using LastEmber.Core;
using UnityEngine;
using UnityEngine.Rendering;
using RD.DependencyInjection;

namespace LastEmber.UI
{
	/// <summary>
	/// Drives sun, ambient, fog, post volumes and snowfall from the clock and weather. Presentation only
	/// (VISUAL_DIRECTION §3): a blue-hour day, an indigo night and a white-out storm where only fires read.
	/// </summary>
	public sealed class AtmospherePresenter : MonoBehaviour
	{
		[SerializeField] private Light _sun;
		[SerializeField] private ParticleSystem _snowfall;
		[SerializeField] private Transform _follow;
		[SerializeField] private Camera _camera;
		[SerializeField] private Volume _nightVolume;
		[SerializeField] private Volume _stormVolume;
		[SerializeField] private Gradient _sunColor;
		[SerializeField] private Gradient _ambientColor;
		[SerializeField] private AnimationCurve _sunIntensity = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		[Tooltip("Sun elevation range in degrees over the day (valley: a low sun behind the veil).")]
		[SerializeField] private Vector2 _sunElevation = new(18f, 30f);
		[Tooltip("Sun yaw at dawn and its sweep over the full cycle, degrees.")]
		[SerializeField] private Vector2 _sunYaw = new(170f, 120f);
		[SerializeField] private Color _fogClear = new(0.56f, 0.64f, 0.75f);
		[SerializeField] private Color _fogNight = new(0.12f, 0.16f, 0.27f);
		[SerializeField] private Color _fogStorm = new(0.72f, 0.78f, 0.86f);

		[Header("Fog beyond the followed point, metres (clear / night / storm)")]
		[SerializeField] private Vector2 _fogClearRange = new(6f, 48f);
		[SerializeField] private Vector2 _fogNightRange = new(2f, 32f);
		[SerializeField] private Vector2 _fogStormRange = new(-8f, 12f);

		private GameSession _session;
		private float _storm;

		[Inject]
		public void Construct(GameSession session) => _session = session;

		private void Update()
		{
			float phase = _session.Clock.DayPhase;
			WeatherState weather = _session.Clock.Weather;
			float stormTarget = weather == WeatherState.Storm ? 1f : weather == WeatherState.Warning ? 0.35f : 0f;
			_storm = Mathf.MoveTowards(_storm, stormTarget, Time.deltaTime * 0.25f);
			float night = NightFactor(phase);

			if (_sun != null)
			{
				_sun.color = _sunColor.Evaluate(phase);
				_sun.intensity = _sunIntensity.Evaluate(phase) * Mathf.Lerp(1f, 0.35f, _storm);
				_sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(_sunElevation.x, _sunElevation.y, Mathf.PingPong(phase * 2f, 1f)),
					_sunYaw.x + phase * _sunYaw.y, 0f);
			}
			Color ambient = _ambientColor.Evaluate(phase);
			RenderSettings.ambientLight = Color.Lerp(ambient, ambient * 0.7f + new Color(0.12f, 0.14f, 0.18f), _storm);

			Color fog = Color.Lerp(_fogClear, _fogNight, night);
			RenderSettings.fogColor = Color.Lerp(fog, Color.Lerp(_fogStorm, _fogNight * 1.6f, night), _storm);
			if (_camera != null)
			{
				_camera.backgroundColor = RenderSettings.fogColor;
			}
			Vector2 range = Vector2.Lerp(Vector2.Lerp(_fogClearRange, _fogNightRange, night), _fogStormRange, _storm);
			float focus = FocusDepth();
			RenderSettings.fogStartDistance = Mathf.Max(0f, focus + range.x);
			RenderSettings.fogEndDistance = Mathf.Max(RenderSettings.fogStartDistance + 1f, focus + range.y);

			if (_nightVolume != null)
			{
				_nightVolume.weight = night;
			}
			if (_stormVolume != null)
			{
				_stormVolume.weight = _storm;
			}

			if (_snowfall != null)
			{
				if (_follow != null)
				{
					_snowfall.transform.position = _follow.position + new Vector3(0f, 9f, 0f);
				}
				ParticleSystem.EmissionModule emission = _snowfall.emission;
				emission.rateOverTime = Mathf.Lerp(25f, 420f, _storm);
				ParticleSystem.VelocityOverLifetimeModule velocity = _snowfall.velocityOverLifetime;
				velocity.x = Mathf.Lerp(0.3f, 5f, _storm);
			}
		}

		/// <summary>View depth of the followed point, so fog distances are measured from what the player looks at.</summary>
		private float FocusDepth()
		{
			if (_camera == null || _follow == null)
			{
				return 30f;
			}
			Transform view = _camera.transform;
			return Vector3.Dot(_follow.position - view.position, view.forward);
		}

		/// <summary>0 by day, 1 at night, with short dusk and dawn ramps.</summary>
		private static float NightFactor(float phase) =>
			Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.56f, phase)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f, 0.92f, phase));
	}
}
