using System.Threading;

namespace LastEmber.UI
{
	public sealed class UiAsyncOperationGate
	{
		private CancellationTokenSource _cancellation;
		private int _generation;

		public bool IsBusy => _cancellation != null;

		public bool TryBegin(CancellationToken lifetime, out Request request)
		{
			request = default;
			if (IsBusy || lifetime.IsCancellationRequested)
			{
				return false;
			}

			_cancellation = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
			request = new Request(this, ++_generation, _cancellation.Token);
			return true;
		}

		public bool BeginLatest(CancellationToken lifetime, out Request request)
		{
			Cancel();
			return TryBegin(lifetime, out request);
		}

		public void Complete(Request request)
		{
			if (!ReferenceEquals(request._owner, this) || request._generation != _generation || _cancellation == null)
			{
				return;
			}

			_cancellation.Dispose();
			_cancellation = null;
		}

		public void Cancel()
		{
			_generation++;
			CancellationTokenSource cancellation = _cancellation;
			_cancellation = null;
			if (cancellation == null)
			{
				return;
			}

			cancellation.Cancel();
			cancellation.Dispose();
		}

		private bool IsCurrent(int generation) => generation == _generation && _cancellation != null
			&& !_cancellation.IsCancellationRequested;

		public readonly struct Request
		{
			internal readonly UiAsyncOperationGate _owner;
			internal readonly int _generation;

			internal Request(UiAsyncOperationGate owner, int generation, CancellationToken token)
			{
				_owner = owner;
				_generation = generation;
				Token = token;
			}

			public CancellationToken Token { get; }
			public bool IsCurrent => _owner != null && _owner.IsCurrent(_generation);
		}
	}
}