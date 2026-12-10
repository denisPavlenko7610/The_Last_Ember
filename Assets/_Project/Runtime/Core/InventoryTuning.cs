using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Inventory", fileName = "InventoryTuning")]
	public sealed class InventoryTuning : ScriptableObject
	{
		public int Slots = 16;
		public int MaxStack = 99;
		public float DeathDropFraction = 0.25f;
		public float PlacementMaxDistance = 3f;
	}
}