using System.IO;
using LastEmber.Core;
using LastEmber.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class UIItemIconRendererTests
	{
		private const string CatalogPath = "Assets/_Project/Editor/UI/ItemIconRenderCatalog.asset";
		private const string OutputFolder = "Assets/_Project/UI/Icons/Items/";
		private const string ReviewPath = "Assets/_Project/Editor/UI/ItemIconReview.uxml";
		private const string ReviewStylesPath = "Assets/_Project/Editor/UI/ItemIconReview.uss";
		private const string WoodModelPath = "Assets/ThirdPartyAssets/KayKit_ResourceBits_1.0_FREE/Assets/fbx(unity)/Wood_Log_Stack.fbx";

		[Test]
		public void P0CatalogMapsStableIdsToRealModelsAndGeneratedTextures()
		{
			ItemIconRenderCatalog catalog = AssetDatabase.LoadAssetAtPath<ItemIconRenderCatalog>(CatalogPath);
			Assert.That(catalog, Is.Not.Null, CatalogPath);
			Assert.That(catalog.TryValidate(out string issue), Is.True, issue);
			Assert.That(catalog.Entries.Count, Is.EqualTo(2));

			foreach (ItemIconRenderEntry entry in catalog.Entries)
			{
				Assert.That(entry.SourceModel, Is.Not.Null, entry.StableId);
				Assert.That(entry.RenderedIcon, Is.Not.Null, entry.StableId);
				Assert.That(AssetDatabase.GetAssetPath(entry.RenderedIcon), Is.EqualTo(OutputFolder + entry.StableId + ".png"));
				Assert.That(entry.RenderedIcon.width, Is.EqualTo(256));
				Assert.That(entry.RenderedIcon.height, Is.EqualTo(256));
			}

			CollectionAssert.AreEquivalent(new[] { ItemIds.Wood, ItemIds.Stone },
				new[] { catalog.Entries[0].StableId, catalog.Entries[1].StableId });
		}

		[Test]
		public void CatalogRejectsDuplicateIdsUnsafeFileNamesAndMissingModels()
		{
			GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(WoodModelPath);
			Assert.That(model, Is.Not.Null, WoodModelPath);
			ItemIconRenderCatalog catalog = ScriptableObject.CreateInstance<ItemIconRenderCatalog>();
			try
			{
				catalog.SetEntries(new[]
				{
					new ItemIconRenderEntry("wood", model),
					new ItemIconRenderEntry("wood", model)
				});
				Assert.That(catalog.TryValidate(out string duplicateIssue), Is.False);
				Assert.That(duplicateIssue, Does.Contain("Duplicate"));

				catalog.SetEntries(new[] { new ItemIconRenderEntry("../wood", model) });
				Assert.That(catalog.TryValidate(out string unsafeIssue), Is.False);
				Assert.That(unsafeIssue, Does.Contain("stable ID"));

				catalog.SetEntries(new[] { new ItemIconRenderEntry("wood", null) });
				Assert.That(catalog.TryValidate(out string missingModelIssue), Is.False);
				Assert.That(missingModelIssue, Does.Contain("no source model"));
			}
			finally
			{
				Object.DestroyImmediate(catalog);
			}
		}

		[Test]
		public void RendererFitsTheModelAndLeavesTransparentPadding()
		{
			GameObject sourceModel = AssetDatabase.LoadAssetAtPath<GameObject>(WoodModelPath);
			Assert.That(sourceModel, Is.Not.Null, WoodModelPath);
			Texture2D icon = ItemIconRenderer.RenderModel(sourceModel);
			try
			{
				Assert.That(icon.width, Is.EqualTo(256));
				Assert.That(icon.height, Is.EqualTo(256));
				Color32[] pixels = icon.GetPixels32();
				Assert.That(pixels[0].a, Is.EqualTo(0));
				Assert.That(pixels[255].a, Is.EqualTo(0));

				int visiblePixels = 0;
				for (int index = 0; index < pixels.Length; index++)
				{
					if (pixels[index].a > 0)
					{
						visiblePixels++;
					}
				}
				Assert.That(visiblePixels, Is.GreaterThan(500));
			}
			finally
			{
				Object.DestroyImmediate(icon);
			}
		}

		[Test]
		public void ReviewSheetReferencesGeneratedIconsAtFortyPixels()
		{
			VisualTreeAsset review = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ReviewPath);
			Assert.That(review, Is.Not.Null, ReviewPath);
			TemplateContainer root = review.CloneTree();
			Assert.That(root.Q<VisualElement>("item-icon-wood-40px"), Is.Not.Null);
			Assert.That(root.Q<VisualElement>("item-icon-stone-40px"), Is.Not.Null);

			string[] dependencies = AssetDatabase.GetDependencies(ReviewPath);
			CollectionAssert.Contains(dependencies, ReviewStylesPath);
			Assert.That(AssetDatabase.LoadAssetAtPath<Texture2D>(OutputFolder + "wood.png"), Is.Not.Null);
			Assert.That(AssetDatabase.LoadAssetAtPath<Texture2D>(OutputFolder + "stone.png"), Is.Not.Null);

			string stylesPath = Path.Combine(Application.dataPath, "_Project", "Editor", "UI", "ItemIconReview.uss");
			string styles = File.ReadAllText(stylesPath);
			Assert.That(styles, Does.Contain("url(\"../../UI/Icons/Items/wood.png\")"));
			Assert.That(styles, Does.Contain("url(\"../../UI/Icons/Items/stone.png\")"));
		}
	}
}