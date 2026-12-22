using System;
using LastEmber.Core;
using RD.TopDownCharacter;
using UnityEngine;

namespace LastEmber.Gameplay
{
	internal sealed class PlayerMovementController
	{
		private readonly Transform _transform;
		private readonly Rigidbody _body;
		private readonly TopDownCharacter _character;
		private readonly GameSession _session;
		private readonly EmberInput _input;
		private readonly Camera _camera;
		private readonly Vector2 _zoomLimits;
		private readonly HumanMovement _humanMovement = new();
		private readonly DodgeState _dodge = new();

		public float DodgeCooldownRemaining => _dodge.CooldownRemaining;

		public PlayerMovementController(Transform transform, Rigidbody body, TopDownCharacter character, GameSession session,
			EmberInput input, Camera camera, Vector2 zoomLimits)
		{
			_transform = transform;
			_body = body;
			_character = character;
			_session = session;
			_input = input;
			_camera = camera;
			_zoomLimits = zoomLimits;
		}

		public void TickDodge(float deltaTime) => _dodge.Tick(deltaTime);

		public void ResetMovement() => _humanMovement.Reset();

		public void Stop()
		{
			_humanMovement.Reset();
			_character.SetMoveInput(Vector2.zero);
		}

		public void UpdateMovement()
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

		public void FixedUpdate()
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

		public void UpdateZoom()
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

		public void TryDodge(Func<PlayerAction, bool> permit, Action dodgePerformed)
		{
			if (!permit(PlayerAction.Dodge))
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
				direction = WorldXZ.Of(_transform.forward);
			}

			PlayerTuning tuning = _session.Tuning.Player;
			if (!_dodge.TryStart(direction, tuning.DodgeDistanceMeters, tuning.DodgeDurationSeconds,
					tuning.DodgeCooldownSeconds))
			{
				return;
			}

			_humanMovement.Reset();
			_character.SetMoveInput(Vector2.zero);
			dodgePerformed?.Invoke();
		}

		public void CaptureMotion(PlayerSnapshot snapshot) => snapshot.DodgeCooldown = _dodge.CooldownRemaining;

		public void RestoreMotion(PlayerSnapshot snapshot) => _dodge.RestoreCooldown(snapshot.DodgeCooldown);

		public void CancelDodge() => _dodge.CancelMotion();

		private Vector2 ReadWorldMoveInput()
		{
			Vector2 raw = _input.Move.ReadValue<Vector2>();
			float yaw = _camera != null ? _camera.transform.eulerAngles.y : 0f;
			Vector3 world = Quaternion.Euler(0f, yaw, 0f) * new Vector3(raw.x, 0f, raw.y);
			return new Vector2(world.x, world.z);
		}
	}
}