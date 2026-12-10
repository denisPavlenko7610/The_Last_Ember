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

	[CreateAssetMenu(menuName = "Last Ember/Tuning/World", fileName = "WorldTuning")]
	public sealed class WorldTuning : ScriptableObject
	{
		public int WorldSeed = 42;
		public Vector2Int WorldSize = new(64, 64);
		public ColdProfileId ActiveProfile = ColdProfileId.B_Experiment;
		public ColdProfile ProfileA = new();
		public ColdProfile ProfileB = new() { ColdRate = 4f, StormRate = 6f, WarmRecovery = 8f };

		public ColdProfile GetProfile(ColdProfileId id) => id == ColdProfileId.B_Experiment ? ProfileB : ProfileA;
	}
}