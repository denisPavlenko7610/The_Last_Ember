using LastEmber.Core;
using LastEmber.Tests.EditMode;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests
{
	public sealed class HeatGridTests
	{
		private PlayerTuning _playerTuning;
		private HeatTuning _heatTuning;

		[TearDown]
		public void TearDown()
		{
			Object.DestroyImmediate(_playerTuning);
			Object.DestroyImmediate(_heatTuning);
		}

		private static HeatGrid NewGrid() => new(64, 64, Vector2.zero, 1f, 4f, 12f);

		[Test]
		public void H01_PermanentSourceWarmsCenterButNotBeyondReach()
		{
			HeatGrid grid = NewGrid();
			grid.AddSource(new Vector2(32f, 32f), 5f, HeatSourceFlags.Permanent);
			grid.Tick(0.5f);
			Assert.That(grid.SampleStationary(new Vector2(32.5f, 32.5f)), Is.GreaterThanOrEqualTo(0.99f));
			Assert.That(grid.SampleStationary(new Vector2(32.5f + 6.5f, 32.5f)), Is.EqualTo(0f));
		}

		[Test]
		public void H02_OverlapUsesMaxAndRemovalRecomputes()
		{
			HeatGrid grid = NewGrid();
			HeatSource a = grid.AddSource(new Vector2(30f, 30f), 5f);
			grid.AddSource(new Vector2(31f, 30f), 5f);
			grid.Tick(0.5f);
			Assert.That(grid.SampleStationary(new Vector2(30.5f, 30.5f)), Is.EqualTo(1f), "Max, not sum.");
			var edge = new Vector2(24.5f, 30.5f);
			Assert.That(grid.SampleStationary(edge), Is.GreaterThan(0f), "Only source A reaches this cell.");
			grid.RemoveSource(a);
			grid.Tick(0.5f);
			Assert.That(grid.SampleStationary(edge), Is.EqualTo(0f));
		}

		[Test]
		public void H03_WarmStateHasHysteresis()
		{
			_playerTuning = ScriptableObject.CreateInstance<PlayerTuning>();
			_heatTuning = ScriptableObject.CreateInstance<HeatTuning>();
			var vitals = new PlayerVitals(_playerTuning);
			var profile = new ColdProfile();
			vitals.Tick(0.1f, 0.56f, 0f, false, profile, _heatTuning);
			Assert.That(vitals.IsWarm, Is.True);
			vitals.Tick(0.1f, 0.5f, 0f, false, profile, _heatTuning);
			Assert.That(vitals.IsWarm, Is.True, "Between thresholds the state must hold.");
			vitals.Tick(0.1f, 0.44f, 0f, false, profile, _heatTuning);
			Assert.That(vitals.IsWarm, Is.False);
		}

		[Test]
		public void H04_SourceWithoutFuelStopsWarming()
		{
			HeatGrid grid = NewGrid();
			HeatSource source = grid.AddSource(new Vector2(20f, 20f), 5f);
			var tank = new FuelTank(360f, 0f);
			Assert.That(tank.TryAdd(90f), Is.True);
			tank.Tick(91f);
			source.Active = tank.HasFuel;
			grid.Tick(0.5f);
			Assert.That(grid.SampleStationary(new Vector2(20.5f, 20.5f)), Is.EqualTo(0f));
		}

		[Test]
		public void H05_PulseThawsGroundButNeverCountsAsStationaryHeat()
		{
			HeatGrid grid = NewGrid();
			grid.AddSource(new Vector2(10f, 10f), 2.5f, HeatSourceFlags.Pulse);
			for (int i = 0; i < 8; i++)
			{
				grid.Tick(0.5f);
			}
			Assert.That(grid.SampleStationary(new Vector2(10.5f, 10.5f)), Is.EqualTo(0f));
			Assert.That(grid.SampleThaw(new Vector2(10.5f, 10.5f)), Is.GreaterThan(0.9f));
		}

		[Test]
		public void H06_PulseDoesNotOpenGateStationaryHeatDoesForever()
		{
			HeatGrid grid = NewGrid();
			var gate = new GateLatch("g", new[] { new Vector2Int(33, 33), new Vector2Int(34, 33), new Vector2Int(35, 33) }, 6f);
			HeatSource pulse = grid.AddSource(new Vector2(34.5f, 33.5f), 2.5f, HeatSourceFlags.Pulse);
			for (int i = 0; i < 8; i++)
			{
				grid.Tick(0.5f);
				gate.Tick(0.5f, grid, 0.55f);
			}
			Assert.That(gate.IsOpen, Is.False);
			grid.RemoveSource(pulse);
			HeatSource fire = grid.AddSource(new Vector2(34f, 30f), 5f);
			for (int i = 0; i < 12; i++)
			{
				grid.Tick(0.5f);
				gate.Tick(0.5f, grid, 0.55f);
			}
			Assert.That(gate.IsOpen, Is.True);
			fire.Active = false;
			grid.Tick(0.5f);
			gate.Tick(0.5f, grid, 0.55f);
			Assert.That(gate.IsOpen, Is.True, "Gate is latched.");
		}
	}

	public sealed class InventoryTests
	{
		[Test]
		public void I01_InsufficientOrDuplicateCostSpendsNothing()
		{
			var inventory = new Inventory(16, 99);
			inventory.TryAdd(ItemIds.Wood, 3);
			inventory.TryAdd(ItemIds.Stone, 1);
			Assert.That(inventory.TrySpend(new[] { new ItemStack(ItemIds.Wood, 3), new ItemStack(ItemIds.Stone, 2) }), Is.False);
			Assert.That(inventory.TrySpend(new[] { new ItemStack(ItemIds.Wood, 2), new ItemStack(ItemIds.Wood, 2) }), Is.False);
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(3));
			Assert.That(inventory.Count(ItemIds.Stone), Is.EqualTo(1));
		}

		[Test]
		public void I03_FullInventoryRejectsGatherWhole()
		{
			var inventory = new Inventory(1, 5);
			inventory.TryAdd(ItemIds.Wood, 4);
			Assert.That(inventory.TryAdd(ItemIds.Wood, 3), Is.False);
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(4));
		}

		[Test]
		public void RestoreSlotsRejectsInvalidDataWithoutChangingInventory()
		{
			var inventory = new Inventory(2, 2);
			inventory.TryAdd(ItemIds.Wood, 1);

			Assert.Throws<System.ArgumentException>(() => inventory.RestoreSlots(new[]
			{
				new ItemStack(ItemIds.Stone, 3),
				new ItemStack(null, 0)
			}));
			Assert.Throws<System.ArgumentException>(() => inventory.RestoreSlots(new[]
			{
				new ItemStack(ItemIds.Stone, -1),
				new ItemStack(null, 0)
			}));
			Assert.Throws<System.ArgumentException>(() => inventory.RestoreSlots(new[]
			{
				new ItemStack(null, 1),
				new ItemStack(null, 0)
			}));
			Assert.Throws<System.ArgumentException>(() => inventory.RestoreSlots(new[]
			{
				new ItemStack(ItemIds.Stone, 1)
			}));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(1));
			Assert.That(inventory.Count(ItemIds.Stone), Is.Zero);
		}

		[Test]
		public void TryAddSplitsItemsAcrossSlotsWithinTheStackLimit()
		{
			var inventory = new Inventory(3, 4);

			Assert.IsTrue(inventory.TryAdd(ItemIds.Wood, 9));
			Assert.That(inventory.GetSlot(0).Count, Is.EqualTo(4));
			Assert.That(inventory.GetSlot(1).Count, Is.EqualTo(4));
			Assert.That(inventory.GetSlot(2).Count, Is.EqualTo(1));
			Assert.IsFalse(inventory.TryAdd(ItemIds.Wood, 4));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(9));
		}

		[Test]
		public void TryMoveSlotMovesWholeStackAndRejectsInvalidMoves()
		{
			var inventory = new Inventory(3, 5);
			inventory.TryAdd(ItemIds.Wood, 3);
			int changes = 0;
			inventory.Changed += () => changes++;

			Assert.IsTrue(inventory.TryMoveSlot(0, 1));
			Assert.That(inventory.GetSlot(0).Count, Is.Zero);
			Assert.That(inventory.GetSlot(1).Id, Is.EqualTo(ItemIds.Wood));
			Assert.That(inventory.GetSlot(1).Count, Is.EqualTo(3));
			Assert.IsFalse(inventory.TryMoveSlot(0, 2));
			Assert.IsFalse(inventory.TryMoveSlot(1, 1));
			Assert.IsFalse(inventory.TryMoveSlot(-1, 0));
			Assert.IsFalse(inventory.TryMoveSlot(1, 3));
			Assert.That(changes, Is.EqualTo(1));
		}

		[Test]
		public void TryMoveSlotSwapsOccupiedStacks()
		{
			var inventory = new Inventory(2, 5);
			inventory.TryAdd(ItemIds.Wood, 3);
			inventory.TryAdd(ItemIds.Stone, 2);

			Assert.IsTrue(inventory.TryMoveSlot(0, 1));
			Assert.That(inventory.GetSlot(0).Id, Is.EqualTo(ItemIds.Stone));
			Assert.That(inventory.GetSlot(0).Count, Is.EqualTo(2));
			Assert.That(inventory.GetSlot(1).Id, Is.EqualTo(ItemIds.Wood));
			Assert.That(inventory.GetSlot(1).Count, Is.EqualTo(3));
		}

		[Test]
		public void I04_FuelCapacityKeepsExtraWood()
		{
			var tank = new FuelTank(360f, 0f);
			for (int i = 0; i < 4; i++)
			{
				Assert.That(tank.TryAdd(90f), Is.True);
			}
			Assert.That(tank.TryAdd(90f), Is.False);
			Assert.That(tank.Seconds, Is.EqualTo(360f));
		}

		[Test]
		public void TryAddAllRejectsEntireBatchWhenAnyStackDoesNotFit()
		{
			var inventory = new Inventory(2, 2);
			inventory.TryAdd(ItemIds.Wood, 1);
			int changes = 0;
			inventory.Changed += () => changes++;

			Assert.IsFalse(inventory.TryAddAll(new[]
			{
				new ItemStack(ItemIds.Stone, 2),
				new ItemStack(ItemIds.Resin, 2)
			}));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(1));
			Assert.That(inventory.Count(ItemIds.Stone), Is.Zero);
			Assert.That(inventory.Count(ItemIds.Resin), Is.Zero);
			Assert.That(changes, Is.Zero);
		}

		[Test]
		public void PreviewFractionPlansEligibleItemsWithoutChangingInventory()
		{
			var inventory = new Inventory(2, 5);
			inventory.TryAdd(ItemIds.Wood, 4);
			inventory.TryAdd(ItemIds.EmberSeed, 1);
			int changes = 0;
			inventory.Changed += () => changes++;

			var preview = inventory.PreviewFraction(0.25f, ItemIds.IsOrdinary);

			Assert.That(preview, Has.Count.EqualTo(1));
			Assert.That(preview[0].Id, Is.EqualTo(ItemIds.Wood));
			Assert.That(preview[0].Count, Is.EqualTo(1));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(4));
			Assert.That(inventory.Count(ItemIds.EmberSeed), Is.EqualTo(1));
			Assert.That(changes, Is.Zero);
		}

		[Test]
		public void PreviewFractionRoundsDownByTotalAndBreaksRemainderTiesByItemId()
		{
			var smallInventory = new Inventory(2, 5);
			smallInventory.TryAdd(ItemIds.Wood, 1);
			smallInventory.TryAdd(ItemIds.Stone, 1);
			Assert.IsEmpty(smallInventory.PreviewFraction(0.25f, ItemIds.IsOrdinary));

			var inventory = new Inventory(2, 5);
			inventory.TryAdd(ItemIds.Wood, 3);
			inventory.TryAdd(ItemIds.Stone, 3);
			var preview = inventory.PreviewFraction(0.25f, ItemIds.IsOrdinary);

			Assert.That(preview, Has.Count.EqualTo(1));
			Assert.That(preview[0].Id, Is.EqualTo(ItemIds.Stone));
			Assert.That(preview[0].Count, Is.EqualTo(1));
		}

		[Test]
		public void DeathDropTakesQuarterOfOrdinaryItemsOnly()
		{
			var inventory = new Inventory(16, 99);
			inventory.TryAdd(ItemIds.Wood, 8);
			inventory.TryAdd(ItemIds.EmberSeed, 1);
			int changes = 0;
			inventory.Changed += () => changes++;

			var dropped = inventory.TakeFraction(0.25f, ItemIds.IsOrdinary);
			Assert.That(dropped, Has.Count.EqualTo(1));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(6));
			Assert.That(inventory.Count(ItemIds.EmberSeed), Is.EqualTo(1));
			Assert.That(changes, Is.EqualTo(1));
		}

		[TestCase(-0.1f)]
		[TestCase(1.1f)]
		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void TakeFractionRejectsInvalidFractionsWithoutChangingInventory(float fraction)
		{
			var inventory = new Inventory(2, 5);
			inventory.TryAdd(ItemIds.Wood, 4);

			Assert.Throws<System.ArgumentOutOfRangeException>(() => inventory.TakeFraction(fraction, ItemIds.IsOrdinary));
			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(4));
		}

		[Test]
		public void TakeFractionLeavesInventoryUntouchedWhenEligibilityCheckThrows()
		{
			var inventory = new Inventory(2, 5);
			inventory.TryAdd(ItemIds.Wood, 4);
			inventory.TryAdd(ItemIds.Stone, 2);
			int changes = 0;
			inventory.Changed += () => changes++;

			Assert.Throws<System.InvalidOperationException>(() => inventory.TakeFraction(0.5f, id =>
			{
				if (id == ItemIds.Stone)
				{
					throw new System.InvalidOperationException("Selector failed.");
				}
				return ItemIds.IsOrdinary(id);
			}));

			Assert.That(inventory.Count(ItemIds.Wood), Is.EqualTo(4));
			Assert.That(inventory.Count(ItemIds.Stone), Is.EqualTo(2));
			Assert.That(changes, Is.Zero);
		}
	}

	public sealed class SessionTests
	{
		[Test]
		public void IncompleteTuningReportsTheMissingAsset()
		{
			var tuning = ScriptableObject.CreateInstance<EmberTuning>();
			try
			{
				System.InvalidOperationException exception = Assert.Throws<System.InvalidOperationException>(tuning.ValidateRequiredReferences);
				Assert.That(exception.Message, Does.Contain("World"));
			}
			finally
			{
				Object.DestroyImmediate(tuning);
			}
		}

		[Test]
		public void W03_ZeroDeltaChangesNothing()
		{
			var tuning = EmberTuningTestFactory.Create();
			var session = new GameSession(tuning);
			session.Advance(0f);
			Assert.That(session.Clock.Elapsed, Is.EqualTo(0f));
			EmberTuningTestFactory.Destroy(tuning);
		}

		[Test]
		public void WarmthIsRelevantOnlyWhenColdOrARealActionUsesIt()
		{
			var tuning = EmberTuningTestFactory.Create();
			try
			{
				tuning.World.ActiveProfile = ColdProfileId.A_Original;
				tuning.World.ProfileA.ColdRate = 0f;
				tuning.World.ProfileA.StormRate = 0f;
				tuning.Player.ImpulseCostWarmth = 0f;
				tuning.Sources.IgniteWarmthCost = 0f;
				var session = new GameSession(tuning);

				Assert.IsFalse(session.WarmthIsRelevant);
				tuning.World.ProfileA.ColdRate = 1f;
				Assert.IsTrue(session.WarmthIsRelevant);
				tuning.World.ProfileA.ColdRate = 0f;
				tuning.World.ProfileA.StormRate = 1f;
				Assert.IsTrue(session.WarmthIsRelevant);
				tuning.World.ProfileA.StormRate = 0f;
				tuning.Player.ImpulseCostWarmth = 1f;
				Assert.IsTrue(session.WarmthIsRelevant);
				tuning.Player.ImpulseCostWarmth = 0f;
				tuning.Sources.IgniteWarmthCost = 1f;
				Assert.IsTrue(session.WarmthIsRelevant);
			}
			finally
			{
				EmberTuningTestFactory.Destroy(tuning);
			}
		}

		[Test]
		public void StormNeedsFirstResinThenWarns()
		{
			var tuning = EmberTuningTestFactory.Create();
			var session = new GameSession(tuning);
			for (int i = 0; i < 400; i++)
			{
				session.Advance(0.5f);
			}
			Assert.That(session.Clock.Weather, Is.EqualTo(WeatherState.Clear));
			session.MarkFirstResin();
			for (int i = 0; i < 40; i++)
			{
				session.Advance(0.5f);
			}
			Assert.That(session.Clock.Weather, Is.Not.EqualTo(WeatherState.Clear));
			EmberTuningTestFactory.Destroy(tuning);
		}
	}
}
