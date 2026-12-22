using System;
using System.IO;
using LastEmber.Core;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Editor
{
	public static class ItemIconRenderer
	{
		private const string CatalogPath = "Assets/_Project/Editor/UI/ItemIconRenderCatalog.asset";
		private const string OutputFolder = "Assets/_Project/UI/Icons/Items";
		private const string WoodModelPath = "Assets/ThirdPartyAssets/KayKit_ResourceBits_1.0_FREE/Assets/fbx(unity)/Wood_Log_Stack.fbx";
		private const string StoneModelPath = "Assets/ThirdPartyAssets/KayKit_ResourceBits_1.0_FREE/Assets/fbx(unity)/Stone_Chunks_Large.fbx";
		private const int OutputResolution = 256;
		private const int RenderResolution = 512;
		private const float MarginRatio = 0.15f;
		private const float CameraElevation = 25f;
		private const float CameraAzimuth = 35f;

		[MenuItem("Last Ember/UI/Create P0 Item Icon Render Catalog")]
		public static void CreateP0Catalog()
		{
			if (AssetDatabase.LoadAssetAtPath<ItemIconRenderCatalog>(CatalogPath) != null)
			{
				Debug.LogWarning($"[Item Icon Renderer] Catalog already exists at {CatalogPath}.");
				return;
			}

			GameObject woodModel = AssetDatabase.LoadAssetAtPath<GameObject>(WoodModelPath);
			GameObject stoneModel = AssetDatabase.LoadAssetAtPath<GameObject>(StoneModelPath);
			if (woodModel == null || stoneModel == null)
			{
				throw new InvalidOperationException("The registered wood and stone model assets could not be loaded.");
			}

			var catalog = ScriptableObject.CreateInstance<ItemIconRenderCatalog>();
			catalog.name = "ItemIconRenderCatalog";
			catalog.SetEntries(new[]
			{
				new ItemIconRenderEntry(ItemIds.Wood, woodModel),
				new ItemIconRenderEntry(ItemIds.Stone, stoneModel)
			});
			AssetDatabase.CreateAsset(catalog, CatalogPath);
			AssetDatabase.SaveAssets();
			Selection.activeObject = catalog;
			Debug.Log($"[Item Icon Renderer] Created {CatalogPath} with {catalog.Entries.Count} stable-ID model references.");
		}

		[MenuItem("Last Ember/UI/Render Selected Item Icon Catalog")]
		public static void RenderSelectedCatalog()
		{
			ItemIconRenderCatalog catalog = Selection.activeObject as ItemIconRenderCatalog;
			if (catalog == null)
			{
				EditorUtility.DisplayDialog("Item Icon Renderer", "Select an Item Icon Render Catalog asset first.", "OK");
				return;
			}

			bool overwrite = EditorUtility.DisplayDialog("Render Item Icons",
				"Render all catalog entries at the shared 256 px settings? Existing files named by stable ID will be replaced.",
				"Render", "Cancel");
			if (overwrite)
			{
				RenderCatalog(catalog, overwriteExisting: true);
			}
		}

		public static void RenderP0Catalog(bool overwriteExisting)
		{
			ItemIconRenderCatalog catalog = AssetDatabase.LoadAssetAtPath<ItemIconRenderCatalog>(CatalogPath);
			if (catalog == null)
			{
				throw new InvalidOperationException($"Create the P0 render catalog first at {CatalogPath}.");
			}

			RenderCatalog(catalog, overwriteExisting);
		}

		public static void RenderCatalog(ItemIconRenderCatalog catalog, bool overwriteExisting)
		{
			if (catalog == null)
			{
				throw new ArgumentNullException(nameof(catalog));
			}
			if (!catalog.TryValidate(out string issue))
			{
				throw new InvalidOperationException(issue);
			}

			EnsureOutputFolder();
			if (!overwriteExisting)
			{
				foreach (ItemIconRenderEntry entry in catalog.Entries)
				{
					string existingPath = IconPath(entry.StableId);
					if (File.Exists(existingPath))
					{
						throw new IOException($"Refusing to overwrite generated icon '{existingPath}'. Pass overwriteExisting=true to regenerate it.");
					}
				}
			}

			try
			{
				for (int index = 0; index < catalog.Entries.Count; index++)
				{
					ItemIconRenderEntry entry = catalog.Entries[index];
					string outputPath = IconPath(entry.StableId);
					EditorUtility.DisplayProgressBar("Rendering item icons", entry.StableId,
						(float)index / catalog.Entries.Count);
					Texture2D rendered = RenderModel(entry.SourceModel);
					try
					{
						File.WriteAllBytes(outputPath, rendered.EncodeToPNG());
					}
					finally
					{
						UnityEngine.Object.DestroyImmediate(rendered);
					}

					AssetDatabase.ImportAsset(outputPath, ImportAssetOptions.ForceUpdate);
					ConfigureTexture(outputPath);
					entry.SetRenderedIcon(AssetDatabase.LoadAssetAtPath<Texture2D>(outputPath));
					EditorUtility.SetDirty(catalog);
				}

				AssetDatabase.SaveAssets();
				Debug.Log($"[Item Icon Renderer] Rendered {catalog.Entries.Count} stable-ID icons at {OutputResolution}×{OutputResolution} with transparent backgrounds.");
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}

		public static Texture2D RenderModel(GameObject sourceModel)
		{
			if (sourceModel == null)
			{
				throw new ArgumentNullException(nameof(sourceModel));
			}

			var preview = new PreviewRenderUtility();
			Camera camera = null;
			RenderTexture renderTexture = null;
			RenderTexture outputTexture = null;
			RenderTexture previousActiveTexture = RenderTexture.active;

			try
			{
				GameObject modelInstance = preview.InstantiatePrefabInScene(sourceModel);
				if (modelInstance == null)
				{
					throw new InvalidOperationException($"Could not instantiate source model '{sourceModel.name}'.");
				}
				modelInstance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

				Bounds bounds = CalculateBounds(modelInstance);
				camera = preview.camera;
				camera.clearFlags = CameraClearFlags.SolidColor;
				camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
				camera.orthographic = true;
				camera.aspect = 1f;
				camera.allowHDR = false;
				camera.allowMSAA = false;
				camera.nearClipPlane = 0.01f;
				camera.transform.rotation = Quaternion.Euler(CameraElevation, CameraAzimuth, 0f);

				float distance = bounds.extents.magnitude * 4f + 10f;
				camera.transform.position = bounds.center - camera.transform.forward * distance;
				camera.orthographicSize = OrthographicSize(bounds, camera.transform);
				camera.farClipPlane = distance + bounds.extents.magnitude + 1f;

				preview.ambientColor = new Color(0.42f, 0.42f, 0.44f, 1f);
				Light[] lights = preview.lights;
				if (lights == null || lights.Length < 2)
				{
					throw new InvalidOperationException("The Editor preview utility did not provide its key and fill lights.");
				}
				ConfigureLight(lights[0], new Color(1f, 0.93f, 0.82f), 1.25f, Quaternion.Euler(48f, -32f, 0f));
				ConfigureLight(lights[1], new Color(0.72f, 0.82f, 1f), 0.55f, Quaternion.Euler(20f, 145f, 0f));

				renderTexture = new RenderTexture(RenderResolution, RenderResolution, 24, RenderTextureFormat.ARGB32,
					RenderTextureReadWrite.Default)
				{
					filterMode = FilterMode.Bilinear,
					antiAliasing = 1
				};
				renderTexture.Create();
				camera.targetTexture = renderTexture;
				camera.Render();

				outputTexture = RenderTexture.GetTemporary(OutputResolution, OutputResolution, 0,
					RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
				outputTexture.filterMode = FilterMode.Bilinear;
				Graphics.Blit(renderTexture, outputTexture);
				RenderTexture.active = outputTexture;
				var icon = new Texture2D(OutputResolution, OutputResolution, TextureFormat.RGBA32, false, false);
				icon.ReadPixels(new Rect(0f, 0f, OutputResolution, OutputResolution), 0, 0, false);
				icon.Apply(false, false);
				return icon;
			}
			finally
			{
				RenderTexture.active = previousActiveTexture;
				if (camera != null)
				{
					camera.targetTexture = null;
				}
				if (renderTexture != null)
				{
					renderTexture.Release();
					UnityEngine.Object.DestroyImmediate(renderTexture);
				}
				if (outputTexture != null)
				{
					RenderTexture.ReleaseTemporary(outputTexture);
				}
				preview.Cleanup();
			}
		}

		private static Bounds CalculateBounds(GameObject model)
		{
			Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
			if (renderers.Length == 0)
			{
				throw new InvalidOperationException($"Source model '{model.name}' has no renderers.");
			}

			Bounds bounds = renderers[0].bounds;
			for (int index = 1; index < renderers.Length; index++)
			{
				bounds.Encapsulate(renderers[index].bounds);
			}
			if (bounds.size.sqrMagnitude <= Mathf.Epsilon)
			{
				throw new InvalidOperationException($"Source model '{model.name}' has empty render bounds.");
			}

			return bounds;
		}

		private static float OrthographicSize(Bounds bounds, Transform cameraTransform)
		{
			Vector3 extents = bounds.extents;
			Vector3 right = cameraTransform.right;
			Vector3 up = cameraTransform.up;
			float halfWidth = Mathf.Abs(right.x) * extents.x + Mathf.Abs(right.y) * extents.y + Mathf.Abs(right.z) * extents.z;
			float halfHeight = Mathf.Abs(up.x) * extents.x + Mathf.Abs(up.y) * extents.y + Mathf.Abs(up.z) * extents.z;
			return Mathf.Max(halfWidth, halfHeight) / (1f - 2f * MarginRatio);
		}

		private static void ConfigureLight(Light light, Color color, float intensity, Quaternion rotation)
		{
			// PreviewRenderUtility keeps its lights disabled outside its own Render(); a direct camera.Render() needs them on.
			light.enabled = true;
			light.type = LightType.Directional;
			light.color = color;
			light.intensity = intensity;
			light.shadows = LightShadows.Soft;
			light.transform.rotation = rotation;
		}

		private static void ConfigureTexture(string path)
		{
			var importer = AssetImporter.GetAtPath(path) as TextureImporter;
			if (importer == null)
			{
				throw new InvalidOperationException($"Could not configure generated icon texture '{path}'.");
			}

			importer.textureType = TextureImporterType.Default;
			importer.alphaIsTransparency = true;
			importer.mipmapEnabled = false;
			importer.wrapMode = TextureWrapMode.Clamp;
			importer.filterMode = FilterMode.Bilinear;
			importer.textureCompression = TextureImporterCompression.Uncompressed;
			importer.npotScale = TextureImporterNPOTScale.None;
			importer.maxTextureSize = OutputResolution;
			importer.SaveAndReimport();
		}

		private static string IconPath(string stableId) => $"{OutputFolder}/{stableId}.png";

		private static void EnsureOutputFolder()
		{
			if (!AssetDatabase.IsValidFolder(OutputFolder))
			{
				AssetDatabase.CreateFolder("Assets/_Project/UI/Icons", "Items");
			}
		}
	}
}