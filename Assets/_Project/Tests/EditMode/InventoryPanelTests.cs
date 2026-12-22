using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class InventoryPanelTests
	{
		[Test]
		public void InventoryPanelTemplateExposesDynamicGridAndCapacityStates()
		{
			const string assetPath = "Assets/_Project/UI/Shared/InventoryPanel.uxml";
			VisualTreeAsset panel = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(assetPath);
			Assert.That(panel, Is.Not.Null, assetPath);
			if (panel == null)
			{
				return;
			}

			VisualElement root = panel.CloneTree();
			Assert.That(root.Q<Label>("inventory-title"), Is.Not.Null);
			Assert.That(root.Q<Label>("inventory-capacity"), Is.Not.Null);
			Assert.That(root.Q<Label>("inventory-empty"), Is.Not.Null);
			Assert.That(root.Q<Label>("inventory-full"), Is.Not.Null);
			Assert.That(root.Q<VisualElement>("inventory-grid"), Is.Not.Null);
			Assert.That(root.Q<TemplateContainer>("inventory-slot-template")?.templateSource, Is.Not.Null);
		}

		[Test]
		public void BothGameplayHudDocumentsUseTheSharedInventoryPanel()
		{
			foreach (string hudPath in new[]
			{
				"Assets/_Project/UI/Hud/GameHud.uxml",
				"Assets/_Project/UI/Hud/RoadsHud.uxml"
			})
			{
				VisualTreeAsset hud = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(hudPath);
				Assert.That(hud, Is.Not.Null, hudPath);
				Assert.That(hud.CloneTree().Q<TemplateContainer>("bag"), Is.Not.Null, hudPath);
				CollectionAssert.Contains(AssetDatabase.GetDependencies(hudPath),
					"Assets/_Project/UI/Shared/InventoryPanel.uxml");
			}
		}

		[Test]
		public void InventoryPanelRendersModelSlotsStableIdsAndEmptyFullStates()
		{
			VisualTreeAsset panelAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/_Project/UI/Shared/InventoryPanel.uxml");
			TextAsset strings = AssetDatabase.LoadAssetAtPath<TextAsset>(
				"Assets/_Project/Localization/EmberStrings.json");
			var inventory = new Inventory(3, 5);
			var text = new EmberText(strings);
			TemplateContainer panel = panelAsset.CloneTree();
			var presenter = new InventoryPanelPresenter(inventory, text, panel);
			try
			{
				presenter.SetVisible(true);
				VisualElement grid = panel.Q<VisualElement>("inventory-grid");
				Assert.That(grid.childCount, Is.EqualTo(inventory.SlotCount));
				Assert.That(panel.Q<Label>("inventory-title").text, Is.EqualTo(text.Get("ui.inventory.title")));
				Assert.That(panel.Q<Label>("inventory-capacity").text, Is.EqualTo(text.Get("ui.inventory.capacity", 0, 3)));
				Assert.That(panel.Q<Label>("inventory-empty").style.display.value, Is.EqualTo(DisplayStyle.Flex));
				Assert.That(panel.Q<Label>("inventory-full").style.display.value, Is.EqualTo(DisplayStyle.None));

				Assert.That(inventory.TryAdd(ItemIds.Wood, 2), Is.True);
				Button woodSlot = grid.ElementAt(0).Q<Button>("item-slot");
				Assert.That(woodSlot.userData, Is.EqualTo(ItemIds.Wood));
				Assert.That(woodSlot.Q<Label>("item-name").text, Is.EqualTo(text.Item(ItemIds.Wood)));
				Assert.That(woodSlot.Q<Label>("item-quantity").text, Is.EqualTo("2"));
				Assert.That(panel.Q<Label>("inventory-empty").style.display.value, Is.EqualTo(DisplayStyle.None));
				Assert.That(panel.Q<Label>("inventory-capacity").text, Is.EqualTo(text.Get("ui.inventory.capacity", 1, 3)));

				Assert.That(inventory.TryAdd(ItemIds.Wood, 3), Is.True);
				Assert.That(inventory.TryAdd(ItemIds.Stone, 5), Is.True);
				Assert.That(inventory.TryAdd(ItemIds.Resin, 5), Is.True);
				Assert.That(panel.Q<Label>("inventory-full").style.display.value, Is.EqualTo(DisplayStyle.Flex));
				Assert.That(panel.Q<Label>("inventory-capacity").text, Is.EqualTo(text.Get("ui.inventory.capacity", 3, 3)));
			}
			finally
			{
				presenter.Dispose();
				text.Dispose();
			}
		}
	}
}