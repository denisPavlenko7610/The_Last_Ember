using System;
using System.Collections.Generic;

namespace LastEmber.Core
{
	/// <summary>Functional field notes of the first evening, in the order of UI Bible §S15.</summary>
	public enum TutorialHint
	{
		None,
		Movement,
		Interaction,
		Hearth,
		Dusk,
		Trace,
		Dawn,
		Repair
	}

	/// <summary>The facts a hint depends on, read from the game models by the presenter.</summary>
	public readonly struct TutorialContext
	{
		public TutorialContext(int questStage, PlayerForm form, bool hasFocus, bool insideSanctuary, bool hearthEverLit,
			bool isDusk, bool isNight)
		{
			QuestStage = questStage;
			Form = form;
			HasFocus = hasFocus;
			InsideSanctuary = insideSanctuary;
			HearthEverLit = hearthEverLit;
			IsDusk = isDusk;
			IsNight = isNight;
		}

		/// <summary>Q01 stage: 0 available, 1 remembered, 2 part obtained, 3 restored; -1 not started.</summary>
		public int QuestStage { get; }
		public PlayerForm Form { get; }
		public bool HasFocus { get; }
		public bool InsideSanctuary { get; }
		public bool HearthEverLit { get; }
		public bool IsDusk { get; }
		public bool IsNight { get; }
	}

	/// <summary>
	/// Context-driven field notes. A note is "seen" through a one-time flag in the world's progress, so saves keep it and
	/// a reload does not repeat it. Reading notes again never changes quest or world progress.
	/// </summary>
	public static class TutorialHelp
	{
		private static readonly TutorialHint[] HintTopics =
		{
			TutorialHint.Movement,
			TutorialHint.Interaction,
			TutorialHint.Hearth,
			TutorialHint.Dusk,
			TutorialHint.Trace,
			TutorialHint.Dawn,
			TutorialHint.Repair
		};

		public static IReadOnlyList<TutorialHint> Topics => HintTopics;

		/// <summary>The first unseen note whose place and moment apply now, or <see cref="TutorialHint.None"/>.</summary>
		public static TutorialHint Select(GameProgress progress, in TutorialContext context)
		{
			if (progress == null)
			{
				return TutorialHint.None;
			}
			foreach (TutorialHint hint in HintTopics)
			{
				if (!IsSeen(progress, hint) && Applies(hint, context))
				{
					return hint;
				}
			}
			return TutorialHint.None;
		}

		public static bool Applies(TutorialHint hint, in TutorialContext context) => hint switch
		{
			TutorialHint.Movement => true,
			TutorialHint.Interaction => context.HasFocus,
			TutorialHint.Hearth => context.InsideSanctuary && !context.HearthEverLit,
			TutorialHint.Dusk => context.IsDusk && !context.InsideSanctuary,
			TutorialHint.Trace => context.QuestStage == 0 && context.IsNight && context.Form == PlayerForm.Spirit,
			TutorialHint.Dawn => context.QuestStage == 1 && !context.IsNight && context.Form == PlayerForm.Human,
			TutorialHint.Repair => context.QuestStage == 2,
			_ => false
		};

		/// <summary>Notes already read, in topic order: the content of the help screen. Read-only.</summary>
		public static void CollectSeen(GameProgress progress, List<TutorialHint> result)
		{
			result.Clear();
			if (progress == null)
			{
				return;
			}
			foreach (TutorialHint hint in HintTopics)
			{
				if (IsSeen(progress, hint))
				{
					result.Add(hint);
				}
			}
		}

		public static bool IsSeen(GameProgress progress, TutorialHint hint) =>
			hint != TutorialHint.None && OnceFlags.Has(progress, StableId(hint));

		public static bool MarkSeen(GameProgress progress, TutorialHint hint) =>
			hint != TutorialHint.None && OnceFlags.TryMark(progress, StableId(hint));

		public static string StableId(TutorialHint hint) => hint switch
		{
			TutorialHint.Movement => "tutorial.movement",
			TutorialHint.Interaction => "tutorial.interaction",
			TutorialHint.Hearth => "tutorial.hearth",
			TutorialHint.Dusk => "tutorial.dusk",
			TutorialHint.Trace => "tutorial.trace",
			TutorialHint.Dawn => "tutorial.dawn",
			TutorialHint.Repair => "tutorial.repair",
			_ => string.Empty
		};

		public static string LocalizationKey(TutorialHint hint) => hint switch
		{
			TutorialHint.Movement => "help.hint.movement",
			TutorialHint.Interaction => "help.hint.interaction",
			TutorialHint.Hearth => "help.hint.hearth",
			TutorialHint.Dusk => "help.hint.dusk",
			TutorialHint.Trace => "help.hint.trace",
			TutorialHint.Dawn => "help.hint.dawn",
			TutorialHint.Repair => "help.hint.repair",
			_ => string.Empty
		};
	}

	/// <summary>
	/// Keeps one note on screen. Its reading clock runs only while the note is visible; the note is recorded as seen
	/// when the clock ends. A note whose place no longer applies leaves unrecorded and may return later.
	/// </summary>
	public sealed class TutorialHintTracker
	{
		private readonly Func<TutorialHint, float> _readingSeconds;
		private float _remaining;

		public TutorialHintTracker(Func<TutorialHint, float> readingSeconds)
		{
			_readingSeconds = readingSeconds ?? throw new ArgumentNullException(nameof(readingSeconds));
		}

		public TutorialHint Active { get; private set; }

		/// <summary>Picks the note for this frame and advances its clock when <paramref name="visible"/>.</summary>
		public TutorialHint Update(GameProgress progress, in TutorialContext context, bool visible, float deltaTime)
		{
			TutorialHint hint = TutorialHelp.Select(progress, context);
			if (hint != Active)
			{
				Active = hint;
				_remaining = hint == TutorialHint.None ? 0f : _readingSeconds(hint);
			}
			if (Active == TutorialHint.None || !visible)
			{
				return Active;
			}

			_remaining -= deltaTime;
			if (_remaining <= 0f)
			{
				TutorialHelp.MarkSeen(progress, Active);
				// The note stays for this frame; the next update picks the following one.
			}
			return Active;
		}

		/// <summary>Forget the shown note, e.g. after a load replaced the world's flags.</summary>
		public void Reset()
		{
			Active = TutorialHint.None;
			_remaining = 0f;
		}
	}
}
