using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Editor
{
	public static class UiLabCatalogBuilder
	{
		private const string CatalogPath = "Assets/_Project/Editor/UI/UiLabCatalog.asset";
		private const string WindowLayoutPath = "Assets/_Project/Editor/UI/UiLabWindow.uxml";
		private const string MockSnapshotsPath = "Assets/_Project/Editor/UI/UiLabMockSnapshots.uxml";

		[MenuItem("Last Ember/UI/Create UI Lab Catalog")]
		public static void CreateCatalog()
		{
			UiLabCatalog existing = AssetDatabase.LoadAssetAtPath<UiLabCatalog>(CatalogPath);
			if (existing != null)
			{
				Selection.activeObject = existing;
				return;
			}

			var catalog = ScriptableObject.CreateInstance<UiLabCatalog>();
			catalog.name = "UiLabCatalog";
			catalog.SetAssets(Load(WindowLayoutPath), new[]
			{
				new UiLabScreenEntry("Main Menu", Load("Assets/_Project/UI/Menu/MainMenu.uxml")),
				new UiLabScreenEntry("Valley HUD", Load("Assets/_Project/UI/Hud/GameHud.uxml")),
				new UiLabScreenEntry("Forgotten Roads HUD", Load("Assets/_Project/UI/Hud/RoadsHud.uxml"))
			}, Load(MockSnapshotsPath));

			if (!catalog.TryValidate(out string issue))
			{
				UnityEngine.Object.DestroyImmediate(catalog);
				throw new InvalidOperationException(issue);
			}

			AssetDatabase.CreateAsset(catalog, CatalogPath);
			AssetDatabase.SaveAssets();
			Selection.activeObject = catalog;
			Debug.Log($"[UI Lab] Created catalog with {catalog.RealScreens.Count} real UXML screens and a separate mock gallery.");
		}

		private static VisualTreeAsset Load(string assetPath)
		{
			VisualTreeAsset visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(assetPath);
			if (visualTree == null)
			{
				throw new InvalidOperationException($"UI Lab source UXML could not be loaded: {assetPath}");
			}
			return visualTree;
		}
	}
}