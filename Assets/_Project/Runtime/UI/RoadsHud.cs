using System.Collections.Generic;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine;
using RD.SceneFlow;
using UnityEngine.UIElements;
using VContainer;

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

		private readonly List<Label> _bagSlots = new();
		private readonly List<(Label label, float until)> _messages = new();

		private GameSession _session;
		private PauseService _pause;
		private PlayerController _player;
		private EmberText _text;
		private ISceneFlow _scenes;

		private Label _form;
		private VisualElement _healthFill;
		private Label _healthLabel;
		private Label _pulseLabel;
		private Label _controls;
		private Label _objective;
		private Label _phase;
		private Label _shelter;
		private Label _exposure;
		private Label _storyLine;
		private Label _saveStatus;
		private Button _saveRun;
		private Button _loadRun;
		private int _shownPhase = -1;
		private string _storyKey;
		private string _pendingStoryKey;
		private float _storyRemaining;
		private RoadsSaves _saves;
		private QuestPresenter _quests;
		private Label _prompt;
		private VisualElement _progress;
		private VisualElement _progressFill;
		private VisualElement _messageList;
		private VisualTreeAsset _messageTemplate;
		private Label _resources;
		private VisualElement _bag;
		private VisualElement _pausePanel;
		private Button _resume;
		private bool _showingPause;


		[Inject]
		public void Construct(GameSession session, PauseService pause, PlayerController player, EmberText text, RoadsSaves saves,
			ISceneFlow scenes)
		{
			_scenes = scenes;
			_saves = saves;
			_session = session;
			_pause = pause;
			_player = player;
			_text = text;
		}

		private void Start()
		{
			VisualElement root = GetComponent<UIDocument>().rootVisualElement;
			_form = root.Q<Label>("form-label");
			_healthFill = root.Q("health-fill");
			_healthLabel = root.Q<Label>("health-label");
			_pulseLabel = root.Q<Label>("pulse-label");
			_controls = root.Q<Label>("controls");
			_objective = root.Q<Label>("objective");
			_phase = root.Q<Label>("phase");
			_shelter = root.Q<Label>("shelter");
			_exposure = root.Q<Label>("exposure");
			_storyLine = root.Q<Label>("story-line");
			_saveStatus = root.Q<Label>("save-status");
			_saveRun = root.Q<Button>("save-run");
			_loadRun = root.Q<Button>("load-run");
			_quests = GetComponent<QuestPresenter>();
			_prompt = root.Q<Label>("prompt");
			_progress = root.Q("progress");
			_progressFill = root.Q("progress-fill");
			_messageList = root.Q("messages");
			_messageTemplate = root.Q<TemplateContainer>("message-template").templateSource;
			_resources = root.Q<Label>("resources");
			_bag = root.Q("bag");
			_pausePanel = root.Q("pause");
			_resume = root.Q<Button>("resume");
			VisualTreeAsset slotTemplate = root.Q<TemplateContainer>("bag-slot-template").templateSource;
			for (int i = 0; i < _session.Inventory.SlotCount; i++)
			{
				Label slot = slotTemplate.Instantiate().Q<Label>();
				_bag.Add(slot);
				_bagSlots.Add(slot);
			}
			_text.Apply(root, ("pause-title", "pause.title"), ("resume", "pause.resume"),
				("main-menu", "pause.menu"), ("save-run", "pause.save"), ("load-run", "pause.load"));
			_saveRun.clicked += () => RunSaveOperation(false);
			_loadRun.clicked += () => RunSaveOperation(true);
			Show(_saveStatus, false);
			Show(_storyLine, false);
			_resume.clicked += () => _pause.SetPaused(false);
			Button mainMenu = root.Q<Button>("main-menu");
			mainMenu.clicked += ReturnToMainMenu;
			Show(_pausePanel, false);
			_session.Notified += OnNotified;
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
			bool visible = _storyKey != null && !warning;
			Show(_storyLine, visible);
			if (visible)
			{
				_storyLine.text = _text.Get(_storyKey);
			}
		}

		private void OnDestroy()
		{
			if (_session != null)
			{
				_session.Notified -= OnNotified;
				_session.Narrated -= OnNarrated;
				_session.Form.Changed -= OnFormChanged;
			}
		}

		private void OnNotified(string text)
		{
			if (_messageList == null)
			{
				return;
			}
			// Repeated denials (holding a key as the spirit) refresh the last line instead of flooding the list.
			if (_messages.Count > 0 && _messages[^1].label.text == text)
			{
				_messages[^1] = (_messages[^1].label, Time.unscaledTime + _messageSeconds);
				return;
			}
			Label label = _messageTemplate.Instantiate().Q<Label>();
			label.text = text;
			_messageList.Add(label);
			_messages.Add((label, Time.unscaledTime + _messageSeconds));
			while (_messages.Count > _maxMessages)
			{
				_messages[0].label.RemoveFromHierarchy();
				_messages.RemoveAt(0);
			}
		}

		private void Update()
		{
			if (_form == null)
			{
				return;
			}
			bool spirit = _session.Form.Current == PlayerForm.Spirit;
			_form.text = _text.Get(spirit ? "ui.form.spirit" : "ui.form.human");
			_form.EnableInClassList("form-label--spirit", spirit);

			PlayerVitals vitals = _session.Vitals;
			_healthFill.style.width = Length.Percent(Mathf.Clamp01(vitals.Health / vitals.MaxHealth) * 100f);
			_healthLabel.text = _text.Get("hud.health", Mathf.CeilToInt(vitals.Health), string.Empty);
			float pulse = _player.PulseCooldownRemaining;
			Show(_pulseLabel, spirit);
			string pulseBinding = _player.Input.GetBindingDisplayString("Pulse", 0);
			_pulseLabel.text = pulse > 0f
				? _text.Get("hud.pulse.cooldown", pulse, pulseBinding)
				: _text.Get("hud.pulse.free", pulseBinding);
			_controls.text = _text.Get("hud.roads.controls", _player.Input.GetBindingDisplayString("Dodge", 0), pulseBinding);

			string objective = _quests != null ? _quests.Objective : string.Empty;
			Show(_objective, !string.IsNullOrEmpty(objective));
			_objective.text = objective;
			UpdatePhase();

			string prompt = _player.FocusPrompt;
			Show(_prompt, !string.IsNullOrEmpty(prompt) && !_pause.IsPaused);
			_prompt.text = prompt;
			float progress = _player.PendingProgress;
			Show(_progress, progress > 0f);
			_progressFill.style.width = Length.Percent(progress * 100f);

			Inventory inventory = _session.Inventory;
			_resources.text = _text.Get("hud.roads.stock", inventory.Count(ItemIds.Wood), inventory.Count(ItemIds.Stone));
			Show(_bag, _player.InventoryOpen);
			if (_player.InventoryOpen)
			{
				for (int i = 0; i < _bagSlots.Count; i++)
				{
					ItemStack slot = inventory.GetSlot(i);
					_bagSlots[i].text = slot.Id == null ? string.Empty : $"{_text.Item(slot.Id)}\n{slot.Count}";
				}
			}

			for (int i = _messages.Count - 1; i >= 0; i--)
			{
				if (Time.unscaledTime >= _messages[i].until)
				{
					_messages[i].label.RemoveFromHierarchy();
					_messages.RemoveAt(i);
				}
			}

			if (_showingPause != _pause.IsPaused)
			{
				_showingPause = _pause.IsPaused;
				Show(_pausePanel, _showingPause);
				if (_showingPause)
				{
					_resume.schedule.Execute(_resume.Focus);
				}
			}
		}

		private void UpdatePhase()
		{
			WorldClock clock = _session.Clock;
			int phase = clock.IsNight ? 2 : clock.IsDusk ? 1 : 0;
			_phase.text = phase switch
			{
				2 => _text.Get("ui.phase.night"),
				1 => _text.Get("ui.phase.dusk"),
				_ => _text.Get("ui.phase.day")
			};
			_phase.EnableInClassList("phase--dusk", phase == 1);
			_phase.EnableInClassList("phase--night", phase == 2);
			if (phase == 1 && _shownPhase == 0)
			{
				OnNotified(_text.Get("ui.warn.dusk"));
			}
			_shownPhase = phase;

			Sanctuary sanctuary = _session.Sanctuary;
			Show(_shelter, sanctuary.PlayerInside);
			_shelter.text = sanctuary.IsLit
				? _text.Get("hud.shelter", Mathf.CeilToInt(sanctuary.Hearth.Seconds))
				: _text.Get("hud.shelter.out");
			_shelter.EnableInClassList("shelter--safe", sanctuary.IsLit);

			FormDirector forms = _session.Forms;
			bool warning = forms != null && forms.IsWarning;
			Show(_exposure, warning);
			if (warning)
			{
				// One authoritative grace state; the line disappears as soon as protection returns (N01).
				_exposure.text = _text.Get(sanctuary.PlayerInside ? "ui.warn.hearth_out" : "ui.warn.unprotected");
			}
			if (phase == 2 && _session.Form.Current == PlayerForm.Human && sanctuary.IsProtected
				&& OnceFlags.TryMark(_session.Progress, "ui.info.sanctuary"))
			{
				OnNotified(_text.Get("ui.info.sanctuary"));
			}
			UpdateStoryLine(warning);
		}

		private async void RunSaveOperation(bool load)
		{
			if (_pause.SaveOperationInProgress)
			{
				return;
			}
			_pause.SaveOperationInProgress = true;
			_pausePanel.SetEnabled(false);
			_saveStatus.text = _text.Get(load ? "save.loading" : "save.saving");
			Show(_saveStatus, true);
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
					_storyKey = _pendingStoryKey = null;
					_shownPhase = -1;
				}
				else
				{
					await _saves.SaveAsync(destroyCancellationToken);
					_loadRun.SetEnabled(true);
				}
				_saveStatus.text = _text.Get(load ? "save.loaded" : "save.saved");
			}
			catch (System.OperationCanceledException) when (this == null) { }
			catch (System.Exception exception)
			{
				await Awaitable.MainThreadAsync();
				if (this != null)
				{
					_saveStatus.text = exception is System.IO.FileNotFoundException
						? _text.Get("save.missing")
						: _text.Get(load ? "save.load.failure" : "save.write.failure");
					Debug.LogWarning(exception.Message);
				}
			}
			finally
			{
				if (this != null)
				{
					_pause.SaveOperationInProgress = false;
					_pausePanel.SetEnabled(true);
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

		private static void Show(VisualElement element, bool visible) =>
			element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
	}
}
