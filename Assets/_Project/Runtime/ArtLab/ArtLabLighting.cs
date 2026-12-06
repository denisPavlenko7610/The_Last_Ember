using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace LastEmber.ArtLab
{
	/// <summary>
	/// R01 lighting presets for the ArtLab (morning, sunset, night). Presentation only: the game clock stays the
	/// authority for day phase in R03. Applies in the editor when changed; keys 1–3 switch presets in Play Mode.
	/// </summary>
	[ExecuteAlways]
	public sealed class ArtLabLighting : MonoBehaviour
	{
		[Serializable]
		public sealed class Preset
		{
			public string Name = "Day";
			public Vector3 SunEuler = new(40f, 120f, 0f);
			public Color SunColor = Color.white;
			public float SunIntensity = 1.2f;
			public float ShadowStrength = 0.75f;
			public Color AmbientSky = new(0.6f, 0.7f, 0.85f);
			public Color AmbientEquator = new(0.5f, 0.55f, 0.5f);
			public Color AmbientGround = new(0.3f, 0.28f, 0.25f);
			public Color Fog = new(0.75f, 0.82f, 0.85f);
			public Vector2 FogRange = new(45f, 120f);
			[Range(0f, 1f)] public float NightVolume;
			[Min(0f)] public float WarmLights = 1f;
			public bool NightObjects;
		}

		[SerializeField] private Light _sun;
		[SerializeField] private Camera _camera;
		[SerializeField] private Volume _nightVolume;
		[SerializeField] private Light[] _warmLights = Array.Empty<Light>();
		[SerializeField] private float[] _warmBaseIntensity = Array.Empty<float>();
		[SerializeField] private GameObject[] _nightOnly = Array.Empty<GameObject>();
		[SerializeField] private Preset[] _presets = Array.Empty<Preset>();
		[SerializeField] private int _active;

		public int Active => _active;
		public int Count => _presets.Length;
		public string ActiveName => _presets.Length == 0 ? string.Empty : _presets[Mathf.Clamp(_active, 0, _presets.Length - 1)].Name;

		private void OnEnable() => Apply(_active);

		[ContextMenu("Apply Morning")]
		private void ApplyMorning() => Apply(0);

		[ContextMenu("Apply Sunset")]
		private void ApplySunset() => Apply(1);

		[ContextMenu("Apply Night")]
		private void ApplyNight() => Apply(2);

		private void Update()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			Keyboard keyboard = Keyboard.current;
			if (keyboard == null)
			{
				return;
			}
			if (keyboard.digit1Key.wasPressedThisFrame)
			{
				Apply(0);
			}
			else if (keyboard.digit2Key.wasPressedThisFrame)
			{
				Apply(1);
			}
			else if (keyboard.digit3Key.wasPressedThisFrame)
			{
				Apply(2);
			}
		}

		public void Apply(int index)
		{
			if (_presets == null || _presets.Length == 0)
			{
				return;
			}
			_active = Mathf.Clamp(index, 0, _presets.Length - 1);
			Preset preset = _presets[_active];
			if (_sun != null)
			{
				_sun.transform.rotation = Quaternion.Euler(preset.SunEuler);
				_sun.color = preset.SunColor;
				_sun.intensity = preset.SunIntensity;
				_sun.shadowStrength = preset.ShadowStrength;
			}
			RenderSettings.ambientMode = AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = preset.AmbientSky;
			RenderSettings.ambientEquatorColor = preset.AmbientEquator;
			RenderSettings.ambientGroundColor = preset.AmbientGround;
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.fogColor = preset.Fog;
			RenderSettings.fogStartDistance = preset.FogRange.x;
			RenderSettings.fogEndDistance = preset.FogRange.y;
			if (_camera != null)
			{
				_camera.backgroundColor = preset.Fog;
			}
			if (_nightVolume != null)
			{
				_nightVolume.weight = preset.NightVolume;
			}
			for (int i = 0; i < _warmLights.Length; i++)
			{
				if (_warmLights[i] != null && i < _warmBaseIntensity.Length)
				{
					_warmLights[i].intensity = _warmBaseIntensity[i] * preset.WarmLights;
				}
			}
			foreach (GameObject go in _nightOnly)
			{
				if (go != null && go.activeSelf != preset.NightObjects)
				{
					go.SetActive(preset.NightObjects);
				}
			}
		}
	}
}
