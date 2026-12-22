using System;
using UnityEngine;

namespace LastEmber.Core
{
	[Serializable]
	internal sealed class LegacyWeatherTuning
	{
		public float DaySeconds = 360f;
		public float NightSeconds = 240f;
		public float StormWarningSeconds = 20f;
		public float StormSeconds = 60f;
		public float EarliestStormSeconds = 180f;
		public float StormRepeatSeconds = 300f;
		[Tooltip("Last seconds of the day shown as dusk (GDD §7).")] public float DuskSeconds = 45f;
		[Tooltip("Clock time at session start; the Roads intro begins shortly before dusk (GDD §5).")] public float StartSeconds;
	}

	[Serializable]
	internal sealed class LegacySanctuaryTuning
	{
		[Tooltip("Fuel the prepared hearth gets when lit for free the first time; covers the first night.")]
		public float PreparedFuelSeconds = 360f;
		public float WoodFuelSeconds = 120f;
		public float MaxFuelSeconds = 480f;
		[Tooltip("Continuous unprotected seconds before a human at night becomes the spirit (GDD §3.1).")]
		public float ExposureSeconds = 2f;
	}

	[Serializable]
	internal sealed class LegacySourceTuning
	{
		public float IgniteWarmthCost = 10f;
		public float MinIgniteWarmth = 15f;
		public float StarterRadius = 4f;
		public float CampfireRadius = 5f;
		public float CampfireWoodFuelSeconds = 90f;
		public float CampfireMaxFuelSeconds = 360f;
		public float LanternRadius = 3f;
		public float LanternWoodFuelSeconds = 120f;
		public float LanternMaxFuelSeconds = 480f;
		public float AncientHearthRadius = 10f;
		public float LowFuelWarningSeconds = 15f;
	}

	[Serializable]
	internal sealed class LegacyEnemyTuning
	{
		public float Hp = 30f;
		public float SpeedMps = 2.5f;
		public float DetectionMeters = 7f;
		public float TelegraphSeconds = 0.65f;
		public float Damage = 10f;
		public float HitRangeMeters = 1.3f;
		public float RecoverySeconds = 1.5f;
		public int MaxActiveAttackers = 3;
		public float MinSpawnDistance = 8f;
		public float RetreatSeconds = 3f;
		public float PulseMoteWarmth = 8f;
		public float RaidFuelPerSecond = 1f;
		public float RaidWarmthPerSecond = 3f;
	}

	/// <summary>Immutable-at-runtime authoring data for the winter valley profiles.</summary>
	[CreateAssetMenu(menuName = "Last Ember/Tuning", fileName = "EmberTuning")]
	public sealed class EmberTuning : ScriptableObject
	{
		public string TuningVersion = "p0-08-v1";
		public WorldTuning World;
		public int WorldSeed { get => World.WorldSeed; set => World.WorldSeed = value; }
		public Vector2Int WorldSize { get => World.WorldSize; set => World.WorldSize = value; }
		public ColdProfileId ActiveProfile { get => World.ActiveProfile; set => World.ActiveProfile = value; }
		public ColdProfile ProfileA { get => World.ProfileA; set => World.ProfileA = value; }
		public ColdProfile ProfileB { get => World.ProfileB; set => World.ProfileB = value; }
		public PlayerTuning Player;
		public HeatTuning Heat;
		public WeatherTuning Weather;
		public SourceTuning Sources;
		public EnemyTuning Enemy;
		public FormTuning Forms;
		public SanctuaryTuning Sanctuary;
		public InventoryTuning Inventory;
		public int InventorySlots { get => Inventory.Slots; set => Inventory.Slots = value; }
		public int MaxStack { get => Inventory.MaxStack; set => Inventory.MaxStack = value; }
		public float DeathDropFraction { get => Inventory.DeathDropFraction; set => Inventory.DeathDropFraction = value; }
		public float PlacementMaxDistance { get => Inventory.PlacementMaxDistance; set => Inventory.PlacementMaxDistance = value; }

		public void ValidateRequiredReferences()
		{
			string missing = World == null ? nameof(World)
				: World.ProfileA == null ? "World.ProfileA"
				: World.ProfileB == null ? "World.ProfileB"
				: Player == null ? nameof(Player)
				: Heat == null ? nameof(Heat)
				: Weather == null ? nameof(Weather)
				: Sources == null ? nameof(Sources)
				: Enemy == null ? nameof(Enemy)
				: Forms == null ? nameof(Forms)
				: Forms.Value == null ? "Forms.Value"
				: Sanctuary == null ? nameof(Sanctuary)
				: Inventory == null ? nameof(Inventory)
				: Inventory.ItemCatalog == null ? "Inventory.ItemCatalog"
				: null;
			if (missing != null)
			{
				throw new InvalidOperationException($"{nameof(EmberTuning)} requires a {missing} asset.");
			}
			if (!World.HasValidRegionBounds)
			{
				throw new InvalidOperationException("World.RegionBounds must have finite coordinates and positive dimensions.");
			}
		}

		public ColdProfile GetProfile(ColdProfileId id) => id == ColdProfileId.B_Experiment ? ProfileB : ProfileA;
	}
}