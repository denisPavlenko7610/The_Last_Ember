using LastEmber.Core;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	internal static class EmberTuningTestFactory
	{
		public static EmberTuning Create()
		{
			var tuning = ScriptableObject.CreateInstance<EmberTuning>();
			tuning.World = Create<WorldTuning>();
			tuning.Player = Create<PlayerTuning>();
			tuning.Heat = Create<HeatTuning>();
			tuning.Weather = Create<WeatherTuning>();
			tuning.Sources = Create<SourceTuning>();
			tuning.Enemy = Create<EnemyTuning>();
			tuning.Forms = Create<FormTuning>();
			tuning.Sanctuary = Create<SanctuaryTuning>();
			tuning.Inventory = Create<InventoryTuning>();
			tuning.Inventory.ItemCatalog = Create<ItemCatalog>();
			tuning.Inventory.ItemCatalog.Items = new[]
			{
				CreateItem(ItemIds.Wood, 20),
				CreateItem(ItemIds.Stone, 20),
				CreateItem(ItemIds.Resin, 20),
				CreateItem(ItemIds.EmberSeed, 20),
				CreateItem(ItemIds.BridgePart, 1)
			};
			return tuning;
		}

		public static void Destroy(EmberTuning tuning)
		{
			if (tuning == null)
			{
				return;
			}
			Object.DestroyImmediate(tuning.World);
			Object.DestroyImmediate(tuning.Player);
			Object.DestroyImmediate(tuning.Heat);
			Object.DestroyImmediate(tuning.Weather);
			Object.DestroyImmediate(tuning.Sources);
			Object.DestroyImmediate(tuning.Enemy);
			Object.DestroyImmediate(tuning.Forms);
			Object.DestroyImmediate(tuning.Sanctuary);
			foreach (ItemDefinition item in tuning.Inventory.ItemCatalog.Items)
			{
				Object.DestroyImmediate(item);
			}
			Object.DestroyImmediate(tuning.Inventory.ItemCatalog);
			Object.DestroyImmediate(tuning.Inventory);
			Object.DestroyImmediate(tuning);
		}

		private static T Create<T>() where T : ScriptableObject => ScriptableObject.CreateInstance<T>();

		private static ItemDefinition CreateItem(string id, int maxStack)
		{
			ItemDefinition item = Create<ItemDefinition>();
			item.Id = id;
			item.NameKey = $"item.{id}";
			item.MaxStack = maxStack;
			return item;
		}
	}
}