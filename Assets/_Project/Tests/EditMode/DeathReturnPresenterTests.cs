using System;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class DeathReturnPresenterTests
	{
		private const string LocalePreference = "last-ember.locale";
		private const string StringsPath = "Assets/_Project/Localization/EmberStrings.json";
		private const string ScreenPath = "Assets/_Project/UI/Shared/DeathReturn.uxml";
		private const string GameHudPath = "Assets/_Project/UI/Hud/GameHud.uxml";
		private const string RoadsHudPath = "Assets/_Project/UI/Hud/RoadsHud.uxml";
		private bool _hadLocalePreference;
		private string _previousLocale;
		private float _previousTimeScale;
		private EmberTuning _tuning;
		private EmberText _text;
		private GameSession _session;
		private PauseService _pause;
		private UiScreenStack _navigation;
		private VisualElement _pausePanel;
		private VisualElement _pauseActions;
		private Button _resume;
		private VisualElement _screen;
		private DeathReturnPresenter _presenter;

		[SetUp]
		public void SetUp()
		{
			_previousTimeScale = Time.timeScale;
			_hadLocalePreference = PlayerPrefs.HasKey(LocalePreference);
			_previousLocale = PlayerPrefs.GetString(LocalePreference);
			PlayerPrefs.SetString(LocalePreference, "en");
			_text = new EmberText(AssetDatabase.LoadAssetAtPath<TextAsset>(StringsPath));
			_tuning = EmberTuningTestFactory.Create();
			_session = new GameSession(_tuning);
			_pause = new PauseService();
			_navigation = new UiScreenStack(_ => { });
			_pausePanel = new VisualElement();
			_pauseActions = new VisualElement();
			_resume = new Button();
			_pauseActions.Add(_resume);
			_screen = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ScreenPath)
				.CloneTree().Q<VisualElement>("death-return-screen");
			_pausePanel.Add(_pauseActions);
			_pausePanel.Add(_screen);
			_navigation.SetRoot(_pauseActions, _resume);
			_presenter = new DeathReturnPresenter(_session, _pause, _text, _navigation, _pausePanel,
				_pauseActions, _resume, _screen);
		}

		[TearDown]
		public void TearDown()
		{
			_presenter?.Dispose();
			_pause?.Dispose();
			_text?.Dispose();
			EmberTuningTestFactory.Destroy(_tuning);
			Time.timeScale = _previousTimeScale;
			if (_hadLocalePreference)
			{
				PlayerPrefs.SetString(LocalePreference, _previousLocale);
			}
			else
			{
				PlayerPrefs.DeleteKey(LocalePreference);
			}
		}

		[Test]
		public void DroppedStacksOpenOneModalWithActualLossesAndContinueResumes()
		{
			var dropped = new[] { new ItemStack(ItemIds.Wood, 2), new ItemStack(ItemIds.Stone, 1) };
			_session.ReportReturnedFromDeath(dropped);

			Assert.IsTrue(_pause.IsPaused);
			Assert.AreSame(_screen, _navigation.CurrentModal);
			Assert.AreEqual(_text.Get("death.loss.items", _text.Stacks(dropped)),
				_screen.Q<Label>("death-loss").text);

			_session.ReportReturnedFromDeath(new[] { new ItemStack(ItemIds.Wood, 99) });
			Assert.AreSame(_screen, _navigation.CurrentModal, "A duplicate report must not stack another modal.");
			Assert.AreEqual(_text.Get("death.loss.items", _text.Stacks(dropped)),
				_screen.Q<Label>("death-loss").text);

			_presenter.Continue();

			Assert.IsFalse(_pause.IsPaused);
			Assert.IsNull(_navigation.CurrentModal);
			Assert.AreEqual(0, _session.Progress.SeenStoryIds.Length);
		}

		[Test]
		public void BackClosesDeathModalWithoutResumingGameplay()
		{
			_session.ReportReturnedFromDeath(Array.Empty<ItemStack>());

			Assert.IsTrue(_navigation.CloseTop());
			Assert.IsNull(_navigation.CurrentModal);
			Assert.IsTrue(_pause.IsPaused);
		}

		[Test]
		public void EmptyDropExplainsThatNoItemsWereLost()
		{
			_session.ReportReturnedFromDeath(Array.Empty<ItemStack>());

			Assert.IsTrue(_pause.IsPaused);
			Assert.AreEqual(_text.Get("death.loss.none"), _screen.Q<Label>("death-loss").text);
			Assert.IsFalse(string.IsNullOrEmpty(_screen.Q<Button>("death-continue").text));

			_presenter.Continue();

			Assert.IsFalse(_pause.IsPaused);
			Assert.IsNull(_navigation.CurrentModal);
		}

		[Test]
		public void AuthoredScreenContainsReturnAndLossBindings()
		{
			VisualTreeAsset asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ScreenPath);
			Assert.IsNotNull(asset);
			TemplateContainer screen = asset.CloneTree();
			Assert.IsNotNull(screen.Q<Label>("death-title"));
			Assert.IsNotNull(screen.Q<Label>("death-message"));
			Assert.IsNotNull(screen.Q<Label>("death-loss"));
			Assert.IsNotNull(screen.Q<Button>("death-continue"));
			CollectionAssert.Contains(AssetDatabase.GetDependencies(ScreenPath),
				"Assets/_Project/UI/Shared/DeathReturn.uss");

			foreach (string hudPath in new[] { GameHudPath, RoadsHudPath })
			{
				VisualTreeAsset hudAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(hudPath);
				Assert.IsNotNull(hudAsset, hudPath);
				VisualElement hud = hudAsset.CloneTree();
				VisualElement instance = hud.Q<VisualElement>("death-return-instance");
				Assert.IsNotNull(instance, hudPath);
				Assert.IsNotNull(instance.Q<VisualElement>("death-return-screen"), hudPath);
				CollectionAssert.Contains(AssetDatabase.GetDependencies(hudPath), ScreenPath);
			}
		}
	}
}