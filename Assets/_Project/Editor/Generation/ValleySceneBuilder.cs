using System.Collections.Generic;
using System.Linq;
using LastEmber.Bootstrap;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using RD.MapCamera;
using RD.TopDownCharacter;
using RD.TopDown;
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
	/// Generates the winter prototype "Valley of Sleepers" from authored POI coordinates.
	/// Idempotent: regenerates only its own scene and create-or-updates its own assets (GUIDs kept). Decor seed 42.
	/// </summary>
	public static class ValleySceneBuilder
	{
		public const string ScenePath = "Assets/_Project/Scenes/Valley_P0.unity";
		private const int Size = 64;
		private const int DecorSeed = 42;

		// POIs (x, z) from the design table.
		private static readonly Vector2 A = new(10, 8), R1 = new(14, 9), C = new(23, 20), R2 = new(43, 17),
			L = new(34, 29), G = new(34.5f, 33.5f), R3 = new(23, 43), S = new(43, 47), H = new(51, 53);

		private static ValleyAssets _assets;
		private static Transform _decor;
		private static readonly List<(Vector2 center, float radius)> KeepOut = new();
		private static readonly List<(Vector2 a, Vector2 b)> Paths = new();

		[MenuItem("Last Ember/Build P0 Valley Scene")]
		public static void Build()
		{
			_assets = ValleyAssets.Build();
			KeepOut.Clear();
			Paths.Clear();
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

			var scopeGo = new GameObject("GameLifetimeScope");
			scopeGo.SetActive(false);
			var scope = scopeGo.AddComponent<GameLifetimeScope>();
			Set(scope, "_tuning", _assets.Tuning);
			Bootstrap.BootSceneBuilder.ParentToApplication(scope);

			Light sun = BuildLighting();
			BuildGround();
			_decor = new GameObject("Decor").transform;
			BuildBarriers();
			BuildPois();
			PlayerController player = BuildPlayer(out Camera camera);
			BuildSpawner();
			BuildPresenters(sun, player, camera);
			BuildHud();
			BuildDecor();
			ThawEffectsBuilder.Build();
			AudioAssetsBuilder.EnsureGameSoundscape(AudioAssetsBuilder.BuildAssets());

			scopeGo.SetActive(true);
			EditorSceneManager.SaveScene(scene, ScenePath);
			var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
			if (!scenes.Exists(entry => entry.path == ScenePath))
			{
				scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
				EditorBuildSettings.scenes = scenes.ToArray();
			}
			AssetDatabase.SaveAssets();
			Debug.Log($"[LastEmber] Built {ScenePath}");
		}

		private static Light BuildLighting()
		{
			// Eternal blue hour (VISUAL_DIRECTION §3): a pale low sun behind the ice veil, long soft shadows, cold ambient.
			var sunGo = new GameObject("Sun");
			sunGo.transform.rotation = Quaternion.Euler(24f, 200f, 0f);
			var sun = sunGo.AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.color = new Color(0.8f, 0.86f, 1f);
			sun.intensity = 0.8f;
			sun.shadows = LightShadows.Soft;
			sun.shadowStrength = 0.6f;

			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = new Color(0.4f, 0.44f, 0.53f);
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.fogColor = VeilColor;
			RenderSettings.fogStartDistance = 36f;
			RenderSettings.fogEndDistance = 78f;
			RenderSettings.skybox = null;

			_volumes = new[]
			{
				AddVolume("PostVolume_Day", _assets.Volume, 0f, 1f),
				AddVolume("PostVolume_Night", _assets.VolumeNight, 1f, 0f),
				AddVolume("PostVolume_Storm", _assets.VolumeStorm, 2f, 0f)
			};
			return sun;
		}

		/// <summary>Ice veil / distant fog colour (#8FA3BF); the camera clears to it so the world fades into the veil.</summary>
		private static readonly Color VeilColor = new(0.56f, 0.64f, 0.75f);

		private static Volume[] _volumes;

		private static Volume AddVolume(string name, VolumeProfile profile, float priority, float weight)
		{
			var volume = new GameObject(name).AddComponent<Volume>();
			volume.isGlobal = true;
			volume.priority = priority;
			volume.weight = weight;
			volume.sharedProfile = profile;
			return volume;
		}

		private static void BuildGround()
		{
			var ground = new GameObject("Ground");
			ground.AddComponent<GroundSurface>();
			const float margin = 24f;
			var mesh = new Mesh { name = "ValleyGround" };
			mesh.SetVertices(
				new[]
				{
					new Vector3(-margin, 0f, -margin), new Vector3(Size + margin, 0f, -margin),
					new Vector3(-margin, 0f, Size + margin), new Vector3(Size + margin, 0f, Size + margin)
				}
			);
			mesh.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0);
			mesh.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
			mesh.RecalculateBounds();
			Mesh saved = GetOrCreate("Assets/_Project/Art/Meshes/ValleyGround.asset", () => mesh);
			if (saved != mesh)
			{
				EditorUtility.CopySerialized(mesh, saved);
			}
			ground.AddComponent<MeshFilter>().sharedMesh = saved;
			var renderer = ground.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = _assets.Ground;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			var collider = ground.AddComponent<BoxCollider>();
			collider.center = new Vector3(Size * 0.5f, -0.5f, Size * 0.5f);
			collider.size = new Vector3(Size + margin * 2f, 1f, Size + margin * 2f);

			var bounds = new GameObject("WorldBounds");
			Wall(bounds.transform, "South", new Vector3(32f, 1f, -0.5f), new Vector3(66f, 2f, 1f));
			Wall(bounds.transform, "North", new Vector3(32f, 1f, 64.5f), new Vector3(66f, 2f, 1f));
			Wall(bounds.transform, "West", new Vector3(-0.5f, 1f, 32f), new Vector3(1f, 2f, 66f));
			Wall(bounds.transform, "East", new Vector3(64.5f, 1f, 32f), new Vector3(1f, 2f, 66f));
		}

		private static void Wall(Transform parent, string name, Vector3 center, Vector3 size)
		{
			GameObject go = Child(parent, name, center);
			go.AddComponent<BoxCollider>().size = size;
		}

		/// <summary>Ice ridge across z≈33 with the only opening at G; west stone wall from the sketch.</summary>
		private static void BuildBarriers()
		{
			var ridge = new GameObject("NorthRidge");
			Wall(ridge.transform, "RidgeWest", new Vector3(16.5f, 1.5f, 33.5f), new Vector3(33f, 3f, 1.6f));
			Wall(ridge.transform, "RidgeEast", new Vector3(50f, 1.5f, 33.5f), new Vector3(28f, 3f, 1.6f));
			var random = new System.Random(DecorSeed + 1);
			string[] rocks =
			{
				"Rock_2_A_Color1", "Rock_2_C_Color1", "Rock_3_B_Color1", "Rock_3_E_Color1", "Rock_2_F_Color1",
				"Rock_3_H_Color1"
			};
			for (float x = 0.6f; x < Size; x += 1.5f)
			{
				if (x > 32.4f && x < 36.6f)
				{
					continue;
				}
				float height = 1.5f + (float)random.NextDouble() * 1.4f;
				Model(
					ValleyAssets.KayForest + rocks[random.Next(rocks.Length)] + ".fbx",
					ridge.transform,
					_assets.Forest,
					height,
					new Vector3(x, 0f, 33.5f + ((float)random.NextDouble() - 0.5f) * 0.8f),
					random.Next(360)
				);
			}

			var wall = new GameObject("WestStoneWall");
			for (float z = 12f; z < 31f; z += 1.6f)
			{
				Model(
					ValleyAssets.KayForest + rocks[random.Next(rocks.Length)] + ".fbx",
					wall.transform,
					_assets.Forest,
					1.1f + (float)random.NextDouble() * 0.6f,
					new Vector3(5f, 0f, z),
					random.Next(360)
				);
			}
			Wall(wall.transform, "Collider", new Vector3(5f, 1f, 21.5f), new Vector3(1.2f, 2f, 20f));
			KeepOut.Add((new Vector2(5f, 21.5f), 1.5f));
		}

		private static void BuildPois()
		{
			var pois = new GameObject("POI");
			Transform root = pois.transform;
			Paths.Add((A, R1));
			Paths.Add((R1, C));
			Paths.Add((C, L));
			Paths.Add((L, G));
			Paths.Add((G, R3));
			Paths.Add((R3, S));
			Paths.Add((S, H));
			Paths.Add((C, R2));
			Paths.Add((R2, L));

			// A: permanent starter spark and checkpoint.
			GameObject start = Child(root, "A_StarterSpark", At(A));
			MeshObject(
				start.transform,
				"Pedestal",
				_assets.Cylinder,
				_assets.Stone,
				new Vector3(0f, 0.15f, 0f),
				new Vector3(0.9f, 0.15f, 0.9f)
			);
			GameObject crystal = MeshObject(
				start.transform,
				"Spark",
				_assets.EmberMesh,
				_assets.Spark,
				new Vector3(0f, 0.35f, 0f),
				Vector3.one * 0.7f,
				false
			);
			GameObject flame = _assets.FlameRig(crystal.transform, 0.6f, 6.5f, 4.5f);
			flame.transform.localPosition = new Vector3(0f, 0.6f, 0f);
			start.AddComponent<CapsuleCollider>().radius = 0.45f;
			var starter = start.AddComponent<HeatEmitter>();
			Set(starter, "_kind", HeatEmitterKind.Starter);
			Set(starter, "_flame", flame);
			Set(starter, "_light", flame.GetComponentInChildren<Light>());
			Set(starter, "_lightIntensity", 4.5f);
			KeepOut.Add((A, 4f));

			// Resource nodes. Yields follow the minimum-route accounting with spare.
			Node(root, ResourceNodeIds.Valley.R1WoodA, ItemIds.Wood, 3, new Vector2(13f, 11.5f));
			Node(root, ResourceNodeIds.Valley.R1WoodB, ItemIds.Wood, 3, new Vector2(15.5f, 11f));
			Node(root, ResourceNodeIds.Valley.R1WoodC, ItemIds.Wood, 3, new Vector2(16.5f, 8f));
			Node(root, ResourceNodeIds.Valley.R1WoodD, ItemIds.Wood, 3, new Vector2(13f, 5.5f));
			Node(root, ResourceNodeIds.Valley.R1StoneA, ItemIds.Stone, 4, new Vector2(17.5f, 10.5f));
			Node(root, ResourceNodeIds.Valley.R1StoneB, ItemIds.Stone, 4, new Vector2(15f, 6f));
			KeepOut.Add((R1, 4.5f));

			Node(root, ResourceNodeIds.Valley.CWoodA, ItemIds.Wood, 4, new Vector2(19.5f, 18f));
			Node(root, ResourceNodeIds.Valley.CWoodB, ItemIds.Wood, 4, new Vector2(27f, 22.5f));
			Node(root, ResourceNodeIds.Valley.CStoneA, ItemIds.Stone, 2, new Vector2(20.5f, 23f));
			Node(root, ResourceNodeIds.Valley.CStoneB, ItemIds.Stone, 2, new Vector2(26.5f, 17f));
			Node(root, ResourceNodeIds.Valley.CResinA, ItemIds.Resin, 2, new Vector2(22.5f, 19f));
			Node(root, ResourceNodeIds.Valley.CResinB, ItemIds.Resin, 2, new Vector2(24.5f, 19.5f));
			Node(root, ResourceNodeIds.Valley.CResinC, ItemIds.Resin, 2, new Vector2(23f, 17.5f));
			KeepOut.Add((C, 5.5f));

			Node(root, ResourceNodeIds.Valley.R2WoodA, ItemIds.Wood, 2, new Vector2(41.5f, 16f));
			Node(root, ResourceNodeIds.Valley.R2WoodB, ItemIds.Wood, 2, new Vector2(44.5f, 18.5f));
			Node(root, ResourceNodeIds.Valley.R2Stone, ItemIds.Stone, 3, new Vector2(43f, 14.5f));
			KeepOut.Add((R2, 3.5f));

			Node(root, ResourceNodeIds.Valley.LWoodA, ItemIds.Wood, 2, new Vector2(30.5f, 27f));
			Node(root, ResourceNodeIds.Valley.LWoodB, ItemIds.Wood, 2, new Vector2(37.5f, 27f));
			Node(root, ResourceNodeIds.Valley.LStoneA, ItemIds.Stone, 2, new Vector2(31f, 30.5f));
			Node(root, ResourceNodeIds.Valley.LStoneB, ItemIds.Stone, 2, new Vector2(37f, 30.5f));
			KeepOut.Add((L, 4.5f));

			Node(root, ResourceNodeIds.Valley.R3WoodA, ItemIds.Wood, 2, new Vector2(21.5f, 44.5f));
			Node(root, ResourceNodeIds.Valley.R3WoodB, ItemIds.Wood, 2, new Vector2(25.5f, 41.5f));
			Node(root, ResourceNodeIds.Valley.R3StoneA, ItemIds.Stone, 2, new Vector2(20.5f, 41f));
			Node(root, ResourceNodeIds.Valley.R3StoneB, ItemIds.Stone, 2, new Vector2(24.5f, 45.5f));
			Node(root, ResourceNodeIds.Valley.R3ResinA, ItemIds.Resin, 1, new Vector2(27.5f, 45.5f));
			Node(root, ResourceNodeIds.Valley.R3ResinB, ItemIds.Resin, 1, new Vector2(29f, 44f));
			Node(root, ResourceNodeIds.Valley.R3ResinC, ItemIds.Resin, 1, new Vector2(27f, 43f));
			BuildRuin(root, R3 + new Vector2(-3f, 3f));
			KeepOut.Add((R3, 5f));
			KeepOut.Add((new Vector2(28f, 44.5f), 2.5f));

			Node(root, ResourceNodeIds.Valley.HWood, ItemIds.Wood, 2, new Vector2(47.5f, 51f));

			// G: frozen gate.
			GameObject gate = Child(root, "G_FrozenGate", At(G));
			GameObject ice = Child(gate.transform, "Ice");
			var random = new System.Random(DecorSeed + 7);
			for (int i = 0; i < 9; i++)
			{
				float x = -1.3f + i * 0.33f;
				float h = 1.2f + (float)random.NextDouble() * 1.2f;
				GameObject shard = MeshObject(
					ice.transform,
					"Shard" + i,
					_assets.Cube,
					_assets.Ice,
					new Vector3(x, h * 0.5f, ((float)random.NextDouble() - 0.5f) * 0.5f),
					new Vector3(0.45f, h, 0.45f)
				);
				shard.transform.localRotation = Quaternion.Euler(
					((float)random.NextDouble() - 0.5f) * 20f,
					random.Next(90),
					((float)random.NextDouble() - 0.5f) * 20f
				);
			}
			var blocker = gate.AddComponent<BoxCollider>();
			blocker.center = new Vector3(0f, 1.25f, 0f);
			blocker.size = new Vector3(3.2f, 2.5f, 1.4f);
			var frozen = gate.AddComponent<FrozenGate>();
			Set(frozen, "_controlCells", new List<Vector2Int> { new(33, 33), new(34, 33), new(35, 33) });
			Set(frozen, "_ice", ice.transform);
			Set(frozen, "_blocker", blocker);
			for (int side = -1; side <= 1; side += 2)
			{
				Model(
					ValleyAssets.KayForest + "Rock_2_B_Color1.fbx",
					gate.transform,
					_assets.Forest,
					3.2f,
					new Vector3(side * 2.1f, 0f, 0f),
					side * 40f
				);
			}
			KeepOut.Add((G, 3.5f));

			// S: ember seed.
			GameObject seed = Child(root, "S_EmberSeed", At(S));
			MeshObject(
				seed.transform,
				"Pedestal",
				_assets.Cylinder,
				_assets.Rune,
				new Vector3(0f, 0.3f, 0f),
				new Vector3(0.7f, 0.3f, 0.7f)
			);
			GameObject gem = MeshObject(
				seed.transform,
				"Seed",
				_assets.Sphere,
				_assets.Seed,
				new Vector3(0f, 0.85f, 0f),
				new Vector3(0.3f, 0.4f, 0.3f),
				false
			);
			var seedLight = Child(gem.transform, "Light").AddComponent<Light>();
			seedLight.type = LightType.Point;
			seedLight.color = new Color(1f, 0.75f, 0.35f);
			seedLight.range = 4f;
			seedLight.intensity = 2f;
			var seedCollider = seed.AddComponent<CapsuleCollider>();
			seedCollider.radius = 0.4f;
			seedCollider.height = 1.2f;
			seedCollider.center = new Vector3(0f, 0.6f, 0f);
			seed.AddComponent<SeedPickup>();
			KeepOut.Add((S, 3.5f));

			// H: ancient hearth.
			GameObject hearth = Child(root, "H_AncientHearth", At(H));
			for (int i = 0; i < 10; i++)
			{
				float angle = i * Mathf.PI * 2f / 10f;
				Model(
					ValleyAssets.KayForest + "Rock_1_E_Color1.fbx",
					hearth.transform,
					_assets.Forest,
					0.5f,
					new Vector3(Mathf.Cos(angle) * 2f, 0f, Mathf.Sin(angle) * 2f),
					i * 33f
				);
			}
			MeshObject(
				hearth.transform,
				"Pedestal",
				_assets.Cylinder,
				_assets.Rune,
				new Vector3(0f, 0.25f, 0f),
				new Vector3(1.4f, 0.25f, 1.4f)
			);
			var runes = new List<Renderer>();
			for (int i = 0; i < 4; i++)
			{
				float angle = (i * 90f + 45f) * Mathf.Deg2Rad;
				GameObject pillar = MeshObject(
					hearth.transform,
					"RunePillar" + i,
					_assets.Cylinder,
					_assets.Rune,
					new Vector3(Mathf.Cos(angle) * 2.9f, 1.1f, Mathf.Sin(angle) * 2.9f),
					new Vector3(0.45f, 1.1f, 0.45f)
				);
				runes.Add(pillar.GetComponent<Renderer>());
				var pillarCollider = pillar.AddComponent<CapsuleCollider>();
				pillarCollider.radius = 0.5f;
				pillarCollider.height = 2f;
			}
			GameObject hearthFlame = _assets.FlameRig(hearth.transform, 1.8f, 15f, 8f);
			hearthFlame.transform.localPosition = new Vector3(0f, 0.5f, 0f);
			var hearthCollider = hearth.AddComponent<BoxCollider>();
			hearthCollider.center = new Vector3(0f, 0.4f, 0f);
			hearthCollider.size = new Vector3(2.6f, 0.8f, 2.6f);
			var hearthEmitter = hearth.AddComponent<HeatEmitter>();
			Set(hearthEmitter, "_kind", HeatEmitterKind.AncientHearth);
			Set(hearthEmitter, "_flame", hearthFlame);
			Set(hearthEmitter, "_light", hearthFlame.GetComponentInChildren<Light>());
			Set(hearthEmitter, "_lightIntensity", 8f);
			ParticleSystem burst = _assets.Particles(
				hearth.transform,
				"AwakenBurst",
				new Color(1f, 0.7f, 0.3f),
				0f,
				2f,
				0.25f,
				4f
			);
			ParticleSystem.EmissionModule emission = burst.emission;
			emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 120) });
			ParticleSystem.MainModule main = burst.main;
			main.playOnAwake = false;
			main.loop = false;
			var ancient = hearth.AddComponent<AncientHearth>();
			Set(ancient, "_runes", runes);
			Set(ancient, "_awakenBurst", burst);
			KeepOut.Add((H, 5f));
		}

		private static void BuildRuin(Transform root, Vector2 center)
		{
			GameObject ruin = Child(root, "R3_Ruin", At(center));
			float[] heights = { 2.2f, 1.1f, 1.7f, 0.6f };
			for (int i = 0; i < heights.Length; i++)
			{
				float angle = i * 70f * Mathf.Deg2Rad;
				GameObject column = MeshObject(
					ruin.transform,
					"Column" + i,
					_assets.Cylinder,
					_assets.Rune,
					new Vector3(Mathf.Cos(angle) * 1.6f, heights[i] * 0.5f, Mathf.Sin(angle) * 1.6f),
					new Vector3(0.5f, heights[i] * 0.5f, 0.5f)
				);
				var collider = column.AddComponent<CapsuleCollider>();
				collider.radius = 0.5f;
			}
			KeepOut.Add((center, 2.5f));
		}

		private static void Node(Transform root, string id, string item, int yield, Vector2 position)
		{
			GameObject node = Child(root, "Node_" + id, At(position));
			GameObject visual = Child(node.transform, "Visual");
			float yaw = Mathf.Abs(id.GetHashCode() % 360);
			Collider collider;
			switch (item)
			{
				case ItemIds.Wood:
					Model(
						ValleyAssets.KayResources + "Wood_Log_Stack.fbx",
						visual.transform,
						_assets.ResourcesMat,
						0.55f,
						Vector3.zero,
						yaw
					);
					collider = node.AddComponent<BoxCollider>();
					((BoxCollider)collider).size = new Vector3(0.9f, 0.6f, 0.9f);
					((BoxCollider)collider).center = new Vector3(0f, 0.3f, 0f);
					break;

				case ItemIds.Stone:
					Model(
						ValleyAssets.KayResources + "Stone_Chunks_Large.fbx",
						visual.transform,
						_assets.ResourcesMat,
						0.5f,
						Vector3.zero,
						yaw
					);
					collider = node.AddComponent<BoxCollider>();
					((BoxCollider)collider).size = new Vector3(0.9f, 0.5f, 0.9f);
					((BoxCollider)collider).center = new Vector3(0f, 0.25f, 0f);
					break;

				default:
					Model(
						ValleyAssets.KayForest + "Bush_2_A_Color1.fbx",
						visual.transform,
						_assets.Forest,
						0.9f,
						Vector3.zero,
						yaw
					);
					collider = node.AddComponent<CapsuleCollider>();
					((CapsuleCollider)collider).radius = 0.45f;
					((CapsuleCollider)collider).center = new Vector3(0f, 0.45f, 0f);
					break;
			}
			var resource = node.AddComponent<ResourceNode>();
			ResourceTuning(item, out float respawn, out bool thaw);
			Set(resource, "_placementId", id);
			Set(resource, "_itemId", item);
			Set(resource, "_yield", yield);
			Set(resource, "_respawnSeconds", respawn);
			Set(resource, "_requiresThaw", thaw);
			Set(resource, "_visual", visual);
			KeepOut.Add((position, 1.2f));
		}

		private static void ResourceTuning(string item, out float respawn, out bool thaw)
		{
			respawn = item switch
			{
				ItemIds.Stone => 180f,
				ItemIds.Resin => 90f,
				_ => 120f
			};
			thaw = item == ItemIds.Resin;
		}

		private static PlayerController BuildPlayer(out Camera camera)
		{
			var root = new GameObject("Ember");
			root.transform.position = At(A + new Vector2(0f, 2f));
			var body = root.AddComponent<Rigidbody>();
			body.mass = 1f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
			body.collisionDetectionMode = CollisionDetectionMode.Continuous;
			var capsule = root.AddComponent<CapsuleCollider>();
			capsule.center = new Vector3(0f, 0.4f, 0f);
			capsule.height = 0.8f;
			capsule.radius = 0.3f;
			var character = root.AddComponent<TopDownCharacter>();
			Set(character, "_moveSpeed", _assets.Tuning.Player.SpeedMps);

			GameObject visual = Child(root.transform, "Visual");
			GameObject emberBody = MeshObject(
				visual.transform,
				"Body",
				_assets.EmberMesh,
				_assets.Ember,
				Vector3.zero,
				Vector3.one
			);
			var eyes = new List<Transform>();
			for (int side = -1; side <= 1; side += 2)
			{
				eyes.Add(
					MeshObject(
						visual.transform,
						side < 0 ? "EyeL" : "EyeR",
						_assets.Sphere,
						_assets.Eye,
						new Vector3(side * 0.11f, 0.42f, 0.3f),
						new Vector3(0.08f, 0.12f, 0.06f),
						false
					).transform
				);
			}
			var glow = Child(visual.transform, "Glow", new Vector3(0f, 0.5f, 0f)).AddComponent<Light>();
			glow.type = LightType.Point;
			glow.range = 3.5f;
			glow.intensity = 2f;
			glow.shadows = LightShadows.None;
			var emberVisual = visual.AddComponent<EmberVisual>();
			Set(emberVisual, "_body", emberBody.GetComponent<Renderer>());
			Set(emberVisual, "_eyes", eyes);
			Set(emberVisual, "_glow", glow);

			ParticleSystem pulse = _assets.Particles(
				root.transform,
				"PulseBurst",
				new Color(1f, 0.65f, 0.25f),
				0f,
				0.8f,
				0.2f,
				4f
			);
			pulse.transform.localPosition = new Vector3(0f, 0.3f, 0f);
			ParticleSystem.ShapeModule shape = pulse.shape;
			shape.shapeType = ParticleSystemShapeType.Sphere;
			shape.radius = 0.3f;
			ParticleSystem.EmissionModule emission = pulse.emission;
			emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 60) });
			ParticleSystem.MainModule main = pulse.main;
			main.playOnAwake = false;
			main.loop = false;

			// Camera rig from the TopDown kit: StrategyCamera + follow, orthographic per the art recipe.
			var cameraGo = new GameObject("MainCamera") { tag = "MainCamera" };
			camera = cameraGo.AddComponent<Camera>();
			camera.orthographic = true;
			camera.orthographicSize = 6.5f;
			camera.nearClipPlane = 0.3f;
			camera.farClipPlane = 120f;
			camera.clearFlags = CameraClearFlags.SolidColor;
			camera.backgroundColor = VeilColor;
			var cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>();
			cameraData.renderPostProcessing = true;
			cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
			cameraGo.AddComponent<AudioListener>();
			var rig = cameraGo.AddComponent<StrategyCamera>();
			Vector3 focus = root.transform.position;
			Set(rig, "_mapBounds", new Rect(0f, 0f, Size, Size));
			Set(rig, "_minimumDistance", 10f);
			Set(rig, "_maximumDistance", 50f);
			Set(rig, "_focus", focus);
			Set(rig, "_distance", 30f);
			Set(rig, "_pitch", 55f);
			Set(rig, "_yaw", 45f);
			Quaternion rotation = Quaternion.Euler(55f, 45f, 0f);
			cameraGo.transform.SetPositionAndRotation(focus - rotation * Vector3.forward * 30f, rotation);
			var follow = cameraGo.AddComponent<TopDownFollowCamera>();
			Set(follow, "_target", root.transform);
			Set(follow, "_smoothSeconds", 0.2f);
			var occlusion = cameraGo.AddComponent<CameraOcclusionPresenter>();
			Set(occlusion, "_camera", camera);
			Set(occlusion, "_followCamera", follow);

			var player = root.AddComponent<PlayerController>();
			Set(player, "_camera", camera);
			Set(player, "_visual", emberVisual);
			Set(player, "_lootBagPrefab", _assets.LootPrefab);
			Set(player, "_pulseBurst", pulse);
			var build = root.AddComponent<BuildController>();
			Set(build, "_buildables", new List<Object> { _assets.Campfire, _assets.Lantern });
			Set(build, "_ghostMaterial", _assets.Ghost);
			return player;
		}

		private static void BuildSpawner()
		{
			var spawnerGo = new GameObject("MoteSpawner");
			var points = new List<Object>();
			Vector2[] positions =
				{ new(29f, 38f), new(40f, 40f), new(47f, 24f), new(28f, 27f), new(50f, 43f), new(15f, 26f) };
			foreach (Vector2 p in positions)
			{
				points.Add(Child(spawnerGo.transform, $"Point_{p.x}_{p.y}", At(p)).transform);
			}
			var spawner = spawnerGo.AddComponent<MoteSpawner>();
			Set(spawner, "_prefab", _assets.MotePrefab);
			Set(spawner, "_points", points);
		}

		private static void BuildPresenters(Light sun, PlayerController player, Camera camera)
		{
			var presenters = new GameObject("Presenters");
			presenters.AddComponent<SnowMaskPresenter>();
			var atmosphere = presenters.AddComponent<AtmospherePresenter>();
			ParticleSystem snow = _assets.Particles(
				presenters.transform,
				"Snowfall",
				new Color(1f, 1f, 1f, 0.9f),
				25f,
				7f,
				0.12f,
				0f
			);
			snow.transform.rotation = Quaternion.identity;
			ParticleSystem.MainModule main = snow.main;
			main.maxParticles = 4000;
			main.gravityModifier = 0f;
			ParticleSystem.ShapeModule shape = snow.shape;
			shape.shapeType = ParticleSystemShapeType.Box;
			shape.scale = new Vector3(44f, 1f, 44f);
			ParticleSystem.VelocityOverLifetimeModule velocity = snow.velocityOverLifetime;
			velocity.enabled = true;
			velocity.space = ParticleSystemSimulationSpace.World;
			velocity.x = 0.3f;
			velocity.y = -1.6f;
			velocity.z = 0.2f;
			Set(atmosphere, "_sun", sun);
			Set(atmosphere, "_snowfall", snow);
			Set(atmosphere, "_follow", player.transform);
			Set(atmosphere, "_camera", camera);
			Set(atmosphere, "_nightVolume", _volumes[1]);
			Set(atmosphere, "_stormVolume", _volumes[2]);
			// Day is a dim blue hour, dusk a brief rose tint, night a cold moon (VISUAL_DIRECTION §3–4).
			Set(
				atmosphere,
				"_sunColor",
				Gradient(
					(0f, new Color(0.86f, 0.78f, 0.82f)),
					(0.12f, new Color(0.9f, 0.92f, 1f)),
					(0.4f, new Color(0.9f, 0.91f, 1f)),
					(0.48f, new Color(0.95f, 0.7f, 0.68f)),
					(0.56f, new Color(0.5f, 0.6f, 0.92f)),
					(0.94f, new Color(0.5f, 0.6f, 0.92f)),
					(1f, new Color(0.86f, 0.78f, 0.82f))
				)
			);
			Set(
				atmosphere,
				"_ambientColor",
				Gradient(
					(0f, new Color(0.36f, 0.38f, 0.48f)),
					(0.12f, new Color(0.4f, 0.44f, 0.53f)),
					(0.42f, new Color(0.38f, 0.41f, 0.5f)),
					(0.56f, new Color(0.11f, 0.15f, 0.27f)),
					(0.94f, new Color(0.11f, 0.15f, 0.27f)),
					(1f, new Color(0.3f, 0.34f, 0.48f))
				)
			);
			Set(
				atmosphere,
				"_sunIntensity",
				new AnimationCurve(
					new Keyframe(0f, 0.5f),
					new Keyframe(0.12f, 0.8f),
					new Keyframe(0.4f, 0.78f),
					new Keyframe(0.5f, 0.45f),
					new Keyframe(0.56f, 0.3f),
					new Keyframe(0.94f, 0.3f),
					new Keyframe(1f, 0.5f)
				)
			);
			Set(atmosphere, "_fogClear", VeilColor);
			Set(atmosphere, "_fogNight", new Color(0.12f, 0.16f, 0.27f));
			Set(atmosphere, "_fogStorm", new Color(0.72f, 0.78f, 0.86f));
		}

		private static void BuildHud()
		{
			var hudGo = new GameObject("Hud");
			var document = hudGo.AddComponent<UIDocument>();
			document.panelSettings = _assets.HudPanel;
			document.visualTreeAsset = _assets.HudTree;
			hudGo.AddComponent<GameHud>();
		}

		/// <summary>Seeded decor outside paths and POI clearings. Trees block, so the route stays readable.</summary>
		private static void BuildDecor()
		{
			var random = new System.Random(DecorSeed);
			string[] pines =
			{
				"Tree_1_A_Color1", "Tree_1_B_Color1", "Tree_2_A_Color1", "Tree_2_C_Color1", "Tree_3_A_Color1",
				"Tree_4_A_Color1"
			};
			string[] bare =
				{ "Tree_Bare_1_A_Color1", "Tree_Bare_1_B_Color1", "Tree_Bare_2_A_Color1", "Tree_Bare_2_B_Color1" };
			string[] rocks = { "Rock_1_F_Color1", "Rock_1_H_Color1", "Rock_3_C_Color1", "Rock_3_J_Color1" };
			var placed = new List<Vector2>();
			int trees = 0;
			for (int attempt = 0; attempt < 4000 && trees < 230; attempt++)
			{
				var p = new Vector2(
					(float)random.NextDouble() * (Size + 16f) - 8f,
					(float)random.NextDouble() * (Size + 16f) - 8f
				);
				bool outside = p.x < 0.5f || p.y < 0.5f || p.x > Size - 0.5f || p.y > Size - 0.5f;
				if (!outside && (Blocked(p, 2.6f) || Mathf.Abs(p.y - 33.5f) < 1.8f))
				{
					continue;
				}
				if (placed.Exists(q => (q - p).sqrMagnitude < 2.6f * 2.6f))
				{
					continue;
				}
				placed.Add(p);
				bool isBare = random.NextDouble() < 0.5;
				string model = isBare ? bare[random.Next(bare.Length)] : pines[random.Next(pines.Length)];
				float height = isBare
					? 2.6f + (float)random.NextDouble() * 1.4f
					: 3.2f + (float)random.NextDouble() * 2.2f;
				GameObject tree = Model(
					ValleyAssets.KayForest + model + ".fbx",
					_decor,
					_assets.Forest,
					height,
					new Vector3(p.x, 0f, p.y),
					random.Next(360)
				);
				tree.name = "Tree_" + trees;
				if (!outside)
				{
					var trunk = tree.AddComponent<CapsuleCollider>();
					float scale = Mathf.Max(0.0001f, tree.transform.lossyScale.y);
					trunk.radius = 0.35f / scale;
					trunk.height = 2f / scale;
					trunk.center = new Vector3(0f, 1f / scale, 0f);
					Renderer[] renderers = tree.GetComponentsInChildren<Renderer>(true);
					CameraOcclusionTarget target = tree.AddComponent<CameraOcclusionTarget>();
					Set(target, "_renderers", renderers.Cast<Object>().ToList());
					if (renderers.Length > 0)
					{
						Bounds bounds = renderers[0].bounds;
						for (int rendererIndex = 1; rendererIndex < renderers.Length; rendererIndex++)
						{
							bounds.Encapsulate(renderers[rendererIndex].bounds);
						}
						AddOcclusionVolume(tree.transform, bounds);
					}
				}
				trees++;
			}
			for (int i = 0, rocksPlaced = 0; i < 600 && rocksPlaced < 45; i++)
			{
				var p = new Vector2((float)random.NextDouble() * Size, (float)random.NextDouble() * Size);
				if (Blocked(p, 1.6f) || placed.Exists(q => (q - p).sqrMagnitude < 2f))
				{
					continue;
				}
				placed.Add(p);
				Model(
					ValleyAssets.KayForest + rocks[random.Next(rocks.Length)] + ".fbx",
					_decor,
					_assets.Forest,
					0.25f + (float)random.NextDouble() * 0.35f,
					new Vector3(p.x, 0f, p.y),
					random.Next(360)
				);
				rocksPlaced++;
			}
		}

		private static void AddOcclusionVolume(Transform parent, Bounds bounds)
		{
			var volume = new GameObject("CameraOcclusionVolume");
			volume.layer = LayerMask.NameToLayer("Ignore Raycast");
			volume.transform.SetParent(parent, false);
			volume.transform.localPosition = parent.InverseTransformPoint(bounds.center);
			Vector3 scale = parent.lossyScale;
			var collider = volume.AddComponent<BoxCollider>();
			collider.size = new Vector3(bounds.size.x / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
				bounds.size.y / Mathf.Max(0.0001f, Mathf.Abs(scale.y)),
				bounds.size.z / Mathf.Max(0.0001f, Mathf.Abs(scale.z)));
			collider.isTrigger = true;
		}

		private static bool Blocked(Vector2 p, float pathClearance)
		{
			foreach ((Vector2 center, float radius) in KeepOut)
			{
				if ((p - center).sqrMagnitude < (radius + 1f) * (radius + 1f))
				{
					return true;
				}
			}
			foreach ((Vector2 a, Vector2 b) in Paths)
			{
				Vector2 ab = b - a;
				float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
				if ((a + ab * t - p).sqrMagnitude < pathClearance * pathClearance)
				{
					return true;
				}
			}
			return false;
		}

		private static Gradient Gradient(params (float time, Color color)[] keys)
		{
			var colorKeys = new GradientColorKey[keys.Length];
			for (int i = 0; i < keys.Length; i++)
			{
				colorKeys[i] = new GradientColorKey(keys[i].color, keys[i].time);
			}
			var gradient = new Gradient();
			gradient.SetKeys(colorKeys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
			return gradient;
		}

		private static Vector3 At(Vector2 xz) => new(xz.x, 0f, xz.y);
	}
}