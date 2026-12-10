using System;
using UnityEngine;

namespace LastEmber.Core
{
	public sealed class HumanMovement
	{
		private const float MinimumSpeed = 0.0001f;

		public Vector2 Velocity { get; private set; }

		public Vector2 Advance(Vector2 input, PlayerTuning tuning, float deltaTime)
		{
			if (tuning == null)
			{
				throw new ArgumentNullException(nameof(tuning));
			}
			if (float.IsNaN(input.x) || float.IsInfinity(input.x) || float.IsNaN(input.y) || float.IsInfinity(input.y))
			{
				throw new ArgumentException("Movement input must be finite.", nameof(input));
			}
			if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
			{
				throw new ArgumentOutOfRangeException(nameof(deltaTime));
			}
			if (deltaTime == 0f)
			{
				return Velocity;
			}

			Vector2 target = Vector2.ClampMagnitude(input, 1f) * tuning.SpeedMps;
			float currentSpeed = Velocity.magnitude;
			float targetSpeed = target.magnitude;
			if (targetSpeed <= MinimumSpeed)
			{
				Velocity = Vector2.MoveTowards(Velocity, Vector2.zero, tuning.HumanBrakingMps2 * deltaTime);
				if (Velocity.sqrMagnitude <= MinimumSpeed * MinimumSpeed)
				{
					Velocity = Vector2.zero;
				}
				return Velocity;
			}

			float speedRate = targetSpeed < currentSpeed
				? tuning.HumanBrakingMps2
				: tuning.HumanAccelerationMps2;
			float nextSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedRate * deltaTime);
			Vector2 direction = target.normalized;
			if (currentSpeed > MinimumSpeed)
			{
				float currentAngle = Mathf.Atan2(Velocity.y, Velocity.x) * Mathf.Rad2Deg;
				float targetAngle = Mathf.Atan2(target.y, target.x) * Mathf.Rad2Deg;
				float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle,
					tuning.HumanTurnDegreesPerSecond * deltaTime) * Mathf.Deg2Rad;
				direction = new Vector2(Mathf.Cos(nextAngle), Mathf.Sin(nextAngle));
			}

			Velocity = direction * nextSpeed;
			return Velocity;
		}

		public void Reset() => Velocity = Vector2.zero;
	}
}