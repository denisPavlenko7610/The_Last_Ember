using System;
using System.Collections.Generic;

namespace LastEmber.Core
{
	public static class ItemIds
	{
		public const string Wood = "wood";
		public const string Stone = "stone";
		public const string Resin = "resin";
		public const string EmberSeed = "ember_seed";
		public const string BridgePart = "bridge_part";

		public static bool IsOrdinary(string id) => id == Wood || id == Stone || id == Resin;
	}

	[Serializable]
	public struct ItemStack
	{
		public string Id;
		public int Count;

		public ItemStack(string id, int count)
		{
			Id = id;
			Count = count;
		}

		public override string ToString() => $"{Count} {Id}";
	}

	/// <summary>Slot inventory with atomic add/spend (contracts §4). Gather on a full inventory is rejected whole.</summary>
	public sealed class Inventory
	{
		private readonly string[] _ids;
		private readonly int[] _counts;

		public Inventory(int slots, int maxStack)
		{
			if (slots <= 0 || maxStack <= 0)
			{
				throw new ArgumentException("Inventory needs positive slots and stack size.");
			}
			_ids = new string[slots];
			_counts = new int[slots];
			MaxStack = maxStack;
		}

		public event Action Changed;
		public int SlotCount => _ids.Length;
		public int MaxStack { get; }

		public ItemStack GetSlot(int index) => new(_ids[index], _counts[index]);

		public void RestoreSlots(ItemStack[] slots)
		{
			for (int index = 0; index < SlotCount; index++)
			{
				ItemStack slot = slots[index];
				_ids[index] = slot.Count == 0 ? null : slot.Id;
				_counts[index] = slot.Count;
			}
			Changed?.Invoke();
		}

		public int Count(string id)
		{
			int total = 0;
			for (int i = 0; i < _ids.Length; i++)
			{
				if (_ids[i] == id)
				{
					total += _counts[i];
				}
			}
			return total;
		}

		public bool CanAdd(string id, int amount)
		{
			if (string.IsNullOrEmpty(id) || amount <= 0)
			{
				return false;
			}
			int room = 0;
			for (int i = 0; i < _ids.Length && room < amount; i++)
			{
				if (_ids[i] == null)
				{
					room += MaxStack;
				}
				else if (_ids[i] == id)
				{
					room += MaxStack - _counts[i];
				}
			}
			return room >= amount;
		}

		public bool TryAdd(string id, int amount)
		{
			if (!CanAdd(id, amount))
			{
				return false;
			}
			int remaining = amount;
			for (int i = 0; i < _ids.Length && remaining > 0; i++)
			{
				if (_ids[i] == id && _counts[i] < MaxStack)
				{
					int put = Math.Min(MaxStack - _counts[i], remaining);
					_counts[i] += put;
					remaining -= put;
				}
			}
			for (int i = 0; i < _ids.Length && remaining > 0; i++)
			{
				if (_ids[i] == null)
				{
					int put = Math.Min(MaxStack, remaining);
					_ids[i] = id;
					_counts[i] = put;
					remaining -= put;
				}
			}
			Changed?.Invoke();
			return true;
		}

		public bool TryAddAll(IReadOnlyList<ItemStack> stacks)
		{
			Dictionary<string, int> totals = Aggregate(stacks);
			if (totals == null)
			{
				return false;
			}
			// Simulate on a copy so a mixed bag never lands partially.
			var probe = Clone();
			foreach (KeyValuePair<string, int> pair in totals)
			{
				if (!probe.TryAdd(pair.Key, pair.Value))
				{
					return false;
				}
			}
			Array.Copy(probe._ids, _ids, _ids.Length);
			Array.Copy(probe._counts, _counts, _counts.Length);
			Changed?.Invoke();
			return true;
		}

		public bool CanAfford(IReadOnlyList<ItemStack> cost)
		{
			Dictionary<string, int> totals = Aggregate(cost);
			if (totals == null)
			{
				return false;
			}
			foreach (KeyValuePair<string, int> pair in totals)
			{
				if (Count(pair.Key) < pair.Value)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Describe what is missing for a cost, e.g. "1 stone, 2 resin"; empty when affordable.</summary>
		public string DescribeShortfall(IReadOnlyList<ItemStack> cost, Func<string, string> itemName = null)
		{
			Dictionary<string, int> totals = Aggregate(cost) ?? new Dictionary<string, int>();
			var parts = new List<string>();
			foreach (KeyValuePair<string, int> pair in totals)
			{
				int missing = pair.Value - Count(pair.Key);
				if (missing > 0)
				{
					parts.Add($"{missing} {itemName?.Invoke(pair.Key) ?? pair.Key}");
				}
			}
			return string.Join(", ", parts);
		}

		public bool TrySpend(IReadOnlyList<ItemStack> cost)
		{
			if (!CanAfford(cost))
			{
				return false;
			}
			foreach (KeyValuePair<string, int> pair in Aggregate(cost))
			{
				RemoveUnchecked(pair.Key, pair.Value);
			}
			Changed?.Invoke();
			return true;
		}

		public bool TryRemove(string id, int amount) => TrySpend(new[] { new ItemStack(id, amount) });

		/// <summary>Remove a fraction (rounded up per item, at least one when present) of ordinary items.</summary>
		public List<ItemStack> TakeFraction(float fraction, Func<string, bool> eligible)
		{
			var taken = new List<ItemStack>();
			var seen = new HashSet<string>();
			foreach (string id in _ids)
			{
				if (id == null || !seen.Add(id) || !eligible(id))
				{
					continue;
				}
				int count = Count(id);
				int take = Math.Min(count, (int)Math.Ceiling(count * fraction));
				if (take > 0)
				{
					RemoveUnchecked(id, take);
					taken.Add(new ItemStack(id, take));
				}
			}
			if (taken.Count > 0)
			{
				Changed?.Invoke();
			}
			return taken;
		}

		public void Clear()
		{
			Array.Clear(_ids, 0, _ids.Length);
			Array.Clear(_counts, 0, _counts.Length);
			Changed?.Invoke();
		}

		private void RemoveUnchecked(string id, int amount)
		{
			for (int i = _ids.Length - 1; i >= 0 && amount > 0; i--)
			{
				if (_ids[i] != id)
				{
					continue;
				}
				int take = Math.Min(_counts[i], amount);
				_counts[i] -= take;
				amount -= take;
				if (_counts[i] == 0)
				{
					_ids[i] = null;
				}
			}
		}

		private Inventory Clone()
		{
			var copy = new Inventory(_ids.Length, MaxStack);
			Array.Copy(_ids, copy._ids, _ids.Length);
			Array.Copy(_counts, copy._counts, _counts.Length);
			return copy;
		}

		private static Dictionary<string, int> Aggregate(IReadOnlyList<ItemStack> stacks)
		{
			var totals = new Dictionary<string, int>();
			foreach (ItemStack stack in stacks)
			{
				if (string.IsNullOrEmpty(stack.Id) || stack.Count <= 0)
				{
					return null;
				}
				totals.TryGetValue(stack.Id, out int current);
				totals[stack.Id] = current + stack.Count;
			}
			return totals;
		}
	}
}
