using System;
using System.IO;
using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class RoadsSaveMigrationTests
	{
		private const BindingFlags MigrationFlags = BindingFlags.NonPublic | BindingFlags.Static;
		private const string SnapshotTypeName = "LastEmber.Gameplay.RoadsSnapshot";

		[Test]
		public void VersionOneFixtureMigratesWithoutLosingSavedState()
		{
			(Type snapshotType, object snapshot) = LoadVersionOneFixture();

			Migrate(snapshot);

			Assert.AreEqual(2, snapshotType.GetField("SchemaVersion").GetValue(snapshot));
			Assert.AreEqual("roads_p0", snapshotType.GetField("RegionId").GetValue(snapshot));
			Assert.AreEqual(5011, snapshotType.GetField("WorldSeed").GetValue(snapshot));
			Assert.AreEqual(123.5f, snapshotType.GetField("ClockElapsed").GetValue(snapshot));
			Assert.IsEmpty((Array)snapshotType.GetField("Loot").GetValue(snapshot));
		}

		[Test]
		public void VersionOneLootIsPreservedByMigration()
		{
			(Type snapshotType, object snapshot) = LoadVersionOneFixture();
			Type lootType = typeof(RoadsSaves).Assembly.GetType("LastEmber.Gameplay.LootSnapshot", throwOnError: true);
			Array savedLoot = Array.CreateInstance(lootType, 1);
			snapshotType.GetField("Loot").SetValue(snapshot, savedLoot);

			Migrate(snapshot);

			Assert.AreSame(savedLoot, snapshotType.GetField("Loot").GetValue(snapshot));
		}

		[Test]
		public void UnknownSchemaVersionIsRejected()
		{
			(Type snapshotType, object snapshot) = LoadVersionOneFixture();
			snapshotType.GetField("SchemaVersion").SetValue(snapshot, 3);

			TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() => Migrate(snapshot));

			StringAssert.Contains("Unsupported Roads save version", exception.InnerException.Message);
		}

		private static (Type SnapshotType, object Snapshot) LoadVersionOneFixture()
		{
			string path = Path.Combine(Application.dataPath, "_Project", "Tests", "EditMode", "RoadsSaveV1Fixture.json");
			Type snapshotType = typeof(RoadsSaves).Assembly.GetType(SnapshotTypeName, throwOnError: true);
			object snapshot = JsonUtility.FromJson(File.ReadAllText(path), snapshotType);
			return (snapshotType, snapshot);
		}

		private static void Migrate(object snapshot)
		{
			MethodInfo method = typeof(RoadsSaves).GetMethod("Migrate", MigrationFlags);
			Assert.IsNotNull(method);
			method.Invoke(null, new[] { snapshot });
		}
	}
}