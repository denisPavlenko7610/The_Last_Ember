using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using RD.Audio;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Editor
{
	public sealed class ContentValidationReport
	{
		private readonly List<string> _issues = new();

		internal ContentValidationReport(int assetsChecked)
		{
			AssetsChecked = assetsChecked;
		}

		public int AssetsChecked { get; }
		public int DependenciesChecked { get; internal set; }
		public IReadOnlyList<string> Issues => _issues;
		public bool IsValid => _issues.Count == 0;

		internal void Add(string asset, string message) => _issues.Add($"{asset}: {message}");
	}

	public static class ContentValidator
	{
		private const string ProjectRoot = "Assets/_Project";
		private const string LocalizationRoot = ProjectRoot + "/Localization";
		private static readonly string[] RequiredLocales = { "en", "ru", "uk" };

		[MenuItem("Last Ember/Validate Content")]
		public static void ValidateProjectFromMenu()
		{
			ContentValidationReport report = ValidateProject();
			if (report.IsValid)
			{
				Debug.Log($"[Content Validator] PASS: checked {report.AssetsChecked} assets and " +
					$"{report.DependenciesChecked} asset references.");
				return;
			}

			foreach (string issue in report.Issues)
			{
				Debug.LogError($"[Content Validator] {issue}");
			}
			Debug.LogError($"[Content Validator] FAIL: {report.Issues.Count} issue(s) in " +
				$"{report.AssetsChecked} assets.");
		}

		public static ContentValidationReport ValidateProject()
		{
			string[] paths = AssetDatabase.FindAssets("t:ScriptableObject", new[] { ProjectRoot })
				.Select(AssetDatabase.GUIDToAssetPath)
				.Distinct(StringComparer.Ordinal)
				.OrderBy(path => path, StringComparer.Ordinal)
				.ToArray();
			var assets = paths.Select(path => AssetDatabase.LoadAssetAtPath<ScriptableObject>(path))
				.Where(asset => asset != null)
				.ToArray();
			var report = new ContentValidationReport(assets.Length);
			HashSet<string> localizationKeys = ValidateLocalization(report);
			ValidateAssets(assets, localizationKeys, report, checkPersistentReferences: true);
			return report;
		}

		public static ContentValidationReport ValidateAssets(IEnumerable<ScriptableObject> assets,
			IEnumerable<string> localizationKeys = null)
		{
			ScriptableObject[] validAssets = assets?.Where(asset => asset != null).ToArray()
				?? throw new ArgumentNullException(nameof(assets));
			var report = new ContentValidationReport(validAssets.Length);
			HashSet<string> keys = localizationKeys != null
				? new HashSet<string>(localizationKeys.Where(key => !string.IsNullOrWhiteSpace(key)), StringComparer.Ordinal)
				: null;
			ValidateAssets(validAssets, keys, report, checkPersistentReferences: false);
			return report;
		}

		private static void ValidateAssets(IEnumerable<ScriptableObject> assets, HashSet<string> localizationKeys,
			ContentValidationReport report, bool checkPersistentReferences)
		{
			ScriptableObject[] allAssets = assets.ToArray();
			foreach (ScriptableObject asset in allAssets)
			{
				string path = AssetDatabase.GetAssetPath(asset);
				string label = string.IsNullOrEmpty(path) ? asset.name : path;
				ValidateSerializedData(asset, label, report, checkPersistentReferences);
				ValidateKnownAsset(asset, label, localizationKeys, report);
			}

			ValidateUniqueIds(allAssets.OfType<BuildableDefinition>(), asset => asset.Id, "BuildableDefinition", report);
			ValidateUniqueIds(allAssets.OfType<QuestDefinition>(), asset => asset.Id, "QuestDefinition", report);
		}

		private static void ValidateSerializedData(ScriptableObject asset, string label, ContentValidationReport report,
			bool checkPersistentReferences)
		{
			var serialized = new SerializedObject(asset);
			SerializedProperty property = serialized.GetIterator();
			while (property.Next(true))
			{
				if (property.propertyType == SerializedPropertyType.Float &&
					(float.IsNaN(property.floatValue) || float.IsInfinity(property.floatValue)))
				{
					report.Add(label, $"{property.propertyPath} must be a finite number.");
				}

				if (property.propertyType != SerializedPropertyType.ObjectReference)
				{
					continue;
				}

				UnityEngine.Object reference = property.objectReferenceValue;
				if (reference == null)
				{
					if (property.objectReferenceEntityIdValue.IsValid())
					{
						report.Add(label, $"{property.propertyPath} has a missing asset reference.");
					}
					continue;
				}

				report.DependenciesChecked++;
				if (checkPersistentReferences &&
					(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(reference)) || !AssetDatabase.Contains(reference)))
				{
					report.Add(label, $"{property.propertyPath} references an object that is not a persistent asset.");
				}
			}
		}

		private static void ValidateKnownAsset(ScriptableObject asset, string label, HashSet<string> localizationKeys,
			ContentValidationReport report)
		{
			switch (asset)
			{
				case EmberTuning tuning:
					try
					{
						tuning.ValidateRequiredReferences();
					}
					catch (InvalidOperationException exception)
					{
						report.Add(label, exception.Message);
					}
					break;
				case WorldTuning world:
					ValidateWorld(world, label, report);
					break;
				case PlayerTuning player:
					ValidatePlayer(player, label, report);
					break;
				case HeatTuning heat:
					ValidateHeat(heat, label, report);
					break;
				case WeatherTuning weather:
					ValidateWeather(weather, label, report);
					break;
				case SanctuaryTuning sanctuary:
					ValidateSanctuary(sanctuary, label, report);
					break;
				case SourceTuning sources:
					ValidateSources(sources, label, report);
					break;
				case EnemyTuning enemy:
					ValidateEnemy(enemy, label, report);
					break;
				case InventoryTuning inventory:
					ValidateInventory(inventory, label, report);
					break;
				case FormTuning forms:
					ValidateForms(forms, label, report);
					break;
				case BuildableDefinition buildable:
					ValidateBuildable(buildable, label, localizationKeys, report);
					break;
				case QuestDefinition quest:
					ValidateQuest(quest, label, localizationKeys, report);
					break;
				case SoundscapeProfile soundscape:
					ValidateSoundscape(soundscape, label, report);
					break;
			}
		}

		private static void ValidateWorld(WorldTuning tuning, string label, ContentValidationReport report)
		{
			if (tuning.WorldSize.x <= 0 || tuning.WorldSize.y <= 0)
			{
				report.Add(label, "WorldSize dimensions must be positive.");
			}
			if (!tuning.HasValidRegionBounds)
			{
				report.Add(label, "RegionBounds must have finite coordinates and positive dimensions.");
			}
			if (!Enum.IsDefined(typeof(ColdProfileId), tuning.ActiveProfile))
			{
				report.Add(label, "ActiveProfile is not a defined ColdProfileId.");
			}
			ValidateColdProfile(tuning.ProfileA, "ProfileA", label, report);
			ValidateColdProfile(tuning.ProfileB, "ProfileB", label, report);
		}

		private static void ValidateColdProfile(ColdProfile profile, string name, string label,
			ContentValidationReport report)
		{
			if (profile == null)
			{
				report.Add(label, $"{name} is required.");
				return;
			}
			ValidateNonNegativeFields(profile, name, label, report);
		}

		private static void ValidatePlayer(PlayerTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			ValidatePositive(tuning.SpeedMps, nameof(tuning.SpeedMps), label, report);
			ValidatePositive(tuning.HumanAccelerationMps2, nameof(tuning.HumanAccelerationMps2), label, report);
			ValidatePositive(tuning.HumanBrakingMps2, nameof(tuning.HumanBrakingMps2), label, report);
			ValidatePositive(tuning.HumanTurnDegreesPerSecond, nameof(tuning.HumanTurnDegreesPerSecond), label, report);
			ValidatePositive(tuning.DodgeDistanceMeters, nameof(tuning.DodgeDistanceMeters), label, report);
			ValidatePositive(tuning.DodgeDurationSeconds, nameof(tuning.DodgeDurationSeconds), label, report);
			ValidatePositive(tuning.DodgeCooldownSeconds, nameof(tuning.DodgeCooldownSeconds), label, report);
			ValidatePositive(tuning.MaxWarmth, nameof(tuning.MaxWarmth), label, report);
			ValidatePositive(tuning.MaxHp, nameof(tuning.MaxHp), label, report);
			ValidateRange(tuning.AttackConeDegrees, 0f, 360f, nameof(tuning.AttackConeDegrees), label, report);
		}

		private static void ValidateHeat(HeatTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			ValidatePositive(tuning.TickSeconds, nameof(tuning.TickSeconds), label, report);
			ValidatePositive(tuning.ThawSeconds, nameof(tuning.ThawSeconds), label, report);
			ValidatePositive(tuning.RefreezeSeconds, nameof(tuning.RefreezeSeconds), label, report);
			ValidateRange(tuning.EnterWarmAt, 0f, 1f, nameof(tuning.EnterWarmAt), label, report);
			ValidateRange(tuning.ExitWarmAt, 0f, 1f, nameof(tuning.ExitWarmAt), label, report);
			ValidateRange(tuning.ResinMinThaw, 0f, 1f, nameof(tuning.ResinMinThaw), label, report);
			if (IsFinite(tuning.EnterWarmAt) && IsFinite(tuning.ExitWarmAt) && tuning.EnterWarmAt <= tuning.ExitWarmAt)
			{
				report.Add(label, "EnterWarmAt must be greater than ExitWarmAt.");
			}
		}

		private static void ValidateWeather(WeatherTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			ValidatePositive(tuning.DaySeconds, nameof(tuning.DaySeconds), label, report);
			ValidatePositive(tuning.NightSeconds, nameof(tuning.NightSeconds), label, report);
			if (IsFinite(tuning.DuskSeconds) && IsFinite(tuning.DaySeconds) && tuning.DuskSeconds >= tuning.DaySeconds)
			{
				report.Add(label, "DuskSeconds must be shorter than DaySeconds.");
			}
			if (IsFinite(tuning.StartSeconds) && IsFinite(tuning.DaySeconds) && IsFinite(tuning.NightSeconds) &&
				tuning.StartSeconds >= tuning.DaySeconds + tuning.NightSeconds)
			{
				report.Add(label, "StartSeconds must fall within the first day and night.");
			}
		}

		private static void ValidateSanctuary(SanctuaryTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			if (IsFinite(tuning.PreparedFuelSeconds) && IsFinite(tuning.MaxFuelSeconds) &&
				tuning.MaxFuelSeconds < tuning.PreparedFuelSeconds)
			{
				report.Add(label, "MaxFuelSeconds cannot be less than PreparedFuelSeconds.");
			}
		}

		private static void ValidateSources(SourceTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			if (IsFinite(tuning.CampfireWoodFuelSeconds) && IsFinite(tuning.CampfireMaxFuelSeconds) &&
				tuning.CampfireMaxFuelSeconds < tuning.CampfireWoodFuelSeconds)
			{
				report.Add(label, "CampfireMaxFuelSeconds cannot be less than CampfireWoodFuelSeconds.");
			}
			if (IsFinite(tuning.LanternWoodFuelSeconds) && IsFinite(tuning.LanternMaxFuelSeconds) &&
				tuning.LanternMaxFuelSeconds < tuning.LanternWoodFuelSeconds)
			{
				report.Add(label, "LanternMaxFuelSeconds cannot be less than LanternWoodFuelSeconds.");
			}
		}

		private static void ValidateEnemy(EnemyTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			ValidatePositive(tuning.Hp, nameof(tuning.Hp), label, report);
			ValidatePositive(tuning.SpeedMps, nameof(tuning.SpeedMps), label, report);
			if (tuning.MaxActiveAttackers <= 0)
			{
				report.Add(label, "MaxActiveAttackers must be positive.");
			}
		}

		private static void ValidateInventory(InventoryTuning tuning, string label, ContentValidationReport report)
		{
			ValidateNonNegativeFields(tuning, string.Empty, label, report);
			if (tuning.Slots <= 0 || tuning.MaxStack <= 0)
			{
				report.Add(label, "Slots and MaxStack must be positive.");
			}
			if (tuning.ItemCatalog == null)
			{
				report.Add(label, "ItemCatalog is required.");
			}
			else
			{
				try
				{
					foreach (KeyValuePair<string, ItemDefinition> pair in tuning.ItemCatalog.BuildIndex())
					{
						if (pair.Value.MaxStack > tuning.MaxStack)
						{
							report.Add(label, $"Item '{pair.Key}' MaxStack cannot exceed the inventory ceiling.");
						}
					}
				}
				catch (ArgumentException exception)
				{
					report.Add(label, $"Invalid ItemCatalog: {exception.Message}");
				}
			}
			ValidateRange(tuning.DeathDropFraction, 0f, 1f, nameof(tuning.DeathDropFraction), label, report);
		}

		private static void ValidateForms(FormTuning tuning, string label, ContentValidationReport report)
		{
			if (tuning.Value == null)
			{
				report.Add(label, "Value is required.");
				return;
			}
			if (!Enum.IsDefined(typeof(FormRuleSet), tuning.Value.Rules))
			{
				report.Add(label, "Value.Rules is not a defined FormRuleSet.");
			}
			if (!Enum.IsDefined(typeof(PlayerForm), tuning.Value.StartForm))
			{
				report.Add(label, "Value.StartForm is not a defined PlayerForm.");
			}
			ValidateRange(tuning.Value.TransitionSeconds, 0.6f, 1f, "Value.TransitionSeconds", label, report);
		}

		private static void ValidateBuildable(BuildableDefinition definition, string label,
			HashSet<string> localizationKeys, ContentValidationReport report)
		{
			ValidateRequiredText(definition.Id, nameof(definition.Id), label, report);
			ValidateRequiredText(definition.DisplayName, nameof(definition.DisplayName), label, report);
			if (definition.Prefab == null)
			{
				report.Add(label, "Prefab is required.");
			}
			if (definition.Footprint.x <= 0 || definition.Footprint.y <= 0)
			{
				report.Add(label, "Footprint dimensions must be positive.");
			}
			if (definition.Cost == null)
			{
				report.Add(label, "Cost cannot be null.");
			}
			else
			{
				for (int index = 0; index < definition.Cost.Length; index++)
				{
					ItemStack cost = definition.Cost[index];
					if (string.IsNullOrWhiteSpace(cost.Id) || cost.Count <= 0)
					{
						report.Add(label, $"Cost[{index}] requires an item ID and a positive count.");
					}
					else
					{
						ValidateLocalizationKey("item." + cost.Id, label, localizationKeys, report);
					}
				}
			}
			if (!string.IsNullOrWhiteSpace(definition.Id))
			{
				ValidateLocalizationKey("building." + definition.Id, label, localizationKeys, report);
			}
		}

		private static void ValidateQuest(QuestDefinition quest, string label, HashSet<string> localizationKeys,
			ContentValidationReport report)
		{
			ValidateRequiredText(quest.Id, nameof(quest.Id), label, report);
			ValidateRequiredText(quest.TitleKey, nameof(quest.TitleKey), label, report);
			if (!string.IsNullOrWhiteSpace(quest.TitleKey))
			{
				ValidateLocalizationKey(quest.TitleKey, label, localizationKeys, report);
			}
			if (!string.IsNullOrWhiteSpace(quest.CompletedKey))
			{
				ValidateLocalizationKey(quest.CompletedKey, label, localizationKeys, report);
			}
			if (quest.Stages == null || quest.Stages.Length == 0)
			{
				report.Add(label, "Stages must contain at least one stage.");
				return;
			}

			var stageIds = new HashSet<string>(StringComparer.Ordinal);
			for (int index = 0; index < quest.Stages.Length; index++)
			{
				QuestStage stage = quest.Stages[index];
				if (stage == null)
				{
					report.Add(label, $"Stages[{index}] is missing.");
					continue;
				}
				ValidateRequiredText(stage.Id, $"Stages[{index}].Id", label, report);
				if (!string.IsNullOrWhiteSpace(stage.Id) && !stageIds.Add(stage.Id))
				{
					report.Add(label, $"duplicate QuestStage ID '{stage.Id}'.");
				}
				ValidateLocalizationKey(stage.ObjectiveKey, label, localizationKeys, report);
				ValidateLocalizationKey(stage.DawnKey, label, localizationKeys, report);
			}
		}

		private static void ValidateSoundscape(SoundscapeProfile profile, string label, ContentValidationReport report)
		{
			CheckCue(profile.ColdWind, nameof(profile.ColdWind), label, report);
			CheckCue(profile.Storm, nameof(profile.Storm), label, report);
			CheckCue(profile.Snowfall, nameof(profile.Snowfall), label, report);
			CheckCue(profile.Warmth, nameof(profile.Warmth), label, report);
			CheckCue(profile.Life, nameof(profile.Life), label, report);
			CheckCue(profile.Creak, nameof(profile.Creak), label, report);
			CheckCue(profile.MusicFor(MusicMoment.FirstFire), "FirstFireTheme", label, report);
			CheckCue(profile.MusicFor(MusicMoment.Dawn), "DawnTheme", label, report);
			CheckCue(profile.MusicFor(MusicMoment.HearthAwakened), "HearthTheme", label, report);
			CheckCue(profile.MusicFor(MusicMoment.Calm), "Calm", label, report);
			if (profile.Music == null)
			{
				report.Add(label, "Music tuning is required.");
			}
			else
			{
				ValidateNonNegativeFields(profile.Music, "Music", label, report);
				Vector2 silence = profile.Music.SilenceGapSeconds;
				if (!IsFinite(silence.x) || !IsFinite(silence.y) || silence.x < 0f || silence.y < silence.x)
				{
					report.Add(label, "Music.SilenceGapSeconds must be finite, non-negative and ordered.");
				}
			}
			ValidateRange(profile.CalmVolume, 0f, 1f, nameof(profile.CalmVolume), label, report);
			ValidateNonNegative(profile.ThemeFadeOutSeconds, nameof(profile.ThemeFadeOutSeconds), label, report);
			ValidateNonNegative(profile.CalmFadeOutSeconds, nameof(profile.CalmFadeOutSeconds), label, report);
			Vector2 interval = profile.CreakIntervalSeconds;
			if (!IsFinite(interval.x) || !IsFinite(interval.y) || interval.x < 0f || interval.y < interval.x)
			{
				report.Add(label, "CreakIntervalSeconds must be finite, non-negative and ordered.");
			}
		}

		private static void CheckCue(AudioCue cue, string name, string label, ContentValidationReport report)
		{
			if (cue == null)
			{
				report.Add(label, $"{name} audio cue is required.");
			}
		}

		private static void ValidateUniqueIds<T>(IEnumerable<T> assets, Func<T, string> getId, string type,
			ContentValidationReport report) where T : ScriptableObject
		{
			foreach (IGrouping<string, T> group in assets.Where(asset => !string.IsNullOrWhiteSpace(getId(asset)))
				.GroupBy(getId, StringComparer.Ordinal).Where(group => group.Count() > 1))
			{
				foreach (T asset in group)
				{
					report.Add(AssetLabel(asset), $"duplicate {type} ID '{group.Key}'.");
				}
			}
		}

		private static HashSet<string> ValidateLocalization(ContentValidationReport report)
		{
			string[] paths = AssetDatabase.FindAssets("t:TextAsset", new[] { LocalizationRoot })
				.Select(AssetDatabase.GUIDToAssetPath)
				.Where(path => path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
				.ToArray();
			if (paths.Length != 1)
			{
				report.Add(LocalizationRoot, $"expected one localization JSON table, found {paths.Length}.");
				return new HashSet<string>(StringComparer.Ordinal);
			}

			TextAsset text = AssetDatabase.LoadAssetAtPath<TextAsset>(paths[0]);
			LocalizationCatalog catalog;
			try
			{
				catalog = text == null ? null : JsonUtility.FromJson<LocalizationCatalog>(text.text);
			}
			catch (Exception exception)
			{
				report.Add(paths[0], $"localization JSON could not be parsed: {exception.Message}");
				return new HashSet<string>(StringComparer.Ordinal);
			}

			if (catalog == null)
			{
				report.Add(paths[0], "localization table is empty or invalid.");
				return new HashSet<string>(StringComparer.Ordinal);
			}

			var languages = new HashSet<string>(catalog.languages ?? Array.Empty<string>(), StringComparer.Ordinal);
			if (catalog.languages == null || catalog.languages.Length == 0 || languages.Count != catalog.languages.Length ||
				!languages.Contains(catalog.fallback))
			{
				report.Add(paths[0], "languages must be unique and include the fallback locale.");
			}
			foreach (string locale in RequiredLocales)
			{
				if (!languages.Contains(locale))
				{
					report.Add(paths[0], $"required locale '{locale}' is missing.");
				}
			}

			var keys = new HashSet<string>(StringComparer.Ordinal);
			if (catalog.strings == null)
			{
				report.Add(paths[0], "strings array is required.");
				return keys;
			}

			for (int index = 0; index < catalog.strings.Length; index++)
			{
				LocalizationEntry entry = catalog.strings[index];
				if (entry == null || string.IsNullOrWhiteSpace(entry.id))
				{
					report.Add(paths[0], $"strings[{index}] requires an ID.");
					continue;
				}
				if (!keys.Add(entry.id))
				{
					report.Add(paths[0], $"duplicate localization ID '{entry.id}'.");
				}
				if (string.IsNullOrWhiteSpace(entry.en) || string.IsNullOrWhiteSpace(entry.ru) ||
					string.IsNullOrWhiteSpace(entry.uk))
				{
					report.Add(paths[0], $"'{entry.id}' must have en, ru and uk translations.");
				}
			}
			return keys;
		}

		private static void ValidateLocalizationKey(string key, string label, HashSet<string> localizationKeys,
			ContentValidationReport report)
		{
			if (localizationKeys != null && !string.IsNullOrWhiteSpace(key) && !localizationKeys.Contains(key))
			{
				report.Add(label, $"localization key '{key}' does not exist.");
			}
		}

		private static void ValidateRequiredText(string value, string field, string label, ContentValidationReport report)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				report.Add(label, $"{field} is required.");
			}
		}

		private static void ValidateNonNegativeFields(object values, string prefix, string label,
			ContentValidationReport report)
		{
			if (values == null)
			{
				return;
			}
			foreach (FieldInfo field in values.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
				.Where(field => field.FieldType == typeof(float)))
			{
				float value = (float)field.GetValue(values);
				string fieldName = string.IsNullOrEmpty(prefix) ? field.Name : prefix + "." + field.Name;
				ValidateNonNegative(value, fieldName, label, report);
			}
		}

		private static void ValidatePositive(float value, string field, string label, ContentValidationReport report)
		{
			if (IsFinite(value) && value <= 0f)
			{
				report.Add(label, $"{field} must be positive.");
			}
		}

		private static void ValidateNonNegative(float value, string field, string label, ContentValidationReport report)
		{
			if (IsFinite(value) && value < 0f)
			{
				report.Add(label, $"{field} cannot be negative.");
			}
		}

		private static void ValidateRange(float value, float minimum, float maximum, string field, string label,
			ContentValidationReport report)
		{
			if (IsFinite(value) && (value < minimum || value > maximum))
			{
				report.Add(label, $"{field} must be between {minimum} and {maximum}.");
			}
		}

		private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

		private static string AssetLabel(ScriptableObject asset)
		{
			string path = AssetDatabase.GetAssetPath(asset);
			return string.IsNullOrEmpty(path) ? asset.name : path;
		}

		[Serializable]
		private sealed class LocalizationCatalog
		{
			public string[] languages;
			public string fallback;
			public LocalizationEntry[] strings;
		}

		[Serializable]
		private sealed class LocalizationEntry
		{
			public string id;
			public string en;
			public string ru;
			public string uk;
		}
	}
}