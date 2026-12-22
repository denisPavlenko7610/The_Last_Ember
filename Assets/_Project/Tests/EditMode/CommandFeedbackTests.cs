using LastEmber.Core;
using NUnit.Framework;

namespace LastEmber.Tests.EditMode
{
	public sealed class CommandFeedbackTests
	{
		[Test]
		public void AvailabilityCarriesReasonKeyAndArguments()
		{
			var availability = ActionAvailability.Unavailable(new LocalizedFeedback("build.need", "2 stone"));

			Assert.IsFalse(availability.CanExecute);
			Assert.AreEqual("build.need", availability.Reason.Key);
			CollectionAssert.AreEqual(new object[] { "2 stone" }, availability.Reason.Arguments);
			Assert.IsTrue(ActionAvailability.Available.CanExecute);
			Assert.IsTrue(ActionAvailability.Available.Reason.IsEmpty);
		}

		[Test]
		public void CommandResultPreservesStatusAndActualItemDeltas()
		{
			var changes = new[] { new ItemDelta(ItemIds.Wood, -2), new ItemDelta(ItemIds.Stone, 1) };
			CommandResult result = CommandResult.Succeeded(new LocalizedFeedback("build.success"), changes);
			changes[0] = new ItemDelta(ItemIds.Wood, 8);
			((ItemDelta[])result.ItemDeltas)[0] = new ItemDelta(ItemIds.Wood, 9);

			Assert.AreEqual(CommandResultStatus.Succeeded, result.Status);
			CollectionAssert.AreEqual(new[] { new ItemDelta(ItemIds.Wood, -2), new ItemDelta(ItemIds.Stone, 1) },
				result.ItemDeltas);
			Assert.AreEqual("build.success", result.Feedback.Key);
		}

		[Test]
		public void CommandIdentityUsesStructuredFeedbackRatherThanRenderedText()
		{
			CommandResult first = CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			CommandResult same = CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			CommandResult refreshed = CommandResult.Denied(new LocalizedFeedback("interaction.full", "localized argument"));
			CommandResult differentReason = CommandResult.Denied(new LocalizedFeedback("ui.error.materials"));
			CommandResult differentOutcome = CommandResult.Succeeded(new LocalizedFeedback("interaction.full"));

			Assert.IsTrue(first.Equals(same));
			Assert.IsFalse(first.Equals(refreshed));
			Assert.IsTrue(first.HasSameNotificationIdentity(refreshed));
			Assert.IsFalse(first.Equals(differentReason));
			Assert.IsFalse(first.Equals(differentOutcome));
		}

		[Test]
		public void CanAddAllPredictsWholeBagWithoutMutatingInventory()
		{
			var inventory = new Inventory(1, 2);
			Assert.IsTrue(inventory.TryAdd(ItemIds.Wood, 2));
			var bag = new[] { new ItemStack(ItemIds.Stone, 1) };

			Assert.IsFalse(inventory.CanAddAll(bag));
			Assert.AreEqual(0, inventory.Count(ItemIds.Stone));
			Assert.AreEqual(2, inventory.Count(ItemIds.Wood));

			var room = new Inventory(2, 2);
			Assert.IsTrue(room.CanAddAll(bag));
			Assert.AreEqual(0, room.Count(ItemIds.Stone));
		}
	}
}