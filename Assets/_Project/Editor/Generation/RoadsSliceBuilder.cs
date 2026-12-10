using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastEmber.Bootstrap;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using RD.MapCamera;
using RD.TopDown;
using RD.TopDownCharacter;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// The Forgotten Roads P0 slice scene (R02+): the R01 ArtLab world made walkable, one player root with both
	/// presentations on one capsule, the Roads tuning (GDD §3.2 rules, no forest cold) and the Roads HUD.
	/// Idempotent: assets keep their GUIDs, the scene is regenerated. Never touches Valley_P0, MainMenu or the ArtLab.
	/// </summary>
	public static partial class RoadsArtLabBuilder
	{
		public const string SliceScenePath = "Assets/_Project/Scenes/Roads_P0.unity";
		public const string RoadsTuningPath = "Assets/_Project/Settings/Gameplay/EmberTuning_Roads.asset";
		private const float WorldHalf = 48f;
		private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Characters/Player_Roads.prefab";
		private const string CameraPrefabPath = "Assets/_Project/Prefabs/Gameplay/RoadsCamera.prefab";
		private const string HudPrefabPath = "Assets/_Project/Prefabs/UI/Hud_Roads.prefab";
		private const string LootBagPrefabPath = "Assets/_Project/Prefabs/Gameplay/LootBag.prefab";

		[MenuItem("Last Ember/Forgotten Roads/Build Roads P0 Slice")]
		public static void BuildSlice()
		{
			Scene current = SceneManager.GetActiveScene();
			if (current.isDirty && current.path != SliceScenePath)
			{
				Debug.LogError($"[Roads] '{current.path}' has unsaved changes; save it before building the slice.");
				return;
			}
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
			Kit kit = BuildAssets();
			EmberTuning tuning = BuildRoadsTuning();
			var random = new System.Random(Seed);

			var scopeGo = new GameObject("GameLifetimeScope");
			scopeGo.SetActive(false);
			var scope = scopeGo.AddComponent<GameLifetimeScope>();
			Set(scope, "_tuning", tuning);
			Bootstrap.BootSceneBuilder.ParentToApplication(scope);

			Light sun = BuildSun();
			sun.transform.rotation = Quaternion.Euler(38f, 105f, 0f);
			Volume night = BuildVolumes(kit);
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.skybox = null;

			Transform world = new GameObject("World").transform;
			BuildGround(kit, world);
			ExtendStream(kit, world);
			var warm = new List<Light>();
			BuildHouse(kit, world, warm);
			warm.Add(BuildCampfire(kit, world));
			BuildBridgeAndRuins(kit, world);
			BuildForest(kit, world, random);
			ClearExtendedStream(world);
			BuildBlockers(world);
			BuildShelter(kit, world);
			BuildResourceNodes(kit, world);
			QuestDefinition crossing = BuildCrossingQuest();
			BuildCrossing(kit, world, crossing);

			PlayerController player = BuildPlayerRoot(kit, tuning, out Camera camera);
			BuildAtmosphere(sun, night, player, camera);
			BuildRoadsHud(crossing);
			AudioAssetsBuilder.EnsureGameSoundscape(AudioAssetsBuilder.BuildAssets());

			scopeGo.SetActive(true);
			EnsureFolder(Path.GetDirectoryName(SliceScenePath)!.Replace('\\', '/'));
			EditorSceneManager.SaveScene(scene, SliceScenePath);
			var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
			if (!scenes.Exists(entry => entry.path == SliceScenePath))
			{
				scenes.Add(new EditorBuildSettingsScene(SliceScenePath, true));
				EditorBuildSettings.scenes = scenes.ToArray();
			}
			AssetDatabase.SaveAssets();
			Debug.Log($"[Roads] Built {SliceScenePath} (seed {Seed}).");
		}

		/// <summary>Roads profile: GDD §3.2 form rules, human start, free 5 s pulse, no cold in the forest, 6/4 min cycle.</summary>
		private static EmberTuning BuildRoadsTuning()
		{
			return EmberTuningAssetsBuilder.BuildRoadsProfile();
		}

		/// <summary>Ground, map edge, stream (open only at the bridge), cabin and tree trunks block the one capsule.</summary>
		private static void BuildBlockers(Transform world)
		{
			Transform ground = world.Find("Ground");
			ground.gameObject.AddComponent<BoxCollider>();
			ground.gameObject.AddComponent<GroundSurface>();

			Transform blockers = new GameObject("Blockers").transform;
			blockers.SetParent(world, false);
			void Box(string name, Vector3 center, Vector3 size, float yaw = 0f)
			{
				GameObject go = Child(blockers, name, center);
				go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
				go.AddComponent<BoxCollider>().size = size;
			}
			Box("EdgeNorth", new Vector3(0f, 1f, WorldHalf), new Vector3(WorldHalf * 2f, 2f, 1f));
			Box("EdgeSouth", new Vector3(0f, 1f, -WorldHalf), new Vector3(WorldHalf * 2f, 2f, 1f));
			Box("EdgeEast", new Vector3(WorldHalf, 1f, 0f), new Vector3(1f, 2f, WorldHalf * 2f));
			Box("EdgeWest", new Vector3(-WorldHalf, 1f, 0f), new Vector3(1f, 2f, WorldHalf * 2f));

			// The stream is a wall from map edge to map edge except under the bridge (content 01 §2: no way around the
			// closed crossing); R04 swaps the bridge gap for a repairable crossing.
			List<Vector2> stream = Smooth(SliceStreamPoints, 6);
			var bridge = new Vector2(BridgePosition.x, BridgePosition.z);
			for (int i = 0; i < stream.Count - 1; i++)
			{
				Vector2 a = stream[i];
				Vector2 b = stream[i + 1];
				Vector2 mid = (a + b) * 0.5f;
				if (Vector2.Distance(mid, bridge) < 3.2f)
				{
					continue;
				}
				Vector2 d = b - a;
				float yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
				Box($"Stream_{i:00}", new Vector3(mid.x, 1f, mid.y), new Vector3(3f, 2f, d.magnitude + 0.3f), yaw);
			}


			Transform forest = world.Find("Forest");
			if (forest != null)
			{
				foreach (Transform tree in forest.Cast<Transform>().Where(t => t.name.StartsWith("Tree_")))
				{
					GameObject trunk = Child(blockers, "Trunk_" + tree.GetSiblingIndex(), tree.position + Vector3.up);
					var capsule = trunk.AddComponent<CapsuleCollider>();
					capsule.radius = 0.35f;
					capsule.height = 2f;
					Renderer[] renderers = tree.GetComponentsInChildren<Renderer>(true);
					CameraOcclusionTarget target = trunk.AddComponent<CameraOcclusionTarget>();
					Set(target, "_renderers", renderers.Cast<Object>().ToList());
					AddOcclusionVolume(trunk.transform, WorldBounds(renderers));
				}
				// Rocks the character cannot step over; bushes and grass stay walkable.
				foreach (Transform rock in forest.Cast<Transform>().Where(t => t.name.StartsWith("Rock_")))
				{
					Renderer shape = rock.GetComponentInChildren<Renderer>();
					if (shape != null && shape.bounds.size.y >= 0.6f)
					{
						Solidify(rock);
					}
				}
			}

			// Ruins, the lone pillar and the cabin yard props are solid; the broken floor tiles stay walkable.
			Transform ruins = world.Find("Ruins");
			foreach (Transform part in ruins.Cast<Transform>().Where(t => !t.name.StartsWith("floor_tile")))
			{
				Solidify(part);
			}
			Solidify(world.Find("pillar_decorated"));
			Transform cabinProps = world.Find("Cabin");
			foreach (Transform prop in cabinProps.Cast<Transform>().Where(t => t.name is "wheelbarrow" or "Wood_Log_B"
				         or "Wood_Log_Stack" or "barrel_large"))
			{
				Solidify(prop);
			}

			// The campfire ring is one round obstacle so the character walks around the flames, not through them.
			GameObject fireRing = Child(blockers, "Campfire", world.Find("Campfire").position + Vector3.up);
			var ring = fireRing.AddComponent<CapsuleCollider>();
			ring.radius = 0.7f;
			ring.height = 2f;
		}

		/// <summary>Fits a box collider to every mesh of a decorative prop in its own (rotated) frame.</summary>
		private static void Solidify(Transform prop)
		{
			foreach (MeshFilter mesh in prop.GetComponentsInChildren<MeshFilter>(true))
			{
				if (mesh.sharedMesh != null && mesh.GetComponent<Collider>() == null)
				{
					mesh.gameObject.AddComponent<BoxCollider>();
				}
			}
			Renderer[] renderers = prop.GetComponentsInChildren<Renderer>(true);
			if (renderers.Length > 0)
			{
				CameraOcclusionTarget target = prop.GetComponent<CameraOcclusionTarget>()
					?? prop.gameObject.AddComponent<CameraOcclusionTarget>();
				Set(target, "_renderers", renderers.Cast<Object>().ToList());
			}
		}

		private static void AddOcclusionVolume(Transform parent, Bounds bounds)
		{
			var volume = new GameObject("CameraOcclusionVolume");
			volume.layer = LayerMask.NameToLayer("Ignore Raycast");
			volume.transform.SetParent(parent, false);
			volume.transform.localPosition = parent.InverseTransformPoint(bounds.center);
			var collider = volume.AddComponent<BoxCollider>();
			collider.size = bounds.size;
			collider.isTrigger = true;
		}

		/// <summary>
		/// The P0 shelter (GDD §3.1, §16): the cabin becomes enterable through its door, with walls, a floor, the prepared
		/// hearth and the authored footprint. Built in the cabin model's frame (its door faces local +Z).
		/// </summary>
		private static void BuildShelter(Kit kit, Transform world)
		{
			Transform cabin = world.Find("Cabin");
			Transform building = cabin.GetChild(0);
			var shelter = new GameObject("Shelter").transform;
			shelter.SetParent(cabin, false);
			Bounds bounds = WorldBounds(building.GetComponentsInChildren<Renderer>());
			shelter.SetPositionAndRotation(new Vector3(bounds.center.x, 0f, bounds.center.z), Quaternion.Euler(0f, building.eulerAngles.y, 0f));

			Vector2 half = ShelterHalfSize;
			const float wall = 0.3f;
			const float height = 2.6f;
			void Wall(string name, Vector3 local, Vector3 size)
			{
				GameObject go = Child(shelter, name);
				go.transform.localPosition = local + Vector3.up * height * 0.5f;
				go.AddComponent<BoxCollider>().size = size + Vector3.up * height;
			}
			Wall("WallBack", new Vector3(0f, 0f, -half.y - wall * 0.5f), new Vector3(half.x * 2f + wall * 2f, 0f, wall));
			Wall("WallLeft", new Vector3(-half.x - wall * 0.5f, 0f, 0f), new Vector3(wall, 0f, half.y * 2f));
			Wall("WallRight", new Vector3(half.x + wall * 0.5f, 0f, 0f), new Vector3(wall, 0f, half.y * 2f));
			// Front wall with the doorway: an open doorway still counts as part of the outline (GDD §3.1).
			float doorLeft = DoorCenterX - DoorWidth * 0.5f;
			float doorRight = DoorCenterX + DoorWidth * 0.5f;
			float leftLength = doorLeft + half.x + wall;
			float rightLength = half.x + wall - doorRight;
			Wall("WallFrontLeft", new Vector3(-half.x - wall + leftLength * 0.5f, 0f, half.y + wall * 0.5f), new Vector3(leftLength, 0f, wall));
			Wall("WallFrontRight", new Vector3(doorRight + rightLength * 0.5f, 0f, half.y + wall * 0.5f), new Vector3(rightLength, 0f, wall));

			GameObject floor = MeshObject(shelter, "Floor", PrimitiveMesh(PrimitiveType.Quad), kit.Bank,
				new Vector3(0f, 0.03f, 0f), new Vector3(half.x * 2f, half.y * 2f, 1f), false);
			floor.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
			Renderer[] buildingRenderers = building.GetComponentsInChildren<Renderer>(true);
			CameraOcclusionTarget cameraTarget = shelter.gameObject.AddComponent<CameraOcclusionTarget>();
			Set(cameraTarget, "_renderers", buildingRenderers.Cast<Object>().ToList());
			AddOcclusionVolume(shelter, bounds);

			Vector3 hearthWorld = shelter.TransformPoint(new Vector3(-half.x * 0.45f, 0f, -half.y * 0.45f));
			Light hearthLight = BuildFire(kit, shelter, "Hearth", hearthWorld);
			Transform hearth = hearthLight.transform.parent;
			var hearthCollider = hearth.gameObject.AddComponent<SphereCollider>();
			hearthCollider.isTrigger = true;
			hearthCollider.radius = 0.7f;
			hearthCollider.center = new Vector3(0f, 0.3f, 0f);
			var hearthComponent = hearth.gameObject.AddComponent<ShelterHearth>();
			Set(hearthComponent, "_flame", hearth.Find("Flame").gameObject);
			Set(hearthComponent, "_light", hearthLight);
			Set(hearthComponent, "_sparks", hearth.Find("Sparks").GetComponent<ParticleSystem>());

			var zone = shelter.gameObject.AddComponent<SanctuaryZone>();
			Set(zone, "_size", new Vector3(half.x * 2f, height, half.y * 2f));
			Set(zone, "_cutaway", buildingRenderers.Cast<Object>().ToList());
		}

		/// <summary>Interior half extents and the doorway in the cabin's frame, metres (measured against the KayKit home).</summary>
		private static readonly Vector2 ShelterHalfSize = new(1.9f, 1.9f);
		private const float DoorCenterX = 0.4f;
		private const float DoorWidth = 1.3f;

		/// <summary>One wood and one stone source by the road: the human gathers, the spirit gets the explicit refusal.</summary>
		private static void BuildResourceNodes(Kit kit, Transform world)
		{
			Transform nodes = new GameObject("Resources").transform;
			nodes.SetParent(world, false);
			void Node(string id, string item, int yield, string model, float height, Vector3 position)
			{
				GameObject node = Child(nodes, id, position);
				GameObject visual = Child(node.transform, "Visual");
				Model(ResourceBits + model, visual.transform, kit.Resources, height, Vector3.zero, 25f);
				var collider = node.AddComponent<BoxCollider>();
				collider.size = new Vector3(0.9f, 0.6f, 0.9f);
				collider.center = new Vector3(0f, 0.3f, 0f);
				var resource = node.AddComponent<ResourceNode>();
				Set(resource, "_placementId", id);
				Set(resource, "_itemId", item);
				Set(resource, "_yield", yield);
				Set(resource, "_respawnSeconds", 240f);
				Set(resource, "_requiresThaw", false);
				Set(resource, "_visual", visual);
			}
			Node(ResourceNodeIds.Roads.Wood01, ItemIds.Wood, 3, "Wood_Log_Stack.fbx", 0.6f, new Vector3(2.6f, 0f, -1.6f));
			Node(ResourceNodeIds.Roads.Stone01, ItemIds.Stone, 2, "Stone_Chunks_Large.fbx", 0.5f, new Vector3(4.6f, 0f, 3.6f));
			// Second wood and stone source on the near bank (content 01 §2: 6 wood and 4 stone before the bridge), so the
			// hearth can be relit without spending the repair materials.
			Node(ResourceNodeIds.Roads.Wood02, ItemIds.Wood, 3, "Wood_Log_Stack.fbx", 0.6f, new Vector3(-1.2f, 0f, -3.4f));
			Node(ResourceNodeIds.Roads.Stone02, ItemIds.Stone, 2, "Stone_Chunks_Large.fbx", 0.5f, new Vector3(1.6f, 0f, 5.6f));
		}

		/// <summary>The R01 stream continued past both map edges (slice-only meshes; the ArtLab keeps its own).</summary>
		private static readonly Vector2[] SliceStreamPoints = new[] { new Vector2(17.6f, -52f) }
			.Concat(StreamPoints).Append(new Vector2(2.4f, 52f)).ToArray();

		private static void ExtendStream(Kit kit, Transform world)
		{
			world.Find("StreamBank").GetComponent<MeshFilter>().sharedMesh =
				Ribbon(Meshes + "Roads_StreamBank.asset", SliceStreamPoints, 5f, 1.1f);
			world.Find("Stream").GetComponent<MeshFilter>().sharedMesh =
				Ribbon(Meshes + "Roads_Stream.asset", SliceStreamPoints, 3.4f, 1.3f);
		}

		/// <summary>Removes forest props that the R01 layout put where the extended stream now runs.</summary>
		private static void ClearExtendedStream(Transform world)
		{
			Transform forest = world.Find("Forest");
			foreach (Transform prop in forest.Cast<Transform>().ToList())
			{
				var p = new Vector2(prop.position.x, prop.position.z);
				float clearance = prop.name.StartsWith("Tree_") ? 2.6f : 1.5f;
				if (DistanceTo(SliceStreamPoints, p) < clearance)
				{
					Object.DestroyImmediate(prop.gameObject);
				}
			}
		}

		private static PlayerController BuildPlayerRoot(Kit kit, EmberTuning tuning, out Camera camera)
		{
			var root = new GameObject("PlayerRoot");
			root.transform.SetPositionAndRotation(PlayerPosition, Quaternion.Euler(0f, 215f, 0f));
			var body = root.AddComponent<Rigidbody>();
			body.mass = 1f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
			body.collisionDetectionMode = CollisionDetectionMode.Continuous;
			// One capsule for both forms (GDD §3.2): the compact spirit keeps the wanderer's collision.
			var capsule = root.AddComponent<CapsuleCollider>();
			capsule.center = new Vector3(0f, 0.9f, 0f);
			capsule.height = 1.8f;
			capsule.radius = 0.35f;
			var character = root.AddComponent<TopDownCharacter>();
			Set(character, "_moveSpeed", tuning.Player.SpeedMps);

			FormRig rig = BuildFormRig(kit, root.transform);
			ParticleSystem pulse = Particles(root.transform, "PulseBurst", kit.Particle, new Color(1f, 0.65f, 0.25f), 0f, 0.8f, 0.2f, 4f);
			pulse.transform.localPosition = new Vector3(0f, 0.3f, 0f);
			ParticleSystem.ShapeModule shape = pulse.shape;
			shape.shapeType = ParticleSystemShapeType.Sphere;
			shape.radius = 0.3f;
			ParticleSystem.EmissionModule emission = pulse.emission;
			emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 60) });
			ParticleSystem.MainModule main = pulse.main;
			main.playOnAwake = false;
			main.loop = false;

			var forms = root.AddComponent<PlayerFormPresenter>();
			Set(forms, "_human", rig.Human.transform);
			Set(forms, "_spirit", rig.Spirit.transform);
			Set(forms, "_humanAnimator", rig.Human.GetComponentInChildren<Animator>());
			Set(forms, "_spiritVisual", rig.SpiritVisual);
			Set(forms, "_wisps", rig.Wisps);
			Set(forms, "_ring", rig.Ring);
			Set(forms, "_flash", rig.Flash);
			Set(forms, "_transformCue", AudioAssetsBuilder.FormShiftCue());
			// The scene opens on the start form so the saved hierarchy matches the first frame.
			rig.Spirit.SetActive(tuning.Forms.Value.StartForm == PlayerForm.Spirit);
			rig.Human.SetActive(tuning.Forms.Value.StartForm == PlayerForm.Human);

			var cameraGo = new GameObject("MainCamera") { tag = "MainCamera" };
			camera = cameraGo.AddComponent<Camera>();
			camera.orthographic = true;
			camera.orthographicSize = 6.5f;
			camera.nearClipPlane = 0.3f;
			camera.farClipPlane = 150f;
			camera.clearFlags = CameraClearFlags.SolidColor;
			var cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>();
			cameraData.renderPostProcessing = true;
			cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
			cameraGo.AddComponent<AudioListener>();
			var cameraRig = cameraGo.AddComponent<StrategyCamera>();
			Vector3 focus = root.transform.position;
			Set(cameraRig, "_mapBounds", new Rect(-WorldHalf, -WorldHalf, WorldHalf * 2f, WorldHalf * 2f));
			Set(cameraRig, "_minimumDistance", 10f);
			Set(cameraRig, "_maximumDistance", 50f);
			Set(cameraRig, "_focus", focus);
			Set(cameraRig, "_distance", CameraDistance);
			Set(cameraRig, "_pitch", 50f);
			Set(cameraRig, "_yaw", 45f);
			Quaternion rotation = Quaternion.Euler(50f, 45f, 0f);
			cameraGo.transform.SetPositionAndRotation(focus - rotation * Vector3.forward * CameraDistance, rotation);
			var follow = cameraGo.AddComponent<TopDownFollowCamera>();
			Set(follow, "_target", root.transform);
			Set(follow, "_smoothSeconds", 0.2f);
			var occlusion = cameraGo.AddComponent<CameraOcclusionPresenter>();
			Set(occlusion, "_camera", camera);
			Set(occlusion, "_followCamera", follow);

			var player = root.AddComponent<PlayerController>();
			Set(player, "_camera", camera);
			Set(player, "_visual", rig.SpiritVisual);
			Set(player, "_pulseBurst", pulse);
			// Death drops part of the bag (GDD §8.3); without the prefab the dropped items would be lost.
			LootBag lootBag = AssetDatabase.LoadAssetAtPath<LootBag>(LootBagPrefabPath)
				?? throw new System.InvalidOperationException($"Missing {LootBagPrefabPath}; run the valley asset build first.");
			Set(player, "_lootBagPrefab", lootBag);
			Set(player, "_zoomLimits", new Vector2(4.5f, 9f));
			// The player and its camera are prefabs; the links between them are scene overrides of the two instances.
			SaveAndConnect(cameraGo, CameraPrefabPath);
			SaveAndConnect(root, PlayerPrefabPath);
			return player;
		}

		/// <summary>The clock drives the R01 palettes: morning → sunset at dusk → blue night (GDD §11.2).</summary>
		private static void BuildAtmosphere(Light sun, Volume night, PlayerController player, Camera camera)
		{
			var atmosphere = new GameObject("Atmosphere").AddComponent<AtmospherePresenter>();
			Set(atmosphere, "_sun", sun);
			Set(atmosphere, "_follow", player.transform);
			Set(atmosphere, "_camera", camera);
			Set(atmosphere, "_nightVolume", night);
			var morning = new Color(1f, 0.93f, 0.8f);
			var sunset = new Color(1f, 0.6f, 0.36f);
			var moon = new Color(0.55f, 0.66f, 1f);
			Set(atmosphere, "_sunColor", GradientOf((0f, sunset), (0.1f, morning), (0.38f, morning), (0.47f, sunset),
				(0.56f, moon), (0.94f, moon), (1f, sunset)));
			var dayAmbient = new Color(0.58f, 0.64f, 0.66f);
			var duskAmbient = new Color(0.56f, 0.45f, 0.46f);
			var nightAmbient = new Color(0.17f, 0.21f, 0.33f);
			Set(atmosphere, "_ambientColor", GradientOf((0f, duskAmbient), (0.1f, dayAmbient), (0.38f, dayAmbient),
				(0.47f, duskAmbient), (0.56f, nightAmbient), (0.94f, nightAmbient), (1f, duskAmbient)));
			Set(atmosphere, "_sunIntensity", new AnimationCurve(new Keyframe(0f, 0.9f), new Keyframe(0.1f, 1.35f),
				new Keyframe(0.4f, 1.4f), new Keyframe(0.47f, 1.3f), new Keyframe(0.56f, 0.5f), new Keyframe(0.94f, 0.5f),
				new Keyframe(1f, 0.9f)));
			Set(atmosphere, "_fogClear", new Color(0.74f, 0.83f, 0.86f));
			Set(atmosphere, "_fogNight", new Color(0.07f, 0.1f, 0.18f));
			Set(atmosphere, "_fogClearRange", new Vector2(22f, 110f));
			Set(atmosphere, "_fogNightRange", new Vector2(12f, 80f));
			Set(atmosphere, "_sunElevation", new Vector2(24f, 46f));
			Set(atmosphere, "_sunYaw", new Vector2(100f, 160f));
		}

		private static void BuildRoadsHud(QuestDefinition crossing)
		{
			var hud = new GameObject("Hud");
			var document = hud.AddComponent<UIDocument>();
			document.panelSettings = Load<PanelSettings>("Assets/_Project/UI/Hud/HudPanelSettings.asset");
			document.visualTreeAsset = Load<VisualTreeAsset>("Assets/_Project/UI/Hud/RoadsHud.uxml");
			var quests = hud.AddComponent<QuestPresenter>();
			Set(quests, "_quests", new List<Object> { crossing });
			Set(quests, "_openAtNight", new List<Object> { crossing });
			hud.AddComponent<RoadsHud>();
			SaveAndConnect(hud, HudPrefabPath);
		}

		private static Gradient GradientOf(params (float time, Color color)[] keys)
		{
			var gradient = new Gradient();
			gradient.SetKeys(keys.Select(k => new GradientColorKey(k.color, k.time)).ToArray(),
				new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
			return gradient;
		}
	}
}
