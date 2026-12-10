using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Heat Sources", fileName = "SourceTuning")]
	public sealed class SourceTuning : ScriptableObject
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
}