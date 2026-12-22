using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Inventory", fileName = "InventoryTuning")]
	public sealed class InventoryTuning : ScriptableObject
	{
		public int Slots = 16;
		[Tooltip("Global stack ceiling; item definitions can set lower limits.")]
		public int MaxStack = 99;
		public ItemCatalog ItemCatalog;
		public float DeathDropFraction = 0.25f;
		public float PlacementMaxDistance = 3f;
	}
}