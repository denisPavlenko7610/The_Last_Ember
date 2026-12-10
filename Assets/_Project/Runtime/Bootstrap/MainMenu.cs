using System.Collections.Generic;
using System.Linq;
using LastEmber.Gameplay;
using LastEmber.UI;
using RD.Menus;
using RD.SceneFlow;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;

namespace LastEmber.Bootstrap
{
	/// <summary>Binds the authored main menu: entry points into both regions, settings and language.</summary>
	[RequireComponent(typeof(UIDocument))]
	public sealed class MainMenu : MonoBehaviour
	{
		[Tooltip("Seconds the menu music fades out before a region scene loads.")]
		[SerializeField, Min(0f)] private float _musicFadeSeconds = 1f;

		private SettingsPage _settings;
		private EmberText _text;
		private ISceneFlow _scenes;
		private string[] _localeCodes;
		private VisualElement _root;
		private DropdownField _locale;
		private MenuSoundscape _soundscape;
		private bool _entering;
		private MenuView _home;
		private SettingsPageView _settingsView;
		private Button _settingsButton;
		private DropdownField _frameRate;
		private ToggleRow _vsync;

		[Inject]
		public void Construct(SettingsPage settings, MenuSoundscape soundscape, EmberText text, ISceneFlow scenes)
		{
			_scenes = scenes;
			_settings = settings;
			_text = text;
			_soundscape = soundscape;
		}

		private void Start()
		{
			VisualElement root = GetComponent<UIDocument>().rootVisualElement;
			_root = root;
			var menu = new Menu("main", "The Last Ember");
			// The Forgotten Roads slice first (R06 playtest); the winter valley keeps its entries below.
			menu.Add("roads-continue", "Continue the road", () => EnterRoads(true), isEnabled: () => RoadsSaves.HasSave);
			menu.Add("roads-play", "The Forgotten Roads", () => EnterRoads(false));
			menu.Add("continue", "Continue", () => EnterValley(true), isEnabled: () => ValleySaves.HasSave);
			menu.Add("play", "New game", () => EnterValley(false));
			menu.Add("settings", "Settings", ShowSettings);
			menu.Add("quit", "Quit to desktop", Application.Quit);
			_home = MenuView.BindAuthored(menu, root.Q("menu"));
			_settingsButton = root.Q<Button>("entry-settings");

			_settingsView = SettingsPageView.BindAuthored(_settings, root.Q("settings"));
			_settingsView.BackRequested += ShowMain;
			_locale = root.Q<DropdownField>("locale");
			_localeCodes = _text.Locales.ToArray();
			_locale.choices = _localeCodes.Select(_text.LanguageName).ToList();
			_locale.SetValueWithoutNotify(_text.LanguageName(_text.Locale));
			_locale.RegisterValueChangedCallback(ChangeLocale);
			Toggle captions = root.Q<Toggle>("story-captions");
			captions.SetValueWithoutNotify(PlayerPrefs.GetInt(GameHud.StoryPreference, 1) != 0);
			captions.RegisterValueChangedCallback(change =>
			{
				PlayerPrefs.SetInt(GameHud.StoryPreference, change.newValue ? 1 : 0);
				PlayerPrefs.Save();
			});
			ApplyText();
			_frameRate = _settingsView.Root.Q<DropdownField>(UnitySettingRows.FrameRateId);
			_settings.TryGetRow(UnitySettingRows.VSyncId, out _vsync);
			_settings.Changed += SyncFrameRate;
			SyncFrameRate();
			_home.Show();
		}

		private async void ChangeLocale(ChangeEvent<string> change)
		{
			int index = _locale.choices.IndexOf(change.newValue);
			if (index < 0)
			{
				return;
			}
			try
			{
				await _text.SetLocaleAsync(_localeCodes[index], destroyCancellationToken);
				ApplyText();
			}
			catch (System.OperationCanceledException) when (destroyCancellationToken.IsCancellationRequested) { }
		}

		private void ApplyText()
		{
			_text.Apply(_root, ("menu-subtitle", "menu.subtitle"), ("entry-roads-continue", "menu.roads.continue"),
				("entry-roads-play", "menu.roads.play"), ("entry-continue", "menu.continue"),
				("entry-play", "menu.play"), ("entry-settings", "menu.settings"), ("entry-quit", "menu.quit"),
				("settings-title", "menu.settings"), ("display-title", "settings.display"), ("audio-title", "settings.audio"),
				("settings-back", "settings.back"), ("settings-defaults", "settings.defaults"),
				("settings-revert", "settings.revert"), ("settings-apply", "settings.apply"));
			_locale.label = _text.Get("menu.language");
			_root.Q<Toggle>("story-captions").label = _text.Get("settings.story");
			_root.Q<DropdownField>("graphics.display-mode").label = _text.Get("settings.mode");
			_root.Q<DropdownField>("graphics.resolution").label = _text.Get("settings.resolution");
			_root.Q<DropdownField>("graphics.frame-rate").label = _text.Get("settings.fps");
			_root.Q<Slider>("audio.master-volume").label = _text.Get("settings.volume");
		}

		private async Awaitable EnterRoads(bool loadSave)
		{
			if (_entering)
			{
				return;
			}
			_entering = true;
			try
			{
				await _soundscape.FadeOutAsync(_musicFadeSeconds);
				RoadsSaves.ContinueRequested = loadSave;
				await _scenes.ChangeSceneAsync(SceneIds.Roads);
			}
			catch
			{
				RoadsSaves.ContinueRequested = false;
				_entering = false;
				_home.Root.schedule.Execute((loadSave ? _home.Buttons[0] : _home.Buttons[1]).Focus);
				throw;
			}
		}

		private async Awaitable EnterValley(bool loadSave)
		{
			if (_entering)
			{
				return;
			}
			_entering = true;
			try
			{
				await _soundscape.FadeOutAsync(_musicFadeSeconds);
				ValleySaves.ContinueRequested = loadSave;
				await _scenes.ChangeSceneAsync(SceneIds.Valley);
			}
			catch
			{
				ValleySaves.ContinueRequested = false;
				_entering = false;
				_home.Root.schedule.Execute((loadSave ? _home.Buttons[2] : _home.Buttons[3]).Focus);
				throw;
			}
		}

		private void ShowSettings()
		{
			_home.Hide();
			_settingsView.Show();
		}

		private void ShowMain()
		{
			_settings.Revert();
			_settingsView.Hide();
			_home.Show();
			_home.Root.schedule.Execute(_settingsButton.Focus);
		}

		private void SyncFrameRate() => _frameRate.SetEnabled(!_vsync.Value);

		private void OnDestroy()
		{
			if (_settings != null)
			{
				_settings.Changed -= SyncFrameRate;
			}
			_settingsView?.Dispose();
			_home?.Dispose();
		}
	}
}
