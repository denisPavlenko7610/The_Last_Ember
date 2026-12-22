using System;
using System.Collections.Generic;
using LastEmber.Core;
using RD.TopDownCharacter;
using UnityEngine;
using UnityEngine.InputSystem;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The one player root: camera-relative movement through the TopDownCharacter motor, warmth/HP ticking,
	/// context interaction (E), attack (LMB), dodge (Left Shift), heat pulse (Space), death and respawn at the checkpoint.
	/// Every action passes the shared form check (<see cref="PlayerFormState"/>) before it starts.
	/// </summary>
	[DefaultExecutionOrder(10)]
	[RequireComponent(typeof(TopDownCharacter))]
	public sealed class PlayerController : MonoBehaviour
	{
		[SerializeField] private Camera _camera;
		[SerializeField] private EmberVisual _visual;
		[SerializeField] private LootBag _lootBagPrefab;
		[SerializeField] private ParticleSystem _pulseBurst;
		[SerializeField] private Vector2 _zoomLimits = new(4.5f, 9f);

		private GameSession _session;
		private EmberText _text;
		private PauseService _pause;
		private IPrefabInstantiator _prefabInstantiator;
		private TopDownCharacter _character;
		private Rigidbody _body;
		private BuildController _build;
		private readonly InteractionSelector _interactionSelector = new();
		private readonly HumanMovement _humanMovement = new();
		private readonly DodgeState _dodge = new();
		private IInteractable _focus;
		private IInteractable _pending;
		private float _pendingRemaining;
		private float _pendingTotal;
		private float _attackCooldown;
		private float _pulseCooldown;
		private float _pulseRemaining;
		private HeatSource _pulseSource;
		private InputActionAsset _inputActions;
		private IDisposable _saveOperationInputContext;

		public EmberInput Input { get; private set; }
		public string FocusPrompt { get; private set; }
		public ActionAvailability FocusAvailability { get; private set; } = ActionAvailability.Available;
		public float PendingProgress => _pending == null ? 0f : 1f - _pendingRemaining / Mathf.Max(0.01f, _pendingTotal);
		public float PulseCooldownRemaining => _pulseCooldown;
		public float DodgeCooldownRemaining => _dodge.CooldownRemaining;
		public Camera ViewCamera => _camera;
		public bool InventoryOpen { get; private set; }
		public event Action WeaponAttackPerformed;
		public event Action GatherPerformed;
		public event Action DodgePerformed;

		[Inject]
		public void Construct(
			GameSession session,
			PauseService pause,
			IPrefabInstantiator prefabInstantiator,
			EmberText text,
			InputActionAsset inputActions
		)
		{
			_session = session;
			_text = text;
			_pause = pause;
			_prefabInstantiator = prefabInstantiator;
			_inputActions = inputActions;
		}

		private void Awake()
		{
			_character = GetComponent<TopDownCharacter>();
			_body = GetComponent<Rigidbody>();
			_build = GetComponent<BuildController>();
		}

		private void Start()
		{
			Input = new EmberInput(_inputActions);
			_pause.PausedChanged += OnPauseStateChanged;
			_pause.SaveOperationChanged += OnSaveOperationChanged;
			_session.Progress.Checkpoint = transform.position;
			_session.Form.Changed += OnFormChanged;
			SynchronizeInputContext();
			SynchronizeSaveOperationInputContext(_pause.SaveOperationInProgress);
		}

		private void OnDestroy()
		{
			_interactionSelector.Clear();
			if (_pause != null)
			{
				_pause.PausedChanged -= OnPauseStateChanged;
				_pause.SaveOperationChanged -= OnSaveOperationChanged;
			}
			_saveOperationInputContext?.Dispose();
			_saveOperationInputContext = null;
			if (_session != null)
			{
				_session.Form.Changed -= OnFormChanged;
			}
			Input?.Dispose();
		}

		public IDisposable PushInputBlock()
		{
			if (Input == null)
			{
				throw new InvalidOperationException("Player input is not initialized.");
			}

			IDisposable inputContext = Input.PushBlockingContext();
			try
			{
				ResetGameplayInputState();
				return inputContext;
			}
			catch
			{
				inputContext.Dispose();
				throw;
			}
		}

		/// <summary>True when the current form may do this now; otherwise tells the player why (GDD §3.2, §3.5).</summary>
		public bool Permit(PlayerAction action)
		{
			ActionAvailability availability = FormAvailability(action);
			if (availability.CanExecute)
			{
				return true;
			}
			_session.ReportCommand(CommandResult.Denied(availability.Reason));
			return false;
		}

		private ActionAvailability FormAvailability(PlayerAction action)
		{
			FormCheck check = _session.Form.Check(action);
			if (check == FormCheck.Allowed)
			{
				return ActionAvailability.Available;
			}

			string key;
			if (check == FormCheck.Transforming)
			{
				key = "form.denied.transforming";
			}
			else if (action == PlayerAction.RememberTrace)
			{
				key = "ui.error.spirit_required";
			}
			else
			{
				key = FormRules.Allows(_session.Form.Rules, PlayerForm.Human, action)
					? "form.denied.human"
					: "form.denied.spirit";
			}
			return ActionAvailability.Unavailable(new LocalizedFeedback(key));
		}

		private void OnFormChanged(PlayerForm form, bool animated)
		{
			_humanMovement.Reset();
			// A started-but-unfinished interaction is dropped without spending anything (GDD §3.5).
			_pending = null;
			if (_build != null && !_session.Form.Allows(PlayerAction.Build))
			{
				_build.Cancel();
			}
		}

		private void Update()
		{
			if (Input.Consume(Input.Pause))
			{
				HandleBackInput();
				if (_pause.IsPaused)
				{
					Input.ClearPresses();
					_humanMovement.Reset();
					_character.SetMoveInput(Vector2.zero);
				}
				return;
			}
			SynchronizeInputContext();
			if (_pause.IsPaused)
			{
				Input.ClearPresses();
				_humanMovement.Reset();
				_character.SetMoveInput(Vector2.zero);
				return;
			}

			float dt = Time.deltaTime;
			_dodge.Tick(dt);
			if (Input.Consume(Input.Inventory))
			{
				InventoryOpen = !InventoryOpen;
				SynchronizeInputContext();
			}

			UpdateMovement();
			UpdateZoom();

			Vector2 xz = WorldXZ.Of(transform.position);
			_session.Vitals.Tick(dt, _session.Heat.SampleStationary(xz), _session.Heat.SamplePermanent(xz),
				_session.IsStorm, _session.ActiveProfile, _session.Tuning.Heat);
			if (_session.Vitals.IsDead)
			{
				Die();
				return;
			}

			_attackCooldown = Mathf.Max(0f, _attackCooldown - dt);
			_pulseCooldown = Mathf.Max(0f, _pulseCooldown - dt);
			UpdatePulse(dt);
			UpdateInteraction(dt);

			bool building = _build != null && _build.IsActive;
			if (!building && Input.Consume(Input.Attack))
			{
				TryAttack();
			}
			if (Input.Consume(Input.Pulse))
			{
				TryPulse();
			}
			if (Input.Consume(Input.Dodge))
			{
				TryDodge();
			}
			if (_visual != null)
			{
				_visual.SetWarmth(_session.Vitals.Warmth / _session.Vitals.MaxWarmth);
				_visual.SetVelocity(_body.linearVelocity);
			}
		}

		private void HandleBackInput()
		{
			if (_pause.IsPaused)
			{
				_pause.ToggleFromInput();
			}
			else if (_build != null && _build.IsActive)
			{
				_build.Cancel();
				Input.ClearPresses();
			}
			else if (InventoryOpen)
			{
				InventoryOpen = false;
			}
			else
			{
				_pause.ToggleFromInput();
			}

			SynchronizeInputContext();
		}

		private void SynchronizeInputContext()
		{
			bool gameplayEnabled = !_pause.IsPaused && !InventoryOpen;
			bool contextChanged = Input.IsGameplayEnabled != gameplayEnabled;
			Input.SetGameplayEnabled(gameplayEnabled);
			if (!contextChanged || gameplayEnabled)
			{
				return;
			}

			ResetGameplayInputState();
		}

		private void OnPauseStateChanged(bool paused) => SynchronizeInputContext();

		private void OnSaveOperationChanged(bool inProgress) => SynchronizeSaveOperationInputContext(inProgress);

		private void SynchronizeSaveOperationInputContext(bool inProgress)
		{
			if (Input == null)
			{
				return;
			}
			if (inProgress)
			{
				_saveOperationInputContext ??= PushInputBlock();
			}
			else
			{
				_saveOperationInputContext?.Dispose();
				_saveOperationInputContext = null;
			}
		}

		private void ResetGameplayInputState()
		{
			_build?.Cancel();
			_pending = null;
			_humanMovement.Reset();
			_character.SetMoveInput(Vector2.zero);
		}

		private void UpdateMovement()
		{
			Vector2 moveInput = ReadWorldMoveInput();
			if (_dodge.IsActive)
			{
				_humanMovement.Reset();
				_character.SetMoveInput(Vector2.zero);
			}
			else if (_session.Form.Current == PlayerForm.Human)
			{
				PlayerTuning tuning = _session.Tuning.Player;
				Vector2 velocity = _humanMovement.Advance(moveInput, tuning, Time.deltaTime);
				_character.SetMoveInput(velocity / tuning.SpeedMps);
			}
			else
			{
				_humanMovement.Reset();
				_character.SetMoveInput(moveInput);
			}
			if (_camera != null && TryGetPointerGround(out Vector3 point))
			{
				_character.AimAt(point);
			}
		}

		private Vector2 ReadWorldMoveInput()
		{
			Vector2 raw = Input.Move.ReadValue<Vector2>();
			float yaw = _camera != null ? _camera.transform.eulerAngles.y : 0f;
			Vector3 world = Quaternion.Euler(0f, yaw, 0f) * new Vector3(raw.x, 0f, raw.y);
			return new Vector2(world.x, world.z);
		}

		private void FixedUpdate()
		{
			if (!_dodge.IsActive || _body == null || Time.fixedDeltaTime <= 0f)
			{
				return;
			}

			Vector2 displacement = _dodge.ConsumeDisplacement(Time.fixedDeltaTime);
			Vector3 velocity = _body.linearVelocity;
			velocity.x = displacement.x / Time.fixedDeltaTime;
			velocity.z = displacement.y / Time.fixedDeltaTime;
			_body.linearVelocity = velocity;
		}

		private void UpdateZoom()
		{
			float scroll = EmberInput.Scroll;
			if (_camera != null && _camera.orthographic && Mathf.Abs(scroll) > 0.01f)
			{
				_camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize - Mathf.Sign(scroll) * 0.5f,
					_zoomLimits.x, _zoomLimits.y);
			}
		}

		public bool TryGetPointerGround(out Vector3 point)
		{
			point = default;
			if (_camera == null)
			{
				return false;
			}
			Ray ray = _camera.ScreenPointToRay(EmberInput.PointerPosition);
			var plane = new Plane(Vector3.up, Vector3.zero);
			if (!plane.Raycast(ray, out float distance))
			{
				return false;
			}
			point = ray.GetPoint(distance);
			return true;
		}

		private void UpdateInteraction(float dt)
		{
			_focus = FindFocus(out string prompt);
			FocusPrompt = Input.ResolveBindingTokens(prompt);
			if (_pending != null)
			{
				bool moved = Input.Move.ReadValue<Vector2>().sqrMagnitude > 0.01f;
				if (moved || _pending != _focus)
				{
					_pending = null;
				}
				else
				{
					_pendingRemaining -= dt;
					if (_pendingRemaining <= 0f)
					{
						IInteractable done = _pending;
						_pending = null;
						if (Permit(done.Action, done.Availability))
						{
							_session.ReportCommand(Interact(done));
						}
					}
				}
			}
			if (Input.Consume(Input.Alternate) && _pending == null && _focus is IAlternateInteractable alternate
				&& alternate.TryGetAlternatePrompt(out _) && Permit(alternate.AlternateAction, alternate.AlternateAvailability))
			{
				_session.ReportCommand(alternate.InteractAlternate());
			}
			bool interact = Input.Consume(Input.Interact);
			if (_pending == null && _focus != null && interact && Permit(_focus.Action, _focus.Availability))
			{
				if (_focus.InteractSeconds <= 0f)
				{
					_session.ReportCommand(Interact(_focus));
				}
				else
				{
					_pending = _focus;
					_pendingTotal = _pendingRemaining = _focus.InteractSeconds;
				}
			}
		}

		private IInteractable FindFocus(out string prompt)
		{
			float reach = _session.Tuning.Player.InteractionDistanceMeters;
			bool hasPointerRay = _camera != null && Mouse.current != null;
			Ray pointerRay = hasPointerRay ? _camera.ScreenPointToRay(EmberInput.PointerPosition) : default;
			IInteractable best = _interactionSelector.Select(transform, _body, reach, pointerRay, hasPointerRay,
				out prompt);
			FocusAvailability = ActionAvailability.Available;
			if (best != null)
			{
				FocusAvailability = GetAvailability(best.Action, best.Availability);
				prompt = AppendReason(prompt, FocusAvailability);
			}
			if (best is IAlternateInteractable alternate && alternate.TryGetAlternatePrompt(out string second))
			{
				ActionAvailability availability = GetAvailability(alternate.AlternateAction, alternate.AlternateAvailability);
				prompt = string.IsNullOrEmpty(prompt) ? AppendReason(second, availability)
					: prompt + "\n" + AppendReason(second, availability);
			}
			return best;
		}

		private ActionAvailability GetAvailability(PlayerAction action, ActionAvailability actionAvailability)
		{
			ActionAvailability formAvailability = FormAvailability(action);
			return formAvailability.CanExecute ? actionAvailability : formAvailability;
		}

		private bool Permit(PlayerAction action, ActionAvailability actionAvailability)
		{
			ActionAvailability availability = GetAvailability(action, actionAvailability);
			if (availability.CanExecute)
			{
				return true;
			}
			_session.ReportCommand(CommandResult.Denied(availability.Reason));
			return false;
		}

		private string AppendReason(string prompt, ActionAvailability availability)
		{
			if (availability.CanExecute || availability.Reason.IsEmpty)
			{
				return prompt;
			}
			string reason = _text.Get(availability.Reason.Key, availability.Reason.Arguments);
			return string.IsNullOrEmpty(prompt) ? reason : prompt + "\n" + reason;
		}

		private CommandResult Interact(IInteractable interactable)
		{
			if (interactable is not ResourceNode node)
			{
				return interactable.Interact();
			}

			node.Gathered += OnGathered;
			try
			{
				return node.Interact();
			}
			finally
			{
				node.Gathered -= OnGathered;
			}
		}

		private void OnGathered() => GatherPerformed?.Invoke();

		private void TryAttack()
		{
			if (_attackCooldown > 0f || !Permit(PlayerAction.WeaponAttack))
			{
				return;
			}
			PlayerTuning tuning = _session.Tuning.Player;
			_attackCooldown = tuning.AttackCooldownSeconds;
			Vector3 aim = transform.forward;
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				Vector3 offset = mote.transform.position - transform.position;
				offset.y = 0f;
				if (offset.magnitude > tuning.AttackRangeMeters + 0.4f
					|| Vector3.Angle(aim, offset) > tuning.AttackConeDegrees * 0.5f)
				{
					continue;
				}
				mote.TakeDamage(tuning.AttackDamage, transform.position);
			}
			if (WeaponAttackPerformed != null)
			{
				WeaponAttackPerformed.Invoke();
			}
			else
			{
				_visual?.TriggerAttack();
			}
		}

		private void TryPulse()
		{
			PlayerTuning tuning = _session.Tuning.Player;
			if (_pulseCooldown > 0f || !Permit(PlayerAction.Pulse))
			{
				return;
			}
			if (!_session.Vitals.TrySpendWarmth(tuning.ImpulseCostWarmth))
			{
				_session.ReportCommand(CommandResult.Denied(new LocalizedFeedback("interaction.pulse.cold")));
				return;
			}
			_pulseCooldown = tuning.ImpulseCooldownSeconds;
			_pulseRemaining = tuning.ImpulseDurationSeconds;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _session.Heat.AddSource(WorldXZ.Of(transform.position), tuning.ImpulseRadiusMeters, HeatSourceFlags.Pulse);
			_visual?.TriggerPulse();
			if (_pulseBurst != null)
			{
				_pulseBurst.Play();
			}
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				if (Vector3.Distance(mote.transform.position, transform.position) <= tuning.ImpulseRadiusMeters + 1.5f)
				{
					mote.WarmWithPulse(transform.position);
				}
			}
		}

		private void TryDodge()
		{
			if (!Permit(PlayerAction.Dodge))
			{
				return;
			}

			Vector2 direction = ReadWorldMoveInput();
			if (direction.sqrMagnitude <= 0.0001f)
			{
				direction = WorldXZ.Of(_body.linearVelocity);
			}
			if (direction.sqrMagnitude <= 0.0001f)
			{
				direction = WorldXZ.Of(transform.forward);
			}

			PlayerTuning tuning = _session.Tuning.Player;
			if (!_dodge.TryStart(direction, tuning.DodgeDistanceMeters, tuning.DodgeDurationSeconds,
					tuning.DodgeCooldownSeconds))
			{
				return;
			}

			_humanMovement.Reset();
			_character.SetMoveInput(Vector2.zero);
			DodgePerformed?.Invoke();
		}

		private void UpdatePulse(float dt)
		{
			if (_pulseSource == null)
			{
				return;
			}
			_pulseRemaining -= dt;
			if (_pulseRemaining <= 0f)
			{
				_session.Heat.RemoveSource(_pulseSource);
				_pulseSource = null;
			}
		}

		internal bool CanSpawnLoot => _lootBagPrefab != null;

		internal LootBag SpawnLoot(Vector3 position, IEnumerable<ItemStack> stacks)
		{
			LootBag bag = _prefabInstantiator.Instantiate(_lootBagPrefab, position, Quaternion.identity);
			try
			{
				bag.SetContents(stacks);
				return bag;
			}
			catch (Exception)
			{
				if (bag != null)
				{
					bag.gameObject.SetActive(false);
					Destroy(bag.gameObject);
				}
				throw;
			}
		}

		internal void CaptureMotion(PlayerSnapshot snapshot)
		{
			snapshot.Position = _body.position;
			snapshot.Yaw = transform.eulerAngles.y;
			snapshot.PulseCooldown = _pulseCooldown;
			snapshot.PulseRemaining = _pulseSource == null ? 0f : _pulseRemaining;
			snapshot.PulseCenter = _pulseSource == null ? Vector2.zero : _pulseSource.Center;
			snapshot.AttackCooldown = _attackCooldown;
			snapshot.DodgeCooldown = _dodge.CooldownRemaining;
		}

		internal void RestoreMotion(PlayerSnapshot snapshot)
		{
			_build?.Cancel();
			_focus = null;
			_pending = null;
			FocusPrompt = null;
			FocusAvailability = ActionAvailability.Available;
			InventoryOpen = false;
			Input.ClearPresses();
			_humanMovement.Reset();
			_character.ResetMotion();
			_body.position = snapshot.Position;
			_body.rotation = Quaternion.Euler(0f, snapshot.Yaw, 0f);
			transform.SetPositionAndRotation(_body.position, _body.rotation);
			_pulseCooldown = snapshot.PulseCooldown;
			_attackCooldown = snapshot.AttackCooldown;
			_dodge.RestoreCooldown(snapshot.DodgeCooldown);
			_pulseRemaining = snapshot.PulseRemaining;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _pulseRemaining > 0f
				? _session.Heat.AddSource(snapshot.PulseCenter, _session.Tuning.Player.ImpulseRadiusMeters, HeatSourceFlags.Pulse)
				: null;
		}

		private void Die()
		{
			_build?.Cancel();
			_pending = null;
			_focus = null;
			FocusPrompt = null;
			FocusAvailability = ActionAvailability.Available;
			InventoryOpen = false;
			Input?.ClearPresses();
			List<ItemStack> dropped = CreateDeathDrop();
			Vector3 checkpoint = _session.Progress.Checkpoint;
			_body.position = checkpoint;
			transform.position = checkpoint;
			_humanMovement.Reset();
			_dodge.CancelMotion();
			_character.ResetMotion();
			_session.Vitals.Restore();
			// Respawn decides the form from clock and place, without replaying the transformation (GDD §3.5).
			_session.Forms?.RequestResolve();
			_session.ReportReturnedFromDeath(dropped);
		}

		private List<ItemStack> CreateDeathDrop()
		{
			if (!CanSpawnLoot)
			{
				return new List<ItemStack>();
			}

			List<ItemStack> dropped = _session.Inventory.PreviewFraction(_session.Tuning.DeathDropFraction, ItemIds.IsOrdinary);
			if (dropped.Count == 0)
			{
				return dropped;
			}

			LootBag bag;
			try
			{
				bag = SpawnLoot(new Vector3(transform.position.x, 0f, transform.position.z), dropped);
			}
			catch (Exception)
			{
				return new List<ItemStack>();
			}
			if (bag == null)
			{
				return new List<ItemStack>();
			}

			if (!_session.Inventory.TrySpend(dropped))
			{
				bag.gameObject.SetActive(false);
				Destroy(bag.gameObject);
				return new List<ItemStack>();
			}
			return dropped;
		}
	}
}
