using LastEmber.Core;
using UnityEditor;
using UnityEngine;
using static LastEmber.Editor.Generation.BuilderUtility;

namespace LastEmber.Editor.Generation
{
	public static class EmberTuningAssetsBuilder
	{
		private const string SettingsPath = "Assets/_Project/Settings/Gameplay/";

		public static void BuildAll()
		{
			BuildValleyProfile();
			BuildRoadsProfile();
			AssetDatabase.SaveAssets();
		}

		public static EmberTuning BuildValleyProfile() => Build("EmberTuning_P0", "P0", roads: false);

		public static EmberTuning BuildRoadsProfile() => Build("EmberTuning_Roads", "Roads", roads: true);

		private static EmberTuning Build(string assetName, string profileId, bool roads)
		{
			EmberTuning tuning = GetOrCreate(SettingsPath + assetName + ".asset", ScriptableObject.CreateInstance<EmberTuning>);
			tuning.TuningVersion = roads ? "roads-p0-r04" : "p0-08-v1";
			string worldPath = SettingsPath + "WorldTuning_" + profileId + ".asset";
			bool newWorldTuning = tuning.World == null && AssetDatabase.LoadAssetAtPath<WorldTuning>(worldPath) == null;
			tuning.World = Group(tuning.World, "WorldTuning", profileId);
			tuning.Player = Group(tuning.Player, "PlayerTuning", profileId);
			tuning.Heat = Group(tuning.Heat, "HeatTuning", profileId);
			tuning.Weather = Group(tuning.Weather, "WeatherTuning", profileId);
			tuning.Sources = Group(tuning.Sources, "SourceTuning", profileId);
			tuning.Enemy = Group(tuning.Enemy, "EnemyTuning", profileId);
			tuning.Forms = Group(tuning.Forms, "FormTuning", profileId);
			tuning.Sanctuary = Group(tuning.Sanctuary, "SanctuaryTuning", profileId);
			tuning.Inventory = Group(tuning.Inventory, "InventoryTuning", profileId);
			tuning.Forms.Value ??= new FormTuningSettings();

			if (tuning.World.ProfileA == null)
			{
				tuning.World.ProfileA = new ColdProfile();
			}
			if (tuning.World.ProfileB == null)
			{
				tuning.World.ProfileB = new ColdProfile { ColdRate = 4f, StormRate = 6f, WarmRecovery = 8f };
			}
			tuning.World.WorldSeed = roads ? 5011 : 42;
			tuning.World.WorldSize = new Vector2Int(64, 64);
			if (newWorldTuning)
			{
				float half = RoadsArtLabBuilder.WorldHalf;
				tuning.World.RegionBounds = roads
					? new Rect(-half, -half, half * 2f, half * 2f)
					: new Rect(0f, 0f, tuning.World.WorldSize.x, tuning.World.WorldSize.y);
			}
			tuning.World.ActiveProfile = roads ? ColdProfileId.A_Original : ColdProfileId.B_Experiment;
			if (roads)
			{
				tuning.World.ProfileA.ColdRate = 0f;
				tuning.World.ProfileA.StormRate = 0f;
				tuning.World.ProfileA.WarmRecovery = 5f;
				tuning.World.ProfileB.ColdRate = 0f;
				tuning.World.ProfileB.StormRate = 0f;
				tuning.World.ProfileB.WarmRecovery = 5f;

				tuning.Player.ImpulseCostWarmth = 0f;
				tuning.Player.ImpulseCooldownSeconds = 5f;
				tuning.Player.ImpulseDurationSeconds = 1f;
				tuning.Player.AttackDamage = 18f;
				tuning.Player.AttackCooldownSeconds = 0.65f;

				tuning.Weather.EarliestStormSeconds = float.MaxValue;
				tuning.Weather.StormRepeatSeconds = float.MaxValue;
				tuning.Weather.StartSeconds = 270f;
				tuning.Forms.Value.Rules = FormRuleSet.Roads;
				tuning.Forms.Value.StartForm = PlayerForm.Human;
				tuning.Inventory.DeathDropFraction = 0f;
			}

			tuning.ValidateRequiredReferences();
			EditorUtility.SetDirty(tuning.World);
			EditorUtility.SetDirty(tuning.Player);
			EditorUtility.SetDirty(tuning.Heat);
			EditorUtility.SetDirty(tuning.Weather);
			EditorUtility.SetDirty(tuning.Sources);
			EditorUtility.SetDirty(tuning.Enemy);
			EditorUtility.SetDirty(tuning.Forms);
			EditorUtility.SetDirty(tuning.Sanctuary);
			EditorUtility.SetDirty(tuning.Inventory);
			EditorUtility.SetDirty(tuning);
			return tuning;
		}

		private static T Group<T>(T current, string typeName, string profileId) where T : ScriptableObject =>
			current != null ? current : GetOrCreate(SettingsPath + typeName + "_" + profileId + ".asset", ScriptableObject.CreateInstance<T>);
	}
}