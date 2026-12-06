using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	/// <summary>Project-owned rendering settings, materials, meshes, definitions and gameplay prefabs for the P0 valley.</summary>
	internal sealed class ValleyAssets
	{
		public const string Root = "Assets/_Project";
		public const string KayForest = "Assets/ThirdPartyAssets/KayKit_Forest_Nature_Pack_1.0_FREE/Assets/fbx(unity)/";
		public const string KayResources = "Assets/ThirdPartyAssets/KayKit_ResourceBits_1.0_FREE/Assets/fbx(unity)/";
		public const string KayHoliday = "Assets/ThirdPartyAssets/KayKit_Holiday_Bits_1.0_FREE/Assets/fbx(unity)/";

		private const string Materials = Root + "/Art/Materials/";
		private const string Meshes = Root + "/Art/Meshes/";
		private const string Prefabs = Root + "/Prefabs/Gameplay/";
		private const string Data = Root + "/Settings/Gameplay/";

		public UniversalRenderPipelineAsset Pipeline;
		public VolumeProfile Volume, VolumeNight, VolumeStorm;
		private const string FrostableShader = "LE/Frostable";
		public Material Ground, Forest, ResourcesMat, Holiday, Ember, Eye, Mote, Ice, Stone, Rune,
			Flame, Particle, Ghost, Telegraph, Seed, Spark;
		public Mesh EmberMesh, MoteMesh, HornMesh, FlameMesh, Sphere, Cylinder, Cube;
		public EmberTuning Tuning;
		public BuildableDefinition Campfire, Lantern;
		public GameObject CampfirePrefab, LanternPrefab;
		public FrostMote MotePrefab;
		public LootBag LootPrefab;
		public PanelSettings HudPanel;
		public VisualTreeAsset HudTree;

		public static ValleyAssets Build()
		{
			var assets = new ValleyAssets();
			assets.BuildRendering();
			assets.BuildMaterials();
			assets.BuildMeshes();
			assets.BuildData();
			assets.BuildPrefabs();
			assets.BuildUi();
			AssetDatabase.SaveAssets();
			return assets;
		}

		private void BuildRendering()
		{
			const string folder = Root + "/Settings/Rendering/";
			var renderer = GetOrCreate(folder + "LastEmber_Renderer.asset", ScriptableObject.CreateInstance<UniversalRendererData>);
			renderer.postProcessData ??= AssetDatabase.LoadAssetAtPath<PostProcessData>(
				"Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
			EditorUtility.SetDirty(renderer);

			Pipeline = GetOrCreate(folder + "LastEmber_URP.asset", () => UniversalRenderPipelineAsset.Create(renderer));
			Pipeline.mainLightShadowmapResolution = 2048;
			Pipeline.supportsHDR = true;
			Pipeline.msaaSampleCount = 4;
			EditorUtility.SetDirty(Pipeline);

			GraphicsSettings.defaultRenderPipeline = Pipeline;
			int current = QualitySettings.GetQualityLevel();
			for (int i = 0; i < QualitySettings.names.Length; i++)
			{
				QualitySettings.SetQualityLevel(i, false);
				QualitySettings.renderPipeline = Pipeline;
			}
			QualitySettings.SetQualityLevel(current, false);

			// Day "blue hour" base profile (VISUAL_DIRECTION §3, §13). Night and storm blend on top by weight.
			Volume = GetOrCreate(folder + "Valley_Volume.asset", ScriptableObject.CreateInstance<VolumeProfile>);
			Bloom bloom = Override<Bloom>(Volume);
			bloom.threshold.Override(0.95f);
			bloom.intensity.Override(0.9f);
			bloom.scatter.Override(0.68f);
			bloom.tint.Override(new Color(1f, 0.86f, 0.72f));
			Override<Tonemapping>(Volume).mode.Override(TonemappingMode.Neutral);
			ShadowsVolumeOverride shadows = Override<ShadowsVolumeOverride>(Volume);
			shadows.maxShadowDistance.Override(70f);
			shadows.cascadeCount.Override(2);
			ColorAdjustments color = Override<ColorAdjustments>(Volume);
			color.postExposure.Override(-0.1f);
			color.saturation.Override(-18f);
			color.contrast.Override(14f);
			Override<WhiteBalance>(Volume).temperature.Override(-6f);
			SplitToning split = Override<SplitToning>(Volume);
			split.shadows.Override(new Color(0.4f, 0.45f, 0.56f));
			split.highlights.Override(new Color(0.62f, 0.56f, 0.5f));
			split.balance.Override(-25f);
			Vignette vignette = Override<Vignette>(Volume);
			vignette.color.Override(new Color(0.06f, 0.09f, 0.17f));
			vignette.intensity.Override(0.3f);
			vignette.smoothness.Override(0.5f);
			FilmGrain grain = Override<FilmGrain>(Volume);
			grain.type.Override(FilmGrainLookup.Thin1);
			grain.intensity.Override(0.12f);
			EditorUtility.SetDirty(Volume);

			// Night: deep indigo, the world dims and fires become islands.
			VolumeNight = GetOrCreate(folder + "Valley_Volume_Night.asset", ScriptableObject.CreateInstance<VolumeProfile>);
			ColorAdjustments night = Override<ColorAdjustments>(VolumeNight);
			night.postExposure.Override(-0.35f);
			night.saturation.Override(-22f);
			night.colorFilter.Override(new Color(0.78f, 0.84f, 1f));
			Bloom nightBloom = Override<Bloom>(VolumeNight);
			nightBloom.threshold.Override(0.85f);
			nightBloom.intensity.Override(1.3f);
			Override<Vignette>(VolumeNight).intensity.Override(0.42f);
			EditorUtility.SetDirty(VolumeNight);

			// Storm: white-out haze; contrast drops so only the fires read.
			VolumeStorm = GetOrCreate(folder + "Valley_Volume_Storm.asset", ScriptableObject.CreateInstance<VolumeProfile>);
			ColorAdjustments storm = Override<ColorAdjustments>(VolumeStorm);
			storm.saturation.Override(-35f);
			storm.contrast.Override(-18f);
			storm.postExposure.Override(0.15f);
			Bloom stormBloom = Override<Bloom>(VolumeStorm);
			stormBloom.intensity.Override(1.4f);
			stormBloom.scatter.Override(0.82f);
			EditorUtility.SetDirty(VolumeStorm);
		}

		private static T Override<T>(VolumeProfile profile) where T : VolumeComponent
		{
			if (!profile.TryGet(out T component))
			{
				component = profile.Add<T>(true);
				AssetDatabase.AddObjectToAsset(component, profile);
			}
			component.active = true;
			return component;
		}

		/// <summary>Round, soft-edged particle sprite so snow and sparks are not square quads.</summary>
		private static Texture2D SoftDot(string targetPath)
		{
			const int size = 64;
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
			var pixels = new Color[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size * 0.5f, size * 0.5f)) / (size * 0.5f);
					pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.35f, 1f, d)));
				}
			}
			texture.SetPixels(pixels);
			EnsureFolder(System.IO.Path.GetDirectoryName(targetPath)!.Replace('\\', '/'));
			System.IO.File.WriteAllBytes(targetPath, texture.EncodeToPNG());
			Object.DestroyImmediate(texture);
			AssetDatabase.ImportAsset(targetPath);
			var importer = (TextureImporter)AssetImporter.GetAtPath(targetPath);
			importer.alphaIsTransparency = true;
			importer.mipmapEnabled = false;
			importer.SaveAndReimport();
			return AssetDatabase.LoadAssetAtPath<Texture2D>(targetPath);
		}

		private void BuildMaterials()
		{
			var forestTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(KayForest + "forest_texture.png");
			var resourceTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(KayResources + "resource_bits_texture.png");
			var holidayTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(KayHoliday + "holiday_bits_texture.png");


			Ground = Material(Materials + "M_SnowGround.mat", "LastEmber/SnowGround");
			Ground.SetColor("_SnowColor", new Color(0.79f, 0.84f, 0.89f));
			Ground.SetColor("_SnowShade", new Color(0.44f, 0.53f, 0.65f));
			Ground.SetColor("_GrassColor", new Color(0.45f, 0.62f, 0.33f));
			Ground.SetColor("_SoilColor", new Color(0.36f, 0.29f, 0.22f));
			Ground.SetColor("_FrostColor", new Color(0.66f, 0.85f, 0.98f));
			EditorUtility.SetDirty(Ground);
			Forest = Lit(Materials + "M_KayKitForest.mat", Color.white, forestTexture, shaderName: FrostableShader);
			ResourcesMat = Lit(Materials + "M_KayKitResources.mat", Color.white, resourceTexture, shaderName: FrostableShader);
			Holiday = Lit(Materials + "M_KayKitHoliday.mat", Color.white, holidayTexture, shaderName: FrostableShader);
			Ember = Lit(Materials + "M_Ember.mat", new Color(1f, 0.78f, 0.45f), null, 0.4f, new Color(1f, 0.55f, 0.15f) * 2f);
			Eye = Lit(Materials + "M_EmberEye.mat", new Color(0.12f, 0.08f, 0.1f), null, 0.8f);
			Mote = Lit(Materials + "M_FrostMote.mat", new Color(0.82f, 0.92f, 1f), null, 0.6f, new Color(0.2f, 0.55f, 0.9f));
			Ice = Lit(Materials + "M_Ice.mat", new Color(0.75f, 0.9f, 1f), null, 0.85f, new Color(0.08f, 0.2f, 0.32f));
			Stone = Lit(Materials + "M_Stone.mat", new Color(0.55f, 0.56f, 0.6f), null, 0.05f, shaderName: FrostableShader);
			Rune = Lit(Materials + "M_RuneStone.mat", new Color(0.42f, 0.42f, 0.48f), null, 0.1f, new Color(0.1f, 0.18f, 0.3f), FrostableShader);
			Flame = Lit(Materials + "M_Flame.mat", new Color(1f, 0.6f, 0.2f), null, 0f, new Color(1f, 0.45f, 0.08f) * 10f);
			Seed = Lit(Materials + "M_EmberSeed.mat", new Color(1f, 0.85f, 0.4f), null, 0.7f, new Color(1f, 0.7f, 0.2f) * 3f);
			Spark = Lit(Materials + "M_StarterSpark.mat", new Color(1f, 0.7f, 0.35f), null, 0.5f, new Color(1f, 0.5f, 0.12f) * 3f);
			Particle = Transparent(Materials + "M_Particle.mat", ParticleShader, Color.white);
			Particle.SetTexture("_BaseMap", SoftDot(Root + "/Art/Textures/T_SoftDot.png"));
			Ghost = Transparent(Materials + "M_BuildGhost.mat", UnlitShader, new Color(0.4f, 1f, 0.5f, 0.45f));
			Telegraph = Transparent(Materials + "M_Telegraph.mat", UnlitShader, new Color(0.55f, 0.85f, 1f, 0.45f));
		}

		private void BuildMeshes()
		{
			EmberMesh = BuildEmberMesh();
			MoteMesh = Lathe(Meshes + "FrostMote_Body.asset", new[]
			{
				new Vector2(0f, 0f), new Vector2(.34f, .03f), new Vector2(.5f, .2f), new Vector2(.53f, .42f),
				new Vector2(.44f, .66f), new Vector2(.26f, .86f), new Vector2(0f, 1f)
			}, 18, 0.85f);
			HornMesh = Lathe(Meshes + "FrostMote_Horn.asset", new[]
			{
				new Vector2(0f, 0f), new Vector2(.12f, 0f), new Vector2(.08f, .5f), new Vector2(0f, 1f)
			}, 8, 0.35f);
			FlameMesh = Lathe(Meshes + "Flame.asset", new[]
			{
				new Vector2(0f, 0f), new Vector2(.4f, .15f), new Vector2(.45f, .35f), new Vector2(.3f, .6f),
				new Vector2(.12f, .85f), new Vector2(0f, 1f)
			}, 12, 0.7f);
			Sphere = PrimitiveMesh(PrimitiveType.Sphere);
			Cylinder = PrimitiveMesh(PrimitiveType.Cylinder);
			Cube = PrimitiveMesh(PrimitiveType.Cube);
		}

		private static Mesh BuildEmberMesh()
		{
			Mesh mesh = Lathe(Meshes + "Ember_Body.asset", new[]
			{
				new Vector2(0f, 0f), new Vector2(.27f, .04f), new Vector2(.34f, .18f), new Vector2(.35f, .32f),
				new Vector2(.29f, .49f), new Vector2(.20f, .70f), new Vector2(.12f, .85f), new Vector2(0f, 1f)
			}, 24, 1.0f);
			Vector3[] vertices = mesh.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				float lean = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, vertices[i].y));
				vertices[i].x += lean * 0.23f;
				vertices[i].z -= lean * 0.12f;
			}
			mesh.vertices = vertices;
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			return mesh;
		}

		private void BuildData()
		{
			Tuning = GetOrCreate(Data + "EmberTuning_P0.asset", ScriptableObject.CreateInstance<EmberTuning>);
			Campfire = GetOrCreate(Data + "Buildable_Campfire.asset", ScriptableObject.CreateInstance<BuildableDefinition>);
			Campfire.Id = "campfire";
			Campfire.DisplayName = "Campfire";
			Campfire.Cost = new[] { new ItemStack(ItemIds.Wood, 3), new ItemStack(ItemIds.Stone, 2) };
			Campfire.Footprint = new Vector2Int(2, 2);
			Lantern = GetOrCreate(Data + "Buildable_Lantern.asset", ScriptableObject.CreateInstance<BuildableDefinition>);
			Lantern.Id = "lantern";
			Lantern.DisplayName = "Lantern";
			Lantern.Cost = new[] { new ItemStack(ItemIds.Wood, 2), new ItemStack(ItemIds.Stone, 1), new ItemStack(ItemIds.Resin, 1) };
			Lantern.Footprint = new Vector2Int(1, 1);
		}

		private void BuildPrefabs()
		{
			EnsureFolder(Prefabs.TrimEnd('/'));
			CampfirePrefab = SavePrefab(BuildCampfire(), Prefabs + "Campfire.prefab");
			LanternPrefab = SavePrefab(BuildLantern(), Prefabs + "Lantern.prefab");
			LootPrefab = SavePrefab(BuildLootBag(), Prefabs + "LootBag.prefab").GetComponent<LootBag>();
			MotePrefab = SavePrefab(BuildMote(), Prefabs + "FrostMote.prefab").GetComponent<FrostMote>();
			Campfire.Prefab = CampfirePrefab;
			Lantern.Prefab = LanternPrefab;
			EditorUtility.SetDirty(Campfire);
			EditorUtility.SetDirty(Lantern);
		}

		private void BuildUi()
		{
			const string folder = Root + "/UI/Hud/";
			HudTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(folder + "GameHud.uxml");
			var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/Themes/LastEmberRuntimeTheme.tss");
			HudPanel = GetOrCreate(folder + "HudPanelSettings.asset", ScriptableObject.CreateInstance<PanelSettings>);
			HudPanel.themeStyleSheet = theme;
			HudPanel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
			HudPanel.referenceResolution = new Vector2Int(1920, 1080);
			HudPanel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
			HudPanel.match = 1f;
			EditorUtility.SetDirty(HudPanel);
		}

		private static GameObject SavePrefab(GameObject root, string path)
		{
			GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
			Object.DestroyImmediate(root);
			return prefab;
		}

		public GameObject FlameRig(Transform parent, float scale, float lightRange, float intensity)
		{
			GameObject flame = Child(parent, "Flame", new Vector3(0f, 0.15f * scale, 0f));
			MeshObject(flame.transform, "Core", FlameMesh, Flame, Vector3.zero, Vector3.one * scale, false);
			ParticleSystem sparks = Particles(flame.transform, "Sparks", new Color(1f, 0.6f, 0.2f), 18f, 0.9f, 0.08f * scale, 0.6f);
			ParticleSystem.ShapeModule shape = sparks.shape;
			shape.shapeType = ParticleSystemShapeType.Cone;
			shape.angle = 12f;
			shape.radius = 0.15f * scale;
			var lightGo = Child(flame.transform, "Light", new Vector3(0f, 0.6f * scale, 0f));
			var light = lightGo.AddComponent<Light>();
			light.type = LightType.Point;
			light.color = new Color(1f, 0.5f, 0.18f);
			light.range = lightRange;
			light.intensity = intensity;
			light.shadows = LightShadows.None;
			return flame;
		}

		public ParticleSystem Particles(Transform parent, string name, Color color, float rate, float lifetime, float size, float speed)
		{
			GameObject go = Child(parent, name);
			go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
			var system = go.AddComponent<ParticleSystem>();
			system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			ParticleSystem.MainModule main = system.main;
			main.startLifetime = lifetime;
			main.startSpeed = speed;
			main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
			main.startColor = color;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = 200;
			ParticleSystem.EmissionModule emission = system.emission;
			emission.rateOverTime = rate;
			ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
			fade.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
				new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
			fade.color = gradient;
			var renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = Particle;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			return system;
		}

		private GameObject BuildCampfire()
		{
			var root = new GameObject("Campfire");
			var collider = root.AddComponent<BoxCollider>();
			collider.center = new Vector3(0f, 0.25f, 0f);
			collider.size = new Vector3(1.5f, 0.5f, 1.5f);
			GameObject visual = Child(root.transform, "Visual");
			string[] rocks = { "Rock_1_A_Color1", "Rock_1_B_Color1", "Rock_1_C_Color1", "Rock_1_D_Color1" };
			for (int i = 0; i < 8; i++)
			{
				float angle = i * Mathf.PI * 2f / 8f;
				Model(KayForest + rocks[i % rocks.Length] + ".fbx", visual.transform, Stone, 0.22f,
					new Vector3(Mathf.Cos(angle) * 0.62f, 0f, Mathf.Sin(angle) * 0.62f), i * 47f);
			}
			for (int i = 0; i < 3; i++)
			{
				GameObject log = Model(KayResources + "Wood_Log_A.fbx", visual.transform, ResourcesMat, 0.2f, new Vector3(0f, 0.1f, 0f), i * 60f);
				log.transform.localRotation = Quaternion.Euler(0f, i * 60f, 20f);
			}
			GameObject flame = FlameRig(root.transform, 1f, 10f, 12f);
			var emitter = root.AddComponent<HeatEmitter>();
			Set(emitter, "_kind", HeatEmitterKind.Campfire);
			Set(emitter, "_flame", flame);
			Set(emitter, "_light", flame.GetComponentInChildren<Light>());
			Set(emitter, "_lightIntensity", 12f);
			return root;
		}

		private GameObject BuildLantern()
		{
			var root = new GameObject("Lantern");
			var collider = root.AddComponent<CapsuleCollider>();
			collider.center = new Vector3(0f, 0.7f, 0f);
			collider.height = 1.4f;
			collider.radius = 0.3f;
			GameObject visual = Child(root.transform, "Visual");
			MeshObject(visual.transform, "Post", Cylinder, Stone, new Vector3(0f, 0.45f, 0f), new Vector3(0.18f, 0.45f, 0.18f));
			Model(KayHoliday + "lantern.fbx", visual.transform, Holiday, 0.55f, new Vector3(0f, 0.9f, 0f), 0f);
			GameObject flame = FlameRig(root.transform, 0.35f, 5.5f, 3.5f);
			flame.transform.localPosition = new Vector3(0f, 1.05f, 0f);
			var emitter = root.AddComponent<HeatEmitter>();
			Set(emitter, "_kind", HeatEmitterKind.Lantern);
			Set(emitter, "_flame", flame);
			Set(emitter, "_light", flame.GetComponentInChildren<Light>());
			Set(emitter, "_lightIntensity", 3.5f);
			return root;
		}

		private GameObject BuildLootBag()
		{
			var root = new GameObject("LootBag");
			GameObject visual = Child(root.transform, "Visual");
			Model(KayResources + "Textiles_A.fbx", visual.transform, ResourcesMat, 0.35f, Vector3.zero, 0f);
			var trigger = root.AddComponent<SphereCollider>();
			trigger.isTrigger = true;
			trigger.radius = 0.45f;
			trigger.center = new Vector3(0f, 0.25f, 0f);
			root.AddComponent<LootBag>();
			return root;
		}

		private GameObject BuildMote()
		{
			var root = new GameObject("FrostMote");
			var body = root.AddComponent<Rigidbody>();
			body.mass = 1f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
			body.collisionDetectionMode = CollisionDetectionMode.Continuous;
			var capsule = root.AddComponent<CapsuleCollider>();
			capsule.center = new Vector3(0f, 0.42f, 0f);
			capsule.height = 0.85f;
			capsule.radius = 0.4f;
			GameObject visual = Child(root.transform, "Visual");
			GameObject bodyMesh = MeshObject(visual.transform, "Body", MoteMesh, Mote, Vector3.zero, Vector3.one);
			for (int side = -1; side <= 1; side += 2)
			{
				GameObject horn = MeshObject(visual.transform, side < 0 ? "HornL" : "HornR", HornMesh, Ice,
					new Vector3(side * 0.2f, 0.68f, 0.02f), Vector3.one);
				horn.transform.localRotation = Quaternion.Euler(-10f, 0f, side * -28f);
				MeshObject(visual.transform, side < 0 ? "EyeL" : "EyeR", Sphere, Eye,
					new Vector3(side * 0.13f, 0.48f, 0.38f), new Vector3(0.09f, 0.13f, 0.06f), false);
			}
			GameObject ring = MeshObject(root.transform, "Telegraph", Cylinder, Telegraph, new Vector3(0f, 0.03f, 0f),
				new Vector3(1f, 0.01f, 1f), false);
			var mote = root.AddComponent<FrostMote>();
			Set(mote, "_visual", visual.transform);
			Set(mote, "_body", bodyMesh.GetComponent<Renderer>());
			Set(mote, "_telegraphRing", ring.transform);
			return root;
		}
	}
}
