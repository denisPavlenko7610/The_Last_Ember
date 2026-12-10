using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class HumanMovementTests
	{
		private PlayerTuning _tuning;
		private HumanMovement _movement;

		[SetUp]
		public void SetUp()
		{
			_tuning = ScriptableObject.CreateInstance<PlayerTuning>();
			_movement = new HumanMovement();
		}

		[TearDown]
		public void TearDown() => Object.DestroyImmediate(_tuning);

		[Test]
		public void AcceleratesToConfiguredSpeedWithoutExceedingIt()
		{
			Vector2 initial = _movement.Advance(Vector2.up, _tuning, 0.1f);
			Vector2 maximum = _movement.Advance(Vector2.up, _tuning, 1f);

			Assert.That(initial.magnitude, Is.EqualTo(1.2f).Within(0.001f));
			Assert.That(maximum.magnitude, Is.EqualTo(_tuning.SpeedMps).Within(0.001f));
		}

		[Test]
		public void BrakesToRestWhenInputIsReleased()
		{
			_movement.Advance(Vector2.up, _tuning, 1f);

			Vector2 braking = _movement.Advance(Vector2.zero, _tuning, 0.1f);
			Vector2 stopped = _movement.Advance(Vector2.zero, _tuning, 1f);

			Assert.That(braking.magnitude, Is.EqualTo(2.2f).Within(0.001f));
			Assert.That(stopped, Is.EqualTo(Vector2.zero));
		}

		[Test]
		public void TurnsTowardNewDirectionAtConfiguredRate()
		{
			_tuning.HumanTurnDegreesPerSecond = 180f;
			_movement.Advance(Vector2.right, _tuning, 1f);

			Vector2 turning = _movement.Advance(Vector2.up, _tuning, 0.25f);

			Assert.That(Vector2.SignedAngle(Vector2.right, turning), Is.EqualTo(45f).Within(0.001f));
			Assert.That(turning.magnitude, Is.EqualTo(_tuning.SpeedMps).Within(0.001f));
		}

		[Test]
		public void DiagonalInputDoesNotExceedConfiguredTopSpeed()
		{
			Vector2 diagonal = _movement.Advance(Vector2.one, _tuning, 1f);

			Assert.That(diagonal.magnitude, Is.EqualTo(_tuning.SpeedMps).Within(0.001f));
		}
	}
}