using System.Collections.Generic;
using System.Linq;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine;
using RD.SceneFlow;
using UnityEngine.UIElements;
using VContainer;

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

		private readonly List<(Label label, float until)> _messages = new();
		private readonly List<Label> _bagSlots = new();

		private GameSession _session;
		private EmberText _text;
		private ISceneFlow _scenes;
		private PauseService _pause;
		private ValleySaves _saves;
		private Button _loadRun;
		private Label _saveStatus;
		private Label _storyCaption;
		private ResourceNode[] _clearingResin;
		private float _storyRemaining;
		public const string StoryPreference = "last-ember.story-captions";
		private PlayerController _player;
		private BuildController _build;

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
		private VisualElement _messageList;
		private VisualTreeAsset _messageTemplate;
		private Label _resources;
		private VisualElement _bag;
		private VisualElement _pausePanel;
		private VisualElement _pauseActions;
		private VisualElement _leaveConfirmation;
		private Button _resume;
		private Button _mainMenu;
		private Button _cancelLeave;
		private bool _showingPause;
		private Button _profileButton;
		private float _victoryUntil;

		[Inject]
		public void Construct(GameSession session, PauseService pause, PlayerController player, ValleySaves saves, EmberText text,
			ISceneFlow scenes)
		{
			_scenes = scenes;
			_session = session;
			_text = text;
			_pause = pause;
			_saves = saves;
			_player = player;
		}

		private void Start()
		{
			_build = _player.GetComponent<BuildController>();
			VisualElement root = GetComponent<UIDocument>().rootVisualElement;
			_text.Apply(root, ("pause-title", "pause.title"), ("resume", "pause.resume"), ("save-run", "pause.save"),
				("load-run", "pause.load"), ("restart", "pause.restart"), ("main-menu", "pause.menu"),
				("leave-title", "pause.leave"), ("leave-message", "pause.unsaved"), ("cancel-leave", "pause.stay"),
				("confirm-leave", "pause.return"), ("victory-title", "result.valley"),
				("victory-sub", "hud.explore"));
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
			_messageList = root.Q("messages");
			_messageTemplate = root.Q<TemplateContainer>("message-template").templateSource;
			_resources = root.Q<Label>("resources");
			_bag = root.Q("bag");
			_pausePanel = root.Q("pause");
			_pauseActions = root.Q("pause-actions");
			_leaveConfirmation = root.Q("leave-confirmation");
			_resume = root.Q<Button>("resume");
			_mainMenu = root.Q<Button>("main-menu");
			_cancelLeave = root.Q<Button>("cancel-leave");
			_profileButton = root.Q<Button>("profile");

			VisualTreeAsset bagSlotTemplate = root.Q<TemplateContainer>("bag-slot-template").templateSource;
			for (int i = 0; i < _session.Inventory.SlotCount; i++)
			{
				Label slot = bagSlotTemplate.Instantiate().Q<Label>();
				_bag.Add(slot);
				_bagSlots.Add(slot);
			}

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
			_session.Clock.WeatherChanged += OnWeatherChanged;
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
			if (_session != null)
			{
				_session.Notified -= OnNotified;
				_session.Clock.WeatherChanged -= OnWeatherChanged;
			}
		}

		private void OnNotified(string text)
		{
			if (_messageList == null)
			{
				return;
			}
			Label label = _messageTemplate.Instantiate().Q<Label>();
			label.text = text;
			_messageList.Add(label);
			_messages.Add((label, Time.unscaledTime + MessageSeconds));
			while (_messages.Count > MaxMessages)
			{
				_messages[0].label.RemoveFromHierarchy();
				_messages.RemoveAt(0);
			}
			if (_session.Progress.HearthActivated && _victoryUntil <= 0f)
			{
				_victoryUntil = Time.unscaledTime + 10f;
			}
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
				Show(_pauseActions, true);
				Show(_leaveConfirmation, false);
				if (_showingPause)
				{
					_resume.schedule.Execute(_resume.Focus);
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
			SetFill(_warmthFill, vitals.Warmth / vitals.MaxWarmth);
			_warmthFill.EnableInClassList("bar__fill--warm", vitals.IsWarm);
			_warmthFill.EnableInClassList("bar__fill--cold", !vitals.IsWarm);
			_warmthLabel.text = _text.Get("hud.warmth", Mathf.CeilToInt(vitals.Warmth), _text.Get(vitals.IsWarm ? "hud.warm" : "hud.cold"));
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
			_controls.text = _text.Get("hud.controls", _player.Input.GetBindingDisplayString("Dodge", 0),
				_player.Input.GetBindingDisplayString("Pulse", 0));
		}

		private void UpdateResources()
		{
			Inventory inventory = _session.Inventory;
			GameProgress progress = _session.Progress;
			string seed = progress.SeedAcquired && !progress.SeedConsumed ? $"   <color=#FFD27A>◆ {_text.Item(ItemIds.EmberSeed)}</color>" : string.Empty;
			_resources.text = _text.Get("hud.stock", inventory.Count(ItemIds.Wood), inventory.Count(ItemIds.Stone), inventory.Count(ItemIds.Resin)) + seed;
			Show(_bag, _player.InventoryOpen);
			if (_player.InventoryOpen)
			{
				for (int i = 0; i < _bagSlots.Count; i++)
				{
					ItemStack slot = inventory.GetSlot(i);
					_bagSlots[i].text = slot.Id == null ? string.Empty : $"{_text.Item(slot.Id)}\n{slot.Count}";
				}
			}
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
			string weather = clock.Weather switch
			{
				WeatherState.Warning => $"<color=#9FD4FF>{_text.Get("hud.warning", Mathf.CeilToInt(clock.WeatherRemaining))}</color>",
				WeatherState.Storm => $"<color=#CFE8FF>{_text.Get("hud.storm", Mathf.CeilToInt(clock.WeatherRemaining))}</color>",
				_ => _text.Get("hud.calm")
			};
			string profile = _session.Profile == ColdProfileId.A_Original ? "A" : "B";
			_weather.text = $"{_text.Get(clock.IsNight ? "hud.night" : "hud.day")} · {weather}\n<size=14>{_text.Get("hud.profile", profile)}</size>";
		}

		private void UpdatePromptAndBuild()
		{
			bool building = _build != null && _build.IsActive;
			string prompt = building ? null : _player.FocusPrompt;
			_prompt.text = prompt ?? string.Empty;
			float progress = _player.PendingProgress;
			Show(_progress, !building && progress > 0f);
			SetFill(_progressFill, progress);

			if (!building)
			{
				_buildLabel.text = string.Empty;
				return;
			}
			BuildableDefinition selected = _build.Selected;
			string cost = _text.Stacks(selected.Cost, " + ");
			string state = _build.LastValid ? $"<color=#8CFF9A>{_text.Get("hud.place")}</color>" : $"<color=#FF8A7A>{_build.LastReason}</color>";
			_buildLabel.text = _text.Get("hud.build", $"<b>{_text.Building(selected.Id)}</b>", cost, state)
				+ $"\n<size=15>{_text.Get("hud.build.keys")}</size>";
		}

		private void UpdateStory()
		{
			if (_pause.IsPaused || _player.InventoryOpen || _session.Clock.Weather != WeatherState.Clear
				|| !_session.Vitals.IsWarm || (_build != null && _build.IsActive)
				|| PlayerPrefs.GetInt(StoryPreference, 1) == 0)
			{
				_storyRemaining = 0f;
				Show(_storyCaption, false);
				return;
			}
			_storyRemaining = Mathf.Max(0f, _storyRemaining - Time.deltaTime);
			if (_storyRemaining > 0f)
			{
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
				_storyRemaining = 6f;
				_session.Progress.SeenStoryIds = seen.Append(key).ToArray();
			}
		}

		private void UpdateMessages()
		{
			for (int i = _messages.Count - 1; i >= 0; i--)
			{
				if (_messages[i].until < Time.unscaledTime)
				{
					_messages[i].label.RemoveFromHierarchy();
					_messages.RemoveAt(i);
				}
			}
		}

		private void ToggleProfile()
		{
			_session.Profile = _session.Profile == ColdProfileId.A_Original ? ColdProfileId.B_Experiment : ColdProfileId.A_Original;
		}

		private void ShowLeaveConfirmation(bool visible)
		{
			Show(_pauseActions, !visible);
			Show(_leaveConfirmation, visible);
			Button focus = visible ? _cancelLeave : _mainMenu;
			focus.schedule.Execute(focus.Focus);
		}

		private async void RunSaveOperation(bool load, bool resumeAfterLoad = false)
		{
			if (_pause.SaveOperationInProgress)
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
				await Awaitable.NextFrameAsync(destroyCancellationToken);
				if (load)
				{
					await _saves.LoadAsync(destroyCancellationToken);
					foreach (var message in _messages)
					{
						message.label.RemoveFromHierarchy();
					}
					_messages.Clear();
					_storyRemaining = 0f;
					Show(_storyCaption, false);
					_victoryUntil = _session.Progress.HearthActivated ? Time.unscaledTime : 0f;
				}
				else
				{
					await _saves.SaveAsync(destroyCancellationToken);
				}
				success = true;
				_saveStatus.text = _text.Get(load ? "save.loaded" : "save.saved");
			}
			catch (System.OperationCanceledException) when (this == null) { }
			catch (System.Exception exception)
			{
				await Awaitable.MainThreadAsync();
				if (this != null)
				{
					_saveStatus.text = exception is System.IO.FileNotFoundException
						? _text.Get("save.missing") : _text.Get(load ? "save.load.failure" : "save.write.failure");
					Debug.LogWarning(exception.Message);
				}
			}
			finally
			{
				if (this != null)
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
			}
		}

		private async void ReturnToMainMenu()
		{
			_pausePanel.SetEnabled(false);
			try
			{
				await _scenes.ChangeSceneAsync(SceneIds.Menu);
			}
			catch (System.Exception exception)
			{
				Debug.LogException(exception);
				_pausePanel.SetEnabled(true);
			}
		}

		private async void Restart()
		{
			_pause.SetPaused(false);
			_pausePanel.SetEnabled(false);
			try
			{
				// Not tied to this HUD's lifetime: the reload itself destroys it.
				await _scenes.ReloadActiveSceneAsync();
			}
			catch (System.Exception exception)
			{
				Debug.LogException(exception);
				_pausePanel.SetEnabled(true);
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
