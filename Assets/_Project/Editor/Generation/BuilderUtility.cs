using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace LastEmber.Editor.Generation
{
	/// <summary>Create-or-update helpers that keep GUIDs of generated assets stable across rebuilds.</summary>
	internal static class BuilderUtility
	{
		public const string LitShader = "Universal Render Pipeline/Lit";
		public const string UnlitShader = "Universal Render Pipeline/Unlit";
		public const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";

		public static void EnsureFolder(string path)
		{
			if (AssetDatabase.IsValidFolder(path))
			{
				return;
			}
			string parent = Path.GetDirectoryName(path)!.Replace('\\', '/');
			EnsureFolder(parent);
			AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
		}

		public static T GetOrCreate<T>(string path, Func<T> create) where T : Object
		{
			var existing = AssetDatabase.LoadAssetAtPath<T>(path);
			if (existing != null)
			{
				return existing;
			}
			EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
			T created = create();
			AssetDatabase.CreateAsset(created, path);
			return created;
		}

		/// <summary>
		/// Saves a built hierarchy as a prefab (same path keeps its GUID) and turns the scene object into its instance.
		/// References to objects outside the hierarchy stay on the scene instance as overrides.
		/// </summary>
		public static GameObject SaveAndConnect(GameObject instance, string path)
		{
			EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
			return PrefabUtility.SaveAsPrefabAssetAndConnect(instance, path, InteractionMode.AutomatedAction)
				?? throw new InvalidOperationException($"Could not save prefab {path}.");
		}

		public static Material Material(string path, string shaderName)
		{
			Shader shader = Shader.Find(shaderName) ?? throw new InvalidOperationException($"Shader '{shaderName}' not found.");
			Material material = GetOrCreate(path, () => new Material(shader));
			if (material.shader != shader)
			{
				material.shader = shader;
			}
			return material;
		}

		public static Material Lit(string path, Color color, Texture texture = null, float smoothness = 0.1f, Color? emission = null,
			string shaderName = LitShader)
		{
			Material material = Material(path, shaderName);
			material.SetColor("_BaseColor", color);
			material.SetTexture("_BaseMap", texture);
			material.SetFloat("_Smoothness", smoothness);
			material.SetFloat("_Metallic", 0f);
			if (emission.HasValue)
			{
				material.EnableKeyword("_EMISSION");
				material.SetColor("_EmissionColor", emission.Value);
				material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
			}
			else
			{
				material.DisableKeyword("_EMISSION");
				material.SetColor("_EmissionColor", Color.black);
			}
			EditorUtility.SetDirty(material);
			return material;
		}

		public static Material Transparent(string path, string shaderName, Color color, bool additive = false)
		{
			Material material = Material(path, shaderName);
			material.SetColor("_BaseColor", color);
			material.SetFloat("_Surface", 1f);
			material.SetFloat("_Blend", additive ? 2f : 0f);
			material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
			material.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
			material.SetFloat("_ZWrite", 0f);
			material.SetOverrideTag("RenderType", "Transparent");
			material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			material.renderQueue = (int)RenderQueue.Transparent;
			EditorUtility.SetDirty(material);
			return material;
		}

		/// <summary>Lathe a normalized (radius, height) profile into a closed, smooth mesh asset.</summary>
		public static Mesh Lathe(string path, Vector2[] profile, int segments, float height, float radiusScale = 1f)
		{
			Mesh mesh = GetOrCreate(path, () => new Mesh());
			mesh.Clear();
			var vertices = new List<Vector3>();
			var triangles = new List<int>();
			for (int ring = 0; ring < profile.Length; ring++)
			{
				for (int s = 0; s < segments; s++)
				{
					float angle = s * Mathf.PI * 2f / segments;
					Vector2 p = profile[ring];
					vertices.Add(new Vector3(Mathf.Cos(angle) * p.x * height * radiusScale, p.y * height, Mathf.Sin(angle) * p.x * height * radiusScale));
				}
			}
			for (int ring = 0; ring < profile.Length - 1; ring++)
			{
				for (int s = 0; s < segments; s++)
				{
					int a = ring * segments + s;
					int b = ring * segments + (s + 1) % segments;
					int c = a + segments;
					int d = b + segments;
					triangles.AddRange(new[] { a, c, b, b, c, d });
				}
			}
			mesh.SetVertices(vertices);
			mesh.SetTriangles(triangles, 0);
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			EditorUtility.SetDirty(mesh);
			return mesh;
		}

		public static GameObject Child(Transform parent, string name, Vector3 localPosition = default)
		{
			var go = new GameObject(name);
			go.transform.SetParent(parent, false);
			go.transform.localPosition = localPosition;
			return go;
		}

		public static GameObject MeshObject(Transform parent, string name, Mesh mesh, Material material, Vector3 localPosition, Vector3 scale, bool shadows = true)
		{
			GameObject go = Child(parent, name, localPosition);
			go.transform.localScale = scale;
			go.AddComponent<MeshFilter>().sharedMesh = mesh;
			var renderer = go.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = material;
			renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
			return go;
		}

		public static Mesh PrimitiveMesh(PrimitiveType type)
		{
			GameObject temp = GameObject.CreatePrimitive(type);
			Mesh mesh = temp.GetComponent<MeshFilter>().sharedMesh;
			Object.DestroyImmediate(temp);
			return mesh;
		}

		/// <summary>Instantiate an external model (keeps the model link), apply a project material, fit its height.</summary>
		public static GameObject Model(string assetPath, Transform parent, Material material, float targetHeight, Vector3 position, float yaw)
		{
			var source = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath)
				?? throw new FileNotFoundException($"Model not found: {assetPath}");
			var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
			instance.transform.SetParent(parent, false);
			foreach (Collider collider in instance.GetComponentsInChildren<Collider>())
			{
				Object.DestroyImmediate(collider);
			}
			Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in renderers)
			{
				var materials = new Material[renderer.sharedMaterials.Length];
				for (int i = 0; i < materials.Length; i++)
				{
					materials[i] = material;
				}
				renderer.sharedMaterials = materials;
			}
			instance.transform.localRotation = Quaternion.identity;
			instance.transform.localPosition = Vector3.zero;
			instance.transform.localScale = Vector3.one;
			Bounds bounds = WorldBounds(renderers);
			float height = Mathf.Max(0.001f, bounds.size.y);
			instance.transform.localScale = Vector3.one * (targetHeight / height * parentScaleCompensation(parent));
			instance.transform.localPosition = position;
			instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
			return instance;

			static float parentScaleCompensation(Transform p) => p == null ? 1f : 1f / Mathf.Max(0.0001f, p.lossyScale.y);
		}

		public static Bounds WorldBounds(Renderer[] renderers)
		{
			if (renderers.Length == 0)
			{
				return new Bounds(Vector3.zero, Vector3.one);
			}
			Bounds bounds = renderers[0].bounds;
			foreach (Renderer renderer in renderers)
			{
				bounds.Encapsulate(renderer.bounds);
			}
			return bounds;
		}

		/// <summary>Assign a serialized field by name (private [SerializeField] included).</summary>
		public static void Set(Object target, string field, object value)
		{
			var serialized = new SerializedObject(target);
			SerializedProperty property = serialized.FindProperty(field)
				?? throw new ArgumentException($"{target.GetType().Name} has no serialized field '{field}'.");
			Assign(property, value);
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		private static void Assign(SerializedProperty property, object value)
		{
			switch (value)
			{
				case null:
					property.objectReferenceValue = null;
					break;
				case Object reference:
					property.objectReferenceValue = reference;
					break;
				case float f:
					property.floatValue = f;
					break;
				case int i when property.propertyType == SerializedPropertyType.Enum:
					property.enumValueIndex = i;
					break;
				case int i:
					property.intValue = i;
					break;
				case bool b:
					property.boolValue = b;
					break;
				case string s:
					property.stringValue = s;
					break;
				case Enum e:
					property.enumValueIndex = Convert.ToInt32(e);
					break;
				case Vector2 v2:
					property.vector2Value = v2;
					break;
				case Vector3 v3:
					property.vector3Value = v3;
					break;
				case Vector2Int v2i:
					property.vector2IntValue = v2i;
					break;
				case Rect rect:
					property.rectValue = rect;
					break;
				case Color color:
					property.colorValue = color;
					break;
				case Gradient gradient:
					property.gradientValue = gradient;
					break;
				case AnimationCurve curve:
					property.animationCurveValue = curve;
					break;
				case System.Collections.IList list:
					property.arraySize = list.Count;
					for (int i = 0; i < list.Count; i++)
					{
						Assign(property.GetArrayElementAtIndex(i), list[i]);
					}
					break;
				default:
					throw new ArgumentException($"Unsupported value type {value.GetType().Name} for '{property.propertyPath}'.");
			}
		}
	}
}
