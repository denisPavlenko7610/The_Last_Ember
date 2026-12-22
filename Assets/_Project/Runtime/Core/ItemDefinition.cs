using System;
using UnityEngine;

namespace LastEmber.Core
{
	public enum ItemCategory
	{
		Resource = 0,
		Tool = 1,
		Weapon = 2,
		Food = 3,
		Seed = 4,
		Equipment = 5,
		Relic = 6,
		Quest = 7
	}

	[CreateAssetMenu(menuName = "Last Ember/Inventory/Item", fileName = "Item")]
	public sealed class ItemDefinition : ScriptableObject
	{
		[Tooltip("Stable gameplay and save ID. Never rename.")]
		public string Id;
		public string NameKey;
		public ItemCategory Category;
		[Min(1)] public int MaxStack = 20;

		public bool HasRequiredData => !string.IsNullOrWhiteSpace(Id) && !string.IsNullOrWhiteSpace(NameKey) &&
			Enum.IsDefined(typeof(ItemCategory), Category) && MaxStack > 0;
	}
}