using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastEmber.ArtLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// Renders the R01 ArtLab through its URP camera to 1920×1080 PNGs (real Unity frames, post-processing on):
	/// every view × lighting preset, plus the transformation probe sequence. Poses are sampled from the project clips.
	/// </summary>
	public static class RoadsArtLabCapture
	{
		public const string OutputFolder = "Artifacts/ForgottenRoads/R01";
		private const int Width = 1920;
		private const int Height = 1080;

		[MenuItem("Last Ember/Forgotten Roads/Capture R01 Shots")]
		public static void CaptureMenu() => Debug.Log("[Roads] " + Capture());

		public static string Capture()
		{
			Scene scene = SceneManager.GetActiveScene();
			if (scene.path != RoadsArtLabBuilder.ScenePath)
			{
				if (scene.isDirty)
				{
					return $"'{scene.path}' has unsaved changes; capture aborted.";
				}
				scene = EditorSceneManager.OpenScene(RoadsArtLabBuilder.ScenePath, OpenSceneMode.Single);
			}
			Camera camera = Object.FindAnyObjectByType<Camera>();
			ArtLabLighting lighting = Object.FindAnyObjectByType<ArtLabLighting>();
			FormVisualProbe probe = Object.FindAnyObjectByType<FormVisualProbe>();
			GameObject reference = GameObject.Find("Characters/SpiritReference");
			Animator human = probe.transform.Find("HumanVisual").GetComponentInChildren<Animator>();
			Animator ghost = Object.FindObjectsByType<Animator>(FindObjectsInactive.Include)
				.First(a => a.transform.parent != null && a.transform.parent.name == "GhostTraveller");
			var idle = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/_Project/Art/Animations/Human/Human_Idle.anim");
			var walk = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/_Project/Art/Animations/Human/Human_Walk.anim");
			Directory.CreateDirectory(OutputFolder);
			var written = new List<string>();

			// Poses and preset changes are sampled into the open scene; it is reloaded from disk afterwards.
			try
			{
				void Pose()
				{
					idle.SampleAnimation(human.gameObject, 0.35f);
					walk.SampleAnimation(ghost.gameObject, 0.4f);
				}
				foreach (ParticleSystem system in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include))
				{
					if (system.main.loop)
					{
						system.Simulate(2.5f, true, true);
					}
				}

				probe.Snap(false);
				for (int preset = 0; preset < lighting.Count; preset++)
				{
					lighting.Apply(preset);
					Pose();
					foreach (string view in RoadsArtLabBuilder.Views.Keys)
					{
						RoadsArtLabBuilder.Frame(camera, view);
						written.Add(Render(camera, $"{view}_{lighting.ActiveName.ToLowerInvariant()}"));
					}
				}

				// Transformation on the spot (night and sunset): human → spirit.
				reference.SetActive(false);
				foreach (int preset in new[] { 2, 1 })
				{
					lighting.Apply(preset);
					Pose();
					Frame(camera, probe.transform.position + Vector3.up * 0.7f, 1.7f);
					foreach (float t in new[] { 0f, 0.2f, 0.4f, 0.6f, 1f })
					{
						probe.Evaluate(true, t);
						written.Add(Render(camera, $"transform_{lighting.ActiveName.ToLowerInvariant()}_t{Mathf.RoundToInt(t * 100):000}"));
					}
				}
			}
			finally
			{
				EditorSceneManager.OpenScene(RoadsArtLabBuilder.ScenePath, OpenSceneMode.Single);
			}
			return $"Wrote {written.Count} frames to {OutputFolder}: {string.Join(", ", written.Select(Path.GetFileName))}";
		}

		private static void Frame(Camera camera, Vector3 focus, float size)
		{
			Quaternion rotation = Quaternion.Euler(50f, 45f, 0f);
			camera.transform.SetPositionAndRotation(focus - rotation * Vector3.forward * RoadsArtLabBuilder.CameraDistance, rotation);
			camera.orthographicSize = size;
		}

		private static string Render(Camera camera, string name)
		{
			var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
			target.Create();
			camera.aspect = Width / (float)Height;
			var request = new RenderPipeline.StandardRequest { destination = target };
			if (RenderPipeline.SupportsRenderRequest(camera, request))
			{
				RenderPipeline.SubmitRenderRequest(camera, request);
			}
			else
			{
				camera.targetTexture = target;
				camera.Render();
				camera.targetTexture = null;
			}
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = target;
			var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
			texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
			texture.Apply();
			RenderTexture.active = previous;
			string path = Path.Combine(OutputFolder, name + ".png").Replace('\\', '/');
			File.WriteAllBytes(path, texture.EncodeToPNG());
			Object.DestroyImmediate(texture);
			target.Release();
			Object.DestroyImmediate(target);
			camera.ResetAspect();
			return path;
		}
	}
}
