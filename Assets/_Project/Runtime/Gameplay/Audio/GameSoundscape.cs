using LastEmber.Core;
using RD.Audio;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Valley soundscape: ambience layers follow warmth, weather and progress; music follows <see cref="MusicScheduler"/>.
	/// Presentation only — reads session state, never changes it (UX_AND_AUDIO §6).
	/// </summary>
	public sealed class GameSoundscape : MonoBehaviour
	{
		private const float GainEpsilon = 0.005f;
		private const float GainSlewSeconds = 0.2f;
		private const float WarmthFadeSeconds = 1.5f;
		private const float StormFadeRate = 0.25f;

		[SerializeField] private SoundscapeProfile _profile;

		private GameSession _session;
		private AudioService _audio;
		private MusicScheduler _music;
		private Layer _cold, _storm, _snow, _warm, _life;
		private AudioVoiceHandle _musicVoice;
		private float _warmth;
		private float _stormLevel;
		private float _nextCreak;
		private bool _wasNight;
		private int _sourcesBuilt;
		private bool _hearthActivated;

		public MusicScheduler Music => _music;

		[Inject]
		public void Construct(GameSession session, AudioService audio)
		{
			_session = session;
			_audio = audio;
		}

		private void Start()
		{
			_music = new MusicScheduler(_profile.Music, () => Random.value);
			_cold = StartLayer(_profile.ColdWind);
			_storm = StartLayer(_profile.Storm);
			_snow = StartLayer(_profile.Snowfall);
			_warm = StartLayer(_profile.Warmth);
			_life = StartLayer(_profile.Life);
			_wasNight = _session.Clock.IsNight;
			_sourcesBuilt = _session.Progress.SourcesBuilt;
			_hearthActivated = _session.Progress.HearthActivated;
			ScheduleCreak();
		}

		private void Update()
		{
			float dt = Time.deltaTime;
			WeatherState weather = _session.Clock.Weather;
			PlayerVitals vitals = _session.Vitals;
			GameProgress progress = _session.Progress;

			float stormTarget = weather == WeatherState.Storm ? 1f : weather == WeatherState.Warning ? 0.35f : 0f;
			_stormLevel = Mathf.MoveTowards(_stormLevel, stormTarget, dt * StormFadeRate);
			bool warmShelter = _session.Sanctuary.IsProtected;
			_warmth = Mathf.MoveTowards(_warmth, vitals.IsWarm || warmShelter ? 1f : 0f, dt / WarmthFadeSeconds);
			float calm = 1f - _stormLevel;

			_cold.SetGain(Mathf.Lerp(0.25f, 1f, 1f - _warmth) * Mathf.Lerp(1f, 0.3f, _stormLevel));
			_storm.SetGain(_stormLevel);
			_snow.SetGain(0.6f * calm);
			_warm.SetGain(_warmth * Mathf.Lerp(1f, 0.5f, _stormLevel));
			_life.SetGain(progress.HearthActivated ? _warmth * calm : 0f);

			UpdateCreak(weather, vitals);
			DetectMoments(progress);
			UpdateMusic(dt, weather != WeatherState.Clear || vitals.IsDead);
		}

		private void UpdateCreak(WeatherState weather, PlayerVitals vitals)
		{
			if (Time.time < _nextCreak)
			{
				return;
			}
			if (_profile.Creak != null && weather == WeatherState.Clear && !vitals.IsWarm)
			{
				_audio.Play(_profile.Creak);
			}
			ScheduleCreak();
		}

		private void DetectMoments(GameProgress progress)
		{
			bool night = _session.Clock.IsNight;
			if (_wasNight && !night)
			{
				_music.Trigger(MusicMoment.Dawn);
			}
			_wasNight = night;
			if (_sourcesBuilt == 0 && progress.SourcesBuilt > 0)
			{
				_music.Trigger(MusicMoment.FirstFire);
			}
			_sourcesBuilt = progress.SourcesBuilt;
			if (!_hearthActivated && progress.HearthActivated)
			{
				_music.Trigger(MusicMoment.HearthAwakened);
			}
			_hearthActivated = progress.HearthActivated;
		}

		private void UpdateMusic(float dt, bool suppressed)
		{
			if (_musicVoice != default && !_musicVoice.IsValid)
			{
				_musicVoice = default;
				_music.NotifyFinished();
			}

			MusicCommand command = _music.Tick(dt, suppressed);
			switch (command.Kind)
			{
				case MusicCommandKind.Play:
					StopMusic(_profile.ThemeFadeOutSeconds);
					AudioCue cue = _profile.MusicFor(command.Moment);
					float volume = command.Moment == MusicMoment.Calm ? _profile.CalmVolume : 1f;
					if (cue == null || !_audio.TryPlay(cue, out _musicVoice, volume))
					{
						_musicVoice = default;
						_music.NotifyFinished();
					}
					break;
				case MusicCommandKind.Stop:
					StopMusic(command.Moment == MusicMoment.Calm ? _profile.CalmFadeOutSeconds : _profile.ThemeFadeOutSeconds);
					break;
			}
		}

		private void StopMusic(float fadeSeconds)
		{
			_musicVoice.Stop(fadeSeconds);
			_musicVoice = default;
		}

		private void ScheduleCreak()
		{
			Vector2 range = _profile.CreakIntervalSeconds;
			_nextCreak = Time.time + Random.Range(range.x, range.y);
		}

		private Layer StartLayer(AudioCue cue)
		{
			if (cue == null)
			{
				return default;
			}
			AudioVoiceHandle handle = _audio.Play(cue);
			handle.FadeTo(0f, 0f);
			return new Layer(handle);
		}

		/// <summary>A looping ambience voice whose gain follows a target.</summary>
		private struct Layer
		{
			private readonly AudioVoiceHandle _handle;
			private float _gain;

			public Layer(AudioVoiceHandle handle)
			{
				_handle = handle;
				_gain = 0f;
			}

			public void SetGain(float gain)
			{
				if (Mathf.Abs(gain - _gain) < GainEpsilon)
				{
					return;
				}
				_gain = gain;
				_handle.FadeTo(gain, GainSlewSeconds);
			}
		}
	}
}
