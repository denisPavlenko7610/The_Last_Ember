using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastEmber.Tests.EditMode
{
	public sealed class RoadsSaveValidationTests
	{
		private const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		private EmberTuning _tuning;
		private GameSession _session;
		private RoadsSaves _saves;
		private GameObject _playerRoot;
		private readonly List<GameObject> _resourceRoots = new();
		private string _directory;

		[SetUp]
		public void SetUp()
		{
			_tuning = EmberTuningTestFactory.Create();
			_tuning.World.RegionBounds = new Rect(-48f, -48f, 96f, 96f);
			_session = new GameSession(_tuning);

			_playerRoot = new GameObject("roads-save-validation-player");
			_playerRoot.SetActive(false);
			PlayerController player = _playerRoot.AddComponent<PlayerController>();
			AddResourceNode(ResourceNodeIds.Roads.Wood01);
			AddResourceNode(ResourceNodeIds.Roads.Stone01);

			_directory = Path.Combine(Path.GetTempPath(), "LastEmberRoadsSaveValidation_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_directory);
			_saves = new RoadsSaves(_session, player, _directory);
		}

		[TearDown]
		public void TearDown()
		{
			foreach (GameObject resourceRoot in _resourceRoots)
			{
				if (resourceRoot != null)
				{
					Object.DestroyImmediate(resourceRoot);
				}
			}
			if (_playerRoot != null)
			{
				Object.DestroyImmediate(_playerRoot);
			}
			if (Directory.Exists(_directory))
			{
				Directory.Delete(_directory, true);
			}
			EmberTuningTestFactory.Destroy(_tuning);
		}

		[Test]
		public void CorruptPrimaryRecoversUsingAValidRoadsBackup()
		{
			string primary = Path.Combine(_directory, "roads.json");
			string backup = primary + ".bak";
			const string corrupt = "{ broken";
			string valid = JsonUtility.ToJson(CreateSnapshot(RegionIds.RoadsP0, _tuning.WorldSeed,
				new[] { CreateResourceSnapshot(ResourceNodeIds.Roads.Wood01, 30f) }));
			File.WriteAllText(primary, corrupt);
			File.WriteAllText(backup, valid);

			string rejected = SaveSlotRecovery.RecoverPrimary(_directory, "roads", IsValidPayload);

			Assert.IsNotNull(rejected);
			Assert.AreEqual(corrupt, File.ReadAllText(rejected));
			Assert.AreEqual(valid, File.ReadAllText(primary));
		}

		[Test]
		public void BothCorruptRoadsCopiesRemainUntouched()
		{
			string primary = Path.Combine(_directory, "roads.json");
			string backup = primary + ".bak";
			File.WriteAllText(primary, "{ primary broken");
			File.WriteAllText(backup, "{ backup broken");

			string rejected = SaveSlotRecovery.RecoverPrimary(_directory, "roads", IsValidPayload);

			Assert.IsNull(rejected);
			Assert.AreEqual("{ primary broken", File.ReadAllText(primary));
			Assert.AreEqual("{ backup broken", File.ReadAllText(backup));
		}

		[Test]
		public void RoadsPayloadRejectsAnotherRegion()
		{
			object snapshot = CreateSnapshot(RegionIds.ValleyP0, _tuning.WorldSeed, Array.Empty<object>());

			Assert.IsFalse(IsValidPayload(JsonUtility.ToJson(snapshot)));
		}

		[Test]
		public void RoadsPayloadRejectsAnotherWorldSeed()
		{
			object snapshot = CreateSnapshot(RegionIds.RoadsP0, _tuning.WorldSeed + 1, Array.Empty<object>());

			Assert.IsFalse(IsValidPayload(JsonUtility.ToJson(snapshot)));
		}

		[Test]
		public void RoadsPayloadAcceptsAnOlderResourceList()
		{
			object snapshot = CreateSnapshot(RegionIds.RoadsP0, _tuning.WorldSeed,
				new[] { CreateResourceSnapshot(ResourceNodeIds.Roads.Wood01, 30f) });

			Assert.IsTrue(IsValidPayload(JsonUtility.ToJson(snapshot)));
		}

		private ResourceNode AddResourceNode(string placementId)
		{
			var resourceRoot = new GameObject(placementId);
			resourceRoot.SetActive(false);
			_resourceRoots.Add(resourceRoot);
			ResourceNode node = resourceRoot.AddComponent<ResourceNode>();
			SetField(typeof(ResourceNode), node, "_placementId", placementId);
			SetField(typeof(ResourceNode), node, "_respawnSeconds", 120f);
			return node;
		}

		private object CreateSnapshot(string regionId, int worldSeed, object[] resources)
		{
			Assembly assembly = typeof(RoadsSaves).Assembly;
			Type snapshotType = assembly.GetType("LastEmber.Gameplay.RoadsSnapshot", throwOnError: true);
			Type playerType = assembly.GetType("LastEmber.Gameplay.PlayerSnapshot", throwOnError: true);
			object snapshot = Activator.CreateInstance(snapshotType, nonPublic: true);
			object player = Activator.CreateInstance(playerType, nonPublic: true);

			SetField(playerType, player, "Position", Vector3.zero);
			SetField(playerType, player, "Health", 1f);
			SetField(playerType, player, "Warmth", 0f);
			SetField(playerType, player, "Slots", new ItemStack[_session.Inventory.SlotCount]);
			SetField(snapshotType, snapshot, "SchemaVersion", 2);
			SetField(snapshotType, snapshot, "RegionId", regionId);
			SetField(snapshotType, snapshot, "WorldSeed", worldSeed);
			SetField(snapshotType, snapshot, "Player", player);
			SetField(snapshotType, snapshot, "ClockElapsed", 0f);
			SetField(snapshotType, snapshot, "Form", PlayerForm.Human);
			SetField(snapshotType, snapshot, "HearthEverLit", false);
			SetField(snapshotType, snapshot, "HearthFuel", 0f);
			SetField(snapshotType, snapshot, "Quests", Array.Empty<QuestEntry>());
			SetField(snapshotType, snapshot, "Flags", Array.Empty<string>());
			SetField(snapshotType, snapshot, "Resources", CreateResourceArray(snapshotType, resources));
			SetField(snapshotType, snapshot, "Loot", Array.CreateInstance(
				snapshotType.GetField("Loot").FieldType.GetElementType(), 0));
			return snapshot;
		}

		private static Array CreateResourceArray(Type snapshotType, object[] entries)
		{
			Type resourceType = snapshotType.GetField("Resources").FieldType.GetElementType();
			Array resources = Array.CreateInstance(resourceType, entries.Length);
			for (int index = 0; index < entries.Length; index++)
			{
				resources.SetValue(entries[index], index);
			}
			return resources;
		}

		private static object CreateResourceSnapshot(string placementId, float respawnRemaining)
		{
			Type resourceType = typeof(RoadsSaves).Assembly.GetType("LastEmber.Gameplay.ResourceSnapshot", throwOnError: true);
			object resource = Activator.CreateInstance(resourceType);
			SetField(resourceType, resource, "PlacementId", placementId);
			SetField(resourceType, resource, "RespawnRemaining", respawnRemaining);
			return resource;
		}

		private bool IsValidPayload(string payload)
		{
			MethodInfo method = typeof(RoadsSaves).GetMethod("IsValidPayload", BindingFlags.Instance | BindingFlags.NonPublic);
			return (bool)method.Invoke(_saves, new object[] { payload });
		}

		private static void SetField(Type type, object target, string fieldName, object value)
		{
			type.GetField(fieldName, InstanceFields).SetValue(target, value);
		}
	}
}