using System.Collections.Generic;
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
	/// The Forgotten Roads HUD: current form, shared health, pulse, interaction prompt, messages, bag and pause.
	/// Binds the authored RoadsHud.uxml; no element is created here except instances of its own templates.
	/// </summary>
	[RequireComponent(typeof(UIDocument))]
	public sealed class RoadsHud : MonoBehaviour
	{
		[Tooltip("Seconds a message stays on screen.")]
		[SerializeField, Min(0.5f)] private float _messageSeconds = 5f;
		[Tooltip("Messages shown at once; the oldest leaves first.")]
		[SerializeField, Min(1)] private int _maxMessages = 4;

		private const float CompactWidth = 1500f;
		private const float LowHealthFraction = 0.3f;

		private GameSession _session;
		private PauseService _pause;
		private AudioService _audio;
		private AudioCue _uiClickCue;
		private UiSoundFeedback _uiSoundFeedback;
		private readonly UiAsyncOperationGate _saveOperation = new();
		private readonly UiAsyncOperationGate _sceneOperation = new();
		private PlayerController _player;
		private EmberText _text;
		private ISceneFlow _scenes;

		private VisualElement _root;
		private VisualElement _vitals;
		private VisualElement _formGlyph;
		private Label _form;
		private VisualElement _warmthWidget;
		private VisualElement _warmthFill;
		private Label _warmthLabel;
		private VisualElement _healthFill;
		private Label _healthLabel;
		private Label _pulseLabel;
		private Label _controls;
		private Label _objective;
		private VisualElement _objectiveCard;
		private Label _phase;
		private Label _dayLabel;
		private DayPhaseDial _dayDial;
		private VisualElement _phaseGlyph;
		private VisualElement _weatherGlyph;
		private Label _weatherStatus;
		private VisualElement _weatherForecast;
		private Label _weatherForecastStatus;
		private Label _shelter;
		private VisualElement _shelterChip;
		private VisualElement _fuelFill;
		private Label _exposure;
		private VisualElement _exposureBand;
		private VisualElement _graceFill;
		private VisualElement _dodgeAbility;
		private VisualElement _pulseAbility;
		private RadialCooldown _dodgeRing;
		private RadialCooldown _pulseRing;
		private Label _dodgeKey;
		private Label _pulseKey;
		private Label _storyLine;
		private Label _saveStatus;
		private Button _saveRun;
		private Button _loadRun;
		private const int Unset = int.MinValue;
		private int _lastPhase = -1;
		private int _shownPhase = Unset;
		private int _shownForm = Unset;
		private int _shownWarmth = Unset;
		private int _shownHealth = Unset;
		private int _shownMaxHealth = Unset;
		private int _shownWood = Unset;
		private int _shownStone = Unset;
		private int _shownDay = Unset;
		private int _shownShelter = Unset;
		private int _shownExposure = Unset;
		private int _shownWeather = Unset;
		private int _shownForecast = Unset;
		private int _shownDodgeTenths = Unset;
		private int _shownPulseTenths = Unset;
		private float _shownWarmthFill = -1f;
		private float _shownHealthFill = -1f;
		private float _shownFuelFill = -1f;
		private float _shownGraceFill = -1f;
		private float _shownProgressFill = -1f;
		private string _shownObjective;
		private string _shownPrompt;
		private string _shownStoryKey;
		private string _shownDodgeKey;
		private string _shownPulseKey;
		private InventoryPanelPresenter _inventoryPanel;
		private bool _controlsStale = true;
		private bool _textPaused;
		private string _storyKey;
		private string _pendingStoryKey;
		private float _storyRemaining;
		private RoadsSaves _saves;
		private QuestPresenter _quests;
		private Label _prompt;
		private VisualElement _progress;
		private VisualElement _progressFill;
		private HudMessageQueue _messageQueue;
		private Label _woodCount;
		private Label _stoneCount;
		private VisualElement _pausePanel;
		private VisualElement _pauseActions;
		private UiScreenStack _navigation;
		private DeathReturnPresenter _deathReturn;
		private Button _resume;
		private Button _helpButton;
		private TutorialHelpPresenter _help;
		private bool _showingPause;


		[Inject]
		public void Construct(GameSession session, PauseService pause, PlayerController player, EmberText text, RoadsSaves saves,
			ISceneFlow scenes, AudioService audio, AudioCue uiClickCue)
		{
			_scenes = scenes;
			_saves = saves;
			_session = session;
			_pause = pause;
			_audio = audio;
			_uiClickCue = uiClickCue;
			_player = player;
			_text = text;
		}

		private void Start()
		{
			VisualElement root = GetComponent<UIDocument>().rootVisualElement;
			ReducedMotionPreference.Apply(root);
			_root = root.Q("root");
			_vitals = root.Q("vitals");
			_formGlyph = root.Q("form-glyph");
			_form = root.Q<Label>("form-label");
			_warmthWidget = root.Q("warmth-widget");
			_warmthFill = root.Q("warmth-fill");
			_warmthLabel = root.Q<Label>("warmth-label");
			_healthFill = root.Q("health-fill");
			_healthLabel = root.Q<Label>("health-label");
			_pulseLabel = root.Q<Label>("pulse-label");
			_controls = root.Q<Label>("controls");
			_objective = root.Q<Label>("objective");
			_objectiveCard = root.Q("objective-card");
			_phase = root.Q<Label>("phase");
			_dayLabel = root.Q<Label>("day-label");
			_dayDial = root.Q<DayPhaseDial>("day-dial");
			_phaseGlyph = root.Q("phase-glyph");
			_weatherGlyph = root.Q("weather-glyph");
			_weatherStatus = root.Q<Label>("weather-status");
			_weatherForecast = root.Q("weather-forecast");
			_weatherForecastStatus = root.Q<Label>("weather-forecast-status");
			_shelter = root.Q<Label>("shelter");
			_shelterChip = root.Q("shelter-chip");
			_fuelFill = root.Q("fuel-fill");
			_exposure = root.Q<Label>("exposure");
			_exposureBand = root.Q("exposure-band");
			_graceFill = root.Q("grace-fill");
			_dodgeAbility = root.Q("dodge-ability");
			_pulseAbility = root.Q("pulse-ability");
			_dodgeRing = root.Q<RadialCooldown>("dodge-ring");
			_pulseRing = root.Q<RadialCooldown>("pulse-ring");
			_dodgeKey = root.Q<Label>("dodge-key");
			_pulseKey = root.Q<Label>("pulse-key");
			_storyLine = root.Q<Label>("story-line");
			_saveStatus = root.Q<Label>("save-status");
			_saveRun = root.Q<Button>("save-run");
			_loadRun = root.Q<Button>("load-run");
			_quests = GetComponent<QuestPresenter>();
			_prompt = root.Q<Label>("prompt");
			_progress = root.Q("progress");
			_progressFill = root.Q("progress-fill");
			_messageQueue = new HudMessageQueue(root.Q("messages"),
				root.Q<TemplateContainer>("message-template").templateSource, _text, _messageSeconds, _maxMessages);
			_woodCount = root.Q<Label>("wood-count");
			_stoneCount = root.Q<Label>("stone-count");
			// Compact layout when the logical panel gets narrow (4:3, or a large user UI scale).
			_root.RegisterCallback<GeometryChangedEvent>(_ =>
				_root.EnableInClassList("hud-root--compact", _root.layout.width < CompactWidth));
			_inventoryPanel = new InventoryPanelPresenter(_session.Inventory, _text,
				root.Q<TemplateContainer>("bag"));
			_pausePanel = root.Q("pause");
			_pauseActions = root.Q("pause-actions");
			_resume = root.Q<Button>("resume");
			_navigation = new UiScreenStack();
			_navigation.SetRoot(_pauseActions);
			TemplateContainer deathReturnTemplate = root.Q<TemplateContainer>("death-return-instance");
			_deathReturn = new DeathReturnPresenter(_session, _pause, _text, _navigation, _pausePanel, _pauseActions,
				_resume, deathReturnTemplate.Q("death-return-screen"));
			_helpButton = root.Q<Button>("help");
			_help = new TutorialHelpPresenter(_session, _player, _text, root.Q<Label>("help-hint"),
				root.Q("tutorial-help-instance"));
			_helpButton.clicked += OpenHelp;
			_help.CloseButton.clicked += () => _navigation.CloseTop();
			_text.Apply(root, ("pause-title", "pause.title"), ("resume", "pause.resume"),
				("main-menu", "pause.menu"), ("save-run", "pause.save"), ("load-run", "pause.load"),
				("help", "pause.help"));
			_saveRun.clicked += () => RunSaveOperation(false);
			_loadRun.clicked += () => RunSaveOperation(true);
			Show(_saveStatus, false);
			Show(_storyLine, false);
			_resume.clicked += () => _pause.SetPaused(false);
			_pause.BackHandler = HandlePauseBack;
			Button mainMenu = root.Q<Button>("main-menu");
			mainMenu.clicked += ReturnToMainMenu;
			_uiSoundFeedback = new UiSoundFeedback(root, () => _audio.Play(_uiClickCue));
			Show(_pausePanel, false);
			_session.Notified += OnNotified;
			_session.CommandReported += OnCommandReported;
			_session.Narrated += OnNarrated;
			_session.Form.Changed += OnFormChanged;
			_loadRun.SetEnabled(RoadsSaves.HasSave);
			if (RoadsSaves.ContinueRequested)
			{
				// Continue from the menu: the save's one-time flags decide which lines were already seen.
				RoadsSaves.ContinueRequested = false;
				RunSaveOperation(true);
			}
			else
			{
				_session.NarrateOnce(StoryEventIds.RoadsAwake);
			}
		}

		private void OnFormChanged(PlayerForm form, bool animated)
		{
			// One story line for the first real transformation; later shifts are sound and VFX only (Narrative 01 §2).
			if (animated && form == PlayerForm.Spirit)
			{
				_session.NarrateOnce(StoryEventIds.FirstShift);
			}
		}

		/// <summary>At most one atmospheric line on screen and one waiting; newer lines replace the waiting one.</summary>
		private void OnNarrated(string key)
		{
			if (!GameHud.StoryCaptionsEnabled)
			{
				return;
			}
			if (_storyKey == null)
			{
				_storyKey = key;
				_storyRemaining = ReadingTime.Seconds(_text.Get(key));
			}
			else
			{
				_pendingStoryKey = key;
			}
		}

		private void UpdateStoryLine(bool warning)
		{
			bool captionsEnabled = GameHud.StoryCaptionsEnabled;
			if (!captionsEnabled)
			{
				_storyKey = _pendingStoryKey = null;
				_storyRemaining = 0f;
			}
			// Warnings outrank story lines: the line is hidden and its clock waits, input is never blocked.
			if (_storyKey != null && !warning && !_pause.IsPaused)
			{
				_storyRemaining -= Time.unscaledDeltaTime;
				if (_storyRemaining <= 0f)
				{
					_storyKey = _pendingStoryKey;
					_pendingStoryKey = null;
					_storyRemaining = _storyKey == null ? 0f : ReadingTime.Seconds(_text.Get(_storyKey));
				}
			}
			bool visible = captionsEnabled && _storyKey != null && !warning;
			Show(_storyLine, visible);
			if (visible && !ReferenceEquals(_storyKey, _shownStoryKey))
			{
				_shownStoryKey = _storyKey;
				_storyLine.text = _text.Get(_storyKey);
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
				_session.Narrated -= OnNarrated;
				_session.Form.Changed -= OnFormChanged;
			}
		}

		private void OnNotified(string text)
		{
			_messageQueue?.Add(text, Time.unscaledTime);
		}

		private void OnCommandReported(CommandResult result)
		{
			_messageQueue?.Add(result, Time.unscaledTime);
		}

		private void Update()
		{
			if (_form == null)
			{
				return;
			}
			// Locale and bindings only change in a paused screen; re-read every text when the pause state flips.
			if (_textPaused != _pause.IsPaused)
			{
				_textPaused = _pause.IsPaused;
				InvalidateText();
			}

			bool spirit = _session.Form.Current == PlayerForm.Spirit;
			if (Changed(ref _shownForm, spirit ? 1 : 0))
			{
				_form.text = _text.Get(spirit ? "ui.form.spirit" : "ui.form.human");
				_form.EnableInClassList("form-label--spirit", spirit);
				_root.EnableInClassList("roads-hud--spirit", spirit);
				_formGlyph.EnableInClassList("ui-glyph--spirit", spirit);
				_formGlyph.EnableInClassList("ui-glyph--human", !spirit);
			}

			PlayerVitals vitals = _session.Vitals;
			bool showWarmth = _session.WarmthIsRelevant;
			Show(_warmthWidget, showWarmth);
			if (showWarmth)
			{
				SetPercent(_warmthFill, ref _shownWarmthFill, vitals.Warmth / vitals.MaxWarmth);
				int warmth = Mathf.CeilToInt(vitals.Warmth);
				if (Changed(ref _shownWarmth, vitals.IsWarm ? warmth : -1 - warmth))
				{
					_warmthFill.EnableInClassList("roads-bar__fill--warm", vitals.IsWarm);
					_warmthFill.EnableInClassList("roads-bar__fill--cold", !vitals.IsWarm);
					_warmthLabel.text = _text.Get("hud.warmth", warmth, _text.Get(vitals.IsWarm ? "hud.warm" : "hud.cold"));
				}
			}
			float health = Mathf.Clamp01(vitals.Health / vitals.MaxHealth);
			SetPercent(_healthFill, ref _shownHealthFill, health);
			int healthPoints = Mathf.CeilToInt(vitals.Health);
			int maxHealth = Mathf.CeilToInt(vitals.MaxHealth);
			if (Changed(ref _shownHealth, healthPoints) | Changed(ref _shownMaxHealth, maxHealth))
			{
				_healthLabel.text = $"{healthPoints}/{maxHealth}";
				_vitals.EnableInClassList("roads-vitals--low", health <= LowHealthFraction);
			}

			UpdateAbilities();
			if (_controlsStale)
			{
				_controlsStale = false;
				_controls.text = _player.Input.ResolveBindingTokens(_text.Get("hud.roads.controls"));
			}

			string objective = _quests != null ? _quests.Objective : string.Empty;
			if (!string.Equals(objective, _shownObjective))
			{
				_shownObjective = objective;
				Show(_objectiveCard, !string.IsNullOrEmpty(objective));
				_objective.text = objective;
			}
			UpdatePhase();
			UpdateWeather();

			UpdateInteractionPrompt();
			// Field notes are functional help: independent of the story-caption setting, hidden with the bag or pause.
			_help.Update(!_pause.IsPaused && !_player.InventoryOpen, Time.unscaledDeltaTime);

			Inventory inventory = _session.Inventory;
			if (Changed(ref _shownWood, inventory.Count(ItemIds.Wood)))
			{
				_woodCount.text = _shownWood.ToString();
			}
			if (Changed(ref _shownStone, inventory.Count(ItemIds.Stone)))
			{
				_stoneCount.text = _shownStone.ToString();
			}
			_inventoryPanel.SetVisible(_player.InventoryOpen);

			_messageQueue?.Update(Time.unscaledTime);

			if (_showingPause != _pause.IsPaused)
			{
				_showingPause = _pause.IsPaused;
				Show(_pausePanel, _showingPause);
				if (_navigation.CurrentModal == null)
				{
					_navigation.SetRoot(_pauseActions, _showingPause ? _resume : null);
				}
			}
		}

		/// <summary>Forget every shown text so the next frame re-reads it in the current locale and bindings.</summary>
		private void InvalidateText()
		{
			_shownForm = _shownWarmth = _shownHealth = _shownMaxHealth = _shownWood = _shownStone = Unset;
			_shownPhase = _shownDay = _shownShelter = _shownExposure = _shownWeather = _shownForecast = Unset;
			_shownDodgeTenths = _shownPulseTenths = Unset;
			_shownObjective = _shownPrompt = _shownStoryKey = null;
			_shownDodgeKey = _shownPulseKey = null;
			_controlsStale = true;
			_inventoryPanel?.Refresh();
			_help?.Invalidate();
		}

		/// <summary>Help is a screen of the pause stack: Esc/Back and Close return focus to the Help button.</summary>
		private void OpenHelp()
		{
			if (!_pause.IsPaused || _navigation.CurrentScreen != _pauseActions)
			{
				return;
			}
			_help.RefreshScreen();
			_navigation.PushScreen(_help.Screen, _helpButton, _help.CloseButton);
		}

		private void UpdateInteractionPrompt()
		{
			bool interactionUiVisible = !_pause.IsPaused && !_player.InventoryOpen;
			string prompt = interactionUiVisible ? _player.FocusPrompt : null;
			if (!string.Equals(prompt, _shownPrompt))
			{
				_shownPrompt = prompt;
				Show(_prompt, !string.IsNullOrEmpty(prompt));
				_prompt.text = prompt ?? string.Empty;
			}
			float progress = _player.PendingProgress;
			Show(_progress, interactionUiVisible && progress > 0f);
			SetPercent(_progressFill, ref _shownProgressFill, progress);
		}

		private void UpdatePhase()
		{
			WorldClock clock = _session.Clock;
			int phase = clock.IsNight ? 2 : clock.IsDusk ? 1 : 0;
			if (phase == 1 && _lastPhase == 0)
			{
				OnNotified(_text.Get("ui.warn.dusk"));
			}
			_lastPhase = phase;
			if (Changed(ref _shownPhase, phase))
			{
				_phase.text = phase switch
				{
					2 => _text.Get("ui.phase.night"),
					1 => _text.Get("ui.phase.dusk"),
					_ => _text.Get("ui.phase.day")
				};
				_phase.EnableInClassList("phase--dusk", phase == 1);
				_phase.EnableInClassList("phase--night", phase == 2);
				_phaseGlyph.EnableInClassList("ui-glyph--night", phase == 2);
				_phaseGlyph.EnableInClassList("ui-glyph--clear", phase != 2);
			}
			if (Changed(ref _shownDay, clock.DayIndex))
			{
				_dayLabel.text = _text.Get("hud.day.number", clock.DayIndex + 1);
			}
			_dayDial.Phase = clock.DayPhase;

			Sanctuary sanctuary = _session.Sanctuary;
			Show(_shelterChip, sanctuary.PlayerInside);
			if (sanctuary.PlayerInside)
			{
				FuelTank hearth = sanctuary.Hearth;
				int shelter = sanctuary.IsLit ? Mathf.CeilToInt(hearth.Seconds) : -1;
				if (Changed(ref _shownShelter, shelter))
				{
					_shelter.text = sanctuary.IsLit ? _text.Get("hud.shelter", shelter) : _text.Get("hud.shelter.out");
					_shelterChip.EnableInClassList("shelter-chip--lit", sanctuary.IsLit);
				}
				SetPercent(_fuelFill, ref _shownFuelFill, hearth.MaxSeconds > 0f ? hearth.Seconds / hearth.MaxSeconds : 0f);
			}

			FormDirector forms = _session.Forms;
			bool warning = forms != null && forms.IsWarning;
			Show(_exposureBand, warning);
			if (warning)
			{
				// One authoritative grace state, never throttled; the band disappears as soon as protection returns (N01).
				if (Changed(ref _shownExposure, sanctuary.PlayerInside ? 1 : 0))
				{
					_exposure.text = _text.Get(sanctuary.PlayerInside ? "ui.warn.hearth_out" : "ui.warn.unprotected");
				}
				float grace = forms.Exposure + forms.ExposureRemaining;
				SetPercent(_graceFill, ref _shownGraceFill, grace > 0f ? forms.ExposureRemaining / grace : 0f);
			}
			if (phase == 2 && _session.Form.Current == PlayerForm.Human && sanctuary.IsProtected
				&& OnceFlags.TryMark(_session.Progress, "ui.info.sanctuary"))
			{
				OnNotified(_text.Get("ui.info.sanctuary"));
			}
			UpdateStoryLine(warning);
		}

		private void UpdateWeather()
		{
			WorldClock clock = _session.Clock;
			bool warning = clock.Weather == WeatherState.Warning;
			bool storm = clock.Weather == WeatherState.Storm;
			int remaining = Mathf.CeilToInt(clock.WeatherRemaining);
			if (Changed(ref _shownWeather, storm ? remaining : -1))
			{
				_weatherStatus.text = storm ? _text.Get("hud.storm", remaining) : _text.Get("hud.calm");
				_weatherGlyph.EnableInClassList("ui-glyph--clear", !storm);
				_weatherGlyph.EnableInClassList("ui-glyph--blizzard", storm);
				_weatherStatus.EnableInClassList("roads-weather__status--storm", storm);
			}
			Show(_weatherForecast, warning);
			if (warning && Changed(ref _shownForecast, remaining))
			{
				_weatherForecastStatus.text = _text.Get("hud.warning", remaining);
			}
		}

		/// <summary>Ability rings read the form capability, binding and remaining cooldown straight from the player model.</summary>
		private void UpdateAbilities()
		{
			PlayerTuning tuning = _session.Tuning.Player;
			bool canDodge = _session.Form.Allows(PlayerAction.Dodge);
			Show(_dodgeAbility, canDodge);
			int dodgeTenths = 0;
			if (canDodge)
			{
				float remaining = _player.DodgeCooldownRemaining;
				_dodgeRing.Ready = 1f - remaining / Mathf.Max(0.01f, tuning.DodgeCooldownSeconds);
				_dodgeAbility.EnableInClassList("roads-ability--cooling", remaining > 0f);
				_shownDodgeKey ??= _dodgeKey.text = _player.Input.GetBindingDisplayString("Dodge", 0);
				dodgeTenths = Mathf.CeilToInt(remaining * 10f);
			}

			bool canPulse = _session.Form.Allows(PlayerAction.Pulse);
			Show(_pulseAbility, canPulse);
			int pulseTenths = 0;
			if (canPulse)
			{
				float pulse = _player.PulseCooldownRemaining;
				_pulseRing.Ready = 1f - pulse / Mathf.Max(0.01f, tuning.ImpulseCooldownSeconds);
				_pulseAbility.EnableInClassList("roads-ability--cooling", pulse > 0f);
				_shownPulseKey ??= _pulseKey.text = _player.Input.GetBindingDisplayString("Pulse", 0);
				pulseTenths = Mathf.CeilToInt(pulse * 10f);
			}
			// Seconds next to the ring, read from the model at 0.1 s steps; hidden while every ability is ready.
			if (Changed(ref _shownDodgeTenths, dodgeTenths) | Changed(ref _shownPulseTenths, pulseTenths))
			{
				string status = null;
				if (dodgeTenths > 0)
				{
					status = _text.Get("hud.dodge.cooldown", dodgeTenths / 10f, _shownDodgeKey);
				}
				if (pulseTenths > 0)
				{
					string line = _text.Get("hud.pulse.cooldown", pulseTenths / 10f, _shownPulseKey);
					status = status == null ? line : $"{status}\n{line}";
				}
				Show(_pulseLabel, status != null);
				_pulseLabel.text = status ?? string.Empty;
			}
		}

		private static bool Changed(ref int shown, int value)
		{
			if (shown == value)
			{
				return false;
			}
			shown = value;
			return true;
		}

		/// <summary>Bar width in 0.1 % steps; layout is only dirtied when the visible fill moves.</summary>
		private static void SetPercent(VisualElement fill, ref float shown, float fraction)
		{
			float percent = Mathf.Round(Mathf.Clamp01(fraction) * 1000f) / 10f;
			if (!Mathf.Approximately(percent, shown))
			{
				shown = percent;
				fill.style.width = Length.Percent(percent);
			}
		}

		private bool HandlePauseBack() => _navigation != null
			&& (_navigation.CancelPointerCapture() || _navigation.CloseTop());

		private async void RunSaveOperation(bool load)
		{
			if (_pause.SaveOperationInProgress || !_saveOperation.TryBegin(destroyCancellationToken, out var request))
			{
				return;
			}
			_pause.SaveOperationInProgress = true;
			_pausePanel.SetEnabled(false);
			_saveStatus.text = _text.Get(load ? "save.loading" : "save.saving");
			Show(_saveStatus, true);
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
					_storyKey = _pendingStoryKey = null;
					// A load replaces the whole state: no dusk notice for the jump, and every text is re-read.
					_lastPhase = -1;
					_help.ResetAfterLoad();
					InvalidateText();
				}
				else
				{
					await _saves.SaveAsync(request.Token);
					if (this == null || !request.IsCurrent)
					{
						return;
					}
					_loadRun.SetEnabled(true);
				}
				_saveStatus.text = _text.Get(load ? "save.loaded" : "save.saved");
			}
			catch (System.OperationCanceledException) when (request.Token.IsCancellationRequested) { }
			catch (System.Exception exception)
			{
				await Awaitable.MainThreadAsync();
				if (this != null && request.IsCurrent)
				{
					_saveStatus.text = exception is System.IO.FileNotFoundException
						? _text.Get("save.missing")
						: _text.Get(load ? "save.load.failure" : "save.write.failure");
					Debug.LogWarning(exception.Message);
				}
			}
			finally
			{
				if (this != null && request.IsCurrent)
				{
					_pause.SaveOperationInProgress = false;
					_pausePanel.SetEnabled(true);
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

		private static void Show(VisualElement element, bool visible)
		{
			DisplayStyle display = visible ? DisplayStyle.Flex : DisplayStyle.None;
			if (element.style.display.keyword != StyleKeyword.Undefined || element.style.display.value != display)
			{
				element.style.display = display;
			}
		}
	}
}
