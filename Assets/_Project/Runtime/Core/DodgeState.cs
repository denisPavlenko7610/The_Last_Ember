using UnityEngine;

namespace LastEmber.Core
{
	public sealed class DodgeState
	{
		private Vector2 _direction;
		private float _distanceRemaining;
		private float _speed;

		public float CooldownRemaining { get; private set; }
		public bool IsActive => _distanceRemaining > 0f;

		public bool TryStart(Vector2 direction, float distance, float duration, float cooldown)
		{
			float directionLengthSquared = direction.sqrMagnitude;
			if (IsActive || CooldownRemaining > 0f || !float.IsFinite(direction.x) || !float.IsFinite(direction.y)
				|| !float.IsFinite(directionLengthSquared) || directionLengthSquared <= 0.0001f
				|| !float.IsFinite(distance) || distance <= 0f
				|| !float.IsFinite(duration) || duration <= 0f || !float.IsFinite(cooldown) || cooldown < 0f)
			{
				return false;
			}

			float speed = distance / duration;
			if (!float.IsFinite(speed) || speed <= 0f)
			{
				return false;
			}

			_direction = direction.normalized;
			_distanceRemaining = distance;
			_speed = speed;
			CooldownRemaining = cooldown;
			return true;
		}

		public Vector2 ConsumeDisplacement(float deltaTime)
		{
			if (!IsActive || !float.IsFinite(deltaTime) || deltaTime <= 0f)
			{
				return Vector2.zero;
			}

			float distance = Mathf.Min(_distanceRemaining, _speed * deltaTime);
			Vector2 displacement = _direction * distance;
			_distanceRemaining = Mathf.Max(0f, _distanceRemaining - distance);
			if (!IsActive)
			{
				_direction = Vector2.zero;
				_speed = 0f;
			}
			return displacement;
		}

		public void Tick(float deltaTime)
		{
			if (float.IsFinite(deltaTime) && deltaTime > 0f)
			{
				CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaTime);
			}
		}

		public void RestoreCooldown(float remaining)
		{
			CancelMotion();
			CooldownRemaining = float.IsFinite(remaining) ? Mathf.Max(0f, remaining) : 0f;
		}

		public void CancelMotion()
		{
			_direction = Vector2.zero;
			_distanceRemaining = 0f;
			_speed = 0f;
		}
	}
}