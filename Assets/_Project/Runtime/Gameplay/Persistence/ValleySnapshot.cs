using System;
using LastEmber.Core;
using UnityEngine;

namespace LastEmber.Gameplay
{
	[Serializable]
	internal sealed class ValleySnapshot
	{
		public int SchemaVersion;
		public string RegionId;
		public int WorldSeed;
		public int GenerationVersion;
		public string TuningVersion;
		public ColdProfileId Profile;
		public PlayerSnapshot Player;
		public ClockSnapshot Clock;
		public GameProgress Progress;
		public float GateProgress;
		public float HeatTickRemainder;
		public float[] Thaw;
		public ResourceSnapshot[] Resources;
		public BuildingSnapshot[] Buildings;
		public LootSnapshot[] Loot;
	}

	[Serializable]
	internal sealed class PlayerSnapshot
	{
		public Vector3 Position;
		public float Yaw;
		public float Health;
		public float Warmth;
		public bool IsWarm;
		public float SecondsSinceDamage;
		public ItemStack[] Slots;
		public float PulseCooldown;
		public float PulseRemaining;
		public Vector2 PulseCenter;
		public float AttackCooldown;
		public float DodgeCooldown;
	}

	[Serializable]
	internal sealed class ClockSnapshot
	{
		public float Elapsed;
		public WeatherState Weather;
		public float Remaining;
		public bool StormsUnlocked;
		public float NextStormAt;
	}

	[Serializable]
	internal struct ResourceSnapshot
	{
		public string PlacementId;
		public float RespawnRemaining;
	}

	[Serializable]
	internal struct BuildingSnapshot
	{
		public string InstanceId;
		public string DefinitionId;
		public Vector3 Position;
		public float Yaw;
		public float Fuel;
		public bool HasBeenLit;
	}

	[Serializable]
	internal struct LootSnapshot
	{
		public string InstanceId;
		public Vector3 Position;
		public ItemStack[] Stacks;
	}
}
