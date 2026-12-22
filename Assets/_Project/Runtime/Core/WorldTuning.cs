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
		[Tooltip("World X/Z bounds; Rect X maps to world X and Rect Y maps to world Z.")]
		public Rect RegionBounds = new(0f, 0f, 64f, 64f);
		public ColdProfileId ActiveProfile = ColdProfileId.B_Experiment;
		public ColdProfile ProfileA = new();
		public ColdProfile ProfileB = new() { ColdRate = 4f, StormRate = 6f, WarmRecovery = 8f };

		public bool HasValidRegionBounds
		{
			get
			{
				Rect bounds = RegionBounds;
				return float.IsFinite(bounds.x) && float.IsFinite(bounds.y) && float.IsFinite(bounds.width)
					&& float.IsFinite(bounds.height) && float.IsFinite(bounds.xMax) && float.IsFinite(bounds.yMax)
					&& bounds.width > 0f && bounds.height > 0f;
			}
		}

		public bool ContainsWorldXZ(Vector3 position) => HasValidRegionBounds
			&& float.IsFinite(position.x) && float.IsFinite(position.z)
			&& position.x >= RegionBounds.x && position.x < RegionBounds.xMax
			&& position.z >= RegionBounds.y && position.z < RegionBounds.yMax;

		public ColdProfile GetProfile(ColdProfileId id) => id == ColdProfileId.B_Experiment ? ProfileB : ProfileA;
	}
}