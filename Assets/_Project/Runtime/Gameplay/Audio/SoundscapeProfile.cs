using LastEmber.Core;
using RD.Audio;
using UnityEngine;

namespace LastEmber.Gameplay
{
	/// <summary>Cues and timing of the valley soundscape (UX_AND_AUDIO §6.2–6.3). Authored by Build Audio Assets.</summary>
	[CreateAssetMenu(fileName = "Soundscape", menuName = "Last Ember/Soundscape Profile")]
	public sealed class SoundscapeProfile : ScriptableObject
	{
		[Header("Ambience loops (2D)")]
		[SerializeField] private AudioCue _coldWind;
		[SerializeField] private AudioCue _storm;
		[SerializeField] private AudioCue _snowfall;
		[SerializeField] private AudioCue _warmth;
		[SerializeField] private AudioCue _life;

		[Header("Ambience one-shots")]
		[SerializeField] private AudioCue _creak;
		[SerializeField] private Vector2 _creakIntervalSeconds = new(25f, 60f);

		[Header("Music")]
		[SerializeField] private AudioCue _firstFireTheme;
		[SerializeField] private AudioCue _dawnTheme;
		[SerializeField] private AudioCue _hearthTheme;
		[Tooltip("Weighted pool of quiet tracks for long silences.")]
		[SerializeField] private AudioCue _calm;
		[SerializeField, Range(0f, 1f)] private float _calmVolume = 0.4f;
		[SerializeField, Min(0f)] private float _themeFadeOutSeconds = 4f;
		[SerializeField, Min(0f)] private float _calmFadeOutSeconds = 10f;
		[SerializeField] private MusicTuning _music = new();

		public AudioCue ColdWind => _coldWind;
		public AudioCue Storm => _storm;
		public AudioCue Snowfall => _snowfall;
		public AudioCue Warmth => _warmth;
		public AudioCue Life => _life;
		public AudioCue Creak => _creak;
		public Vector2 CreakIntervalSeconds => _creakIntervalSeconds;
		public float CalmVolume => _calmVolume;
		public float ThemeFadeOutSeconds => _themeFadeOutSeconds;
		public float CalmFadeOutSeconds => _calmFadeOutSeconds;
		public MusicTuning Music => _music;

		public AudioCue MusicFor(MusicMoment moment) => moment switch
		{
			MusicMoment.Calm => _calm,
			MusicMoment.Dawn => _dawnTheme,
			MusicMoment.FirstFire => _firstFireTheme,
			MusicMoment.HearthAwakened => _hearthTheme,
			_ => null
		};
	}
}
