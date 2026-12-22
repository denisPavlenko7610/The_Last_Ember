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
		private PlayerMovementController _movement;
		private PlayerCombatController _combat;
		private PlayerInteractionController _interaction;
		private PlayerDeathController _death;
		private InputActionAsset _inputActions;
		private IDisposable _saveOperationInputContext;

		public EmberInput Input { get; private set; }
		public string FocusPrompt => _interaction?.FocusPrompt;
		public ActionAvailability FocusAvailability => _interaction?.FocusAvailability ?? ActionAvailability.Available;
		public float PendingProgress => _interaction?.PendingProgress ?? 0f;
		public float PulseCooldownRemaining => _combat?.PulseCooldownRemaining ?? 0f;
		public float DodgeCooldownRemaining => _movement?.DodgeCooldownRemaining ?? 0f;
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
			_movement = new PlayerMovementController(transform, _body, _character, _session, Input, _camera, _zoomLimits);
			_combat = new PlayerCombatController(_session, transform, _visual, _pulseBurst, Permit, OnWeaponAttackPerformed);
			_interaction = new PlayerInteractionController(_session, Input, _text, transform, _body, _camera,
				FormAvailability, OnGathered);
			_death = new PlayerDeathController(_session, transform, _body, _character, _movement, _interaction, Input,
				() => _lootBagPrefab, () => _prefabInstantiator, () => _build?.Cancel(), () => InventoryOpen = false);
			_pause.PausedChanged += OnPauseStateChanged;
			_pause.SaveOperationChanged += OnSaveOperationChanged;
			_session.Progress.Checkpoint = transform.position;
			_session.Form.Changed += OnFormChanged;
			SynchronizeInputContext();
			SynchronizeSaveOperationInputContext(_pause.SaveOperationInProgress);
		}

		private void OnDestroy()
		{
			_interaction?.Dispose();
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
			_movement.ResetMovement();
			// A started-but-unfinished interaction is dropped without spending anything (GDD §3.5).
			_interaction.CancelPending();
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
					_movement.Stop();
				}
				return;
			}
			SynchronizeInputContext();
			if (_pause.IsPaused)
			{
				Input.ClearPresses();
				_movement.Stop();
				return;
			}

			float dt = Time.deltaTime;
			_movement.TickDodge(dt);
			if (Input.Consume(Input.Inventory))
			{
				InventoryOpen = !InventoryOpen;
				SynchronizeInputContext();
			}

			_movement.UpdateMovement();
			_movement.UpdateZoom();

			Vector2 xz = WorldXZ.Of(transform.position);
			_session.Vitals.Tick(dt, _session.Heat.SampleStationary(xz), _session.Heat.SamplePermanent(xz),
				_session.IsStorm, _session.ActiveProfile, _session.Tuning.Heat);
			if (_session.Vitals.IsDead)
			{
				_death.Die();
				return;
			}

			_combat.Tick(dt);
			_interaction.Update(dt);

			bool building = _build != null && _build.IsActive;
			if (!building && Input.Consume(Input.Attack))
			{
				_combat.TryAttack();
			}
			if (Input.Consume(Input.Pulse))
			{
				_combat.TryPulse();
			}
			if (Input.Consume(Input.Dodge))
			{
				_movement.TryDodge(Permit, OnDodgePerformed);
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
			_interaction.CancelPending();
			_movement.Stop();
		}

		private void FixedUpdate() => _movement.FixedUpdate();

		public bool TryGetPointerGround(out Vector3 point) => _movement.TryGetPointerGround(out point);

		private void OnWeaponAttackPerformed()
		{
			if (WeaponAttackPerformed != null)
			{
				WeaponAttackPerformed.Invoke();
			}
			else
			{
				_visual?.TriggerAttack();
			}
		}

		private void OnGathered() => GatherPerformed?.Invoke();

		private void OnDodgePerformed() => DodgePerformed?.Invoke();

		internal bool CanSpawnLoot => _death.CanSpawnLoot;

		internal LootBag SpawnLoot(Vector3 position, IEnumerable<ItemStack> stacks) => _death.SpawnLoot(position, stacks);

		internal void CaptureMotion(PlayerSnapshot snapshot)
		{
			snapshot.Position = _body.position;
			snapshot.Yaw = transform.eulerAngles.y;
			_combat.CaptureMotion(snapshot);
			_movement.CaptureMotion(snapshot);
		}

		internal void RestoreMotion(PlayerSnapshot snapshot)
		{
			_build?.Cancel();
			_interaction.Reset();
			InventoryOpen = false;
			Input.ClearPresses();
			_movement.ResetMovement();
			_character.ResetMotion();
			_body.position = snapshot.Position;
			_body.rotation = Quaternion.Euler(0f, snapshot.Yaw, 0f);
			transform.SetPositionAndRotation(_body.position, _body.rotation);
			_combat.RestoreMotion(snapshot);
			_movement.RestoreMotion(snapshot);
		}
	}
}
