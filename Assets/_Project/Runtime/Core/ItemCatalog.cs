using System;
using System.Collections.Generic;
using RD.Foundation;
using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Inventory/Item Catalog", fileName = "ItemCatalog")]
	public sealed class ItemCatalog : ScriptableObject
	{
		public ItemDefinition[] Items = Array.Empty<ItemDefinition>();

		public Dictionary<string, ItemDefinition> BuildIndex()
		{
			if (Items == null || Items.Length == 0)
			{
				throw new ArgumentException("At least one item definition is required.", nameof(Items));
			}

			return Catalog.BuildUniqueDictionary(Items, item => item.Id, nameof(Items),
				item => item.HasRequiredData, StringComparer.Ordinal);
		}

		public Dictionary<string, int> BuildStackLimitIndex()
		{
			Dictionary<string, ItemDefinition> definitions = BuildIndex();
			var stackLimits = new Dictionary<string, int>(definitions.Count, StringComparer.Ordinal);
			foreach (KeyValuePair<string, ItemDefinition> pair in definitions)
			{
				stackLimits.Add(pair.Key, pair.Value.MaxStack);
			}
			return stackLimits;
		}

		private void OnValidate()
		{
			try
			{
				BuildIndex();
			}
			catch (ArgumentException exception)
			{
				Debug.LogError($"Item catalog '{name}' is invalid: {exception.Message}", this);
			}
		}
	}
}