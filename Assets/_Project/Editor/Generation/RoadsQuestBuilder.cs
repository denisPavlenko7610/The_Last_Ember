using System.Collections.Generic;
using System.Linq;
using LastEmber.Core;
using LastEmber.ArtLab;
using LastEmber.Gameplay;
using LastEmber.UI;
using UnityEditor;
using UnityEngine;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// Q01 "Lost Crossing" authoring for the Roads slice (R04, GDD §16, Narrative 02): the quest asset, the broken
	/// crossing with its blocker, the stone slab cache, the night echo and its trace, and the repair mechanism. Every
	/// object reads its state from the quest stage; nothing is hidden or shown by script outside these components.
	/// </summary>
	public static partial class RoadsArtLabBuilder
	{
		public const string CrossingQuestPath = "Assets/_Project/Settings/Quests/Q01_LostCrossing.asset";

		// Near (house) bank of the stream; the slab sits south of the road, the mechanism at the bridge's west end.
		private static readonly Vector3 SlabPosition = new(7.0f, 0f, -1.0f);
		private static readonly Vector3 MechanismPosition = new(6.3f, 0f, 3.4f);
		private static readonly Vector3[] EchoRoute =
		{
			new(-4f, 0f, -0.7f), new(3f, 0f, 0.9f), new(6.4f, 0f, 1.3f), new(7.0f, 0f, -0.3f)
		};

		private const int Available = 0;
		private const int Remembered = 1;
		private const int PartObtained = 2;
		private const int Restored = 3;

		private static QuestDefinition BuildCrossingQuest()
		{
			EnsureFolder("Assets/_Project/Settings/Quests");
			QuestDefinition quest = GetOrCreate(CrossingQuestPath, ScriptableObject.CreateInstance<QuestDefinition>);
			quest.Id = QuestIds.LostCrossing;
			quest.TitleKey = "quest.q01.title";
			quest.CompletedKey = "quest.q01.done";
			quest.Stages = new[]
			{
				new QuestStage { Id = QuestStageIds.Available, ObjectiveKey = "quest.q01.obj_echo", DawnKey = "quest.q01.repeat" },
				new QuestStage { Id = QuestStageIds.Remembered, ObjectiveKey = "quest.q01.obj_cache", DawnKey = "ui.info.dawn_marked" },
				new QuestStage { Id = QuestStageIds.PartObtained, ObjectiveKey = "quest.q01.obj_repair" },
				new QuestStage { Id = QuestStageIds.Restored }
			};
			EditorUtility.SetDirty(quest);
			return quest;
		}

		private static void BuildCrossing(Kit kit, Transform world, QuestDefinition quest)
		{
			Transform root = new GameObject("Q01_LostCrossing").transform;
			root.SetParent(world, false);
			var views = new List<(GameObject target, int min, int max)>();

			// The authored span appears only after the repair; until then a blocker closes the gap in the stream wall.
			GameObject span = world.Find("Bridge").gameObject;
			views.Add((span, Restored, Restored));
			// The blocker spans the whole gap left in the stream wall (walls stop 3.2 m from the bridge on each side).
			GameObject blocker = Child(root, "CrossingBlocker", new Vector3(BridgePosition.x, 1f, BridgePosition.z));
			blocker.transform.rotation = Quaternion.Euler(0f, -12.4f, 0f);
			blocker.AddComponent<BoxCollider>().size = new Vector3(5.6f, 2f, 7.6f);
			views.Add((blocker, QuestLog.NotStarted, PartObtained));
			// Once restored, rails keep the crossing to the deck instead of the whole gap beside it.
			GameObject rails = Child(root, "BridgeRails", new Vector3(BridgePosition.x, 1f, BridgePosition.z));
			rails.transform.rotation = blocker.transform.rotation;
			float deckHalf = DeckHalfWidth(span.transform, rails.transform);
			foreach (float side in new[] { -1f, 1f })
			{
				float inner = deckHalf;
				const float outer = 3.9f;
				var rail = rails.AddComponent<BoxCollider>();
				rail.size = new Vector3(5.6f, 2f, outer - inner);
				rail.center = new Vector3(0f, 0f, side * (inner + outer) * 0.5f);
			}
			views.Add((rails, Restored, Restored));

			GameObject broken = Child(root, "BrokenCrossing");
			Place(Builder + "bridge.fbx", broken.transform, null, 2.2f, new Vector3(12.9f, -0.35f, 2.85f), -12.4f, false);
			Place(ResourceBits + "Wood_Plank_A.fbx", broken.transform, kit.Resources, 1.4f, new Vector3(7.6f, 0f, 2.2f), 70f, false);
			Place(ResourceBits + "Wood_Plank_C.fbx", broken.transform, kit.Resources, 1.2f, new Vector3(8.0f, 0f, 0.9f), 15f, false);
			Place(Dungeon + "rubble_half.fbx", broken.transform, kit.Dungeon, 0.45f, new Vector3(8.2f, 0f, 1.7f), 40f, true);
			views.Add((broken, QuestLog.NotStarted, PartObtained));

			// Stone slab cache (Retrieve). The remembered mark keeps the place readable by day without the journal.
			GameObject slab = Child(root, "Slab", SlabPosition);
			Place(Dungeon + "floor_tile_large.fbx", slab.transform, kit.Dungeon, 1.7f, Vector3.zero, 18f, false);
			var slabCollider = slab.AddComponent<BoxCollider>();
			slabCollider.isTrigger = true;
			slabCollider.size = new Vector3(1.6f, 0.6f, 1.6f);
			slabCollider.center = new Vector3(0f, 0.3f, 0f);
			var cache = slab.AddComponent<QuestCache>();
			Set(cache, "_quest", quest);
			Set(cache, "_openStage", Remembered);
			Set(cache, "_itemId", ItemIds.BridgePart);
			Set(cache, "_count", 1);
			Set(cache, "_blockedKey", "quest.q01.blocked");
			GameObject mark = Child(slab.transform, "RememberedMark");
			PointLight(mark.transform, "MarkLight", new Vector3(0f, 0.5f, 0f), new Color(0.5f, 0.88f, 1f), 3.2f, 2.2f);
			ParticleSystem markWisps = Particles(mark.transform, "MarkWisps", kit.Wisp, new Color(0.55f, 0.9f, 1f), 6f, 2f, 0.18f, 0.25f);
			ParticleSystem.ShapeModule markShape = markWisps.shape;
			markShape.shapeType = ParticleSystemShapeType.Circle;
			markShape.radius = 0.6f;
			markShape.rotation = new Vector3(90f, 0f, 0f);
			views.Add((mark, Remembered, Remembered));

			// Night echo and the static trace it leaves at the slab (Inspect/Remember).
			GameObject ghost = BuildGhost(kit, root);
			Object.DestroyImmediate(ghost.GetComponent<ArtLabWander>());
			ghost.transform.SetPositionAndRotation(EchoRoute[0], Quaternion.identity);
			GameObject model = ghost.transform.GetChild(0).gameObject;
			var echo = ghost.AddComponent<EchoWalker>();
			Set(echo, "_quest", quest);
			Set(echo, "_stage", Available);
			Set(echo, "_route", EchoRoute.ToList());
			Set(echo, "_speed", 1.1f);
			Set(echo, "_delaySeconds", 4f);
			Set(echo, "_endPauseSeconds", 3f);
			Set(echo, "_visual", model);
			Set(echo, "_animator", model.GetComponent<Animator>());
			Set(echo, "_appearanceCue", AudioAssetsBuilder.EchoAppearsCue());
			model.SetActive(false);

			GameObject trace = BuildTrace(kit, root);
			trace.transform.position = SlabPosition + new Vector3(0f, 0.05f, 0f);
			GameObject traceVisual = Child(trace.transform, "Visual");
			foreach (Transform child in trace.transform.Cast<Transform>().Where(t => t != traceVisual.transform).ToList())
			{
				child.SetParent(traceVisual.transform, true);
			}
			var traceCollider = trace.AddComponent<SphereCollider>();
			traceCollider.isTrigger = true;
			traceCollider.radius = 1.1f;
			var questTrace = trace.AddComponent<QuestTrace>();
			Set(questTrace, "_quest", quest);
			Set(questTrace, "_stage", Available);
			Set(questTrace, "_echo", echo);
			Set(questTrace, "_visual", traceVisual);
			Set(questTrace, "_storyKey", StoryEventIds.BridgeEcho);
			traceVisual.SetActive(false);

			// Repair mechanism at the west end (Restore); its glow marks the objective once the part is in hand.
			GameObject mechanism = Child(root, "Mechanism", MechanismPosition);
			Place(ResourceBits + "Wood_Planks_Stack_Medium.fbx", mechanism.transform, kit.Resources, 0.7f, Vector3.zero, 20f, true);
			Place(Third + "KayKit_RPGToolsBits_1.0_FREE/Assets/fbx(unity)/rope_bundle_A.fbx", mechanism.transform, kit.Resources,
				0.4f, new Vector3(0.7f, 0f, -0.3f), 0f, true);
			var mechanismCollider = mechanism.AddComponent<BoxCollider>();
			mechanismCollider.isTrigger = true;
			mechanismCollider.size = new Vector3(1.8f, 0.8f, 1.6f);
			mechanismCollider.center = new Vector3(0.2f, 0.4f, 0f);
			var site = mechanism.AddComponent<QuestRestoreSite>();
			Set(site, "_quest", quest);
			Set(site, "_repairStage", PartObtained);
			Set(site, "_inspectKey", "quest.q01.start");
			Set(site, "_storyKey", StoryEventIds.BridgeRestored);
			SetCost(site, new ItemStack(ItemIds.Wood, 3), new ItemStack(ItemIds.Stone, 2), new ItemStack(ItemIds.BridgePart, 1));
			GameObject glow = Child(mechanism.transform, "RepairGlow");
			PointLight(glow.transform, "GlowLight", new Vector3(0f, 0.8f, 0f), new Color(1f, 0.72f, 0.38f), 3.5f, 2.4f);
			views.Add((glow, PartObtained, PartObtained));

			var view = root.gameObject.AddComponent<QuestStageView>();
			Set(view, "_quest", quest);
			var serialized = new SerializedObject(view);
			SerializedProperty ranges = serialized.FindProperty("_ranges");
			ranges.arraySize = views.Count;
			for (int i = 0; i < views.Count; i++)
			{
				SerializedProperty range = ranges.GetArrayElementAtIndex(i);
				range.FindPropertyRelative("Target").objectReferenceValue = views[i].target;
				range.FindPropertyRelative("MinStage").intValue = views[i].min;
				range.FindPropertyRelative("MaxStage").intValue = views[i].max;
				// The saved scene opens in the not-started state.
				views[i].target.SetActive(QuestLog.NotStarted >= views[i].min && QuestLog.NotStarted <= views[i].max);
			}
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		/// <summary>Half width of the bridge deck across the road axis of <paramref name="frame"/>, from the mesh bounds.</summary>
		private static float DeckHalfWidth(Transform span, Transform frame)
		{
			float min = float.MaxValue, max = float.MinValue;
			foreach (MeshFilter filter in span.GetComponentsInChildren<MeshFilter>(true))
			{
				Bounds b = filter.sharedMesh.bounds;
				for (int i = 0; i < 8; i++)
				{
					var corner = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
					float z = frame.InverseTransformPoint(filter.transform.TransformPoint(corner)).z;
					min = Mathf.Min(min, z);
					max = Mathf.Max(max, z);
				}
			}
			float half = Mathf.Min(Mathf.Abs(min), Mathf.Abs(max));
			Debug.Log($"[Roads] Bridge deck across the road: {min:F2}..{max:F2} m in the crossing frame.");
			return half;
		}

		private static void SetCost(QuestRestoreSite site, params ItemStack[] cost)
		{
			var serialized = new SerializedObject(site);
			SerializedProperty property = serialized.FindProperty("_cost");
			property.arraySize = cost.Length;
			for (int i = 0; i < cost.Length; i++)
			{
				property.GetArrayElementAtIndex(i).FindPropertyRelative("Id").stringValue = cost[i].Id;
				property.GetArrayElementAtIndex(i).FindPropertyRelative("Count").intValue = cost[i].Count;
			}
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}
	}
}
