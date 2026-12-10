using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	/// <summary>R02: one hero, two forms, one capability check (GDD §3.2, §3.5, §13).</summary>
	public sealed class FormRulesTests
	{
		private static FormTuningSettings Roads(PlayerForm start = PlayerForm.Human) =>
			new() { Rules = FormRuleSet.Roads, StartForm = start, TransitionSeconds = 0.8f };

		[TestCase(PlayerAction.Gather)]
		[TestCase(PlayerAction.Craft)]
		[TestCase(PlayerAction.Build)]
		[TestCase(PlayerAction.Plant)]
		[TestCase(PlayerAction.OpenCache)]
		[TestCase(PlayerAction.Restore)]
		[TestCase(PlayerAction.WeaponAttack)]
		public void ToolsAndWeaponsAreHumanOnly(PlayerAction action)
		{
			Assert.IsTrue(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Human, action));
			Assert.IsFalse(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Spirit, action));
		}

		[TestCase(PlayerAction.Pulse)]
		[TestCase(PlayerAction.RememberTrace)]
		public void PulseAndTracesAreSpiritOnly(PlayerAction action)
		{
			Assert.IsFalse(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Human, action));
			Assert.IsTrue(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Spirit, action));
		}

		[TestCase(PlayerAction.Move)]
		[TestCase(PlayerAction.Pickup)]
		[TestCase(PlayerAction.Interact)]
		[TestCase(PlayerAction.Hearth)]
		[TestCase(PlayerAction.Rest)]
		[TestCase(PlayerAction.Save)]
		[TestCase(PlayerAction.UseItem)]
		[TestCase(PlayerAction.Dodge)]
		public void SharedActionsWorkInBothForms(PlayerAction action)
		{
			Assert.IsTrue(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Human, action));
			Assert.IsTrue(FormRules.Allows(FormRuleSet.Roads, PlayerForm.Spirit, action));
		}

		[Test]
		public void LegacyValleyKeepsEveryAbility()
		{
			foreach (PlayerAction action in System.Enum.GetValues(typeof(PlayerAction)))
			{
				Assert.IsTrue(FormRules.Allows(FormRuleSet.Legacy, PlayerForm.Spirit, action), action.ToString());
			}
			Assert.AreEqual(FormRuleSet.Legacy, new FormTuningSettings().Rules, "Assets without the field must stay Legacy.");
		}

		[Test]
		public void TransformationBlocksOnlyTransactionsUntilItEnds()
		{
			var form = new PlayerFormState(Roads(PlayerForm.Spirit));
			Assert.IsTrue(form.Transform(PlayerForm.Human));
			Assert.IsTrue(form.IsTransforming);
			Assert.AreEqual(FormCheck.Transforming, form.Check(PlayerAction.Gather));
			Assert.AreEqual(FormCheck.Allowed, form.Check(PlayerAction.Move));
			Assert.AreEqual(FormCheck.WrongForm, form.Check(PlayerAction.Pulse));
			form.Tick(0.5f);
			Assert.AreEqual(FormCheck.Transforming, form.Check(PlayerAction.Build));
			form.Tick(0.31f);
			Assert.IsFalse(form.IsTransforming);
			Assert.AreEqual(FormCheck.Allowed, form.Check(PlayerAction.Gather));
		}

		[TestCase(PlayerAction.Pickup)]
		[TestCase(PlayerAction.Hearth)]
		[TestCase(PlayerAction.UseItem)]
		public void ItemTransactionsAreBlockedDuringFormTransition(PlayerAction action)
		{
			var form = new PlayerFormState(Roads());
			Assert.IsTrue(form.Transform(PlayerForm.Spirit));

			Assert.AreEqual(FormCheck.Transforming, form.Check(action));
		}

		[Test]
		public void TransformToSameFormDoesNothing()
		{
			var form = new PlayerFormState(Roads());
			int events = 0;
			form.Changed += (_, _) => events++;
			Assert.IsFalse(form.Transform(PlayerForm.Human));
			Assert.AreEqual(0, events);
			Assert.IsFalse(form.IsTransforming);
		}

		[Test]
		public void RestoreSnapsWithoutEffect()
		{
			var form = new PlayerFormState(Roads());
			bool? animated = null;
			form.Changed += (_, a) => animated = a;
			form.Restore(PlayerForm.Spirit);
			Assert.AreEqual(PlayerForm.Spirit, form.Current);
			Assert.IsFalse(form.IsTransforming);
			Assert.AreEqual(false, animated);
			form.Transform(PlayerForm.Human);
			Assert.AreEqual(true, animated);
		}

		[Test]
		public void SwitchingFormsKeepsSharedHealthItemsAndClock()
		{
			var tuning = EmberTuningTestFactory.Create();
			try
			{
				tuning.Forms.Value = Roads();
				var session = new GameSession(tuning);
				session.Vitals.ApplyDamage(37f);
				Assert.IsTrue(session.Inventory.TryAdd(ItemIds.Wood, 3));
				session.Advance(2f);
				float health = session.Vitals.Health;
				float elapsed = session.Clock.Elapsed;

				session.Form.Transform(PlayerForm.Spirit);
				session.Advance(1f);
				session.Form.Transform(PlayerForm.Human);
				session.Advance(1f);

				Assert.AreEqual(health, session.Vitals.Health);
				Assert.AreEqual(3, session.Inventory.Count(ItemIds.Wood));
				Assert.AreEqual(elapsed + 2f, session.Clock.Elapsed, 1e-4f);
				Assert.IsFalse(session.Form.IsTransforming, "The transition runs on game time inside Advance.");
			}
			finally
			{
				EmberTuningTestFactory.Destroy(tuning);
			}
		}
	}
}
