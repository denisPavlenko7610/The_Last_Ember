using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class DodgeStateTests
	{
		[Test]
		public void DodgeConsumesItsDistanceAndBlocksUntilCooldownExpires()
		{
			var dodge = new DodgeState();

			Assert.IsTrue(dodge.TryStart(Vector2.right * 4f, 2f, 0.25f, 2f));
			Vector2 first = dodge.ConsumeDisplacement(0.1f);
			Vector2 last = dodge.ConsumeDisplacement(0.25f);

			Assert.That(first.x, Is.EqualTo(0.8f).Within(0.0001f));
			Assert.That(last.x, Is.EqualTo(1.2f).Within(0.0001f));
			Assert.IsFalse(dodge.IsActive);
			Assert.That(dodge.CooldownRemaining, Is.EqualTo(2f));
			Assert.IsFalse(dodge.TryStart(Vector2.up, 2f, 0.25f, 2f));

			dodge.Tick(0.75f);
			Assert.That(dodge.CooldownRemaining, Is.EqualTo(1.25f).Within(0.0001f));
			dodge.Tick(1.25f);

			Assert.That(dodge.CooldownRemaining, Is.EqualTo(0f));
			Assert.IsTrue(dodge.TryStart(Vector2.up, 2f, 0.25f, 2f));
		}

		[Test]
		public void RestoredCooldownDoesNotResumeAnInProgressDodge()
		{
			var dodge = new DodgeState();
			Assert.IsTrue(dodge.TryStart(Vector2.right, 2f, 0.25f, 2f));

			dodge.RestoreCooldown(1.5f);

			Assert.IsFalse(dodge.IsActive);
			Assert.That(dodge.CooldownRemaining, Is.EqualTo(1.5f));
			Assert.IsFalse(dodge.TryStart(Vector2.up, 2f, 0.25f, 2f));
		}

		[TestCase(0f, 0.25f, 2f)]
		[TestCase(2f, 0f, 2f)]
		[TestCase(2f, 0.25f, -1f)]
		public void InvalidTuningCannotStartDodge(float distance, float duration, float cooldown)
		{
			var dodge = new DodgeState();

			Assert.IsFalse(dodge.TryStart(Vector2.right, distance, duration, cooldown));
			Assert.IsFalse(dodge.IsActive);
		}
	}
}