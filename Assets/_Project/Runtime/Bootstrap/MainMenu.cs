using System;
using System.Collections.Generic;
using System.Linq;
using LastEmber.Gameplay;
using LastEmber.UI;
using RD.Audio;
using RD.Menus;
using RD.SceneFlow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using RD.DependencyInjection;

namespace LastEmber.Bootstrap
{
	/// <summary>Binds the authored main menu: entry points into both regions, settings and language.</summary>
	[RequireComponent(typeof(UIDocument))]
	public sealed class MainMenu : MonoBehaviour
	{
		private static readonly (string Id, string Action, int BindingIndex, string LabelKey)[] ControlBindings =
		{
			("move-up-wasd", "Move", 1, "settings.controls.move.up.wasd"),
			("move-down-wasd", "Move", 2, "settings.controls.move.down.wasd"),
			("move-left-wasd", "Move", 3, "settings.controls.move.left.wasd"),
			("move-right-wasd", "Move", 4, "settings.controls.move.right.wasd"),
			("move-up-arrows", "Move", 6, "settings.controls.move.up.arrows"),
			("move-down-arrows", "Move", 7, "settings.controls.move.down.arrows"),
			("move-left-arrows", "Move", 8, "settings.controls.move.left.arrows"),
			("move-right-arrows", "Move", 9, "settings.controls.move.right.arrows"),
			("interact", "Interact", 0, "settings.controls.interact"),
			("alternate", "Alternate", 0, "settings.controls.alternate"),
			("attack", "Attack", 0, "settings.controls.attack"),
			("cancel", "Cancel", 0, "settings.controls.cancel"),
			("pulse", "Pulse", 0, "settings.controls.pulse"),
			("dodge", "Dodge", 0, "settings.controls.dodge"),
			("build", "Build", 0, "settings.controls.build"),
			("rotate", "Rotate", 0, "settings.controls.rotate"),
			("slot1", "Slot1", 0, "settings.controls.slot1"),
			("slot2", "Slot2", 0, "settings.controls.slot2"),
			("pause", "Pause", 0, "settings.controls.pause"),
			("inventory", "Inventory", 0, "settings.controls.inventory")
		};

		[Tooltip("Seconds the menu music fades out before a region scene loads.")]
		[SerializeField, Min(0f)] private float _musicFadeSeconds = 1f;

		private SettingsPage _settings;
		private EmberText _text;
		private ISceneFlow _scenes;
		private readonly UiAsyncOperationGate _localeChange = new();
		private readonly UiAsyncOperationGate _sceneChange = new();
		private readonly UiAsyncOperationGate _rebindOperation = new();
		private string[] _localeCodes;
		private VisualElement _root;
		private DropdownField _locale;
		private MenuSoundscape _soundscape;
		private MenuView _home;
		private SettingsPageView _settingsView;
		private UiScreenStack _navigation;
		private Button _settingsButton;
		private Slider _uiScaleSlider;
		private Label _uiScaleValue;
		private DropdownField _frameRate;
		private ToggleRow _vsync;
		private EmberInput _controlsInput;
		private UserInterfaceScale _uiScale;
		private AudioService _audio;
		private AudioCue _uiClickCue;
		private UiSoundFeedback _uiSoundFeedback;
		private VisualElement _controlsRoot;
		private Label _controlsStatus;
		private string _controlsStatusKey;
		private InputActionAsset _inputActions;

		[Inject]
		public void Construct(
			SettingsPage settings,
			MenuSoundscape soundscape,
			EmberText text,
			ISceneFlow scenes,
			UserInterfaceScale uiScale,
			InputActionAsset inputActions,
			AudioService audio,
			AudioCue uiClickCue
		)
		{
			_scenes = scenes;
			_settings = settings;
			_text = text;
			_soundscape = soundscape;
			_inputActions = inputActions;
			_uiScale = uiScale;
			_audio = audio;
			_uiClickCue = uiClickCue;
		}

		private void Start()
		{
			UIDocument document = GetComponent<UIDocument>();
			_uiScale.Attach(document.panelSettings);
			VisualElement root = document.rootVisualElement;
			_root = root;
			ReducedMotionPreference.Apply(root);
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
			_navigation = new UiScreenStack { BackHandler = HandleBack };
			_uiScaleSlider = root.Q<Slider>("ui-scale");
			_uiScaleValue = root.Q<Label>("ui-scale-value");
			_uiScaleSlider.RegisterValueChangedCallback(_ => SyncUiScaleValue());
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
			Toggle reducedMotion = root.Q<Toggle>("reduced-motion");
			reducedMotion.SetValueWithoutNotify(ReducedMotionPreference.IsEnabled);
			reducedMotion.RegisterValueChangedCallback(change =>
			{
				ReducedMotionPreference.SetEnabled(change.newValue);
				ReducedMotionPreference.Apply(root);
			});
			ApplyText();
			BindControlSettings();
			_frameRate = _settingsView.Root.Q<DropdownField>(UnitySettingRows.FrameRateId);
			_settings.TryGetRow(UnitySettingRows.VSyncId, out _vsync);
			_settings.Changed += SyncFrameRate;
			_settings.Changed += SyncUiScaleValue;
			SyncFrameRate();
			SyncUiScaleValue();
			_uiSoundFeedback = new UiSoundFeedback(root, () => _audio.Play(_uiClickCue));
			_home.Show();
			_navigation.SetRoot(_home.Root);
		}

		private async void ChangeLocale(ChangeEvent<string> change)
		{
			int index = _locale.choices.IndexOf(change.newValue);
			if (index < 0 || !_localeChange.BeginLatest(destroyCancellationToken, out var request))
			{
				return;
			}
			try
			{
				await _text.SetLocaleAsync(_localeCodes[index], request.Token);
				if (this == null || !request.IsCurrent)
				{
					return;
				}
				ApplyText();
			}
			catch (OperationCanceledException) when (request.Token.IsCancellationRequested) { }
			catch (Exception exception)
			{
				if (this != null && request.IsCurrent)
				{
					Debug.LogException(exception);
				}
			}
			finally
			{
				_localeChange.Complete(request);
			}
		}

		private void ApplyText()
		{
			_text.Apply(_root, ("menu-subtitle", "menu.subtitle"), ("entry-roads-continue", "menu.roads.continue"),
				("entry-roads-play", "menu.roads.play"), ("entry-continue", "menu.continue"),
				("entry-play", "menu.play"), ("entry-settings", "menu.settings"), ("entry-quit", "menu.quit"),
				("settings-title", "menu.settings"), ("display-title", "settings.display"),
				("accessibility-title", "settings.accessibility"), ("audio-title", "settings.audio"),
				("controls-title", "settings.controls"), ("controls-movement-title", "settings.controls.movement"),
				("controls-actions-title", "settings.controls.actions"),
				("controls-interface-title", "settings.controls.interface"),
				("controls-defaults", "settings.controls.reset"),
				("settings-back", "settings.back"), ("settings-defaults", "settings.defaults"),
				("settings-revert", "settings.revert"), ("settings-apply", "settings.apply"));
			foreach (var binding in ControlBindings)
			{
				_root.Q<Label>($"controls-label-{binding.Id}").text = _text.Get(binding.LabelKey);
			}
			if (_controlsStatus != null && !string.IsNullOrEmpty(_controlsStatusKey))
			{
				_controlsStatus.text = _text.Get(_controlsStatusKey);
			}
			_locale.label = _text.Get("menu.language");
			_root.Q<Slider>("ui-scale").label = _text.Get("settings.ui-scale");
			_root.Q<Toggle>("story-captions").label = _text.Get("settings.story");
			_root.Q<Toggle>("reduced-motion").label = _text.Get("settings.reduced-motion");
			_root.Q<DropdownField>("graphics.display-mode").label = _text.Get("settings.mode");
			_root.Q<DropdownField>("graphics.resolution").label = _text.Get("settings.resolution");
			_root.Q<DropdownField>("graphics.frame-rate").label = _text.Get("settings.fps");
			_root.Q<Slider>("audio.master-volume").label = _text.Get("settings.volume");
		}

		private Awaitable EnterRoads(bool loadSave) => EnterRegion(true, loadSave);

		private Awaitable EnterValley(bool loadSave) => EnterRegion(false, loadSave);

		private async Awaitable EnterRegion(bool roads, bool loadSave)
		{
			if (!_sceneChange.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}
			_root.SetEnabled(false);
			try
			{
				_soundscape.FadeOut(_musicFadeSeconds);
				if (this == null || !request.IsCurrent)
				{
					return;
				}

				if (roads)
				{
					RoadsSaves.ContinueRequested = loadSave;
					await _scenes.ChangeSceneAsync(SceneIds.Roads);
				}
				else
				{
					ValleySaves.ContinueRequested = loadSave;
					await _scenes.ChangeSceneAsync(SceneIds.Valley);
				}
			}
			catch (Exception exception)
			{
				if (roads)
				{
					RoadsSaves.ContinueRequested = false;
				}
				else
				{
					ValleySaves.ContinueRequested = false;
				}

				if (this != null && request.IsCurrent)
				{
					_root.SetEnabled(true);
					_soundscape.Resume();
					int buttonIndex = roads ? (loadSave ? 0 : 1) : (loadSave ? 2 : 3);
					_home.Buttons[buttonIndex].Focus();
					Debug.LogException(exception);
				}
			}
			finally
			{
				_sceneChange.Complete(request);
			}
		}

		private void ShowSettings()
		{
			_settingsView.Show();
			_navigation.PushScreen(_settingsView.Root, _settingsButton, _locale);
			SyncUiScaleValue();
		}

		private void ShowMain()
		{
			_rebindOperation.Cancel();
			_controlsRoot?.SetEnabled(true);
			_settings.Revert();
			SyncUiScaleValue();
			_navigation.CloseTop();
			_settingsView.Hide();
			_home.Show();
		}

		private bool HandleBack()
		{
			if (!ReferenceEquals(_navigation.CurrentScreen, _settingsView.Root))
			{
				return false;
			}

			ShowMain();
			return true;
		}

		private void SyncFrameRate() => _frameRate.SetEnabled(!_vsync.Value);

		private void SyncUiScaleValue() => _uiScaleValue.text = $"{Mathf.RoundToInt(_uiScaleSlider.value * 100f)}%";

		private void BindControlSettings()
		{
			_controlsRoot = _root.Q<VisualElement>("controls");
			_controlsStatus = _root.Q<Label>("controls-status");
			_controlsInput = new EmberInput(_inputActions, enableMaps: false);
			SetControlsStatus("settings.controls.press");
			foreach (var binding in ControlBindings)
			{
				Button button = _root.Q<Button>($"controls-binding-{binding.Id}");
				button.clicked += () => RebindControl(binding);
			}
			_root.Q<Button>("controls-defaults").clicked += ResetControlBindings;
			RefreshControlBindings();
		}

		private async void RebindControl((string Id, string Action, int BindingIndex, string LabelKey) binding)
		{
			if (!_rebindOperation.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}

			_controlsRoot.SetEnabled(false);
			SetControlsStatus("settings.controls.press");
			try
			{
				bool saved = await _controlsInput.RebindAsync(binding.Action, binding.BindingIndex, request.Token);
				if (this == null || !request.IsCurrent)
				{
					return;
				}
				SetControlsStatus(saved ? "settings.controls.saved" : "settings.controls.unchanged");
			}
			catch (OperationCanceledException) when (request.Token.IsCancellationRequested) { }
			catch (Exception exception)
			{
				if (this != null && request.IsCurrent)
				{
					Debug.LogException(exception);
					SetControlsStatus("settings.controls.reset.failed");
				}
			}
			finally
			{
				if (this != null && request.IsCurrent)
				{
					_controlsRoot?.SetEnabled(true);
					RefreshControlBindings();
				}
				_rebindOperation.Complete(request);
			}
		}

		private void ResetControlBindings()
		{
			bool reset = _controlsInput.TryResetBindings();
			RefreshControlBindings();
			SetControlsStatus(reset ? "settings.controls.reset.done" : "settings.controls.reset.failed");
		}

		private void RefreshControlBindings()
		{
			if (_controlsInput == null)
			{
				return;
			}
			foreach (var binding in ControlBindings)
			{
				Button button = _root.Q<Button>($"controls-binding-{binding.Id}");
				button.text = _controlsInput.GetBindingDisplayString(binding.Action, binding.BindingIndex);
			}
		}

		private void SetControlsStatus(string key)
		{
			_controlsStatusKey = key;
			_controlsStatus.text = _text.Get(key);
		}

		private void OnDestroy()
		{
			_uiSoundFeedback?.Dispose();
			_localeChange.Cancel();
			_sceneChange.Cancel();
			_rebindOperation.Cancel();
			_controlsInput?.Dispose();
			if (_settings != null)
			{
				_settings.Changed -= SyncFrameRate;
				_settings.Changed -= SyncUiScaleValue;
			}
			_settingsView?.Dispose();
			_home?.Dispose();
		}
	}
}
