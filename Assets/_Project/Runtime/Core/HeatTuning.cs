using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Heat", fileName = "HeatTuning")]
	public sealed class HeatTuning : ScriptableObject
	{
		public float TickSeconds = 0.5f;
		public float EnterWarmAt = 0.55f;
		public float ExitWarmAt = 0.45f;
		public float ThawSeconds = 4f;
		public float RefreezeSeconds = 12f;
		public float ResinMinThaw = 0.75f;
		public float GateStationaryWarmSeconds = 6f;
	}
}