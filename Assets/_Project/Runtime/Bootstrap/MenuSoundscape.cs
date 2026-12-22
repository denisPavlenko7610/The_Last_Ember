using RD.Audio;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Bootstrap
{
	/// <summary>
	/// Main menu sound: quiet ambience loops and a playlist of menu-only themes separated by ambience gaps
	/// (UX_AND_AUDIO §6.4). Fades everything out as the next scene loads.
	/// </summary>
	public sealed class MenuSoundscape : MonoBehaviour
	{
		[SerializeField] private AudioCue[] _ambience = System.Array.Empty<AudioCue>();
		[SerializeField] private AudioCue[] _playlist = System.Array.Empty<AudioCue>();
		[SerializeField, Min(0f)] private float _firstTrackDelaySeconds = 2f;
		[SerializeField] private Vector2 _gapSeconds = new(20f, 35f);

		private AudioService _audio;
		private AudioVoiceHandle _track;
		private int _next;
		private float _nextTrackAt;

		[Inject]
		public void Construct(AudioService audio) => _audio = audio;

		private void Start()
		{
			PlayAmbience();
			_nextTrackAt = Time.unscaledTime + _firstTrackDelaySeconds;
		}

		private void Update()
		{
			if (_track.IsValid)
			{
				return;
			}
			if (_track != default)
			{
				_track = default;
				_nextTrackAt = Time.unscaledTime + Random.Range(_gapSeconds.x, _gapSeconds.y);
			}
			if (_playlist.Length == 0 || Time.unscaledTime < _nextTrackAt)
			{
				return;
			}
			AudioCue cue = _playlist[_next];
			_next = (_next + 1) % _playlist.Length;
			if (cue == null || !_audio.TryPlay(cue, out _track))
			{
				_track = default;
				_nextTrackAt = Time.unscaledTime + _gapSeconds.x;
			}
		}

		/// <summary>Starts fading every menu voice without delaying the scene transition.</summary>
		public void FadeOut(float seconds)
		{
			enabled = false;
			_audio.StopAll(seconds);
		}

		public void Resume()
		{
			_audio.StopAll();
			_track = default;
			PlayAmbience();
			_nextTrackAt = Time.unscaledTime + _firstTrackDelaySeconds;
			enabled = true;
		}

		private void PlayAmbience()
		{
			foreach (AudioCue cue in _ambience)
			{
				if (cue != null)
				{
					_audio.Play(cue);
				}
			}
		}
	}
}
