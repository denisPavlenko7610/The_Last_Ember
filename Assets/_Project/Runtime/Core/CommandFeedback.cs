using System;
using System.Collections.Generic;

namespace LastEmber.Core
{
	public readonly struct LocalizedFeedback : IEquatable<LocalizedFeedback>
	{
		private readonly object[] _arguments;

		public LocalizedFeedback(string key, params object[] arguments)
		{
			Key = string.IsNullOrWhiteSpace(key)
				? throw new ArgumentException("A feedback key is required.", nameof(key))
				: key;
			_arguments = arguments == null ? Array.Empty<object>() : (object[])arguments.Clone();
		}

		public string Key { get; }
		public bool IsEmpty => string.IsNullOrEmpty(Key);
		public object[] Arguments => _arguments == null ? Array.Empty<object>() : (object[])_arguments.Clone();

		public bool Equals(LocalizedFeedback other)
		{
			if (!string.Equals(Key, other.Key, StringComparison.Ordinal))
			{
				return false;
			}

			int count = _arguments?.Length ?? 0;
			if (count != (other._arguments?.Length ?? 0))
			{
				return false;
			}

			for (int i = 0; i < count; i++)
			{
				if (!object.Equals(_arguments[i], other._arguments[i]))
				{
					return false;
				}
			}
			return true;
		}

		public override bool Equals(object obj) => obj is LocalizedFeedback other && Equals(other);

		public override int GetHashCode()
		{
			unchecked
			{
				int hash = Key == null ? 0 : StringComparer.Ordinal.GetHashCode(Key);
				if (_arguments != null)
				{
					foreach (object argument in _arguments)
					{
						hash = hash * 397 ^ (argument?.GetHashCode() ?? 0);
					}
				}
				return hash;
			}
		}
	}

	public readonly struct ActionAvailability
	{
		private ActionAvailability(bool canExecute, LocalizedFeedback reason)
		{
			CanExecute = canExecute;
			Reason = reason;
		}

		public static ActionAvailability Available { get; } = new(true, default);

		public bool CanExecute { get; }
		public LocalizedFeedback Reason { get; }

		public static ActionAvailability Unavailable(LocalizedFeedback reason) => reason.IsEmpty
			? throw new ArgumentException("An unavailable action requires a reason.", nameof(reason))
			: new ActionAvailability(false, reason);
	}

	public readonly struct ItemDelta : IEquatable<ItemDelta>
	{
		public ItemDelta(string itemId, int amount)
		{
			ItemId = string.IsNullOrWhiteSpace(itemId)
				? throw new ArgumentException("An item ID is required.", nameof(itemId))
				: itemId;
			Amount = amount;
		}

		public string ItemId { get; }
		public int Amount { get; }

		public bool Equals(ItemDelta other) => string.Equals(ItemId, other.ItemId, StringComparison.Ordinal)
			&& Amount == other.Amount;

		public override bool Equals(object obj) => obj is ItemDelta other && Equals(other);
		public override int GetHashCode() => (ItemId == null ? 0 : StringComparer.Ordinal.GetHashCode(ItemId)) * 397 ^ Amount;
	}

	public enum CommandResultStatus
	{
		Succeeded,
		Denied,
		NoChange
	}

	public readonly struct CommandResult : IEquatable<CommandResult>
	{
		private readonly ItemDelta[] _itemDeltas;

		private CommandResult(CommandResultStatus status, LocalizedFeedback feedback, ItemDelta[] itemDeltas)
		{
			Status = status;
			Feedback = feedback;
			_itemDeltas = itemDeltas == null ? Array.Empty<ItemDelta>() : (ItemDelta[])itemDeltas.Clone();
		}

		public CommandResultStatus Status { get; }
		public LocalizedFeedback Feedback { get; }
		public IReadOnlyList<ItemDelta> ItemDeltas => _itemDeltas == null
			? Array.Empty<ItemDelta>()
			: (ItemDelta[])_itemDeltas.Clone();

		public static CommandResult Succeeded(LocalizedFeedback feedback = default, params ItemDelta[] itemDeltas) =>
			new(CommandResultStatus.Succeeded, feedback, itemDeltas);

		public static CommandResult Denied(LocalizedFeedback reason) => reason.IsEmpty
			? throw new ArgumentException("A denied command requires a reason.", nameof(reason))
			: new CommandResult(CommandResultStatus.Denied, reason, null);

		public static CommandResult NoChange(LocalizedFeedback feedback = default) =>
			new(CommandResultStatus.NoChange, feedback, null);

		public bool Equals(CommandResult other)
		{
			if (Status != other.Status || !Feedback.Equals(other.Feedback))
			{
				return false;
			}

			int count = _itemDeltas?.Length ?? 0;
			if (count != (other._itemDeltas?.Length ?? 0))
			{
				return false;
			}

			for (int i = 0; i < count; i++)
			{
				if (!_itemDeltas[i].Equals(other._itemDeltas[i]))
				{
					return false;
				}
			}
			return true;
		}

		public bool HasSameNotificationIdentity(CommandResult other)
		{
			if (Feedback.IsEmpty || other.Feedback.IsEmpty || Status != other.Status
				|| !string.Equals(Feedback.Key, other.Feedback.Key, StringComparison.Ordinal))
			{
				return false;
			}

			int count = _itemDeltas?.Length ?? 0;
			if (count != (other._itemDeltas?.Length ?? 0))
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				if (!_itemDeltas[i].Equals(other._itemDeltas[i]))
				{
					return false;
				}
			}
			return true;
		}

		public override bool Equals(object obj) => obj is CommandResult other && Equals(other);
		public override int GetHashCode() => (int)Status * 397 ^ Feedback.GetHashCode();
	}
}