using System.Threading;
using LastEmber.UI;
using NUnit.Framework;

namespace LastEmber.Tests
{
	public sealed class UiAsyncOperationGateTests
	{
		[Test]
		public void TryBegin_RejectsConcurrentWorkUntilTheCurrentRequestCompletes()
		{
			var gate = new UiAsyncOperationGate();
			Assert.IsTrue(gate.TryBegin(CancellationToken.None, out var request));
			Assert.IsFalse(gate.TryBegin(CancellationToken.None, out _));
			Assert.IsTrue(request.IsCurrent);

			gate.Complete(request);

			Assert.IsFalse(gate.IsBusy);
			Assert.IsTrue(gate.TryBegin(CancellationToken.None, out var next));
			Assert.IsTrue(next.IsCurrent);
		}

		[Test]
		public void Cancel_CancelsRequestAndIgnoresItsLateCompletion()
		{
			var gate = new UiAsyncOperationGate();
			Assert.IsTrue(gate.TryBegin(CancellationToken.None, out var stale));

			gate.Cancel();

			Assert.IsTrue(stale.Token.IsCancellationRequested);
			Assert.IsFalse(stale.IsCurrent);
			Assert.IsTrue(gate.TryBegin(CancellationToken.None, out var current));
			gate.Complete(stale);

			Assert.IsTrue(current.IsCurrent);
			Assert.IsTrue(gate.IsBusy);
		}

		[Test]
		public void BeginLatest_CancelsPreviousRequestAndKeepsNewestCurrent()
		{
			var gate = new UiAsyncOperationGate();
			Assert.IsTrue(gate.TryBegin(CancellationToken.None, out var previous));

			Assert.IsTrue(gate.BeginLatest(CancellationToken.None, out var latest));
			gate.Complete(previous);

			Assert.IsTrue(previous.Token.IsCancellationRequested);
			Assert.IsFalse(previous.IsCurrent);
			Assert.IsTrue(latest.IsCurrent);
		}

		[Test]
		public void OwnerCancellationInvalidatesRequest()
		{
			var gate = new UiAsyncOperationGate();
			using var owner = new CancellationTokenSource();
			Assert.IsTrue(gate.TryBegin(owner.Token, out var request));

			owner.Cancel();

			Assert.IsTrue(request.Token.IsCancellationRequested);
			Assert.IsFalse(request.IsCurrent);
			gate.Complete(request);
			Assert.IsFalse(gate.IsBusy);
		}
	}
}