using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Sanctuary", fileName = "SanctuaryTuning")]
	public sealed class SanctuaryTuning : ScriptableObject
	{
		[Tooltip("Fuel the prepared hearth gets when lit for free the first time; covers the first night.")]
		public float PreparedFuelSeconds = 360f;
		public float WoodFuelSeconds = 120f;
		public float MaxFuelSeconds = 480f;
		[Tooltip("Continuous unprotected seconds before a human at night becomes the spirit (GDD §3.1).")]
		public float ExposureSeconds = 2f;
	}
}