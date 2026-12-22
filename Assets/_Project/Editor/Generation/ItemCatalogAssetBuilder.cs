using System;
using LastEmber.Core;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Editor
{
	public static class ItemCatalogAssetBuilder
	{
		private const string ItemsFolder = "Assets/_Project/Content/Items";
		private const string CatalogPath = ItemsFolder + "/ItemCatalog.asset";

		[MenuItem("Last Ember/Content/Create Initial Item Catalog")]
		public static ItemCatalog CreateInitialCatalog()
		{
			if (AssetDatabase.LoadMainAssetAtPath(CatalogPath) != null)
			{
				throw new InvalidOperationException($"An asset already exists at '{CatalogPath}'.");
			}

			EnsureItemsFolder();
			ItemDefinition[] items =
			{
				CreateItem("Item_Wood", ItemIds.Wood, "item.wood"),
				CreateItem("Item_Stone", ItemIds.Stone, "item.stone"),
				CreateItem("Item_Resin", ItemIds.Resin, "item.resin"),
				CreateItem("Item_EmberSeed", ItemIds.EmberSeed, "item.ember_seed"),
				CreateItem("Item_BridgePart", ItemIds.BridgePart, "item.bridge_part")
			};

			ItemCatalog catalog = ScriptableObject.CreateInstance<ItemCatalog>();
			catalog.Items = items;
			AssetDatabase.CreateAsset(catalog, CatalogPath);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			return catalog;
		}

		private static ItemDefinition CreateItem(string assetName, string id, string nameKey)
		{
			string path = $"{ItemsFolder}/{assetName}.asset";
			UnityEngine.Object existingAsset = AssetDatabase.LoadMainAssetAtPath(path);
			if (existingAsset != null)
			{
				if (existingAsset is not ItemDefinition existingItem)
				{
					throw new InvalidOperationException($"An incompatible asset already exists at '{path}'.");
				}
				if (existingItem.Id != id || existingItem.NameKey != nameKey)
				{
					throw new InvalidOperationException($"Existing item asset '{path}' has different authored data.");
				}
				return existingItem;
			}

			ItemDefinition item = ScriptableObject.CreateInstance<ItemDefinition>();
			item.name = assetName;
			item.Id = id;
			item.NameKey = nameKey;
			AssetDatabase.CreateAsset(item, path);
			return item;
		}

		private static void EnsureItemsFolder()
		{
			if (!AssetDatabase.IsValidFolder(ItemsFolder))
			{
				AssetDatabase.CreateFolder("Assets/_Project/Content", "Items");
			}
		}
	}
}