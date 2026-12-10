using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Enemy", fileName = "EnemyTuning")]
	public sealed class EnemyTuning : ScriptableObject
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
}