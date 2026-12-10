using System;
using System.Collections.Generic;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;

namespace LastEmber.Tests.EditMode
{
	public sealed class StableIdsTests
	{
		[Test]
		public void ExistingIdsKeepTheirSerializedValuesAndAreUnique()
		{
			string[] itemIds = { ItemIds.Wood, ItemIds.Stone, ItemIds.Resin, ItemIds.EmberSeed, ItemIds.BridgePart };
			string[] buildableIds = { BuildableIds.Campfire, BuildableIds.Lantern };
			string[] regionIds = { RegionIds.ValleyP0, RegionIds.RoadsP0 };
			string[] questIds = { QuestIds.LostCrossing };
			string[] stageIds =
			{
				QuestStageIds.Available, QuestStageIds.Remembered, QuestStageIds.PartObtained, QuestStageIds.Restored
			};
			string[] storyIds =
			{
				StoryEventIds.ValleyWake, StoryEventIds.ValleyResinLife, StoryEventIds.RoadsAwake, StoryEventIds.FirstShift,
				StoryEventIds.BridgeEcho, StoryEventIds.BridgeRestored, StoryEventIds.SpiritTraceNotice
			};
			string[] resourceNodeIds = Combine(Constants(typeof(ResourceNodeIds.Valley)), Constants(typeof(ResourceNodeIds.Roads)));
			string[] sceneIds = { SceneIds.Boot, SceneIds.Menu, SceneIds.Valley, SceneIds.Roads };
			string[][] groups = { itemIds, buildableIds, regionIds, questIds, stageIds, resourceNodeIds, storyIds, sceneIds };

			CollectionAssert.AreEqual(new[] { "wood", "stone", "resin", "ember_seed", "bridge_part" }, itemIds);
			CollectionAssert.AreEqual(new[] { "campfire", "lantern" }, buildableIds);
			CollectionAssert.AreEqual(new[] { "valley_p0", "roads_p0" }, regionIds);
			CollectionAssert.AreEqual(new[] { "q01" }, questIds);
			CollectionAssert.AreEqual(new[] { "available", "remembered", "part_obtained", "restored" }, stageIds);
			CollectionAssert.AreEqual(new[] { "story.a.wake", "story.c.life", "story.awake", "story.first_shift",
				"story.bridge.echo", "story.bridge.done", "ui.info.spirit" }, storyIds);
			CollectionAssert.AreEquivalent(new[]
			{
				"r1_wood_a", "r1_wood_b", "r1_wood_c", "r1_wood_d", "r1_stone_a", "r1_stone_b",
				"c_wood_a", "c_wood_b", "c_stone_a", "c_stone_b", "c_resin_a", "c_resin_b", "c_resin_c",
				"r2_wood_a", "r2_wood_b", "r2_stone", "l_wood_a", "l_wood_b", "l_stone_a", "l_stone_b",
				"r3_wood_a", "r3_wood_b", "r3_stone_a", "r3_stone_b", "r3_resin_a", "r3_resin_b", "r3_resin_c", "h_wood",
				"roads.wood.01", "roads.stone.01", "roads.wood.02", "roads.stone.02"
			}, resourceNodeIds);
			CollectionAssert.AreEqual(new[] { "boot", "menu", "valley", "roads" }, sceneIds);
			foreach (string[] group in groups)
			{
				Assert.AreEqual(group.Length, new HashSet<string>(group, StringComparer.Ordinal).Count);
				Assert.IsTrue(Array.TrueForAll(group, id => !string.IsNullOrWhiteSpace(id)));
			}
		}

		private static string[] Combine(params string[][] groups)
		{
			var all = new List<string>();
			foreach (string[] group in groups)
			{
				all.AddRange(group);
			}
			return all.ToArray();
		}

		private static string[] Constants(Type type)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
			var values = new string[fields.Length];
			for (int i = 0; i < fields.Length; i++)
			{
				values[i] = (string)fields[i].GetRawConstantValue();
			}
			return values;
		}
	}
}