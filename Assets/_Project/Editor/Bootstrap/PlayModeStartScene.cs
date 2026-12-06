using LastEmber.Bootstrap;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace LastEmber.Editor.Bootstrap
{
	/// <summary>
	/// Play Mode always starts from Boot, as the player does. The scene open in the Editor is remembered and Boot
	/// continues to it, so any scene can still be tested directly with its application services in place.
	/// </summary>
	[InitializeOnLoad]
	internal static class PlayModeStartScene
	{
		static PlayModeStartScene()
		{
			EditorApplication.delayCall += Apply;
			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
		}

		private static void Apply()
		{
			EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootSceneBuilder.BootScenePath);
		}

		private static void OnPlayModeStateChanged(PlayModeStateChange change)
		{
			if (change != PlayModeStateChange.ExitingEditMode)
			{
				return;
			}
			Apply();
			string active = SceneManager.GetActiveScene().path;
			if (string.IsNullOrEmpty(active) || active == BootSceneBuilder.BootScenePath)
			{
				SessionState.EraseString(ApplicationBootstrap.EditorTargetSceneKey);
			}
			else
			{
				SessionState.SetString(ApplicationBootstrap.EditorTargetSceneKey, active);
			}
		}
	}
}
