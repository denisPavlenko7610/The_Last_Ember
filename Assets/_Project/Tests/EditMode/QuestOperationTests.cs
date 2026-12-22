using System;
using System.Collections.Generic;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastEmber.Tests.EditMode
{
	public sealed class QuestOperationTests
	{
		private const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		private EmberTuning _tuning;
		private GameSession _session;
		private EmberText _text;
		private QuestDefinition _quest;
		private readonly List<GameObject> _objects = new();

		[SetUp]
		public void SetUp()
		{
			_tuning = EmberTuningTestFactory.Create();
			_session = new GameSession(_tuning);
			_text = new EmberText(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Localization/EmberStrings.json"));
			_quest = AssetDatabase.LoadAssetAtPath<QuestDefinition>("Assets/_Project/Settings/Quests/Q01_LostCrossing.asset");
		}

		[TearDown]
		public void TearDown()
		{
			_text?.Dispose();
			foreach (GameObject gameObject in _objects)
			{
				if (gameObject != null)
				{
					Object.DestroyImmediate(gameObject);
				}
			}
			EmberTuningTestFactory.Destroy(_tuning);
		}

		[Test]
		public void QuestCacheRetainsRewardForFullBagAndRejectsRepeatedUse()
		{
			QuestCache cache = CreateCache();
			_session.Quests.Restore(new[] { new QuestEntry { Id = _quest.Id, Stage = 0 } });

			CommandResult beforeRemember = cache.Interact();

			Assert.AreEqual(CommandResultStatus.NoChange, beforeRemember.Status);
			Assert.AreEqual(0, _session.Inventory.Count(ItemIds.BridgePart));
			Assert.AreEqual(0, _session.Quests.StageOf(_quest.Id));

			_session.Quests.Restore(new[] { new QuestEntry { Id = _quest.Id, Stage = 1 } });
			for (int slot = 0; slot < _session.Inventory.SlotCount; slot++)
			{
				Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, _session.Inventory.GetMaxStack(ItemIds.Wood)));
			}
			Assert.IsFalse(_session.Inventory.CanAdd(ItemIds.BridgePart, 1));

			CommandResult fullBag = cache.Interact();

			Assert.AreEqual(CommandResultStatus.Denied, fullBag.Status);
			Assert.AreEqual(1, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(0, _session.Inventory.Count(ItemIds.BridgePart));
			Assert.IsTrue(_session.Inventory.TrySpend(new[] { new ItemStack(ItemIds.Wood, _session.Inventory.GetMaxStack(ItemIds.Wood)) }));

			CommandResult opened = cache.Interact();
			CommandResult repeated = cache.Interact();

			Assert.AreEqual(CommandResultStatus.Succeeded, opened.Status);
			Assert.AreEqual(CommandResultStatus.Denied, repeated.Status);
			Assert.AreEqual(2, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(1, _session.Inventory.Count(ItemIds.BridgePart));
		}

		[Test]
		public void QuestRestoreShortfallAndRepeatedUseDoNotAdvanceOrSpend()
		{
			QuestRestoreSite site = CreateRestoreSite();
			ItemStack[] cost = { new(ItemIds.Wood, 1), new(ItemIds.Stone, 1) };
			SetField(typeof(QuestRestoreSite), site, "_cost", cost);
			_session.Quests.Restore(new[] { new QuestEntry { Id = _quest.Id, Stage = 2 } });
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 1));

			CommandResult firstShortfall = site.Interact();
			CommandResult repeatedShortfall = site.Interact();

			Assert.AreEqual(CommandResultStatus.Denied, firstShortfall.Status);
			Assert.AreEqual(CommandResultStatus.Denied, repeatedShortfall.Status);
			Assert.AreEqual(2, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(1, _session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(0, _session.Inventory.Count(ItemIds.Stone));

			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Stone, 1));
			CommandResult restored = site.Interact();
			CommandResult repeatedRestore = site.Interact();

			Assert.AreEqual(CommandResultStatus.Succeeded, restored.Status);
			Assert.AreEqual(CommandResultStatus.NoChange, repeatedRestore.Status);
			Assert.AreEqual(3, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(0, _session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(0, _session.Inventory.Count(ItemIds.Stone));
		}

		[Test]
		public void QuestPresenterOpensAtNightShowsDawnAndResyncsSilentlyAfterLoad()
		{
			QuestPresenter presenter = CreatePresenter();
			var notifications = new List<string>();
			_session.Notified += notifications.Add;
			Invoke(presenter, "Start");
			Invoke(presenter, "Update");

			Assert.AreEqual(QuestLog.NotStarted, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(0, notifications.Count);

			_session.Clock.Restore(_tuning.Weather.DaySeconds + 1f, WeatherState.Clear, 0f, false, 0f);
			Invoke(presenter, "Update");
			Invoke(presenter, "Update");

			Assert.AreEqual(0, _session.Quests.StageOf(_quest.Id));
			Assert.AreEqual(1, notifications.Count, "Repeated night updates must not reopen the quest or repeat its toast.");

			_session.Clock.Restore(_session.Clock.CycleSeconds + 1f, WeatherState.Clear, 0f, false, 0f);
			Invoke(presenter, "Update");

			Assert.AreEqual(2, notifications.Count);
			Assert.IsNotEmpty(notifications[1], "The dawn waiting-stage notice must be visible.");

			_session.Quests.Restore(new[] { new QuestEntry { Id = _quest.Id, Stage = 1 } });
			presenter.Resync();
			int beforeLoadResync = notifications.Count;
			Invoke(presenter, "Update");

			Assert.AreEqual(beforeLoadResync, notifications.Count, "A load at dawn adopts the phase without replaying a dawn toast.");
			Assert.AreEqual(1, _session.Quests.StageOf(_quest.Id));
		}

		private QuestCache CreateCache()
		{
			QuestCache cache = CreateObject("quest-cache-test").AddComponent<QuestCache>();
			SetField(typeof(QuestCache), cache, "_quest", _quest);
			SetField(typeof(QuestCache), cache, "_openStage", 1);
			SetField(typeof(QuestCache), cache, "_itemId", ItemIds.BridgePart);
			SetField(typeof(QuestCache), cache, "_count", 1);
			SetField(typeof(QuestCache), cache, "_blockedKey", "quest.q01.blocked");
			cache.Construct(_session, _text);
			return cache;
		}

		private QuestRestoreSite CreateRestoreSite()
		{
			QuestRestoreSite site = CreateObject("quest-restore-site-test").AddComponent<QuestRestoreSite>();
			SetField(typeof(QuestRestoreSite), site, "_quest", _quest);
			SetField(typeof(QuestRestoreSite), site, "_inspectKey", "quest.q01.start");
			SetField(typeof(QuestRestoreSite), site, "_storyKey", "story.bridge.done");
			site.Construct(_session, _text);
			return site;
		}

		private QuestPresenter CreatePresenter()
		{
			QuestPresenter presenter = CreateObject("quest-presenter-test").AddComponent<QuestPresenter>();
			SetField(typeof(QuestPresenter), presenter, "_quests", new[] { _quest });
			SetField(typeof(QuestPresenter), presenter, "_openAtNight", new[] { _quest });
			presenter.Construct(_session, _text);
			return presenter;
		}

		private GameObject CreateObject(string name)
		{
			var gameObject = new GameObject(name);
			gameObject.SetActive(false);
			_objects.Add(gameObject);
			return gameObject;
		}

		private static void Invoke(object target, string methodName) =>
			target.GetType().GetMethod(methodName, InstanceFields).Invoke(target, null);

		private static void SetField(Type type, object target, string fieldName, object value) =>
			type.GetField(fieldName, InstanceFields).SetValue(target, value);
	}
}