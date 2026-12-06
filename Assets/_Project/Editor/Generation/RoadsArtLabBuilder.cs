using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastEmber.ArtLab;
using LastEmber.Gameplay;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// The Forgotten Roads R01 visual proof: a separate ArtLab scene (forest road, cabin, campfire, bridge, ruins),
	/// the human wanderer (KayKit Adventurers + Character Animations), the existing ember spirit, three lighting
	/// presets and an on-the-spot transformation probe. Idempotent: assets keep their GUIDs; the lab scene is
	/// regenerated. Never touches Valley_P0 or MainMenu.
	/// </summary>
	public static partial class RoadsArtLabBuilder
	{
		public const string ScenePath = "Assets/_Project/Scenes/Labs/R01_ForgottenRoads_ArtLab.unity";
		public const int Seed = 5011;
		public const float CameraDistance = 40f;

		private const string Materials = "Assets/_Project/Art/Materials/Roads/";
		private const string Animations = "Assets/_Project/Art/Animations/Human/";
		private const string Meshes = "Assets/_Project/Art/Meshes/Roads/";
		private const string Prefabs = "Assets/_Project/Prefabs/Characters/";
		private const string Rendering = "Assets/_Project/Settings/Rendering/";

		private const string Third = "Assets/ThirdPartyAssets/";
		private const string Adventurers = Third + "KayKit_Adventurers_2.0_FREE/Characters/fbx/";
		private const string Clips = Third + "KayKit_Character_Animations_1.1/Animations/fbx/Rig_Medium/";
		private const string Forest = Third + "KayKit_Forest_Nature_Pack_1.0_FREE/Assets/fbx(unity)/";
		private const string Hex = Third + "KayKit_Medieval_Hexagon_Pack_1.0_FREE/Assets/fbx(unity)/";
		private const string Dungeon = Third + "KayKit_Dungeon_Pack_1.1_FREE/Assets/fbx(unity)/";
		private const string ResourceBits = Third + "KayKit_ResourceBits_1.0_FREE/Assets/fbx(unity)/";
		private const string Holiday = Third + "KayKit_Holiday_Bits_1.0_FREE/Assets/fbx(unity)/";
		private const string Builder = Third + "KayKit Medieval Builder Pack 1.0/Models/objects/fbx/";

		// Layout in metres (XZ). The road runs SW→NE, the stream crosses it under the bridge.
		private static readonly Vector2[] RoadPoints =
		{
			new(-30f, -11f), new(-18f, -6f), new(-8f, -1.8f), new(0f, 0.4f), new(6.5f, 1.4f), new(12f, 2.6f),
			new(19f, 5f), new(30f, 9.5f)
		};
		private static readonly Vector2[] StreamPoints =
		{
			new(15f, -32f), new(13f, -16f), new(10.8f, -4f), new(10.2f, 2.2f), new(9f, 10f), new(6.5f, 20f), new(5f, 32f)
		};
		private static readonly Vector3 HousePosition = new(-7.2f, 0f, 5f);
		private static readonly Vector3 CampfirePosition = new(-2.4f, 0f, 2.9f);
		private static readonly Vector3 BridgePosition = new(10.3f, 0f, 2.3f);
		private static readonly Vector3 RuinsPosition = new(18f, 0f, -3.2f);
		private static readonly Vector3 PlayerPosition = new(0.5f, 0f, 1.2f);
		private static readonly Vector3 SpiritPosition = new(2.3f, 0f, 0.5f);
		private static readonly Vector3 GhostPosition = new(15.4f, 0f, 4.1f);
		private static readonly Vector3 TracePosition = new(15.6f, 0f, 0.2f);

		public static readonly Dictionary<string, (Vector3 focus, float size)> Views = new()
		{
			["wide"] = (new Vector3(3f, 0f, 1.5f), 11.5f),
			["home"] = (new Vector3(-4.6f, 0.8f, 3.4f), 5.6f),
			["pair"] = (new Vector3(1.4f, 0.75f, 0.85f), 2.2f),
			["bridge"] = (new Vector3(13.5f, 0.5f, 1.5f), 6.5f)
		};

		private sealed class Kit
		{
			public Material Grass, Road, Shoulder, Water, Bank, Forest, Hex, Dungeon, Resources, Holiday, Rogue, Ghost,
				SpiritBody, SpiritCore, Trail, Wisp, Ember, Eye, Flame, Particle;
			public Mesh EmberMesh, FlameMesh, Sphere;
			public AnimatorController Controller;
			public AnimationClip Idle, Walk, Run, Attack;
			public VolumeProfile Day, Night;
			public GameObject Human, Spirit;
		}

		[MenuItem("Last Ember/Forgotten Roads/Build R01 ArtLab")]
		public static void Build()
		{
			Scene current = SceneManager.GetActiveScene();
			if (current.isDirty && current.path != ScenePath)
			{
				Debug.LogError($"[Roads] '{current.path}' has unsaved changes; save it before building the ArtLab.");
				return;
			}
			// New scene first: temporary prefab roots must never land in a game scene.
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
			Kit kit = BuildAssets();
			var random = new System.Random(Seed);

			Camera camera = BuildCamera();
			Light sun = BuildSun();
			Volume night = BuildVolumes(kit);
			Transform world = new GameObject("World").transform;
			BuildGround(kit, world);
			var warm = new List<Light>();
			BuildHouse(kit, world, warm);
			warm.Add(BuildCampfire(kit, world));
			BuildBridgeAndRuins(kit, world);
			GameObject trace = BuildTrace(kit, world);
			BuildForest(kit, world, random);

			Transform characters = new GameObject("Characters").transform;
			FormVisualProbe probe = BuildPlayerProbe(kit, characters, warm);
			GameObject spirit = (GameObject)PrefabUtility.InstantiatePrefab(kit.Spirit, characters);
			spirit.name = "SpiritReference";
			spirit.transform.SetPositionAndRotation(SpiritPosition, Quaternion.Euler(0f, 210f, 0f));
			var spiritWander = spirit.AddComponent<ArtLabWander>();
			Set(spiritWander, "_to", new Vector3(-1.6f, 0f, -0.9f));
			Set(spiritWander, "_speed", 1.8f);
			Set(spiritWander, "_ember", spirit.GetComponentInChildren<EmberVisual>());
			GameObject ghost = BuildGhost(kit, characters);

			var lightingGo = new GameObject("ArtLabLighting");
			var lighting = lightingGo.AddComponent<ArtLabLighting>();
			Set(lighting, "_sun", sun);
			Set(lighting, "_camera", camera);
			Set(lighting, "_nightVolume", night);
			Set(lighting, "_warmLights", warm.Cast<Object>().ToList());
			SetFloats(lighting, "_warmBaseIntensity", warm.Select(l => l.intensity).ToArray());
			Set(lighting, "_nightOnly", new List<Object> { ghost, trace });
			SetPresets(lighting);
			Set(lighting, "_active", 0);
			lighting.Apply(0);
			Frame(camera, "wide");
			probe.Snap(false);

			EnsureFolder(Path.GetDirectoryName(ScenePath)!.Replace('\\', '/'));
			EditorSceneManager.SaveScene(scene, ScenePath);
			AssetDatabase.SaveAssets();
			Debug.Log($"[Roads] Built {ScenePath} (seed {Seed}).");
		}

		// ---------- assets ----------

		private static Kit BuildAssets()
		{
			var kit = new Kit();
			Texture2D Tex(string path) => AssetDatabase.LoadAssetAtPath<Texture2D>(path)
				?? throw new FileNotFoundException($"Texture not found: {path}");

			kit.Grass = Lit(Materials + "M_Roads_Grass.mat", new Color(0.42f, 0.6f, 0.29f), null, 0.05f);
			kit.Road = Lit(Materials + "M_Roads_Road.mat", new Color(0.66f, 0.53f, 0.36f), null, 0.05f);
			kit.Shoulder = Lit(Materials + "M_Roads_Shoulder.mat", new Color(0.5f, 0.52f, 0.3f), null, 0.05f);
			kit.Water = Lit(Materials + "M_Roads_Water.mat", new Color(0.22f, 0.5f, 0.66f), null, 0.85f);
			kit.Bank = Lit(Materials + "M_Roads_Bank.mat", new Color(0.42f, 0.36f, 0.26f), null, 0.1f);
			// Variants keep the source atlases; only the shader (URP Lit, no frost) is project-owned.
			kit.Forest = Lit(Materials + "M_Roads_KayKitForest.mat", Color.white, Tex(Forest + "forest_texture.png"));
			kit.Hex = Lit(Materials + "M_Roads_KayKitHexagon.mat", Color.white, Tex(Hex + "buildings/neutral/hexagons_medieval.png"));
			kit.Dungeon = Lit(Materials + "M_Roads_KayKitDungeon.mat", Color.white, Tex(Dungeon + "dungeon_texture.png"));
			kit.Resources = Lit(Materials + "M_Roads_KayKitResources.mat", Color.white, Tex(ResourceBits + "resource_bits_texture.png"));
			kit.Holiday = Lit(Materials + "M_Roads_KayKitHoliday.mat", Color.white, Tex(Holiday + "holiday_bits_texture.png"));
			kit.Rogue = Lit(Materials + "M_Human_Rogue.mat", Color.white, Tex(Adventurers + "rogue_texture.png"), 0.15f);

			kit.Ghost = Transparent(Materials + "M_Roads_Ghost.mat", LitShader, new Color(0.6f, 0.9f, 1f, 0.55f));
			kit.Ghost.SetTexture("_BaseMap", Tex(Adventurers + "ranger_texture.png"));
			Emissive(kit.Ghost, new Color(0.3f, 0.75f, 1f) * 2.6f);
			kit.SpiritBody = Transparent(Materials + "M_Spirit_Body.mat", LitShader, new Color(1f, 0.66f, 0.32f, 0.6f));
			kit.SpiritBody.SetFloat("_Smoothness", 0.7f);
			Emissive(kit.SpiritBody, new Color(1f, 0.5f, 0.15f) * 1.1f);
			kit.SpiritCore = Lit(Materials + "M_Spirit_Core.mat", new Color(1f, 0.9f, 0.7f), null, 0.5f, new Color(1f, 0.72f, 0.35f) * 6f);
			var softDot = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Textures/T_SoftDot.png");
			kit.Trail = Transparent(Materials + "M_Spirit_Trail.mat", ParticleShader, new Color(1f, 0.6f, 0.25f, 0.55f), additive: true);
			kit.Wisp = Transparent(Materials + "M_Form_Wisp.mat", ParticleShader, new Color(1f, 0.85f, 0.6f, 1f), additive: true);
			kit.Wisp.SetTexture("_BaseMap", softDot);

			kit.Ember = Load<Material>("Assets/_Project/Art/Materials/M_Ember.mat");
			kit.Eye = Load<Material>("Assets/_Project/Art/Materials/M_EmberEye.mat");
			kit.Flame = Load<Material>("Assets/_Project/Art/Materials/M_Flame.mat");
			kit.Particle = Load<Material>("Assets/_Project/Art/Materials/M_Particle.mat");
			kit.EmberMesh = Load<Mesh>("Assets/_Project/Art/Meshes/Ember_Body.asset");
			kit.FlameMesh = Load<Mesh>("Assets/_Project/Art/Meshes/Flame.asset");
			kit.Sphere = PrimitiveMesh(PrimitiveType.Sphere);

			kit.Idle = CopyClip(Clips + "Rig_Medium_General.fbx", "Idle_A", "Human_Idle", true);
			kit.Walk = CopyClip(Clips + "Rig_Medium_MovementBasic.fbx", "Walking_A", "Human_Walk", true);
			kit.Run = CopyClip(Clips + "Rig_Medium_MovementBasic.fbx", "Running_A", "Human_Run", true);
			kit.Attack = CopyClip(Clips + "Rig_Medium_CombatMelee.fbx", "Melee_1H_Attack_Chop", "Human_Attack", false);
			kit.Controller = BuildController(kit);
			kit.Day = BuildProfile(Rendering + "Roads_Volume_Day.asset", night: false);
			kit.Night = BuildProfile(Rendering + "Roads_Volume_Night.asset", night: true);
			kit.Human = BuildHumanPrefab(kit);
			kit.Spirit = BuildSpiritPrefab(kit);
			AssetDatabase.SaveAssets();
			return kit;
		}

		private static T Load<T>(string path) where T : Object =>
			AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException($"Asset not found: {path}");

		private static void Emissive(Material material, Color emission)
		{
			material.EnableKeyword("_EMISSION");
			material.SetColor("_EmissionColor", emission);
			material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
			EditorUtility.SetDirty(material);
		}

		/// <summary>Copy one clip out of the source FBX into a project .anim (source import settings untouched).</summary>
		private static AnimationClip CopyClip(string fbx, string clipName, string outName, bool loop)
		{
			AnimationClip source = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().FirstOrDefault(c => c.name == clipName)
				?? throw new FileNotFoundException($"Clip '{clipName}' not found in {fbx}");
			string path = Animations + outName + ".anim";
			EnsureFolder(Animations.TrimEnd('/'));
			var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
			if (clip == null)
			{
				clip = Object.Instantiate(source);
				AssetDatabase.CreateAsset(clip, path);
			}
			else
			{
				EditorUtility.CopySerialized(source, clip);
			}
			clip.name = outName;
			AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
			settings.loopTime = loop;
			AnimationUtility.SetAnimationClipSettings(clip, settings);
			EditorUtility.SetDirty(clip);
			return clip;
		}

		private static AnimatorController BuildController(Kit kit)
		{
			string path = Animations + "AC_Human.controller";
			var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
			if (existing != null && existing.parameters.Any(p => p.name == "Speed"))
			{
				return existing;
			}
			AnimatorController controller = existing ?? AnimatorController.CreateAnimatorControllerAtPath(path);
			controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
			controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
			AnimatorState locomotion = controller.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
			tree.blendParameter = "Speed";
			tree.useAutomaticThresholds = false;
			tree.AddChild(kit.Idle, 0f);
			tree.AddChild(kit.Walk, 1.6f);
			tree.AddChild(kit.Run, 4.2f);
			AnimatorStateMachine machine = controller.layers[0].stateMachine;
			machine.defaultState = locomotion;
			AnimatorState attack = machine.AddState("Attack");
			attack.motion = kit.Attack;
			AnimatorStateTransition enter = machine.AddAnyStateTransition(attack);
			enter.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
			enter.duration = 0.08f;
			AnimatorStateTransition back = attack.AddTransition(locomotion);
			back.hasExitTime = true;
			back.exitTime = 0.9f;
			back.duration = 0.12f;
			EditorUtility.SetDirty(controller);
			return controller;
		}

		private static VolumeProfile BuildProfile(string path, bool night)
		{
			VolumeProfile profile = GetOrCreate(path, ScriptableObject.CreateInstance<VolumeProfile>);
			T Get<T>() where T : VolumeComponent
			{
				if (!profile.TryGet(out T component))
				{
					component = profile.Add<T>(true);
					component.name = typeof(T).Name;
					AssetDatabase.AddObjectToAsset(component, profile);
				}
				return component;
			}
			var tonemapping = Get<Tonemapping>();
			tonemapping.mode.Override(TonemappingMode.Neutral);
			var bloom = Get<Bloom>();
			bloom.threshold.Override(night ? 0.8f : 1.1f);
			bloom.intensity.Override(night ? 1.1f : 0.45f);
			bloom.scatter.Override(0.65f);
			var color = Get<ColorAdjustments>();
			color.postExposure.Override(night ? 0.35f : 0.1f);
			color.contrast.Override(night ? 6f : 12f);
			color.saturation.Override(night ? -12f : 12f);
			color.colorFilter.Override(night ? new Color(0.86f, 0.92f, 1f) : Color.white);
			var vignette = Get<Vignette>();
			vignette.intensity.Override(night ? 0.32f : 0.18f);
			vignette.smoothness.Override(0.45f);
			EditorUtility.SetDirty(profile);
			return profile;
		}

		private static GameObject BuildHumanPrefab(Kit kit)
		{
			var root = new GameObject("Human_Wanderer");
			GameObject model = Character(Adventurers + "Rogue_Hooded.fbx", root.transform, kit.Rogue, kit.Controller, 1.8f);
			Transform hand = model.GetComponentsInChildren<Transform>().First(t => t.name == "handslot.l");
			// KayKit "lantern" is a lantern on a pole: carried as the wanderer's road-lantern staff.
			GameObject lantern = AttachProp(Holiday + "lantern.fbx", hand, kit.Holiday, 1.25f);
			lantern.name = "LanternStaff";
			var lanternLight = Child(hand, "LanternLight", new Vector3(0f, 0.2f, 0f)).AddComponent<Light>();
			lanternLight.type = LightType.Point;
			lanternLight.color = new Color(1f, 0.72f, 0.4f);
			lanternLight.range = 3.2f;
			lanternLight.intensity = 1.2f;
			lanternLight.shadows = LightShadows.None;
			return SavePrefab(root, Prefabs + "Human_Wanderer.prefab");
		}

		private static GameObject BuildSpiritPrefab(Kit kit)
		{
			var root = new GameObject("Spirit_Ember");
			GameObject visual = Child(root.transform, "Visual");
			GameObject body = MeshObject(visual.transform, "Body", kit.EmberMesh, kit.SpiritBody, Vector3.zero, Vector3.one * 1.1f);
			MeshObject(visual.transform, "Core", kit.Sphere, kit.SpiritCore, new Vector3(0f, 0.3f, 0f), Vector3.one * 0.22f, false);
			var eyes = new List<Transform>();
			for (int side = -1; side <= 1; side += 2)
			{
				eyes.Add(MeshObject(visual.transform, side < 0 ? "EyeL" : "EyeR", kit.Sphere, kit.Eye,
					new Vector3(side * 0.12f, 0.47f, 0.32f), new Vector3(0.08f, 0.12f, 0.06f), false).transform);
			}
			var glow = Child(visual.transform, "Glow", new Vector3(0f, 0.5f, 0f)).AddComponent<Light>();
			glow.type = LightType.Point;
			glow.color = new Color(1f, 0.62f, 0.25f);
			glow.range = 2.6f;
			glow.intensity = 1.2f;
			glow.shadows = LightShadows.None;
			var ember = visual.AddComponent<EmberVisual>();
			Set(ember, "_body", body.GetComponent<Renderer>());
			Set(ember, "_eyes", eyes);
			Set(ember, "_glow", glow);
			Set(ember, "_bodyAlpha", 0.6f);

			var trailGo = Child(root.transform, "Trail", new Vector3(0f, 0.18f, 0f));
			var trail = trailGo.AddComponent<TrailRenderer>();
			trail.time = 0.7f;
			trail.minVertexDistance = 0.05f;
			trail.widthCurve = new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(1f, 0f));
			trail.sharedMaterial = kit.Trail;
			trail.shadowCastingMode = ShadowCastingMode.Off;
			trail.alignment = LineAlignment.View;
			return SavePrefab(root, Prefabs + "Spirit_Ember.prefab");
		}

		/// <summary>Instantiate a KayKit character (prefab link kept), swap to a project material, add the shared controller.</summary>
		private static GameObject Character(string fbx, Transform parent, Material material, AnimatorController controller, float height)
		{
			var source = Load<GameObject>(fbx);
			var model = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
			model.name = "Model";
			foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>())
			{
				renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();
			}
			// KayKit bind-pose height includes the hood; 2.35 source units ≈ 1.8 m wanderer.
			float sourceHeight = WorldBounds(model.GetComponentsInChildren<Renderer>()).size.y;
			model.transform.localScale = Vector3.one * (height / Mathf.Max(0.01f, sourceHeight));
			if (!model.TryGetComponent(out Animator animator))
			{
				animator = model.AddComponent<Animator>();
			}
			animator.runtimeAnimatorController = controller;
			animator.applyRootMotion = false;
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			return model;
		}

		private static GameObject SavePrefab(GameObject root, string path)
		{
			EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
			GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
			Object.DestroyImmediate(root);
			return prefab;
		}

		// ---------- scene ----------

		private static Camera BuildCamera()
		{
			var go = new GameObject("LabCamera") { tag = "MainCamera" };
			var camera = go.AddComponent<Camera>();
			camera.orthographic = true;
			camera.nearClipPlane = 0.3f;
			camera.farClipPlane = 150f;
			camera.clearFlags = CameraClearFlags.SolidColor;
			var data = go.AddComponent<UniversalAdditionalCameraData>();
			data.renderPostProcessing = true;
			data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
			go.AddComponent<AudioListener>();
			return camera;
		}

		public static void Frame(Camera camera, string view)
		{
			(Vector3 focus, float size) = Views[view];
			Quaternion rotation = Quaternion.Euler(50f, 45f, 0f);
			camera.transform.SetPositionAndRotation(focus - rotation * Vector3.forward * CameraDistance, rotation);
			camera.orthographicSize = size;
		}

		private static Light BuildSun()
		{
			var sun = new GameObject("Sun").AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.shadows = LightShadows.Soft;
			return sun;
		}

		private static Volume BuildVolumes(Kit kit)
		{
			Volume Add(string name, VolumeProfile profile, float priority, float weight)
			{
				var volume = new GameObject(name).AddComponent<Volume>();
				volume.isGlobal = true;
				volume.priority = priority;
				volume.weight = weight;
				volume.sharedProfile = profile;
				return volume;
			}
			Add("PostVolume_Day", kit.Day, 0f, 1f);
			return Add("PostVolume_Night", kit.Night, 1f, 0f);
		}

		private static void BuildGround(Kit kit, Transform world)
		{
			MeshObject(world, "Ground", PrimitiveMesh(PrimitiveType.Plane), kit.Grass, Vector3.zero, new Vector3(10f, 1f, 10f));
			MeshObject(world, "RoadShoulder", Ribbon(Meshes + "R01_RoadShoulder.asset", RoadPoints, 4.4f, 0.4f), kit.Shoulder,
				new Vector3(0f, 0.01f, 0f), Vector3.one, false);
			MeshObject(world, "Road", Ribbon(Meshes + "R01_Road.asset", RoadPoints, 2.6f, 0.6f), kit.Road,
				new Vector3(0f, 0.02f, 0f), Vector3.one, false);
			MeshObject(world, "StreamBank", Ribbon(Meshes + "R01_StreamBank.asset", StreamPoints, 5f, 1.1f), kit.Bank,
				new Vector3(0f, 0.012f, 0f), Vector3.one, false);
			MeshObject(world, "Stream", Ribbon(Meshes + "R01_Stream.asset", StreamPoints, 3.4f, 1.3f), kit.Water,
				new Vector3(0f, 0.025f, 0f), Vector3.one, false);
		}

		private static void BuildHouse(Kit kit, Transform world, List<Light> warm)
		{
			Transform house = new GameObject("Cabin").transform;
			house.SetParent(world, false);
			house.position = HousePosition;
			Place(Hex + "buildings/red/building_home_A_red.fbx", house, kit.Hex, 5.6f, Vector3.zero, 200f, byHeight: true);
			Place(Hex + "decoration/props/wheelbarrow.fbx", house, kit.Hex, 0.9f, new Vector3(2.8f, 0f, 2.6f), 30f, true);
			Place(ResourceBits + "Wood_Log_B.fbx", house, kit.Resources, 0.45f, new Vector3(2.6f, 0f, 1.4f), 70f, true);
			Place(ResourceBits + "Wood_Log_Stack.fbx", house, kit.Resources, 0.8f, new Vector3(-3.2f, 0f, 0.6f), 15f, true);
			Place(Dungeon + "barrel_large.fbx", house, kit.Dungeon, 1.0f, new Vector3(-2.2f, 0f, -2.9f), 0f, true);
			// Hearth glow at the doorway and windows; the authored sanctuary footprint arrives with R03 gameplay data.
			warm.Add(PointLight(house, "HearthGlow", new Vector3(-1.2f, 1.0f, -2.0f), new Color(1f, 0.6f, 0.28f), 5.5f, 3.4f));
			warm.Add(PointLight(house, "WindowGlow", new Vector3(1.6f, 1.6f, 0.2f), new Color(1f, 0.66f, 0.32f), 4f, 1.4f));
		}

		private static Light BuildCampfire(Kit kit, Transform world) => BuildFire(kit, world, "Campfire", CampfirePosition);

		/// <summary>Stone ring, logs, flame, sparks and light at a world position; also the shelter hearth (R03).</summary>
		private static Light BuildFire(Kit kit, Transform world, string name, Vector3 position)
		{
			Transform fire = new GameObject(name).transform;
			fire.SetParent(world, false);
			fire.position = position;
			string[] rocks = { "Rock_1_A_Color1", "Rock_1_B_Color1", "Rock_1_C_Color1", "Rock_1_D_Color1" };
			for (int i = 0; i < 9; i++)
			{
				float angle = i * Mathf.PI * 2f / 9f;
				Place(Forest + rocks[i % rocks.Length] + ".fbx", fire, kit.Forest, 0.24f,
					new Vector3(Mathf.Cos(angle) * 0.62f, 0f, Mathf.Sin(angle) * 0.62f), i * 47f, true);
			}
			for (int i = 0; i < 3; i++)
			{
				GameObject log = Place(ResourceBits + "Wood_Log_A.fbx", fire, kit.Resources, 0.2f, new Vector3(0f, 0.02f, 0f), i * 60f, true);
				log.transform.localScale *= 0.9f;
			}
			MeshObject(fire, "Flame", kit.FlameMesh, kit.Flame, new Vector3(0f, 0.12f, 0f), Vector3.one * 0.75f, false);
			ParticleSystem sparks = Particles(fire, "Sparks", kit.Particle, new Color(1f, 0.62f, 0.25f), 14f, 1.2f, 0.06f, 0.7f);
			sparks.transform.localPosition = new Vector3(0f, 0.4f, 0f);
			ParticleSystem.ShapeModule shape = sparks.shape;
			shape.shapeType = ParticleSystemShapeType.Cone;
			shape.angle = 14f;
			shape.radius = 0.15f;
			Place(ResourceBits + "Wood_Log_B.fbx", fire, kit.Resources, 0.35f, new Vector3(-1.2f, 0f, 0.4f), 100f, true);
			return PointLight(fire, "FireLight", new Vector3(0f, 0.7f, 0f), new Color(1f, 0.52f, 0.2f), 7.5f, 3.2f);
		}

		private static void BuildBridgeAndRuins(Kit kit, Transform world)
		{
			Transform bridge = new GameObject("Bridge").transform;
			bridge.SetParent(world, false);
			bridge.position = BridgePosition;
			// Medieval Builder stone bridge keeps its own embedded materials; long axis (X) follows the road.
			GameObject span = Place(Builder + "bridge.fbx", bridge, null, 7.2f, Vector3.zero, -12.4f, false);
			Bounds bounds = WorldBounds(span.GetComponentsInChildren<Renderer>());
			span.transform.position += Vector3.up * (-0.15f - bounds.min.y);

			Transform ruins = new GameObject("Ruins").transform;
			ruins.SetParent(world, false);
			ruins.position = RuinsPosition;
			Place(Dungeon + "wall_broken.fbx", ruins, kit.Dungeon, 2.9f, new Vector3(-1.6f, 0f, 1.2f), 45f, true);
			Place(Dungeon + "wall_cracked.fbx", ruins, kit.Dungeon, 2.9f, new Vector3(1.4f, 0f, 1.9f), 315f, true);
			Place(Dungeon + "wall_half.fbx", ruins, kit.Dungeon, 1.4f, new Vector3(3.6f, 0f, -0.6f), 300f, true);
			Place(Dungeon + "pillar.fbx", ruins, kit.Dungeon, 3.4f, new Vector3(-3.2f, 0f, -1.4f), 0f, true);
			Place(Dungeon + "pillar_decorated.fbx", ruins, kit.Dungeon, 2.2f, new Vector3(0.4f, 0f, -2.6f), 20f, true);
			Place(Dungeon + "column.fbx", ruins, kit.Dungeon, 1.1f, new Vector3(2.4f, 0f, -2.2f), 60f, true);
			Place(Dungeon + "rubble_large.fbx", ruins, kit.Dungeon, 0.7f, new Vector3(-0.6f, 0f, 0f), 10f, true);
			Place(Dungeon + "rubble_half.fbx", ruins, kit.Dungeon, 0.5f, new Vector3(1.8f, 0f, 0.2f), 140f, true);
			Place(Dungeon + "floor_tile_small_broken_A.fbx", ruins, kit.Dungeon, 0.12f, new Vector3(0.2f, 0f, -0.8f), 0f, true);
			Place(Dungeon + "floor_tile_small_broken_B.fbx", ruins, kit.Dungeon, 0.12f, new Vector3(-1.4f, 0f, -1.0f), 90f, true);
			// Waystone (old road marker) between bridge and ruins.
			Place(Dungeon + "pillar_decorated.fbx", world, kit.Dungeon, 1.5f, new Vector3(14.8f, 0f, 1.0f), 30f, true);
		}

		private static GameObject BuildTrace(Kit kit, Transform world)
		{
			GameObject trace = Child(world, "NightTrace");
			trace.transform.position = TracePosition;
			ParticleSystem wisps = Particles(trace.transform, "TraceWisps", kit.Wisp, new Color(0.5f, 0.9f, 1f), 16f, 2.2f, 0.32f, 0.35f);
			ParticleSystem.ShapeModule shape = wisps.shape;
			shape.shapeType = ParticleSystemShapeType.Circle;
			shape.radius = 0.5f;
			PointLight(trace.transform, "TraceLight", new Vector3(0f, 0.6f, 0f), new Color(0.45f, 0.85f, 1f), 4f, 2.6f);
			return trace;
		}

		private static void BuildForest(Kit kit, Transform world, System.Random random)
		{
			Transform forest = new GameObject("Forest").transform;
			forest.SetParent(world, false);
			string[] trees =
			{
				"Tree_1_A_Color1", "Tree_1_B_Color1", "Tree_1_C_Color1", "Tree_2_A_Color1", "Tree_2_B_Color1", "Tree_2_C_Color1",
				"Tree_2_D_Color1", "Tree_3_A_Color1", "Tree_3_B_Color1", "Tree_3_C_Color1", "Tree_4_A_Color1", "Tree_4_B_Color1"
			};
			string[] bushes = { "Bush_1_A_Color1", "Bush_1_C_Color1", "Bush_2_A_Color1", "Bush_2_C_Color1", "Bush_4_A_Color1" };
			string[] rocks = { "Rock_1_E_Color1", "Rock_1_H_Color1", "Rock_2_A_Color1", "Rock_2_C_Color1", "Rock_3_B_Color1" };
			string[] grass = { "Grass_1_A_Color1", "Grass_1_B_Color1", "Grass_2_A_Color1", "Grass_2_C_Color1" };
			var placed = new List<Vector2>();
			float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);

			for (int attempt = 0; attempt < 1400 && placed.Count < 150; attempt++)
			{
				var p = new Vector2(Range(-34f, 34f), Range(-34f, 34f));
				float clearing = Vector2.Distance(p, new Vector2(1f, 1.5f));
				if (random.NextDouble() > Mathf.InverseLerp(6f, 15f, clearing) + 0.05f
					|| Blocked(p, 3.4f, 2.6f) || placed.Any(q => (q - p).sqrMagnitude < 5.3f))
				{
					continue;
				}
				placed.Add(p);
				Place(Forest + trees[random.Next(trees.Length)] + ".fbx", forest, kit.Forest, Range(3.6f, 5.6f),
					new Vector3(p.x, 0f, p.y), Range(0f, 360f), true);
			}
			for (int i = 0, made = 0; i < 600 && made < 70; i++)
			{
				var p = new Vector2(Range(-30f, 30f), Range(-30f, 30f));
				if (Blocked(p, 2f, 2.1f) || placed.Any(q => (q - p).sqrMagnitude < 2.2f))
				{
					continue;
				}
				made++;
				Place(Forest + bushes[random.Next(bushes.Length)] + ".fbx", forest, kit.Forest, Range(0.6f, 1.1f),
					new Vector3(p.x, 0f, p.y), Range(0f, 360f), true);
			}
			for (int i = 0; i < 26; i++)
			{
				Vector2 bank = Sample(StreamPoints, (float)random.NextDouble());
				var p = bank + new Vector2(Range(-3f, 3f), Range(-1.5f, 1.5f));
				if (DistanceTo(RoadPoints, p) < 2.4f || DistanceTo(StreamPoints, p) < 1.5f)
				{
					continue;
				}
				Place(Forest + rocks[random.Next(rocks.Length)] + ".fbx", forest, kit.Forest, Range(0.3f, 0.9f),
					new Vector3(p.x, 0f, p.y), Range(0f, 360f), true);
			}
			for (int i = 0, made = 0; i < 900 && made < 160; i++)
			{
				var p = new Vector2(Range(-26f, 26f), Range(-26f, 26f));
				if (DistanceTo(RoadPoints, p) < 1.6f || DistanceTo(StreamPoints, p) < 2.2f || Near(p, HousePosition, 3.2f)
					|| Near(p, CampfirePosition, 1.4f))
				{
					continue;
				}
				made++;
				Place(Forest + grass[random.Next(grass.Length)] + ".fbx", forest, kit.Forest, Range(0.25f, 0.45f),
					new Vector3(p.x, 0f, p.y), Range(0f, 360f), true);
			}
		}

		private static bool Blocked(Vector2 p, float road, float stream) =>
			DistanceTo(RoadPoints, p) < road || DistanceTo(StreamPoints, p) < stream || Near(p, HousePosition, 5.8f)
			|| Near(p, CampfirePosition, 3f) || Near(p, RuinsPosition, 5.5f) || Near(p, BridgePosition, 4f)
			|| Near(p, PlayerPosition, 3f) || Near(p, TracePosition, 2f);

		private static bool Near(Vector2 p, Vector3 center, float radius) => (p - new Vector2(center.x, center.z)).sqrMagnitude < radius * radius;

		private static FormVisualProbe BuildPlayerProbe(Kit kit, Transform parent, List<Light> warm)
		{
			var root = new GameObject("PlayerRoot_FormProbe");
			root.transform.SetParent(parent, false);
			root.transform.SetPositionAndRotation(PlayerPosition, Quaternion.Euler(0f, 215f, 0f));
			FormRig rig = BuildFormRig(kit, root.transform);
			warm.Add(rig.Lantern);
			var probe = root.AddComponent<FormVisualProbe>();
			Set(probe, "_human", rig.Human.transform);
			Set(probe, "_spirit", rig.Spirit.transform);
			Set(probe, "_spiritVisual", rig.SpiritVisual);
			Set(probe, "_wisps", rig.Wisps);
			Set(probe, "_ring", rig.Ring);
			Set(probe, "_flash", rig.Flash);
			return probe;
		}

		private sealed class FormRig
		{
			public GameObject Human, Spirit;
			public EmberVisual SpiritVisual;
			public ParticleSystem Wisps, Ring;
			public Light Flash, Lantern;
		}

		/// <summary>Both presentations and the one-shot transformation effects under one root (R01 look, reused by R02).</summary>
		private static FormRig BuildFormRig(Kit kit, Transform root)
		{
			var human = (GameObject)PrefabUtility.InstantiatePrefab(kit.Human, root);
			human.name = "HumanVisual";
			var spirit = (GameObject)PrefabUtility.InstantiatePrefab(kit.Spirit, root);
			spirit.name = "SpiritVisual";

			GameObject fx = Child(root, "FormFx");
			ParticleSystem wisps = Particles(fx.transform, "Wisps", kit.Wisp, new Color(1f, 0.8f, 0.5f), 0f, 1.1f, 0.18f, 1.6f);
			wisps.transform.localPosition = new Vector3(0f, 0.5f, 0f);
			ParticleSystem.ShapeModule wispShape = wisps.shape;
			wispShape.shapeType = ParticleSystemShapeType.Sphere;
			wispShape.radius = 0.45f;
			ParticleSystem.EmissionModule wispEmission = wisps.emission;
			wispEmission.SetBursts(new[] { new ParticleSystem.Burst(0.25f, 70) });
			ParticleSystem.MainModule wispMain = wisps.main;
			wispMain.loop = false;
			wispMain.playOnAwake = false;
			wispMain.gravityModifier = -0.25f;
			wispMain.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.78f, 0.45f), new Color(0.55f, 0.85f, 1f));

			ParticleSystem ring = Particles(fx.transform, "GroundRing", kit.Wisp, new Color(1f, 0.7f, 0.4f), 0f, 0.6f, 0.14f, 3.2f);
			ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
			ring.transform.localRotation = Quaternion.identity;
			ParticleSystem.ShapeModule ringShape = ring.shape;
			ringShape.shapeType = ParticleSystemShapeType.Circle;
			ringShape.radius = 0.25f;
			ringShape.rotation = new Vector3(90f, 0f, 0f);
			ParticleSystem.EmissionModule ringEmission = ring.emission;
			ringEmission.SetBursts(new[] { new ParticleSystem.Burst(0.3f, 90) });
			ParticleSystem.MainModule ringMain = ring.main;
			ringMain.loop = false;
			ringMain.playOnAwake = false;

			Light flash = PointLight(fx.transform, "Flash", new Vector3(0f, 0.8f, 0f), new Color(1f, 0.82f, 0.55f), 5f, 0f);
			return new FormRig
			{
				Human = human,
				Spirit = spirit,
				SpiritVisual = spirit.GetComponentInChildren<EmberVisual>(),
				Wisps = wisps,
				Ring = ring,
				Flash = flash,
				Lantern = human.GetComponentsInChildren<Light>().First(l => l.name == "LanternLight")
			};
		}

		private static GameObject BuildGhost(Kit kit, Transform parent)
		{
			var root = new GameObject("GhostTraveller");
			root.transform.SetParent(parent, false);
			root.transform.SetPositionAndRotation(GhostPosition, Quaternion.Euler(0f, 68f, 0f));
			GameObject model = Character(Adventurers + "Ranger.fbx", root.transform, kit.Ghost, kit.Controller, 1.8f);
			foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>())
			{
				renderer.shadowCastingMode = ShadowCastingMode.Off;
			}
			Transform hand = model.GetComponentsInChildren<Transform>().First(t => t.name == "handslot.l");
			AttachProp(Holiday + "lantern.fbx", hand, kit.Ghost, 1.25f);
			PointLight(hand, "GhostLantern", new Vector3(0f, 0.2f, 0f), new Color(0.5f, 0.85f, 1f), 3f, 1.4f);
			var wander = root.AddComponent<ArtLabWander>();
			Set(wander, "_to", new Vector3(5.2f, 0f, 2.1f));
			Set(wander, "_speed", 1.1f);
			Set(wander, "_pauseSeconds", 2.5f);
			Set(wander, "_animator", model.GetComponent<Animator>());
			return root;
		}

		private static void SetPresets(ArtLabLighting lighting)
		{
			var serialized = new SerializedObject(lighting);
			SerializedProperty presets = serialized.FindProperty("_presets");
			presets.arraySize = 3;
			void Write(int i, string name, Vector3 sun, Color sunColor, float intensity, float shadow, Color sky, Color equator,
				Color ground, Color fog, Vector2 fogRange, float night, float warm, bool nightObjects)
			{
				SerializedProperty p = presets.GetArrayElementAtIndex(i);
				p.FindPropertyRelative("Name").stringValue = name;
				p.FindPropertyRelative("SunEuler").vector3Value = sun;
				p.FindPropertyRelative("SunColor").colorValue = sunColor;
				p.FindPropertyRelative("SunIntensity").floatValue = intensity;
				p.FindPropertyRelative("ShadowStrength").floatValue = shadow;
				p.FindPropertyRelative("AmbientSky").colorValue = sky;
				p.FindPropertyRelative("AmbientEquator").colorValue = equator;
				p.FindPropertyRelative("AmbientGround").colorValue = ground;
				p.FindPropertyRelative("Fog").colorValue = fog;
				p.FindPropertyRelative("FogRange").vector2Value = fogRange;
				p.FindPropertyRelative("NightVolume").floatValue = night;
				p.FindPropertyRelative("WarmLights").floatValue = warm;
				p.FindPropertyRelative("NightObjects").boolValue = nightObjects;
			}
			Write(0, "Morning", new Vector3(38f, 105f, 0f), new Color(1f, 0.93f, 0.8f), 1.35f, 0.7f,
				new Color(0.62f, 0.72f, 0.86f), new Color(0.55f, 0.6f, 0.52f), new Color(0.32f, 0.3f, 0.24f),
				new Color(0.74f, 0.83f, 0.86f), new Vector2(62f, 150f), 0f, 0.3f, false);
			Write(1, "Sunset", new Vector3(14f, 250f, 0f), new Color(1f, 0.6f, 0.36f), 1.5f, 0.8f,
				new Color(0.5f, 0.42f, 0.58f), new Color(0.62f, 0.45f, 0.38f), new Color(0.24f, 0.18f, 0.18f),
				new Color(0.86f, 0.6f, 0.5f), new Vector2(58f, 140f), 0.15f, 0.8f, false);
			Write(2, "Night", new Vector3(48f, 200f, 0f), new Color(0.55f, 0.66f, 1f), 0.5f, 0.6f,
				new Color(0.16f, 0.21f, 0.36f), new Color(0.12f, 0.15f, 0.24f), new Color(0.06f, 0.07f, 0.1f),
				new Color(0.07f, 0.1f, 0.18f), new Vector2(52f, 120f), 1f, 1f, true);
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		// ---------- helpers ----------

		private static void SetFloats(Object target, string field, float[] values)
		{
			var serialized = new SerializedObject(target);
			SerializedProperty property = serialized.FindProperty(field);
			property.arraySize = values.Length;
			for (int i = 0; i < values.Length; i++)
			{
				property.GetArrayElementAtIndex(i).floatValue = values[i];
			}
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		private static Light PointLight(Transform parent, string name, Vector3 local, Color color, float range, float intensity)
		{
			var light = Child(parent, name, local).AddComponent<Light>();
			light.type = LightType.Point;
			light.color = color;
			light.range = range;
			light.intensity = intensity;
			light.shadows = LightShadows.None;
			return light;
		}

		private static ParticleSystem Particles(Transform parent, string name, Material material, Color color, float rate, float lifetime,
			float size, float speed)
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
				new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
			fade.color = gradient;
			var renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = material;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			return system;
		}

		/// <summary>Instantiate a model (prefab link kept), project material, uniform scale; sit it on the ground.</summary>
		private static GameObject Place(string path, Transform parent, Material material, float size, Vector3 local, float yaw, bool byHeight)
		{
			var source = Load<GameObject>(path);
			var instance = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
			foreach (Collider collider in instance.GetComponentsInChildren<Collider>())
			{
				Object.DestroyImmediate(collider);
			}
			Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
			if (material != null)
			{
				foreach (Renderer renderer in renderers)
				{
					renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();
				}
			}
			instance.transform.localPosition = Vector3.zero;
			instance.transform.localRotation = Quaternion.identity;
			instance.transform.localScale = Vector3.one;
			Bounds bounds = WorldBounds(renderers);
			float measure = byHeight ? bounds.size.y : Mathf.Max(bounds.size.x, bounds.size.z);
			float scale = size / Mathf.Max(0.001f, measure) / Mathf.Max(0.0001f, parent.lossyScale.y);
			instance.transform.localScale = Vector3.one * scale;
			instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
			instance.transform.localPosition = local;
			if (byHeight)
			{
				Bounds placed = WorldBounds(renderers);
				instance.transform.position += Vector3.up * (parent.TransformPoint(local).y - placed.min.y);
			}
			return instance;
		}

		/// <summary>Attach a prop to a bone slot, sized by its own mesh bounds (independent of the bone's pose).</summary>
		private static GameObject AttachProp(string path, Transform slot, Material material, float longest)
		{
			var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(path), slot);
			foreach (Collider collider in instance.GetComponentsInChildren<Collider>())
			{
				Object.DestroyImmediate(collider);
			}
			float size = 0.001f;
			foreach (MeshFilter filter in instance.GetComponentsInChildren<MeshFilter>())
			{
				Vector3 extent = Vector3.Scale(filter.sharedMesh.bounds.size, filter.transform.localScale);
				size = Mathf.Max(size, extent.x, extent.y, extent.z);
				filter.GetComponent<Renderer>().sharedMaterial = material;
			}
			instance.transform.localPosition = Vector3.zero;
			instance.transform.localRotation = Quaternion.identity;
			instance.transform.localScale = Vector3.one * (longest / size / Mathf.Max(0.0001f, slot.lossyScale.x));
			return instance;
		}

		private static List<Vector2> Smooth(Vector2[] points, int steps)
		{
			var result = new List<Vector2>();
			for (int i = 0; i < points.Length - 1; i++)
			{
				Vector2 p0 = points[Mathf.Max(0, i - 1)], p1 = points[i], p2 = points[i + 1], p3 = points[Mathf.Min(points.Length - 1, i + 2)];
				for (int s = 0; s < steps; s++)
				{
					float t = s / (float)steps;
					float t2 = t * t, t3 = t2 * t;
					result.Add(0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3));
				}
			}
			result.Add(points[^1]);
			return result;
		}

		private static Vector2 Sample(Vector2[] points, float t)
		{
			List<Vector2> line = Smooth(points, 6);
			return line[Mathf.Clamp(Mathf.RoundToInt(t * (line.Count - 1)), 0, line.Count - 1)];
		}

		private static float DistanceTo(Vector2[] points, Vector2 p)
		{
			List<Vector2> line = Smooth(points, 6);
			float best = float.MaxValue;
			for (int i = 0; i < line.Count - 1; i++)
			{
				Vector2 a = line[i], b = line[i + 1];
				Vector2 ab = b - a;
				float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
				best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
			}
			return best;
		}

		/// <summary>Flat ribbon mesh along a smoothed path with a gently wavering edge; saved as an asset.</summary>
		private static Mesh Ribbon(string path, Vector2[] points, float width, float waver)
		{
			Mesh mesh = GetOrCreate(path, () => new Mesh());
			mesh.Clear();
			List<Vector2> line = Smooth(points, 10);
			var vertices = new List<Vector3>();
			var uvs = new List<Vector2>();
			var triangles = new List<int>();
			float distance = 0f;
			for (int i = 0; i < line.Count; i++)
			{
				Vector2 forward = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized;
				var side = new Vector2(-forward.y, forward.x);
				if (i > 0)
				{
					distance += Vector2.Distance(line[i], line[i - 1]);
				}
				float left = width * 0.5f + waver * 0.5f * (Mathf.Sin(distance * 0.83f) * 0.6f + Mathf.Sin(distance * 2.1f + 1.3f) * 0.4f);
				float right = width * 0.5f + waver * 0.5f * (Mathf.Sin(distance * 0.71f + 2.2f) * 0.6f + Mathf.Sin(distance * 1.9f) * 0.4f);
				Vector2 l = line[i] + side * left, r = line[i] - side * right;
				vertices.Add(new Vector3(l.x, 0f, l.y));
				vertices.Add(new Vector3(r.x, 0f, r.y));
				uvs.Add(new Vector2(0f, distance));
				uvs.Add(new Vector2(1f, distance));
				if (i > 0)
				{
					int b = i * 2;
					triangles.AddRange(new[] { b - 2, b, b - 1, b - 1, b, b + 1 });
				}
			}
			mesh.SetVertices(vertices);
			mesh.SetUVs(0, uvs);
			mesh.SetTriangles(triangles, 0);
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			EditorUtility.SetDirty(mesh);
			return mesh;
		}
	}
}
