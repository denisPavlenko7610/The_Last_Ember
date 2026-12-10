using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Player", fileName = "PlayerTuning")]
	public sealed class PlayerTuning : ScriptableObject
	{
		public float SpeedMps = 4f;
		public float HumanAccelerationMps2 = 12f;
		public float HumanBrakingMps2 = 18f;
		public float HumanTurnDegreesPerSecond = 540f;
		[Min(0.01f)] public float DodgeDistanceMeters = 2f;
		[Min(0.01f)] public float DodgeDurationSeconds = 0.25f;
		[Min(0.01f)] public float DodgeCooldownSeconds = 2f;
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
}