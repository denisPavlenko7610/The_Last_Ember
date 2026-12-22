using System;
using System.IO;
using LastEmber.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class UiLabCatalogTests
	{
		private const string CatalogPath = "Assets/_Project/Editor/UI/UiLabCatalog.asset";
		private const string TokensPath = "Assets/_Project/UI/Shared/DesignTokens.uss";
		private const string BaseStylesPath = "Assets/_Project/UI/Shared/Base.uss";
		private const string ComponentsStylesPath = "Assets/_Project/UI/Shared/Components.uss";

		[Test]
		public void CatalogKeepsAuthoredScreensAndMockGallerySeparate()
		{
			UiLabCatalog catalog = AssetDatabase.LoadAssetAtPath<UiLabCatalog>(CatalogPath);
			Assert.That(catalog, Is.Not.Null, CatalogPath);
			Assert.That(catalog.TryValidate(out string issue), Is.True, issue);
			Assert.That(catalog.RealScreens.Count, Is.EqualTo(3));

			foreach (UiLabScreenEntry screen in catalog.RealScreens)
			{
				string path = AssetDatabase.GetAssetPath(screen.VisualTree);
				Assert.That(path, Does.StartWith("Assets/_Project/UI/"), screen.Label);
				string[] dependencies = AssetDatabase.GetDependencies(path);
				CollectionAssert.Contains(dependencies, TokensPath, screen.Label);
				CollectionAssert.Contains(dependencies, BaseStylesPath, screen.Label);
				CollectionAssert.Contains(dependencies, ComponentsStylesPath, screen.Label);
				Assert.That(screen.VisualTree.Instantiate(), Is.Not.Null, screen.Label);
			}

			string mockPath = AssetDatabase.GetAssetPath(catalog.MockSnapshots);
			Assert.That(mockPath, Does.StartWith("Assets/_Project/Editor/"));
			CollectionAssert.Contains(AssetDatabase.GetDependencies(mockPath), TokensPath);
			var mocks = catalog.MockSnapshots.Instantiate();
			string[] mockNames =
			{
				"mock-day-hud", "mock-night-hud", "mock-snow-hud", "mock-full-inventory", "mock-crafting-shortage",
				"mock-building-invalid", "mock-journal-long-text", "mock-world-rules", "mock-save-error", "mock-demo-end"
			};
			foreach (string mockName in mockNames)
			{
				Assert.That(mocks.Q<VisualElement>(mockName), Is.Not.Null, mockName);
			}
		}

		[Test]
		public void LabAssetsAndAssemblyAreEditorOnlyAndNoLabSceneIsInBuildSettings()
		{
			UiLabCatalog catalog = AssetDatabase.LoadAssetAtPath<UiLabCatalog>(CatalogPath);
			Assert.That(AssetDatabase.GetAssetPath(catalog), Does.StartWith("Assets/_Project/Editor/"));
			Assert.That(AssetDatabase.GetAssetPath(catalog.WindowLayout), Does.StartWith("Assets/_Project/Editor/"));
			string definitionPath = Path.Combine(Application.dataPath, "_Project", "Editor", "LastEmber.Editor.asmdef");
			AssemblyDefinition definition = JsonUtility.FromJson<AssemblyDefinition>(File.ReadAllText(definitionPath));
			CollectionAssert.Contains(definition.includePlatforms, "Editor");
			foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
			{
				Assert.That(scene.path, Does.Not.Contain("UiLab"));
			}
		}

		[Serializable]
		private sealed class AssemblyDefinition
		{
			public string[] includePlatforms;
		}
	}
}