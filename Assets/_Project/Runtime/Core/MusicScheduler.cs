using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Music moments in priority order: a later value outranks an earlier one.</summary>
	public enum MusicMoment
	{
		None,
		Calm,
		Dawn,
		FirstFire,
		HearthAwakened
	}

	public enum MusicCommandKind
	{
		None,
		Play,
		Stop
	}

	public readonly struct MusicCommand
	{
		public MusicCommand(MusicCommandKind kind, MusicMoment moment)
		{
			Kind = kind;
			Moment = moment;
		}

		public MusicCommandKind Kind { get; }

		/// <summary>The moment to start, or the moment being stopped.</summary>
		public MusicMoment Moment { get; }

		public static MusicCommand Nothing => default;
	}

	/// <summary>Timing of in-game music (UX_AND_AUDIO §6.3). Game seconds; pause freezes them.</summary>
	[Serializable]
	public sealed class MusicTuning
	{
		[Tooltip("Pure ambience at the start of a session before calm music may play.")]
		public float InitialSilenceSeconds = 120f;

		[Tooltip("Random silence after any music before calm music may play again.")]
		public Vector2 SilenceGapSeconds = new(180f, 360f);

		[Tooltip("Calm music is faded out after this long.")]
		public float CalmMaxSeconds = 180f;

		[Tooltip("How long a triggered moment waits for a free window (storm, another theme) before it is dropped.")]
		public float PendingEventSeconds = 20f;
	}

	/// <summary>
	/// Decides when in-game music plays. Ambience is the default; event themes play once per session; calm music fills
	/// long silences; nothing plays while suppressed (storm, warning, death). Plain C#, driven by the presenter.
	/// </summary>
	public sealed class MusicScheduler
	{
		private readonly MusicTuning _tuning;
		private readonly Func<float> _random01;
		private readonly HashSet<MusicMoment> _triggered = new();
		private MusicMoment _pending;
		private float _pendingAge;
		private float _silence;
		private float _gap;
		private float _playingFor;

		public MusicScheduler(MusicTuning tuning, Func<float> random01)
		{
			_tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
			_random01 = random01 ?? throw new ArgumentNullException(nameof(random01));
			_gap = tuning.InitialSilenceSeconds;
		}

		public MusicMoment Playing { get; private set; }

		public MusicMoment Pending => _pending;

		/// <summary>Seconds of silence still required before calm music.</summary>
		public float SilenceRemaining => Playing == MusicMoment.None ? Mathf.Max(0f, _gap - _silence) : 0f;

		public bool WasTriggered(MusicMoment moment) => _triggered.Contains(moment);

		/// <summary>Queue a one-time event theme. Repeats and weaker moments than the pending one are ignored.</summary>
		public void Trigger(MusicMoment moment)
		{
			if (moment is MusicMoment.None or MusicMoment.Calm)
			{
				throw new ArgumentOutOfRangeException(nameof(moment), moment, "Only event moments can be triggered.");
			}
			if (!_triggered.Add(moment) || moment < _pending)
			{
				return;
			}
			_pending = moment;
			_pendingAge = 0f;
		}

		public MusicCommand Tick(float dt, bool suppressed)
		{
			if (dt < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(dt));
			}
			if (_pending != MusicMoment.None)
			{
				_pendingAge += dt;
				if (_pendingAge > _tuning.PendingEventSeconds)
				{
					_pending = MusicMoment.None;
				}
			}

			if (suppressed)
			{
				_silence = 0f;
				return Playing == MusicMoment.None ? MusicCommand.Nothing : Finish(MusicCommandKind.Stop);
			}

			if (_pending != MusicMoment.None && Playing is MusicMoment.None or MusicMoment.Calm)
			{
				return Start(TakePending());
			}

			if (Playing == MusicMoment.None)
			{
				_silence += dt;
				return _silence >= _gap ? Start(MusicMoment.Calm) : MusicCommand.Nothing;
			}

			_playingFor += dt;
			return Playing == MusicMoment.Calm && _playingFor >= _tuning.CalmMaxSeconds
				? Finish(MusicCommandKind.Stop)
				: MusicCommand.Nothing;
		}

		/// <summary>The presenter reports that the current track ended on its own or could not start.</summary>
		public void NotifyFinished()
		{
			if (Playing != MusicMoment.None)
			{
				Finish(MusicCommandKind.None);
			}
		}

		private MusicMoment TakePending()
		{
			MusicMoment moment = _pending;
			_pending = MusicMoment.None;
			return moment;
		}

		private MusicCommand Start(MusicMoment moment)
		{
			Playing = moment;
			_playingFor = 0f;
			return new MusicCommand(MusicCommandKind.Play, moment);
		}

		private MusicCommand Finish(MusicCommandKind kind)
		{
			MusicMoment stopped = Playing;
			Playing = MusicMoment.None;
			_silence = 0f;
			Vector2 range = _tuning.SilenceGapSeconds;
			_gap = Mathf.Lerp(range.x, range.y, Mathf.Clamp01(_random01()));
			return new MusicCommand(kind, stopped);
		}
	}
}
