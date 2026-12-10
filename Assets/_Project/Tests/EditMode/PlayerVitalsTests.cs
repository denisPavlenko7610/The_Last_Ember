using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class PlayerVitalsTests
	{
		private PlayerTuning _tuning;

		[TearDown]
		public void TearDown() => Object.DestroyImmediate(_tuning);

		[Test]
		public void ApplyDamageRaisesDamagedOnlyForPositiveDamage()
		{
			_tuning = ScriptableObject.CreateInstance<PlayerTuning>();
			var vitals = new PlayerVitals(_tuning);
			int damagedCount = 0;
			vitals.Damaged += () => damagedCount++;

			vitals.ApplyDamage(0f);
			vitals.ApplyDamage(-1f);
			Assert.That(damagedCount, Is.Zero);

			vitals.ApplyDamage(10f);
			Assert.That(vitals.Health, Is.EqualTo(vitals.MaxHealth - 10f).Within(0.001f));
			Assert.That(damagedCount, Is.EqualTo(1));
		}
	}
}