using System;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class QuestIdCompatibilityTests
	{
		[Test]
		public void UnknownQuestIdIsPreservedForRoundTrip()
		{
			const string removedQuestId = "q_removed";
			var log = new QuestLog();

			log.Restore(new[] { new QuestEntry { Id = removedQuestId, Stage = 2 } });

			Assert.AreEqual(2, log.StageOf(removedQuestId));
			Type snapshotType = typeof(RoadsSaves).Assembly.GetType("LastEmber.Gameplay.RoadsSnapshot", throwOnError: true);
			object snapshot = Activator.CreateInstance(snapshotType, nonPublic: true);
			snapshotType.GetField("Quests").SetValue(snapshot, log.Capture());
			string json = JsonUtility.ToJson(snapshot);
			object restoredSnapshot = JsonUtility.FromJson(json, snapshotType);
			QuestEntry[] savedEntries = (QuestEntry[])snapshotType.GetField("Quests").GetValue(restoredSnapshot);
			log.Restore(savedEntries);

			QuestEntry[] captured = log.Capture();
			Assert.AreEqual(1, captured.Length);
			Assert.AreEqual(removedQuestId, captured[0].Id);
			Assert.AreEqual(2, captured[0].Stage);
		}
	}
}