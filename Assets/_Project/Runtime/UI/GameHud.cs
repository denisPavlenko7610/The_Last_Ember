using System.Collections.Generic;
using System.Linq;
using LastEmber.Core;
using LastEmber.Gameplay;
using RD.Audio;
using UnityEngine;
using RD.SceneFlow;
using UnityEngine.UIElements;
using RD.DependencyInjection;

namespace LastEmber.UI
{
	/// <summary>
	/// P0 HUD on UI Toolkit: warmth, HP, resources, objective, weather, prompts, build info, messages, pause menu.
	/// Reads session state and only sends commands (pause, restart, profile switch).
	/// </summary>
	[RequireComponent(typeof(UIDocument))]
	public sealed class GameHud : MonoBehaviour
	{
		private const float MessageSeconds = 5f;
		private const int MaxMessages = 4;

		private GameSession _session;
		private EmberText _text;
		private ISceneFlow _scenes;
		private PauseService _pause;
		private AudioService _audio;
		private AudioCue _uiClickCue;
		private UiSoundFeedback _uiSoundFeedback;
		private ValleySaves _saves;
		private readonly UiAsyncOperationGate _saveOperation = new();
		private readonly UiAsyncOperationGate _sceneOperation = new();
		private Button _loadRun;
		private Label _saveStatus;
		private Label _storyCaption;
		private ResourceNode[] _clearingResin;
		private float _storyRemaining;
		public const string StoryPreference = "last-ember.story-captions";
		public static bool StoryCaptionsEnabled => PlayerPrefs.GetInt(StoryPreference, 1) != 0;
		private PlayerController _player;
		private BuildController _build;

		private VisualElement _warmthWidget;
		private VisualElement _warmthFill;
		private Label _warmthLabel;
		private VisualElement _healthFill;
		private Label _healthLabel;
		private Label _pulseLabel;
		private Label _controls;
		private Label _objective;
		private Label _weather;
		private VisualElement _center;
		private Label _prompt;
		private VisualElement _progress;
		private VisualElement _progressFill;
		private Label _buildLabel;
		private HudMessageQueue _messageQueue;
		private Label _resources;
		private InventoryPanelPresenter _inventoryPanel;
		private VisualElement _pausePanel;
		private VisualElement _pauseActions;
		private VisualElement _leaveConfirmation;
		private UiScreenStack _navigation;
		private DeathReturnPresenter _deathReturn;
		private Button _resume;
		private Button _mainMenu;
		private Button _cancelLeave;
		private bool _showingPause;
		private Button _profileButton;
		private float _victoryUntil;

		[Inject]
		public void Construct(GameSession session, PauseService pause, PlayerController player, ValleySaves saves, EmberText text,
			ISceneFlow scenes, AudioService audio, AudioCue uiClickCue)
		{
			_scenes = scenes;
			_session = session;
			_text = text;
			_pause = pause;
			_audio = audio;
			_uiClickCue = uiClickCue;
			_saves = saves;
			_player = player;
		}

		private void Start()
		{
			_build = _player.GetComponent<BuildController>();
			VisualElement root = GetComponent<UIDocument>().rootVisualElement;
			ReducedMotionPreference.Apply(root);
			_text.Apply(root, ("pause-title", "pause.title"), ("resume", "pause.resume"), ("save-run", "pause.save"),
				("load-run", "pause.load"), ("restart", "pause.restart"), ("main-menu", "pause.menu"),
				("leave-title", "pause.leave"), ("leave-message", "pause.unsaved"), ("cancel-leave", "pause.stay"),
				("confirm-leave", "pause.return"), ("victory-title", "result.valley"),
				("victory-sub", "hud.explore"));
			_warmthWidget = root.Q("warmth-widget");
			_warmthFill = root.Q("warmth-fill");
			_warmthLabel = root.Q<Label>("warmth-label");
			_healthFill = root.Q("health-fill");
			_healthLabel = root.Q<Label>("health-label");
			_pulseLabel = root.Q<Label>("pulse-label");
			_controls = root.Q<Label>("controls");
			_objective = root.Q<Label>("objective");
			_weather = root.Q<Label>("weather");
			_storyCaption = root.Q<Label>("story-caption");
			_clearingResin = FindObjectsByType<ResourceNode>()
				.Where(node => node.gameObject.scene == gameObject.scene && node.PlacementId.StartsWith("c_resin", System.StringComparison.Ordinal))
				.ToArray();
			_center = root.Q("center");
			_prompt = root.Q<Label>("prompt");
			_progress = root.Q("progress");
			_progressFill = root.Q("progress-fill");
			_buildLabel = root.Q<Label>("build");
			_messageQueue = new HudMessageQueue(root.Q("messages"),
				root.Q<TemplateContainer>("message-template").templateSource, _text, MessageSeconds, MaxMessages);
			_resources = root.Q<Label>("resources");
			_inventoryPanel = new InventoryPanelPresenter(_session.Inventory, _text,
				root.Q<TemplateContainer>("bag"));
			_pausePanel = root.Q("pause");
			_pauseActions = root.Q("pause-actions");
			_leaveConfirmation = root.Q("leave-confirmation");
			_resume = root.Q<Button>("resume");
			_mainMenu = root.Q<Button>("main-menu");
			_cancelLeave = root.Q<Button>("cancel-leave");
			_profileButton = root.Q<Button>("profile");
			_navigation = new UiScreenStack();
			_navigation.SetRoot(_pauseActions, _resume);
			TemplateContainer deathReturnTemplate = root.Q<TemplateContainer>("death-return-instance");
			_deathReturn = new DeathReturnPresenter(_session, _pause, _text, _navigation, _pausePanel, _pauseActions,
				_resume, deathReturnTemplate.Q("death-return-screen"));
			_pause.BackHandler = HandlePauseBack;

			_resume.clicked += () => _pause.SetPaused(false);
			_profileButton.clicked += ToggleProfile;
			_loadRun = root.Q<Button>("load-run");
			_saveStatus = root.Q<Label>("save-status");
			Show(_saveStatus, false);
			_loadRun.SetEnabled(ValleySaves.HasSave);
			_loadRun.clicked += () => RunSaveOperation(load: true);
			root.Q<Button>("save-run").clicked += () => RunSaveOperation(load: false);
			root.Q<Button>("restart").clicked += Restart;
			_mainMenu.clicked += () => ShowLeaveConfirmation(true);
			_cancelLeave.clicked += () => ShowLeaveConfirmation(false);
			root.Q<Button>("confirm-leave").clicked += ReturnToMainMenu;

			_session.Notified += OnNotified;
			_session.CommandReported += OnCommandReported;
			_session.Clock.WeatherChanged += OnWeatherChanged;
			_uiSoundFeedback = new UiSoundFeedback(root, () => _audio.Play(_uiClickCue));
			if (ValleySaves.ContinueRequested)
			{
				ValleySaves.ContinueRequested = false;
				_pause.SetPaused(true);
				RunSaveOperation(load: true, resumeAfterLoad: true);
			}
			else
			{
				OnNotified(_text.Get("hud.start"));
			}
		}

		private void OnDestroy()
		{
			_inventoryPanel?.Dispose();
			_deathReturn?.Dispose();
			_uiSoundFeedback?.Dispose();
			if (_pause != null && _pause.BackHandler == HandlePauseBack)
			{
				_pause.BackHandler = null;
			}
			bool wasSaving = _saveOperation.IsBusy;
			_saveOperation.Cancel();
			_sceneOperation.Cancel();
			if (wasSaving && _pause != null)
			{
				_pause.SaveOperationInProgress = false;
			}
			if (_session != null)
			{
				_session.Notified -= OnNotified;
				_session.CommandReported -= OnCommandReported;
				_session.Clock.WeatherChanged -= OnWeatherChanged;
			}
		}

		private void OnNotified(string text)
		{
			if (_messageQueue == null)
			{
				return;
			}
			_messageQueue.Add(text, Time.unscaledTime);
			UpdateVictoryNotice();
		}

		private void UpdateVictoryNotice()
		{
			if (_session.Progress.HearthActivated && _victoryUntil <= 0f)
			{
				_victoryUntil = Time.unscaledTime + 10f;
			}
		}

		private void OnCommandReported(CommandResult result)
		{
			_messageQueue?.Add(result, Time.unscaledTime);
			UpdateVictoryNotice();
		}

		private void OnWeatherChanged(WeatherState state)
		{
			OnNotified(state switch
			{
				WeatherState.Warning => _text.Get("gameplay.storm"),
				WeatherState.Storm => _text.Get("event.storm"),
				_ => _text.Get("event.storm.end")
			});
		}

		private void Update()
		{
			if (_warmthFill == null)
			{
				return;
			}
			UpdateVitals();
			UpdateControls();
			UpdateResources();
			_objective.text = Objective();
			UpdateWeather();
			UpdatePromptAndBuild();
			UpdateMessages();
			UpdateStory();
			Show(_center, Time.unscaledTime < _victoryUntil);
			if (_showingPause != _pause.IsPaused)
			{
				_showingPause = _pause.IsPaused;
				Show(_pausePanel, _showingPause);
				if (_navigation.CurrentModal == null)
				{
					_navigation.SetRoot(_pauseActions, _showingPause ? _resume : null);
				}
			}
			if (_pause.IsPaused)
			{
				_profileButton.text = _text.Get("pause.profile", _session.Profile == ColdProfileId.A_Original ? "A" : "B");
			}
		}

		private void UpdateVitals()
		{
			PlayerVitals vitals = _session.Vitals;
			Show(_warmthWidget, _session.WarmthIsRelevant);
			if (_session.WarmthIsRelevant)
			{
				SetFill(_warmthFill, vitals.Warmth / vitals.MaxWarmth);
				_warmthFill.EnableInClassList("bar__fill--warm", vitals.IsWarm);
				_warmthFill.EnableInClassList("bar__fill--cold", !vitals.IsWarm);
				_warmthLabel.text = _text.Get("hud.warmth", Mathf.CeilToInt(vitals.Warmth), _text.Get(vitals.IsWarm ? "hud.warm" : "hud.cold"));
			}
			SetFill(_healthFill, vitals.Health / vitals.MaxHealth);
			_healthLabel.text = _text.Get("hud.health", Mathf.CeilToInt(vitals.Health), vitals.IsFreezing ? _text.Get("hud.freezing") : string.Empty);
			float pulse = _player.PulseCooldownRemaining;
			string binding = _player.Input.GetBindingDisplayString("Pulse", 0);
			_pulseLabel.text = pulse > 0f
				? _text.Get("hud.pulse.cooldown", pulse, binding)
				: _text.Get("hud.pulse.ready", _session.Tuning.Player.ImpulseCostWarmth, binding);
		}

		private void UpdateControls()
		{
			_controls.text = _player.Input.ResolveBindingTokens(_text.Get("hud.controls"));
		}

		private void UpdateResources()
		{
			Inventory inventory = _session.Inventory;
			GameProgress progress = _session.Progress;
			string seed = progress.SeedAcquired && !progress.SeedConsumed ? $"   <color=#FFD27A>◆ {_text.Item(ItemIds.EmberSeed)}</color>" : string.Empty;
			_resources.text = _text.Get("hud.stock", inventory.Count(ItemIds.Wood), inventory.Count(ItemIds.Stone), inventory.Count(ItemIds.Resin)) + seed;
			_inventoryPanel.SetVisible(_player.InventoryOpen);
		}

		private string Objective()
		{
			GameProgress p = _session.Progress;
			if (p.HearthActivated)
			{
				return _text.Get("result.valley");
			}
			if (p.SeedAcquired)
			{
				return _text.Get("objective.hearth");
			}
			if (p.GateOpened)
			{
				return _text.Get("objective.seed");
			}
			if (p.FirstResin)
			{
				GateLatch gate = _session.Gates.Count > 0 ? _session.Gates[0] : null;
				string extra = gate != null && gate.Progress > 0f ? $"  ({gate.Progress:0.0}/{gate.RequiredSeconds:0}s)" : string.Empty;
				return _text.Get("objective.gate") + extra;
			}
			return p.SourcesBuilt > 0
				? _text.Get("objective.resin")
				: _text.Get("objective.gather") + " " + _text.Get("objective.campfire");
		}

		private void UpdateWeather()
		{
			WorldClock clock = _session.Clock;
			bool warning = clock.Weather == WeatherState.Warning;
			bool storm = clock.Weather == WeatherState.Storm;
			string weather = storm
				? $"<color=#CFE8FF>{_text.Get("hud.storm", Mathf.CeilToInt(clock.WeatherRemaining))}</color>"
				: _text.Get("hud.calm");
			string forecast = warning
				? $"\n<color=#9FD4FF>{_text.Get("hud.warning", Mathf.CeilToInt(clock.WeatherRemaining))}</color>"
				: string.Empty;
			string profile = _session.Profile == ColdProfileId.A_Original ? "A" : "B";
			_weather.text = $"{_text.Get(clock.IsNight ? "hud.night" : "hud.day")} · {weather}{forecast}\n<size=14>{_text.Get("hud.profile", profile)}</size>";
		}

		private void UpdatePromptAndBuild()
		{
			bool building = _build != null && _build.IsActive;
			bool interactionUiVisible = !building && !_pause.IsPaused && !_player.InventoryOpen;
			string prompt = interactionUiVisible ? _player.FocusPrompt : null;
			_prompt.text = prompt ?? string.Empty;
			Show(_prompt, !string.IsNullOrEmpty(prompt));
			float progress = _player.PendingProgress;
			Show(_progress, interactionUiVisible && progress > 0f);
			SetFill(_progressFill, progress);

			if (!building)
			{
				_buildLabel.text = string.Empty;
				return;
			}
			BuildableDefinition selected = _build.Selected;
			string cost = _text.Stacks(selected.Cost, " + ");
			ActionAvailability availability = _build.PlacementAvailability;
			string state = availability.CanExecute
				? $"<color=#8CFF9A>{_text.Get("hud.place")}</color>"
				: $"<color=#FF8A7A>{_text.Get(availability.Reason.Key, availability.Reason.Arguments)}</color>";
			_buildLabel.text = _player.Input.ResolveBindingTokens(_text.Get("hud.build", $"<b>{_text.Building(selected.Id)}</b>", cost, state)
				+ $"\n<size=15>{_text.Get("hud.build.keys")}</size>");
		}

		private void UpdateStory()
		{
			if (!StoryCaptionsEnabled)
			{
				_storyRemaining = 0f;
				Show(_storyCaption, false);
				return;
			}
			if (_pause.IsPaused || _player.InventoryOpen || _session.Clock.Weather != WeatherState.Clear
				|| !_session.Vitals.IsWarm || (_build != null && _build.IsActive))
			{
				Show(_storyCaption, false);
				return;
			}
			_storyRemaining = Mathf.Max(0f, _storyRemaining - Time.deltaTime);
			if (_storyRemaining > 0f)
			{
				Show(_storyCaption, true);
				return;
			}
			Show(_storyCaption, false);
			string[] seen = _session.Progress.SeenStoryIds;
			string key = null;
			if (!seen.Contains(StoryEventIds.ValleyWake))
			{
				key = StoryEventIds.ValleyWake;
			}
			else if (!seen.Contains(StoryEventIds.ValleyResinLife) && _clearingResin.Any(node =>
				node.IsThawedResin && (node.transform.position - _player.transform.position).sqrMagnitude <= 64f))
			{
				key = StoryEventIds.ValleyResinLife;
			}
			if (key != null)
			{
				_storyCaption.text = _text.Get(key);
				Show(_storyCaption, true);
				_storyRemaining = ReadingTime.Seconds(_storyCaption.text);
				_session.Progress.SeenStoryIds = seen.Append(key).ToArray();
			}
		}

		private void UpdateMessages()
		{
			_messageQueue?.Update(Time.unscaledTime);
		}

		private void ToggleProfile()
		{
			_session.Profile = _session.Profile == ColdProfileId.A_Original ? ColdProfileId.B_Experiment : ColdProfileId.A_Original;
		}

		private void ShowLeaveConfirmation(bool visible)
		{
			if (visible)
			{
				_navigation.PushModal(_leaveConfirmation, _mainMenu, _cancelLeave);
			}
			else
			{
				_navigation.CloseTop();
			}
		}

		private bool HandlePauseBack() => _navigation != null
			&& (_navigation.CancelPointerCapture() || _navigation.CloseTop());

		private async void RunSaveOperation(bool load, bool resumeAfterLoad = false)
		{
			if (_pause.SaveOperationInProgress || !_saveOperation.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}
			_pause.SetPaused(true);
			_pause.SaveOperationInProgress = true;
			_pausePanel.SetEnabled(false);
			_saveStatus.text = _text.Get(load ? "save.loading" : "save.saving");
			Show(_saveStatus, true);
			bool success = false;
			try
			{
				await Awaitable.NextFrameAsync(request.Token);
				if (this == null || !request.IsCurrent)
				{
					return;
				}

				if (load)
				{
					await _saves.LoadAsync(request.Token);
					if (this == null || !request.IsCurrent)
					{
						return;
					}
					_messageQueue.Clear();
					_storyRemaining = 0f;
					Show(_storyCaption, false);
					_victoryUntil = _session.Progress.HearthActivated ? Time.unscaledTime : 0f;
				}
				else
				{
					await _saves.SaveAsync(request.Token);
					if (this == null || !request.IsCurrent)
					{
						return;
					}
				}
				success = true;
				_saveStatus.text = _text.Get(load ? "save.loaded" : "save.saved");
			}
			catch (System.OperationCanceledException) when (request.Token.IsCancellationRequested) { }
			catch (System.Exception exception)
			{
				await Awaitable.MainThreadAsync();
				if (this != null && request.IsCurrent)
				{
					_saveStatus.text = exception is System.IO.FileNotFoundException
						? _text.Get("save.missing") : _text.Get(load ? "save.load.failure" : "save.write.failure");
					Debug.LogWarning(exception.Message);
				}
			}
			finally
			{
				if (this != null && request.IsCurrent)
				{
					_pause.SaveOperationInProgress = false;
					_pausePanel.SetEnabled(true);
					_loadRun.SetEnabled(ValleySaves.HasSave);
					if (success && resumeAfterLoad)
					{
						_pause.SetPaused(false);
					}
					else
					{
						_resume.Focus();
					}
				}
				_saveOperation.Complete(request);
			}
		}

		private async void ReturnToMainMenu()
		{
			if (_pause.SaveOperationInProgress || !_sceneOperation.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}

			_pausePanel.SetEnabled(false);
			try
			{
				using System.IDisposable inputBlock = _player.PushInputBlock();
				await _scenes.ChangeSceneAsync(SceneIds.Menu);
			}
			catch (System.Exception exception)
			{
				if (this != null && request.IsCurrent)
				{
					Debug.LogException(exception);
					_pausePanel.SetEnabled(true);
				}
			}
			finally
			{
				_sceneOperation.Complete(request);
			}
		}

		private async void Restart()
		{
			if (_pause.SaveOperationInProgress || !_sceneOperation.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}

			try
			{
				using System.IDisposable inputBlock = _player.PushInputBlock();
				_pause.SetPaused(false);
				_pausePanel.SetEnabled(false);
				// Not tied to this HUD's lifetime: the reload itself destroys it.
				await _scenes.ReloadActiveSceneAsync();
			}
			catch (System.Exception exception)
			{
				if (this != null && request.IsCurrent)
				{
					Debug.LogException(exception);
					_pausePanel.SetEnabled(true);
				}
			}
			finally
			{
				_sceneOperation.Complete(request);
			}
		}

		private static void SetFill(VisualElement fill, float ratio)
		{
			fill.style.width = Length.Percent(Mathf.Clamp01(ratio) * 100f);
		}

		private static void Show(VisualElement element, bool visible)
		{
			element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
		}
	}
}
