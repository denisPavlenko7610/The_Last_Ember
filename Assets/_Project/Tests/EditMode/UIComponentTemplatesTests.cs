using System.IO;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class UIComponentTemplatesTests
	{
		private const string SharedPath = "Assets/_Project/UI/Shared/";
		private const string DesignTokensPath = SharedPath + "DesignTokens.uss";
		private const string BaseStylesheetPath = SharedPath + "Base.uss";
		private const string StylesheetPath = SharedPath + "Components.uss";

		[TestCase("ButtonTemplate.uxml", "button", "ui-button")]
		[TestCase("TabsTemplate.uxml", "tabs", "ui-tabs")]
		[TestCase("TabTemplate.uxml", "tab", "ui-tab")]
		[TestCase("ListTemplate.uxml", "list", "ui-list")]
		[TestCase("ListItemTemplate.uxml", "list-item", "ui-list-item")]
		[TestCase("ModalTemplate.uxml", "modal", "ui-modal")]
		[TestCase("StatusTemplate.uxml", "status", "ui-status")]
		[TestCase("ProgressTemplate.uxml", "progress", "ui-progress")]
		[TestCase("TooltipTemplate.uxml", "tooltip", "ui-tooltip")]
		[TestCase("ItemSlotTemplate.uxml", "item-slot", "ui-item-slot")]
		[TestCase("ItemDetailTemplate.uxml", "item-detail", "ui-item-detail")]
		public void TemplateImportsClonesAndReferencesSharedStyles(string fileName, string rootName, string rootClass)
		{
			string assetPath = SharedPath + fileName;
			VisualTreeAsset template = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(assetPath);
			Assert.That(template, Is.Not.Null, assetPath);

			TemplateContainer root = template.CloneTree();
			VisualElement componentRoot = root.Q<VisualElement>(rootName);
			Assert.That(componentRoot, Is.Not.Null, assetPath);
			Assert.That(componentRoot.ClassListContains("ui-root"), Is.True, assetPath);
			Assert.That(componentRoot.ClassListContains(rootClass), Is.True, assetPath);
			CollectionAssert.Contains(AssetDatabase.GetDependencies(assetPath), DesignTokensPath);
			CollectionAssert.Contains(AssetDatabase.GetDependencies(assetPath), BaseStylesheetPath);
			CollectionAssert.Contains(AssetDatabase.GetDependencies(assetPath), StylesheetPath);
		}

		[Test]
		public void ModalStatusProgressAndTooltipExposeNamedBindingElements()
		{
			TemplateContainer modal = LoadTemplate("ModalTemplate.uxml").CloneTree();
			Assert.That(modal.Q<Label>("modal-title"), Is.Not.Null);
			Assert.That(modal.Q<Label>("modal-message"), Is.Not.Null);
			Assert.That(modal.Q<Button>("modal-close"), Is.Not.Null);
			Assert.That(modal.Q<Button>("modal-cancel"), Is.Not.Null);
			Assert.That(modal.Q<Button>("modal-confirm"), Is.Not.Null);

			TemplateContainer status = LoadTemplate("StatusTemplate.uxml").CloneTree();
			Assert.That(status.Q<Label>("status-label"), Is.Not.Null);
			Assert.That(status.Q<VisualElement>("status-marker"), Is.Not.Null);

			TemplateContainer progress = LoadTemplate("ProgressTemplate.uxml").CloneTree();
			Assert.That(progress.Q<VisualElement>("progress-fill"), Is.Not.Null);
			Assert.That(LoadTemplate("TooltipTemplate.uxml").CloneTree().Q<Label>("tooltip-text"), Is.Not.Null);
		}

		[Test]
		public void ItemSlotAndDetailTemplatesExposePresentationBindingsAndEmptyStates()
		{
			TemplateContainer slot = LoadTemplate("ItemSlotTemplate.uxml").CloneTree();
			Button slotRoot = slot.Q<Button>("item-slot");
			Assert.That(slotRoot, Is.Not.Null);
			Assert.That(slotRoot.ClassListContains("ui-item-slot--empty"), Is.True);
			Assert.That(slot.Q<VisualElement>("item-icon"), Is.Not.Null);
			Assert.That(slot.Q<Label>("item-name"), Is.Not.Null);
			Assert.That(slot.Q<Label>("item-quantity"), Is.Not.Null);

			TemplateContainer detail = LoadTemplate("ItemDetailTemplate.uxml").CloneTree();
			VisualElement detailRoot = detail.Q<VisualElement>("item-detail");
			Assert.That(detailRoot, Is.Not.Null);
			Assert.That(detailRoot.ClassListContains("ui-item-detail--empty"), Is.True);
			Assert.That(detail.Q<Label>("item-detail-empty"), Is.Not.Null);
			Assert.That(detail.Q<VisualElement>("item-detail-content"), Is.Not.Null);
			Assert.That(detail.Q<VisualElement>("item-detail-icon"), Is.Not.Null);
			Assert.That(detail.Q<Label>("item-detail-name"), Is.Not.Null);
			Assert.That(detail.Q<Label>("item-detail-description"), Is.Not.Null);
			Assert.That(detail.Q<Label>("item-detail-quantity"), Is.Not.Null);
		}

		[Test]
		public void GameplayHudExposesHealthAndOnlyImplementedNeedWidgets()
		{
			VisualElement valley = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/GameHud.uxml").CloneTree();
			VisualElement roads = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/RoadsHud.uxml").CloneTree();

			Assert.That(valley.Q("health-fill"), Is.Not.Null);
			Assert.That(valley.Q("health-label"), Is.Not.Null);
			Assert.That(valley.Q("weather"), Is.Not.Null);
			Assert.That(valley.Q("warmth-widget"), Is.Not.Null);
			Assert.That(roads.Q("health-fill"), Is.Not.Null);
			Assert.That(roads.Q("health-label"), Is.Not.Null);
			Assert.That(roads.Q("warmth-widget"), Is.Not.Null);
			foreach (string need in new[] { "food", "energy", "wetness", "stamina" })
			{
				Assert.That(valley.Q(need + "-fill"), Is.Null, need);
				Assert.That(roads.Q(need + "-fill"), Is.Null, need);
			}
		}

		[Test]
		public void GameHudHidesStalePromptWhilePausedOrInventoryIsOpen()
		{
			var playerObject = new GameObject("prompt-test-player");
			var hudObject = new GameObject("prompt-test-hud");
			var pause = new PauseService();
			try
			{
				PlayerController player = playerObject.AddComponent<PlayerController>();
				SetFocusPrompt(player, "[E] Inspect");
				var prompt = new Label { name = "prompt" };
				prompt.style.display = DisplayStyle.Flex;
				var hud = hudObject.AddComponent<GameHud>();
				SetPrivateField(hud, "_player", player);
				SetPrivateField(hud, "_pause", pause);
				SetPrivateField(hud, "_prompt", prompt);
				SetPrivateField(hud, "_buildLabel", new Label());
				SetPrivateField(hud, "_progress", new VisualElement());
				SetPrivateField(hud, "_progressFill", new VisualElement());

				pause.SetPaused(true);
				InvokePrivate(hud, "UpdatePromptAndBuild");

				Assert.That(prompt.style.display.value, Is.EqualTo(DisplayStyle.None));

				pause.SetPaused(false);
				SetPrivateField(player, "<InventoryOpen>k__BackingField", true);
				InvokePrivate(hud, "UpdatePromptAndBuild");

				Assert.That(prompt.style.display.value, Is.EqualTo(DisplayStyle.None));
			}
			finally
			{
				pause.Dispose();
				Object.DestroyImmediate(hudObject);
				Object.DestroyImmediate(playerObject);
			}
		}

		[Test]
		public void RoadsHudHidesStalePromptWhilePausedOrInventoryIsOpen()
		{
			var playerObject = new GameObject("roads-prompt-test-player");
			var hudObject = new GameObject("roads-prompt-test-hud");
			var pause = new PauseService();
			try
			{
				PlayerController player = playerObject.AddComponent<PlayerController>();
				SetFocusPrompt(player, "[E] Inspect");
				var prompt = new Label { name = "prompt" };
				prompt.style.display = DisplayStyle.Flex;
				var hud = hudObject.AddComponent<RoadsHud>();
				SetPrivateField(hud, "_player", player);
				SetPrivateField(hud, "_pause", pause);
				SetPrivateField(hud, "_prompt", prompt);
				SetPrivateField(hud, "_progress", new VisualElement());
				SetPrivateField(hud, "_progressFill", new VisualElement());

				InvokePrivate(hud, "UpdateInteractionPrompt");
				Assert.That(prompt.style.display.value, Is.EqualTo(DisplayStyle.Flex));

				pause.SetPaused(true);
				InvokePrivate(hud, "UpdateInteractionPrompt");
				Assert.That(prompt.style.display.value, Is.EqualTo(DisplayStyle.None));

				pause.SetPaused(false);
				SetPrivateField(player, "<InventoryOpen>k__BackingField", true);
				InvokePrivate(hud, "UpdateInteractionPrompt");
				Assert.That(prompt.style.display.value, Is.EqualTo(DisplayStyle.None));
			}
			finally
			{
				pause.Dispose();
				Object.DestroyImmediate(hudObject);
				Object.DestroyImmediate(playerObject);
			}
		}

		[Test]
		public void GameHudPausesAndResumesStoryCaptionAcrossWeatherWarning()
		{
			EmberTuning tuning = EmberTuningTestFactory.Create();
			var session = new GameSession(tuning);
			var playerObject = new GameObject("story-warning-test-player");
			var hudObject = new GameObject("story-warning-test-hud");
			var pause = new PauseService();
			bool hadStoryPreference = PlayerPrefs.HasKey(GameHud.StoryPreference);
			int storyPreference = PlayerPrefs.GetInt(GameHud.StoryPreference, 1);
			try
			{
				PlayerPrefs.SetInt(GameHud.StoryPreference, 1);
				PlayerController player = playerObject.AddComponent<PlayerController>();
				var caption = new Label { name = "story-caption", text = "A quiet line." };
				caption.style.display = DisplayStyle.Flex;
				var hud = hudObject.AddComponent<GameHud>();
				SetPrivateField(hud, "_session", session);
				SetPrivateField(hud, "_pause", pause);
				SetPrivateField(hud, "_player", player);
				SetPrivateField(hud, "_storyCaption", caption);
				SetPrivateField(hud, "_storyRemaining", 4f);
				session.Vitals.Restore(session.Vitals.MaxHealth, session.Vitals.MaxWarmth, true, 0f);
				session.Clock.Restore(0f, WeatherState.Warning, 5f, false, 0f);

				InvokePrivate(hud, "UpdateStory");

				Assert.That(caption.style.display.value, Is.EqualTo(DisplayStyle.None));
				Assert.That(GetPrivateField<float>(hud, "_storyRemaining"), Is.EqualTo(4f));
				Assert.That(pause.IsPaused, Is.False);

				session.Clock.Restore(0f, WeatherState.Clear, 0f, false, 0f);
				InvokePrivate(hud, "UpdateStory");

				Assert.That(caption.style.display.value, Is.EqualTo(DisplayStyle.Flex));
				Assert.That(pause.IsPaused, Is.False);
			}
			finally
			{
				if (hadStoryPreference)
				{
					PlayerPrefs.SetInt(GameHud.StoryPreference, storyPreference);
				}
				else
				{
					PlayerPrefs.DeleteKey(GameHud.StoryPreference);
				}
				pause.Dispose();
				Object.DestroyImmediate(hudObject);
				Object.DestroyImmediate(playerObject);
				EmberTuningTestFactory.Destroy(tuning);
			}
		}

		[Test]
		public void RoadsHudCriticalWarningSuppressesStoryWithoutPausingInput()
		{
			var hudObject = new GameObject("roads-warning-test-hud");
			var pause = new PauseService();
			try
			{
				var story = new Label { name = "story-line", text = "A quiet line." };
				story.style.display = DisplayStyle.Flex;
				var hud = hudObject.AddComponent<RoadsHud>();
				SetPrivateField(hud, "_pause", pause);
				SetPrivateField(hud, "_storyLine", story);
				SetPrivateField(hud, "_storyKey", "story.awake");
				SetPrivateField(hud, "_storyRemaining", 4f);

				InvokePrivate(hud, "UpdateStoryLine", true);

				Assert.That(story.style.display.value, Is.EqualTo(DisplayStyle.None));
				Assert.That(GetPrivateField<float>(hud, "_storyRemaining"), Is.EqualTo(4f));
				Assert.That(pause.IsPaused, Is.False);
			}
			finally
			{
				pause.Dispose();
				Object.DestroyImmediate(hudObject);
			}
		}

		[Test]
		public void HudStoryWarningsAndToastChannelsDoNotCapturePointerInput()
		{
			VisualElement valley = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/GameHud.uxml").CloneTree();
			VisualElement roads = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/RoadsHud.uxml").CloneTree();

			Assert.That(valley.Q("messages").pickingMode, Is.EqualTo(PickingMode.Ignore));
			Assert.That(valley.Q("story-caption").pickingMode, Is.EqualTo(PickingMode.Ignore));
			Assert.That(valley.Q("weather").pickingMode, Is.EqualTo(PickingMode.Ignore));
			Assert.That(roads.Q("messages").pickingMode, Is.EqualTo(PickingMode.Ignore));
			Assert.That(roads.Q("story-line").pickingMode, Is.EqualTo(PickingMode.Ignore));
			Assert.That(roads.Q("exposure-band").pickingMode, Is.EqualTo(PickingMode.Ignore));
		}

		[Test]
		public void GameHudGroupsReceivedItemsAndRepeatedDenials()
		{
			EmberTuning tuning = EmberTuningTestFactory.Create();
			var session = new GameSession(tuning);
			var hudObject = new GameObject("game-hud-feedback-test");
			var messageList = new VisualElement();
			VisualTreeAsset messageTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/HudMessage.uxml");
			var text = new EmberText(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Localization/EmberStrings.json"));
			try
			{
				GameHud hud = hudObject.AddComponent<GameHud>();
				SetPrivateField(hud, "_session", session);
				SetPrivateField(hud, "_messageQueue", new HudMessageQueue(messageList, messageTemplate, text, 5f, 4));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(
					new LocalizedFeedback("event.item.got", "2 × Wood"), new ItemDelta("wood", 2)));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(
					new LocalizedFeedback("event.item.got", "3 × Wood"), new ItemDelta("wood", 3), new ItemDelta("stone", 1)));

				Assert.That(messageList.childCount, Is.EqualTo(1));
				Assert.That(messageList[0].Q<Label>().text,
					Is.EqualTo(text.Get("event.item.got", text.Stacks(new[] { new ItemStack("wood", 5), new ItemStack("stone", 1) }))));

				InvokePrivate(hud, "OnNotified", text.Get("event.item.got", text.Stack(new ItemStack(ItemIds.BridgePart, 1))));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(default, new ItemDelta(ItemIds.BridgePart, 1)));
				Assert.That(messageList.childCount, Is.EqualTo(1));
				Assert.That(messageList[0].Q<Label>().text,
					Is.EqualTo(text.Get("event.item.got", text.Stacks(new[]
					{
						new ItemStack("wood", 5), new ItemStack("stone", 1), new ItemStack(ItemIds.BridgePart, 1)
					}))));

				var denial = CommandResult.Denied(new LocalizedFeedback("interaction.full"));
				InvokePrivate(hud, "OnCommandReported", denial);
				InvokePrivate(hud, "OnCommandReported", denial);
				Assert.That(messageList.childCount, Is.EqualTo(2));
			}
			finally
			{
				text.Dispose();
				Object.DestroyImmediate(hudObject);
				EmberTuningTestFactory.Destroy(tuning);
			}
		}

		[Test]
		public void RoadsHudGroupsReceivedItemsAndDoesNotCountCostsAsLoot()
		{
			var hudObject = new GameObject("roads-hud-feedback-test");
			var messageList = new VisualElement();
			VisualTreeAsset messageTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/HudMessage.uxml");
			var text = new EmberText(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Localization/EmberStrings.json"));
			try
			{
				RoadsHud hud = hudObject.AddComponent<RoadsHud>();
				SetPrivateField(hud, "_messageQueue", new HudMessageQueue(messageList, messageTemplate, text, 5f, 4));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(
					new LocalizedFeedback("event.item.got", "2 × Wood"), new ItemDelta("wood", 2)));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(
					new LocalizedFeedback("event.item.got", "3 × Wood"), new ItemDelta("wood", 3), new ItemDelta("stone", 1)));
				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(default,
					new ItemDelta("wood", 4), new ItemDelta("wood", -3)));

				Assert.That(messageList.childCount, Is.EqualTo(1));
				Assert.That(messageList[0].Q<Label>().text,
					Is.EqualTo(text.Get("event.item.got", text.Stacks(new[] { new ItemStack("wood", 6), new ItemStack("stone", 1) }))));

				InvokePrivate(hud, "OnCommandReported", CommandResult.Succeeded(
					new LocalizedFeedback("build.success", "Hearth"), new ItemDelta("wood", -3)));
				Assert.That(messageList.childCount, Is.EqualTo(2));
				Assert.That(messageList[1].Q<Label>().text, Is.EqualTo(text.Get("build.success", "Hearth")));
			}
			finally
			{
				text.Dispose();
				Object.DestroyImmediate(hudObject);
			}
		}

		[Test]
		public void RoadsHudExposesCurrentWeatherAndKnownForecastBindings()
		{
			VisualElement roads = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/Hud/RoadsHud.uxml").CloneTree();

			Assert.That(roads.Q<VisualElement>("weather-glyph"), Is.Not.Null);
			Assert.That(roads.Q<Label>("weather-status"), Is.Not.Null);
			Assert.That(roads.Q<VisualElement>("weather-forecast"), Is.Not.Null);
			Assert.That(roads.Q<Label>("weather-forecast-status"), Is.Not.Null);
		}

		[Test]
		public void RoadsDemoDoesNotAnnounceWeatherBeforeTheConfiguredEvent()
		{
			WeatherTuning tuning = AssetDatabase.LoadAssetAtPath<WeatherTuning>("Assets/_Project/Settings/Gameplay/WeatherTuning_Roads.asset");
			Assert.That(tuning, Is.Not.Null);
			var clock = new WorldClock(tuning);

			clock.UnlockStorms();
			clock.Tick(10000f);

			Assert.That(clock.Weather, Is.EqualTo(WeatherState.Clear));
		}

		[Test]
		public void SharedStylesDefineInteractiveAndFeedbackStates()
		{
			string stylesheet = File.ReadAllText(Path.Combine(Application.dataPath, "_Project", "UI", "Shared", "Components.uss"));
			string[] selectors =
			{
				".ui-button:hover", ".ui-button:focus", ".ui-button:active", ".ui-button:disabled",
				".ui-button--primary:hover", ".ui-button--primary:focus", ".ui-button--primary:active",
				".ui-button--primary:disabled", ".ui-button--danger:hover", ".ui-button--danger:focus",
				".ui-button--danger:active", ".ui-button--danger:disabled",
				".ui-tab:hover", ".ui-tab:focus", ".ui-tab:active", ".ui-tab:disabled", ".ui-tab--selected",
				".ui-tab--selected:hover", ".ui-tab--selected:focus", ".ui-tab--selected:active",
				".ui-list-item:hover", ".ui-list-item:focus", ".ui-list-item:active", ".ui-list-item:disabled",
				".ui-list-item--selected", ".ui-modal--open", ".ui-modal--busy", ".ui-status--info",
				".ui-status--success", ".ui-status--warning", ".ui-status--danger", ".ui-progress--complete",
				".ui-progress--warning", ".ui-progress--danger", ".ui-progress--indeterminate",
				".ui-tooltip--visible", ".ui-tooltip--above", ".ui-tooltip--below", ".ui-tooltip--left",
				".ui-tooltip--right", ".ui-item-slot:hover", ".ui-item-slot:focus", ".ui-item-slot:active",
				".ui-item-slot:disabled",
				".ui-item-slot--selected", ".ui-item-slot--selected:disabled", ".ui-item-slot--stacked",
				".ui-item-detail--empty"
			};

			foreach (string selector in selectors)
			{
				Assert.That(stylesheet, Does.Contain(selector), selector);
			}
		}

		private static VisualTreeAsset LoadTemplate(string fileName)
		{
			VisualTreeAsset template = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(SharedPath + fileName);
			Assert.That(template, Is.Not.Null, fileName);
			return template;
		}

		private static void SetPrivateField(object instance, string name, object value)
		{
			FieldInfo field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.That(field, Is.Not.Null, name);
			field.SetValue(instance, value);
		}

		private static void SetFocusPrompt(PlayerController player, string prompt)
		{
			var interactionType = typeof(PlayerController).Assembly.GetType("LastEmber.Gameplay.PlayerInteractionController");
			Assert.That(interactionType, Is.Not.Null);
			ConstructorInfo[] constructors = interactionType.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			Assert.That(constructors.Length, Is.EqualTo(1));
			object interaction = constructors[0].Invoke(new object[] { null, null, null, player.transform, null, null, null, null });
			SetPrivateField(player, "_interaction", interaction);
			SetPrivateField(interaction, "<FocusPrompt>k__BackingField", prompt);
		}

		private static T GetPrivateField<T>(object instance, string name)
		{
			FieldInfo field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.That(field, Is.Not.Null, name);
			return (T)field.GetValue(instance);
		}

		private static void InvokePrivate(object instance, string name, params object[] arguments)
		{
			MethodInfo method = instance.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.That(method, Is.Not.Null, name);
			method.Invoke(instance, arguments);
		}
	}
}