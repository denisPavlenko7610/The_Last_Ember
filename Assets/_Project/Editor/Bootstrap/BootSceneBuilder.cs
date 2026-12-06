using System;
using System.Collections.Generic;
using System.Linq;
using LastEmber.Bootstrap;
using LastEmber.Editor.Generation;
using LastEmber.Gameplay;
using RD.SceneFlow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Bootstrap
{
	/// <summary>
	/// Authors the application entry: the scene catalog, the ApplicationScope prefab, the Boot scene (first in the build)
	/// and the parent link of every scene scope. Re-running it keeps GUIDs and only updates what changed.
	/// </summary>
	public static class BootSceneBuilder
	{
		public const string BootScenePath = "Assets/_Project/Scenes/Boot.unity";
		public const string CatalogPath = "Assets/_Project/Settings/SceneFlow/SceneCatalog.asset";
		private const string ScopePrefabPath = "Assets/_Project/Prefabs/Bootstrap/ApplicationScope.prefab";
		private const string StringsPath = "Assets/_Project/Localization/EmberStrings.json";

		/// <summary>Catalog entries in build order; Boot must stay first.</summary>
		private static readonly (string id, string path)[] Scenes =
		{
			(SceneIds.Boot, BootScenePath),
			(SceneIds.Menu, "Assets/_Project/Scenes/MainMenu.unity"),
			(SceneIds.Valley, "Assets/_Project/Scenes/Valley_P0.unity"),
			(SceneIds.Roads, "Assets/_Project/Scenes/Roads_P0.unity")
		};

		[MenuItem("Last Ember/Build Boot Scene")]
		public static void Build()
		{
			if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
			{
				return;
			}
			string previous = SceneManager.GetActiveScene().path;
			SceneCatalog catalog = BuildCatalog();
			GameObject prefab = BuildScopePrefab(catalog);
			BuildBootScene(prefab);
			foreach ((string id, string path) in Scenes.Where(scene => scene.id != SceneIds.Boot))
			{
				LinkSceneScope(path);
			}
			EditorBuildSettings.scenes = Scenes.Select(scene => new EditorBuildSettingsScene(scene.path, true))
				.Concat(EditorBuildSettings.scenes.Where(entry => Scenes.All(scene => scene.path != entry.path)))
				.ToArray();
			AssetDatabase.SaveAssets();
			EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath);
			if (!string.IsNullOrEmpty(previous))
			{
				EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
			}
			Debug.Log($"[Boot] Built {BootScenePath}, {CatalogPath} and {ScopePrefabPath}; linked {Scenes.Length - 1} scene scopes.");
		}

		/// <summary>Points a scene scope at the application scope, so it waits for Boot and inherits its services.</summary>
		public static void ParentToApplication(LifetimeScope scope)
		{
			scope.parentReference = ParentReference.Create<ApplicationLifetimeScope>();
			EditorUtility.SetDirty(scope);
		}

		private static SceneCatalog BuildCatalog()
		{
			SceneCatalog catalog = GetOrCreate(CatalogPath, ScriptableObject.CreateInstance<SceneCatalog>);
			var serialized = new SerializedObject(catalog);
			SerializedProperty entries = serialized.FindProperty("_scenes");
			entries.arraySize = Scenes.Length;
			for (int i = 0; i < Scenes.Length; i++)
			{
				SerializedProperty entry = entries.GetArrayElementAtIndex(i);
				entry.FindPropertyRelative("_id").stringValue = Scenes[i].id;
				entry.FindPropertyRelative("_path").stringValue = Scenes[i].path;
			}
			serialized.ApplyModifiedPropertiesWithoutUndo();
			EditorUtility.SetDirty(catalog);
			catalog.ThrowIfInvalid();
			return catalog;
		}

		private static GameObject BuildScopePrefab(SceneCatalog catalog)
		{
			var strings = AssetDatabase.LoadAssetAtPath<TextAsset>(StringsPath)
				?? throw new InvalidOperationException($"String table not found at {StringsPath}.");
			EnsureFolder("Assets/_Project/Prefabs/Bootstrap");
			GameObject root = PrefabUtility.LoadPrefabContents(AssetDatabase.LoadAssetAtPath<GameObject>(ScopePrefabPath) != null
				? ScopePrefabPath
				: SaveEmpty());
			try
			{
				ApplicationLifetimeScope scope = root.GetComponent<ApplicationLifetimeScope>()
					?? root.AddComponent<ApplicationLifetimeScope>();
				Set(scope, "_scenes", catalog);
				Set(scope, "_strings", strings);
				return PrefabUtility.SaveAsPrefabAsset(root, ScopePrefabPath);
			}
			finally
			{
				PrefabUtility.UnloadPrefabContents(root);
			}

			static string SaveEmpty()
			{
				var go = new GameObject("ApplicationScope");
				PrefabUtility.SaveAsPrefabAsset(go, ScopePrefabPath);
				UnityEngine.Object.DestroyImmediate(go);
				return ScopePrefabPath;
			}
		}

		private static void BuildBootScene(GameObject scopePrefab)
		{
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
			PrefabUtility.InstantiatePrefab(scopePrefab, scene);
			// Boot shows one black frame while the first scene loads.
			var camera = new GameObject("BootCamera").AddComponent<Camera>();
			camera.clearFlags = CameraClearFlags.SolidColor;
			camera.backgroundColor = Color.black;
			camera.cullingMask = 0;
			EnsureFolder("Assets/_Project/Scenes");
			EditorSceneManager.SaveScene(scene, BootScenePath);
		}

		private static void LinkSceneScope(string path)
		{
			Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
			List<LifetimeScope> scopes = scene.GetRootGameObjects()
				.SelectMany(root => root.GetComponentsInChildren<LifetimeScope>(true)).ToList();
			if (scopes.Count != 1)
			{
				throw new InvalidOperationException($"{path} must hold exactly one scene scope; found {scopes.Count}.");
			}
			if (scopes[0].parentReference.TypeName == typeof(ApplicationLifetimeScope).FullName)
			{
				return;
			}
			ParentToApplication(scopes[0]);
			EditorSceneManager.MarkSceneDirty(scene);
			EditorSceneManager.SaveScene(scene);
		}
	}
}
