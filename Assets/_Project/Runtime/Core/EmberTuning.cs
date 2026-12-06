using System;
using UnityEngine;

namespace LastEmber.Core
{
	public enum ColdProfileId
	{
		A_Original,
		B_Experiment
	}

	[Serializable]
	public sealed class ColdProfile
	{
		public float ColdRate = 1f;
		public float StormRate = 1.8f;
		public float WarmRecovery = 5f;
	}

	[Serializable]
	public sealed class PlayerTuning
	{
		public float SpeedMps = 4f;
		public float MaxWarmth = 100f;
		public float MaxHp = 100f;
		public float ColdDamagePerSecond = 3f;
		public float HealPerSecondAtPermanentHearth = 5f;
		public float HealDelaySeconds = 3f;
		public float ImpulseCostWarmth = 12f;
		public float ImpulseCooldownSeconds = 8f;
		public float ImpulseDurationSeconds = 4f;
		public float ImpulseRadiusMeters = 2.5f;
		public float AttackDamage = 10f;
		public float AttackRangeMeters = 1.5f;
		public float AttackCooldownSeconds = 0.55f;
		public float AttackConeDegrees = 90f;
		public float InteractionDistanceMeters = 1.8f;
		public float GatherSeconds = 0.6f;
	}

	[Serializable]
	public sealed class HeatTuning
	{
		public float TickSeconds = 0.5f;
		public float EnterWarmAt = 0.55f;
		public float ExitWarmAt = 0.45f;
		public float ThawSeconds = 4f;
		public float RefreezeSeconds = 12f;
		public float ResinMinThaw = 0.75f;
		public float GateStationaryWarmSeconds = 6f;
	}

	[Serializable]
	public sealed class WeatherTuning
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
	public sealed class SanctuaryTuning
	{
		[Tooltip("Fuel the prepared hearth gets when lit for free the first time; covers the first night.")]
		public float PreparedFuelSeconds = 360f;
		public float WoodFuelSeconds = 120f;
		public float MaxFuelSeconds = 480f;
		[Tooltip("Continuous unprotected seconds before a human at night becomes the spirit (GDD §3.1).")]
		public float ExposureSeconds = 2f;
	}

	[Serializable]
	public sealed class SourceTuning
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
	public sealed class EnemyTuning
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
		public int WorldSeed = 42;
		public Vector2Int WorldSize = new(64, 64);
		public ColdProfileId ActiveProfile = ColdProfileId.B_Experiment;
		public ColdProfile ProfileA = new();
		public ColdProfile ProfileB = new() { ColdRate = 4f, StormRate = 6f, WarmRecovery = 8f };
		public PlayerTuning Player = new();
		public HeatTuning Heat = new();
		public WeatherTuning Weather = new();
		public SourceTuning Sources = new();
		public EnemyTuning Enemy = new();
		public FormTuning Forms = new();
		public SanctuaryTuning Sanctuary = new();
		public int InventorySlots = 16;
		public int MaxStack = 99;
		public float DeathDropFraction = 0.25f;
		public float PlacementMaxDistance = 3f;

		public ColdProfile GetProfile(ColdProfileId id) => id == ColdProfileId.B_Experiment ? ProfileB : ProfileA;
	}
}