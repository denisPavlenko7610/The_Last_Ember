using System;
using System.Collections.Generic;
using LastEmber.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class ItemCatalogTests
	{
		private const string CatalogPath = "Assets/_Project/Content/Items/ItemCatalog.asset";
		private readonly List<ScriptableObject> _instances = new();

		[TearDown]
		public void TearDown()
		{
			foreach (ScriptableObject instance in _instances)
			{
				UnityEngine.Object.DestroyImmediate(instance);
			}
			_instances.Clear();
		}

		[Test]
		public void AuthoredCatalogPreservesLegacyIdsAndLocalizedNameKeys()
		{
			ItemCatalog catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(CatalogPath);

			Assert.IsNotNull(catalog);
			Dictionary<string, ItemDefinition> items = catalog.BuildIndex();
			CollectionAssert.AreEquivalent(new[]
			{
				ItemIds.Wood, ItemIds.Stone, ItemIds.Resin, ItemIds.EmberSeed, ItemIds.BridgePart
			}, items.Keys);
			Assert.AreEqual("item.wood", items[ItemIds.Wood].NameKey);
			Assert.AreEqual("item.stone", items[ItemIds.Stone].NameKey);
			Assert.AreEqual("item.resin", items[ItemIds.Resin].NameKey);
			Assert.AreEqual("item.ember_seed", items[ItemIds.EmberSeed].NameKey);
			Assert.AreEqual("item.bridge_part", items[ItemIds.BridgePart].NameKey);
			Assert.AreEqual(ItemCategory.Resource, items[ItemIds.Wood].Category);
			Assert.AreEqual(ItemCategory.Resource, items[ItemIds.Stone].Category);
			Assert.AreEqual(ItemCategory.Resource, items[ItemIds.Resin].Category);
			Assert.AreEqual(ItemCategory.Seed, items[ItemIds.EmberSeed].Category);
			Assert.AreEqual(ItemCategory.Quest, items[ItemIds.BridgePart].Category);
			Assert.AreEqual(20, items[ItemIds.Wood].MaxStack);
			Assert.AreEqual(20, items[ItemIds.Stone].MaxStack);
			Assert.AreEqual(20, items[ItemIds.Resin].MaxStack);
			Assert.AreEqual(20, items[ItemIds.EmberSeed].MaxStack);
			Assert.AreEqual(1, items[ItemIds.BridgePart].MaxStack);
		}

		[Test]
		public void CategoriesCoverEveryPlannedItemGroup()
		{
			CollectionAssert.AreEquivalent(new[]
			{
				ItemCategory.Resource, ItemCategory.Tool, ItemCategory.Weapon, ItemCategory.Food,
				ItemCategory.Seed, ItemCategory.Equipment, ItemCategory.Relic, ItemCategory.Quest
			}, Enum.GetValues(typeof(ItemCategory)));
		}

		[Test]
		public void BuildIndexRejectsDuplicateIds()
		{
			ItemDefinition first = CreateItem("wood");
			ItemDefinition second = CreateItem("wood");
			ItemCatalog catalog = CreateCatalog(first, second);

			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
		}

		[Test]
		public void BuildIndexRejectsUndefinedCategory()
		{
			ItemDefinition item = CreateItem("wood");
			item.Category = (ItemCategory)int.MaxValue;
			ItemCatalog catalog = CreateCatalog(item);

			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
		}

		[Test]
		public void BuildIndexRejectsMissingDefinitionsAndRequiredData()
		{
			ItemDefinition item = CreateItem(string.Empty);
			ItemCatalog catalog = CreateCatalog(item);

			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
			item.Id = "wood";
			item.NameKey = string.Empty;
			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
			item.NameKey = "item.wood";
			item.MaxStack = 0;
			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
			catalog.Items = Array.Empty<ItemDefinition>();
			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
			catalog.Items = null;
			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
			catalog.Items = new ItemDefinition[] { null };
			Assert.Throws<ArgumentException>(() => catalog.BuildIndex());
		}

		[Test]
		public void InventoryUsesItemSpecificLimitsAndMigratesLegacyStacksWithoutLoss()
		{
			ItemDefinition wood = CreateItem("wood");
			ItemDefinition food = CreateItem("food");
			ItemDefinition key = CreateItem("key");
			wood.MaxStack = 20;
			food.MaxStack = 10;
			food.Category = ItemCategory.Food;
			key.MaxStack = 1;
			key.Category = ItemCategory.Quest;
			ItemCatalog catalog = CreateCatalog(wood, food, key);

			var inventory = new Inventory(4, 99, catalog);
			Assert.AreEqual(20, inventory.GetMaxStack("wood"));
			Assert.AreEqual(10, inventory.GetMaxStack("food"));
			Assert.AreEqual(1, inventory.GetMaxStack("key"));
			Assert.AreEqual(0, inventory.GetMaxStack("missing"));
			Assert.IsTrue(inventory.TryAdd("wood", 21));
			Assert.AreEqual(20, inventory.GetSlot(0).Count);
			Assert.AreEqual(1, inventory.GetSlot(1).Count);
			Assert.IsFalse(inventory.TryAdd("missing", 1));

			ItemStack[] legacySlots =
			{
				new ItemStack("wood", 45), new ItemStack(null, 0), new ItemStack(null, 0), new ItemStack(null, 0)
			};
			Assert.IsTrue(inventory.CanRestoreSlots(legacySlots));
			inventory.RestoreSlots(legacySlots);
			Assert.AreEqual(45, inventory.Count("wood"));
			Assert.AreEqual(20, inventory.GetSlot(0).Count);
			Assert.AreEqual(20, inventory.GetSlot(1).Count);
			Assert.AreEqual(5, inventory.GetSlot(2).Count);
			Assert.AreEqual(0, inventory.GetSlot(3).Count);

			var tooSmall = new Inventory(2, 99, catalog);
			tooSmall.TryAdd("wood", 1);
			ItemStack[] impossibleLegacySlots = { new ItemStack("wood", 45), new ItemStack(null, 0) };
			Assert.IsTrue(tooSmall.CanRestoreSlots(impossibleLegacySlots));
			tooSmall.RestoreSlots(impossibleLegacySlots);
			Assert.AreEqual(45, tooSmall.Count("wood"));
			Assert.AreEqual(45, tooSmall.GetSlot(0).Count);
			Assert.AreEqual(0, tooSmall.GetSlot(1).Count);
		}

		private ItemDefinition CreateItem(string id)
		{
			ItemDefinition item = ScriptableObject.CreateInstance<ItemDefinition>();
			item.Id = id;
			item.NameKey = "item.test";
			_instances.Add(item);
			return item;
		}

		private ItemCatalog CreateCatalog(params ItemDefinition[] items)
		{
			ItemCatalog catalog = ScriptableObject.CreateInstance<ItemCatalog>();
			catalog.Items = items;
			_instances.Add(catalog);
			return catalog;
		}
	}
}