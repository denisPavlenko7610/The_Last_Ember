using System;
using System.Linq;
using LastEmber.Core;
using LastEmber.Editor;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class ContentValidatorTests
	{
		[Test]
		public void AuthoredProjectContentPassesValidation()
		{
			ContentValidationReport report = ContentValidator.ValidateProject();

			Assert.IsTrue(report.IsValid, string.Join(Environment.NewLine, report.Issues));
			Assert.Greater(report.AssetsChecked, 0);
			Assert.Greater(report.DependenciesChecked, 0);
		}

		[Test]
		public void DuplicateBuildableIdsAndMissingLocalizationKeysAreReported()
		{
			var first = ScriptableObject.CreateInstance<BuildableDefinition>();
			var second = ScriptableObject.CreateInstance<BuildableDefinition>();
			try
			{
				first.Id = "duplicate";
				second.Id = "duplicate";
				ContentValidationReport report = ContentValidator.ValidateAssets(new[] { first, second },
					new[] { "building.other" });

				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("duplicate BuildableDefinition ID 'duplicate'")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("localization key 'building.duplicate' does not exist")));
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(first);
				UnityEngine.Object.DestroyImmediate(second);
			}
		}

		[Test]
		public void InvalidTuningRangesAreReported()
		{
			var tuning = ScriptableObject.CreateInstance<InventoryTuning>();
			var player = ScriptableObject.CreateInstance<PlayerTuning>();
			var world = ScriptableObject.CreateInstance<WorldTuning>();
			try
			{
				tuning.Slots = 0;
				tuning.DeathDropFraction = 1.5f;
				world.RegionBounds = new Rect(0f, 0f, float.PositiveInfinity, 64f);
				player.SpeedMps = float.PositiveInfinity;
				player.HumanAccelerationMps2 = 0f;
				player.DodgeDurationSeconds = 0f;
				ContentValidationReport report = ContentValidator.ValidateAssets(new ScriptableObject[] { tuning, player, world });

				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("Slots and MaxStack must be positive")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("ItemCatalog is required")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("DeathDropFraction must be between 0 and 1")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("RegionBounds must have finite coordinates")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("must be a finite number")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("HumanAccelerationMps2 must be positive")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("DodgeDurationSeconds must be positive")));
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(tuning);
				UnityEngine.Object.DestroyImmediate(player);
				UnityEngine.Object.DestroyImmediate(world);
			}
		}

		[Test]
		public void MissingRequiredTuningReferencesAreReported()
		{
			var tuning = ScriptableObject.CreateInstance<EmberTuning>();
			try
			{
				ContentValidationReport report = ContentValidator.ValidateAssets(new[] { tuning });

				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("requires a World asset")));
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(tuning);
			}
		}

		[Test]
		public void DuplicateQuestAndStageIdsAndIncompleteStagesAreReported()
		{
			var first = ScriptableObject.CreateInstance<QuestDefinition>();
			var second = ScriptableObject.CreateInstance<QuestDefinition>();
			try
			{
				first.Id = "same.quest";
				first.TitleKey = "quest.title";
				first.Stages = new[]
				{
					new QuestStage { Id = "start" },
					new QuestStage { Id = "start" },
					null
				};
				second.Id = first.Id;
				second.TitleKey = first.TitleKey;
				second.Stages = new[] { new QuestStage { Id = "start" } };

				ContentValidationReport report = ContentValidator.ValidateAssets(new[] { first, second });

				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("duplicate QuestDefinition ID 'same.quest'")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("duplicate QuestStage ID 'start'")));
				Assert.IsTrue(report.Issues.Any(issue => issue.Contains("Stages[2].Id is required")),
					string.Join(Environment.NewLine, report.Issues));
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(first);
				UnityEngine.Object.DestroyImmediate(second);
			}
		}
	}
}