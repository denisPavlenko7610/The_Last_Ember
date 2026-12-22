using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	/// <summary>R04/N00–N02: Q01 stage rules, one-time flags, reading time and the shipped string table.</summary>
	public sealed class QuestRulesTests
	{
		private const string Q01 = QuestIds.LostCrossing;

		[Test]
		public void StagesMoveOnlyForwardFromTheExactStage()
		{
			var log = new QuestLog();
			var events = new List<(int from, int to)>();
			log.Advanced += (_, from, to) => events.Add((from, to));
			Assert.AreEqual(QuestLog.NotStarted, log.StageOf(Q01));
			Assert.IsFalse(log.TryAdvance(Q01, 0, 1), "cannot skip the start");
			Assert.IsTrue(log.TryAdvance(Q01, QuestLog.NotStarted, 0));
			Assert.IsFalse(log.TryAdvance(Q01, QuestLog.NotStarted, 0), "the night start is idempotent");
			Assert.IsTrue(log.TryAdvance(Q01, 0, 1));
			Assert.IsFalse(log.TryAdvance(Q01, 0, 1), "a second remember changes nothing");
			Assert.IsFalse(log.TryAdvance(Q01, 1, 1), "no zero-length step");
			Assert.IsFalse(log.TryAdvance(Q01, 2, 1), "never backwards");
			Assert.AreEqual(1, log.StageOf(Q01));
			Assert.AreEqual(2, events.Count);
		}

		[Test]
		public void RestoreRaisesNoEventsAndRoundTrips()
		{
			var log = new QuestLog();
			log.TryAdvance(Q01, QuestLog.NotStarted, 0);
			log.TryAdvance(Q01, 0, 1);
			log.TryAdvance(Q01, 1, 2);
			QuestEntry[] saved = log.Capture();

			var loaded = new QuestLog();
			int events = 0;
			loaded.Advanced += (_, _, _) => events++;
			loaded.Restore(saved);
			Assert.AreEqual(2, loaded.StageOf(Q01));
			Assert.AreEqual(0, events, "NT07: no toasts or rewards replayed on load");
			Assert.IsFalse(loaded.TryAdvance(Q01, 1, 2), "NT07: the part cannot be taken again after load");
		}

		[Test]
		public void RestoreSpendsBeforeAdvancingQuest()
		{
			EmberTuning tuning = EmberTuningTestFactory.Create();
			QuestDefinition quest = ScriptableObject.CreateInstance<QuestDefinition>();
			quest.Id = Q01;
			var siteObject = new GameObject("quest-restore-site-test");
			EmberText text = null;
			try
			{
				var session = new GameSession(tuning);
				var cost = new[] { new ItemStack(ItemIds.Wood, 1) };
				Assert.IsTrue(session.Inventory.TryAdd(ItemIds.Wood, 1));
				session.Quests.Restore(new[] { new QuestEntry { Id = Q01, Stage = 2 } });
				text = new EmberText(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Localization/EmberStrings.json"));

				QuestRestoreSite site = siteObject.AddComponent<QuestRestoreSite>();
				typeof(QuestRestoreSite).GetField("_quest", BindingFlags.Instance | BindingFlags.NonPublic)
					.SetValue(site, quest);
				typeof(QuestRestoreSite).GetField("_cost", BindingFlags.Instance | BindingFlags.NonPublic)
					.SetValue(site, cost);
				site.Construct(session, text);

				bool competingSpendSucceeded = false;
				session.Quests.Advanced += (id, _, stage) =>
				{
					if (id == Q01 && stage == 3)
					{
						competingSpendSucceeded = session.Inventory.TrySpend(cost);
					}
				};

				CommandResult result = site.Interact();

				Assert.AreEqual(CommandResultStatus.Succeeded, result.Status);
				Assert.IsFalse(competingSpendSucceeded, "The cost must be spent before advancement observers run.");
				Assert.AreEqual(3, session.Quests.StageOf(Q01));
				Assert.AreEqual(0, session.Inventory.Count(ItemIds.Wood));
			}
			finally
			{
				text?.Dispose();
				Object.DestroyImmediate(siteObject);
				Object.DestroyImmediate(quest);
				EmberTuningTestFactory.Destroy(tuning);
			}
		}

		[Test]
		public void OnceFlagsMarkOnlyOnce()
		{
			var progress = new GameProgress();
			Assert.IsTrue(OnceFlags.TryMark(progress, StoryEventIds.FirstShift));
			Assert.IsFalse(OnceFlags.TryMark(progress, StoryEventIds.FirstShift));
			Assert.IsTrue(OnceFlags.Has(progress, StoryEventIds.FirstShift));
			Assert.AreEqual(1, progress.SeenStoryIds.Length);
		}

		[Test]
		public void NarrateOnceDoesNotReplayStoryAfterProgressIsReloaded()
		{
			EmberTuning tuning = EmberTuningTestFactory.Create();
			try
			{
				var session = new GameSession(tuning);
				int narrated = 0;
				session.Narrated += _ => narrated++;
				session.NarrateOnce(StoryEventIds.RoadsAwake);

				GameProgress savedProgress = JsonUtility.FromJson<GameProgress>(JsonUtility.ToJson(session.Progress));
				var reloaded = new GameSession(tuning);
				reloaded.Progress.SeenStoryIds = savedProgress.SeenStoryIds;
				reloaded.Narrated += _ => narrated++;
				reloaded.NarrateOnce(StoryEventIds.RoadsAwake);

				Assert.AreEqual(1, narrated);
				Assert.AreEqual(1, reloaded.Progress.SeenStoryIds.Length);
			}
			finally
			{
				EmberTuningTestFactory.Destroy(tuning);
			}
		}

		[Test]
		public void ReadingTimeFollowsTheNarrativeRule()
		{
			Assert.AreEqual(3f, ReadingTime.Seconds("Ночь."), 1e-4f);
			Assert.AreEqual(3f, ReadingTime.Seconds("one two three four five six"), 1e-4f);
			Assert.AreEqual(5f, ReadingTime.Seconds(string.Join(" ", Enumerable.Repeat("w", 12))), 1e-4f);
			Assert.AreEqual(8f, ReadingTime.Seconds(string.Join(" ", Enumerable.Repeat("w", 60))), 1e-4f);
		}

		[Test]
		public void StoryCaptionsDefaultToEnabledAndHonorTheSavedPreference()
		{
			bool hadPreference = PlayerPrefs.HasKey(GameHud.StoryPreference);
			int previousPreference = PlayerPrefs.GetInt(GameHud.StoryPreference, 1);
			try
			{
				PlayerPrefs.DeleteKey(GameHud.StoryPreference);
				Assert.IsTrue(GameHud.StoryCaptionsEnabled);
				PlayerPrefs.SetInt(GameHud.StoryPreference, 0);
				Assert.IsFalse(GameHud.StoryCaptionsEnabled);
				PlayerPrefs.SetInt(GameHud.StoryPreference, 1);
				Assert.IsTrue(GameHud.StoryCaptionsEnabled);
			}
			finally
			{
				if (hadPreference)
				{
					PlayerPrefs.SetInt(GameHud.StoryPreference, previousPreference);
				}
				else
				{
					PlayerPrefs.DeleteKey(GameHud.StoryPreference);
				}
			}
		}

		[Test]
		public void StringTableHasUniqueIdsAllLanguagesAndMatchingTokens()
		{
			string path = Path.Combine(Application.dataPath, "_Project/Localization/EmberStrings.json");
			Table table = JsonUtility.FromJson<Table>(File.ReadAllText(path));
			var ids = new HashSet<string>();
			var token = new Regex(@"\{[^}]*\}");
			foreach (Row row in table.strings)
			{
				Assert.IsTrue(ids.Add(row.id), $"NT02: duplicate id {row.id}");
				Assert.IsFalse(string.IsNullOrEmpty(row.en) || string.IsNullOrEmpty(row.ru) || string.IsNullOrEmpty(row.uk),
					$"NT11: missing language in {row.id}");
				string Tokens(string text) => string.Join(",", token.Matches(text).Select(m => m.Value.Split(':')[0]).OrderBy(t => t));
				Assert.AreEqual(Tokens(row.en), Tokens(row.ru), $"NT01: tokens differ in {row.id} (ru)");
				Assert.AreEqual(Tokens(row.en), Tokens(row.uk), $"NT01: tokens differ in {row.id} (uk)");
				Assert.IsFalse(Regex.IsMatch(row.en, @"\{[a-z]"), $"named token in {row.id}; EmberText formats {{0}}");
			}
			// N05/NT14: only the R03–R04 slice and the legacy valley; no Full chapter text of the Roads narrative.
			Assert.IsFalse(ids.Any(id => Regex.IsMatch(id, @"^quest\.q(0[2-9]|1[0-2])\.")), "only Q01 is imported");
			foreach (string key in new[] { "story.valley.memory", "story.warden", "story.identity", "story.ending" })
			{
				Assert.IsFalse(ids.Contains(key), $"spoiler {key} must stay out of the build");
			}
		}

		[System.Serializable]
		private sealed class Table
		{
			public Row[] strings;
		}

		[System.Serializable]
		private sealed class Row
		{
			public string id;
			public string en;
			public string ru;
			public string uk;
		}
	}
}
