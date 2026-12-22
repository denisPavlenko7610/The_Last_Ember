using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Threading;
using LastEmber.Bootstrap;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using RD.DependencyInjection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace LastEmber.Tests.PlayMode
{
	public sealed class RoadsFullLoopPlayModeTests
	{
		private const float TransitionTimeoutSeconds = 60f;
		private const float FastCycleTimeScale = 10f;
		private const string RoadsSceneName = "Roads_P0";
		private float _originalTimeScale;
		private string _saveDirectory;

		[SetUp]
		public void SetUp()
		{
			_originalTimeScale = Time.timeScale;
			_saveDirectory = Path.Combine(Application.dataPath, "..", "Temp",
				$"LastEmber_AU014_{Guid.NewGuid():N}");
		}

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			Time.timeScale = _originalTimeScale;
			RoadsSaves.ContinueRequested = false;
			if (Directory.Exists(_saveDirectory))
			{
				Directory.Delete(_saveDirectory, true);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator RoadsP0DayNightTraceCacheRepairAndSaveLoadUsePublicInteractions() => RunFullLoop();

		private async Awaitable RunFullLoop()
		{
			Time.timeScale = 1f;
			RoadsSaves.ContinueRequested = false;
			if (ApplicationLifetimeScope.Active == null)
			{
				AsyncOperation bootLoad = SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);
				Assert.IsNotNull(bootLoad);
				await bootLoad;
				await WaitForCondition(() => ApplicationLifetimeScope.Active != null,
					"Boot did not create the application scope.");
			}
			if (SceneManager.GetActiveScene().name == "Boot")
			{
				await WaitForCondition(() => SceneManager.GetActiveScene().name != "Boot",
					"Boot did not leave for the first application scene.");
			}
			if (SceneManager.GetActiveScene().name != RoadsSceneName)
			{
				AsyncOperation roadsLoad = SceneManager.LoadSceneAsync(RoadsSceneName, LoadSceneMode.Single);
				Assert.IsNotNull(roadsLoad);
				await roadsLoad;
			}
			await Awaitable.NextFrameAsync();

			GameLifetimeScope scope = Object.FindAnyObjectByType<GameLifetimeScope>();
			Assert.IsNotNull(scope);
			GameSession session = scope.Container.Resolve<GameSession>();
			PlayerController player = Object.FindAnyObjectByType<PlayerController>();
			QuestTrace trace = Object.FindAnyObjectByType<QuestTrace>();
			EchoWalker echo = Object.FindAnyObjectByType<EchoWalker>();
			QuestCache cache = Object.FindAnyObjectByType<QuestCache>();
			QuestRestoreSite repair = Object.FindAnyObjectByType<QuestRestoreSite>();
			Assert.IsNotNull(player);
			Assert.IsNotNull(trace);
			Assert.IsNotNull(echo);
			Assert.IsNotNull(cache);
			Assert.IsNotNull(repair);
			Assert.AreEqual(QuestLog.NotStarted, session.Quests.StageOf(QuestIds.LostCrossing));
			Assert.IsFalse(session.Clock.IsNight, "The authored Roads intro should begin during the day.");
			Assert.IsTrue(player.Permit(repair.Action));
			repair.Interact();
			Assert.AreEqual(0, session.Quests.StageOf(QuestIds.LostCrossing));

			Time.timeScale = FastCycleTimeScale;
			await WaitForCondition(() => session.Clock.IsNight, "The Roads clock did not reach night.");
			await WaitForCondition(() => session.Quests.StageOf(QuestIds.LostCrossing) == 0,
				"The night did not open the Lost Crossing quest.");
			await WaitForCondition(() => trace.IsReadable, "The echo did not leave a readable night trace.");
			await WaitForCondition(() => session.Form.Current == PlayerForm.Spirit,
				"The player did not enter Spirit form outdoors at night.");
			Assert.IsTrue(player.Permit(trace.Action));
			trace.Interact();
			Assert.AreEqual(1, session.Quests.StageOf(QuestIds.LostCrossing));

			await WaitForCondition(() => !session.Clock.IsNight, "The Roads clock did not reach dawn.");
			await WaitForCondition(() => session.Form.Current == PlayerForm.Human,
				"The player did not return to Human form at dawn.");
			await WaitForCondition(() => !session.Form.IsTransforming,
				"The dawn transformation did not finish before daytime actions.");
			Time.timeScale = 1f;
			Assert.IsTrue(player.Permit(cache.Action));
			cache.Interact();
			Assert.AreEqual(2, session.Quests.StageOf(QuestIds.LostCrossing));
			Assert.AreEqual(1, session.Inventory.Count(ItemIds.BridgePart));

			ResourceNode wood = FindResource(ResourceNodeIds.Roads.Wood01);
			ResourceNode stone = FindResource(ResourceNodeIds.Roads.Stone01);
			Assert.IsTrue(player.Permit(wood.Action));
			wood.Interact();
			Assert.IsTrue(player.Permit(stone.Action));
			stone.Interact();
			Assert.AreEqual(3, session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(2, session.Inventory.Count(ItemIds.Stone));
			Assert.IsTrue(player.Permit(repair.Action));
			repair.Interact();
			Assert.AreEqual(3, session.Quests.StageOf(QuestIds.LostCrossing));
			Assert.AreEqual(0, session.Inventory.Count(ItemIds.BridgePart));
			Assert.AreEqual(0, session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(0, session.Inventory.Count(ItemIds.Stone));
			await Awaitable.NextFrameAsync();
			Assert.IsNotNull(GameObject.Find("World/Bridge"), "Repair should open the authored bridge.");

			RoadsSaves saves = new(session, player, _saveDirectory);
			ResourceNode extraWood = FindResource(ResourceNodeIds.Roads.Wood02);
			await Awaitable.NextFrameAsync();
			await saves.SaveAsync(CancellationToken.None);
			Assert.IsTrue(File.Exists(Path.Combine(_saveDirectory, "roads.json")));

			Assert.IsTrue(player.Permit(extraWood.Action));
			extraWood.Interact();
			Assert.AreEqual(3, session.Inventory.Count(ItemIds.Wood));

			await saves.LoadAsync(CancellationToken.None);
			Assert.AreEqual(3, session.Quests.StageOf(QuestIds.LostCrossing));
			Assert.AreEqual(0, session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(0, session.Inventory.Count(ItemIds.Stone));
			Assert.IsTrue(extraWood.Availability.CanExecute, "Load should restore the saved resource-node state.");
			Assert.IsNotNull(GameObject.Find("World/Bridge"), "Load should preserve the repaired bridge.");
		}

		private static async Awaitable WaitForCondition(Func<bool> condition, string failure)
		{
			float deadline = Time.realtimeSinceStartup + TransitionTimeoutSeconds;
			while (!condition())
			{
				Assert.Less(Time.realtimeSinceStartup, deadline, failure);
				await Awaitable.NextFrameAsync();
			}
		}

		private static ResourceNode FindResource(string placementId) =>
			Object.FindObjectsByType<ResourceNode>().Single(node => node.PlacementId == placementId);
	}
}