using System.Collections.Generic;
using LastEmber.Core;
using LastEmber.UI;
using NUnit.Framework;

namespace LastEmber.Tests
{
	public sealed class TutorialHelpTests
	{
		private static TutorialContext Context(int stage = 0, PlayerForm form = PlayerForm.Human, bool focus = false,
			bool inside = false, bool everLit = false, bool dusk = false, bool night = false) =>
			new(stage, form, focus, inside, everLit, dusk, night);

		[Test]
		public void HintsFollowTheFirstEveningOrderAndOnlyWhereTheyApply()
		{
			var progress = new GameProgress();
			Assert.AreEqual(TutorialHint.Movement, TutorialHelp.Select(progress, Context()));
			TutorialHelp.MarkSeen(progress, TutorialHint.Movement);

			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context()));
			Assert.AreEqual(TutorialHint.Interaction, TutorialHelp.Select(progress, Context(focus: true)));
			Assert.AreEqual(TutorialHint.Hearth, TutorialHelp.Select(progress, Context(inside: true)));
			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context(inside: true, everLit: true)));
			Assert.AreEqual(TutorialHint.Dusk, TutorialHelp.Select(progress, Context(dusk: true)));
			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context(dusk: true, inside: true, everLit: true)));
			Assert.AreEqual(TutorialHint.Trace,
				TutorialHelp.Select(progress, Context(form: PlayerForm.Spirit, night: true)));
			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context(night: true)),
				"Human in the shelter at night is not told to read a trace only the spirit sees.");
			Assert.AreEqual(TutorialHint.Dawn, TutorialHelp.Select(progress, Context(stage: 1)));
			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context(stage: 1, night: true)));
			Assert.AreEqual(TutorialHint.Repair, TutorialHelp.Select(progress, Context(stage: 2)));
			Assert.AreEqual(TutorialHint.None, TutorialHelp.Select(progress, Context(stage: 3)));
		}

		[Test]
		public void NoteIsRecordedOnlyAfterItsVisibleReadingTime()
		{
			var progress = new GameProgress();
			var tracker = new TutorialHintTracker(_ => 3f);

			Assert.AreEqual(TutorialHint.Movement, tracker.Update(progress, Context(), false, 10f));
			Assert.IsFalse(TutorialHelp.IsSeen(progress, TutorialHint.Movement), "Hidden time is not reading time.");

			tracker.Update(progress, Context(), true, 2f);
			Assert.IsFalse(TutorialHelp.IsSeen(progress, TutorialHint.Movement));
			tracker.Update(progress, Context(), true, 1.5f);
			Assert.IsTrue(TutorialHelp.IsSeen(progress, TutorialHint.Movement));
			Assert.AreEqual(TutorialHint.Interaction, tracker.Update(progress, Context(focus: true), true, 0.1f));
		}

		[Test]
		public void NoteThatLeavesItsPlaceIsNotRecordedAndReturnsWithAFreshClock()
		{
			var progress = new GameProgress();
			TutorialHelp.MarkSeen(progress, TutorialHint.Movement);
			var tracker = new TutorialHintTracker(_ => 3f);

			tracker.Update(progress, Context(inside: true), true, 2.5f);
			Assert.AreEqual(TutorialHint.None, tracker.Update(progress, Context(), true, 1f));
			Assert.IsFalse(TutorialHelp.IsSeen(progress, TutorialHint.Hearth));

			tracker.Update(progress, Context(inside: true), true, 2.5f);
			Assert.IsFalse(TutorialHelp.IsSeen(progress, TutorialHint.Hearth), "The clock restarts on return.");
			tracker.Update(progress, Context(inside: true), true, 0.6f);
			Assert.IsTrue(TutorialHelp.IsSeen(progress, TutorialHint.Hearth));
		}

		[Test]
		public void ReadingTheHelpScreenListsSeenNotesWithoutChangingProgress()
		{
			var progress = new GameProgress();
			var quests = new QuestLog();
			quests.Restore(new[] { new QuestEntry { Id = QuestIds.LostCrossing, Stage = 1 } });
			TutorialHelp.MarkSeen(progress, TutorialHint.Dusk);
			TutorialHelp.MarkSeen(progress, TutorialHint.Movement);
			string[] flagsBefore = (string[])progress.SeenStoryIds.Clone();

			var seen = new List<TutorialHint>();
			TutorialHelp.CollectSeen(progress, seen);
			TutorialHelp.CollectSeen(progress, seen);

			CollectionAssert.AreEqual(new[] { TutorialHint.Movement, TutorialHint.Dusk }, seen, "Topic order, no repeats.");
			CollectionAssert.AreEqual(flagsBefore, progress.SeenStoryIds);
			Assert.AreEqual(1, quests.StageOf(QuestIds.LostCrossing));
			Assert.IsFalse(TutorialHelp.MarkSeen(progress, TutorialHint.Dusk), "A seen note is never reset or re-marked.");
		}

		[Test]
		public void EveryNoteHasStableIdTextAndAuthoredElement()
		{
			var ids = new HashSet<string>();
			foreach (TutorialHint hint in TutorialHelp.Topics)
			{
				Assert.IsTrue(ids.Add(TutorialHelp.StableId(hint)), hint.ToString());
				StringAssert.StartsWith("help.hint.", TutorialHelp.LocalizationKey(hint));
				StringAssert.StartsWith("help-hint-", TutorialHelpPresenter.ElementName(hint));
			}
			Assert.AreEqual(7, ids.Count);
		}
	}
}
