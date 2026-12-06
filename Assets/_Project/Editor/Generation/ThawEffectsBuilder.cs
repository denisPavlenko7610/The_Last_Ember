using System.Collections.Generic;
using LastEmber.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	internal static class ThawEffectsBuilder
	{
		private const string Root = "Assets/_Project/Art/";
		private const string RootName = "ThawEffects";
		private const int ValleySize = 64;

		[MenuItem("Last Ember/Update Valley Thaw Effects")]
		private static void UpdateValley()
		{
			Scene scene = SceneManager.GetActiveScene();
			if (scene.path != ValleySceneBuilder.ScenePath || Application.isPlaying)
			{
				throw new System.InvalidOperationException("Open Valley_P0 outside Play Mode first.");
			}
			Build();
			EditorSceneManager.SaveScene(scene);
			AssetDatabase.SaveAssets();
		}

		public static void Build()
		{
			Transform old = GameObject.Find(RootName)?.transform;
			if (old != null)
			{
				Object.DestroyImmediate(old.gameObject);
			}
			var root = new GameObject(RootName);
			var presenter = root.AddComponent<ThawEffects>();
			var particleMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/M_Particle.mat");
			ParticleSystem steam = Emitter(root.transform, "Steam", particleMaterial, new Color(0.75f, 0.86f, 0.99f, 0.45f), 0.9f, 0.34f, 64);
			ParticleSystem footprints = Emitter(root.transform, "Footprints", particleMaterial,
				new Color(0.25f, 0.28f, 0.37f, 0.48f), 4f, 0.27f, 64);
			var tracksRenderer = footprints.GetComponent<ParticleSystemRenderer>();
			tracksRenderer.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
			var main = footprints.main;
			main.startSize3D = true;
			main.startSizeX = 0.22f;
			main.startSizeY = 0.37f;
			Set(presenter, "_steam", steam);
			Set(presenter, "_footprints", footprints);

			Material sprouts = Material(Root + "Materials/M_ThawSprouts.mat", "LE/ThawSprouts");
			MeshObject(root.transform, "Sprouts", BuildSproutMesh(), sprouts, Vector3.zero, Vector3.one, false);
		}

		private static ParticleSystem Emitter(Transform parent, string name, Material material, Color tint,
			float lifetime, float size, int limit)
		{
			var system = Child(parent, name).AddComponent<ParticleSystem>();
			system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = system.main;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.startLifetime = lifetime;
			main.startSpeed = 0f;
			main.startSize = size;
			main.startColor = tint;
			main.maxParticles = limit;
			var emission = system.emission;
			emission.enabled = false;
			var shape = system.shape;
			shape.enabled = false;
			var colors = system.colorOverLifetime;
			colors.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f) },
				new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
			colors.color = gradient;
			var renderer = system.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = material;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			return system;
		}

		private static Mesh BuildSproutMesh()
		{
			var vertices = new List<Vector3>();
			var roots = new List<Vector2>();
			var colors = new List<Color>();
			var indices = new List<int>();
			var random = new System.Random(1207);
			for (int z = 0; z < ValleySize; z++)
			{
				for (int x = 0; x < ValleySize; x++)
				{
					if (random.NextDouble() > 0.42)
					{
						continue;
					}
					var origin = new Vector3(x + 0.15f + 0.7f * (float)random.NextDouble(),
						0f, z + 0.15f + 0.7f * (float)random.NextDouble());
					for (int blade = 0; blade < 3; blade++)
					{
						float angle = ((float)random.NextDouble() + blade) * 2.09f;
						var side = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
						float height = 0.14f + 0.23f * (float)random.NextDouble();
						int index = vertices.Count;
						vertices.Add(origin - side * 0.035f);
						vertices.Add(origin + side * 0.035f);
						vertices.Add(origin + side * 0.11f + Vector3.up * height);
						var root = new Vector2(origin.x, origin.z);
						roots.Add(root);
						roots.Add(root);
						roots.Add(root);
						colors.Add(new Color(0.09f, 0.17f, 0.105f));
						colors.Add(new Color(0.11f, 0.22f, 0.135f));
						colors.Add(new Color(0.29f, 0.42f, 0.19f));
						indices.Add(index);
						indices.Add(index + 1);
						indices.Add(index + 2);
					}
				}
			}
			Mesh mesh = GetOrCreate(Root + "Meshes/ThawSprouts.asset", () => new Mesh());
			mesh.Clear();
			mesh.SetVertices(vertices);
			mesh.SetUVs(0, roots);
			mesh.SetColors(colors);
			mesh.SetTriangles(indices, 0);
			mesh.RecalculateBounds();
			EditorUtility.SetDirty(mesh);
			return mesh;
		}
	}
}
