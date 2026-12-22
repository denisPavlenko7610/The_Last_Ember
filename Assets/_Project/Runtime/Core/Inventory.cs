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
		private readonly Dictionary<string, int> _itemMaxStacks;

		public Inventory(int slots, int maxStack)
			: this(slots, maxStack, (Dictionary<string, int>)null)
		{
		}

		public Inventory(int slots, int maxStack, ItemCatalog itemCatalog)
			: this(slots, maxStack, itemCatalog != null
				? itemCatalog.BuildStackLimitIndex()
				: throw new ArgumentNullException(nameof(itemCatalog)))
		{
		}

		private Inventory(int slots, int maxStack, Dictionary<string, int> itemMaxStacks)
		{
			if (slots <= 0 || maxStack <= 0)
			{
				throw new ArgumentException("Inventory needs positive slots and stack size.");
			}
			_ids = new string[slots];
			_counts = new int[slots];
			MaxStack = maxStack;
			_itemMaxStacks = itemMaxStacks;
		}

		public event Action Changed;
		public int SlotCount => _ids.Length;
		public int MaxStack { get; }

		public ItemStack GetSlot(int index) => new(_ids[index], _counts[index]);

		public int GetMaxStack(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
			{
				return 0;
			}

			if (_itemMaxStacks == null)
			{
				return MaxStack;
			}

			return _itemMaxStacks.TryGetValue(id, out int maxStack) ? Math.Min(MaxStack, maxStack) : 0;
		}

		public bool TryMoveSlot(int fromIndex, int toIndex)
		{
			if (fromIndex < 0 || fromIndex >= SlotCount || toIndex < 0 || toIndex >= SlotCount
				|| fromIndex == toIndex || _ids[fromIndex] == null)
			{
				return false;
			}

			string targetId = _ids[toIndex];
			int targetCount = _counts[toIndex];
			_ids[toIndex] = _ids[fromIndex];
			_counts[toIndex] = _counts[fromIndex];
			_ids[fromIndex] = targetId;
			_counts[fromIndex] = targetCount;
			Changed?.Invoke();
			return true;
		}

		public void RestoreSlots(ItemStack[] slots)
		{
			ItemStack[] restored = NormalizeSlots(slots);

			for (int index = 0; index < SlotCount; index++)
			{
				ItemStack slot = restored[index];
				_ids[index] = slot.Count == 0 ? null : slot.Id;
				_counts[index] = slot.Count;
			}
			Changed?.Invoke();
		}

		public bool CanRestoreSlots(ItemStack[] slots)
		{
			try
			{
				NormalizeSlots(slots);
				return true;
			}
			catch (ArgumentException)
			{
				return false;
			}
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
			int maxStack = GetMaxStack(id);
			if (maxStack <= 0 || amount <= 0)
			{
				return false;
			}
			long room = 0;
			for (int i = 0; i < _ids.Length && room < amount; i++)
			{
				if (_ids[i] == null)
				{
					room += maxStack;
				}
				else if (_ids[i] == id)
				{
					room += Math.Max(0, maxStack - _counts[i]);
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
			int maxStack = GetMaxStack(id);
			for (int i = 0; i < _ids.Length && remaining > 0; i++)
			{
				if (_ids[i] == id && _counts[i] < maxStack)
				{
					int put = Math.Min(maxStack - _counts[i], remaining);
					_counts[i] += put;
					remaining -= put;
				}
			}
			for (int i = 0; i < _ids.Length && remaining > 0; i++)
			{
				if (_ids[i] == null)
				{
					int put = Math.Min(maxStack, remaining);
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

		public bool CanAddAll(IReadOnlyList<ItemStack> stacks) => CanAddAll(Aggregate(stacks));

		public bool CanAfford(IReadOnlyList<ItemStack> cost)
		{
			return CanAfford(Aggregate(cost));
		}

		private bool CanAfford(Dictionary<string, int> totals)
		{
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
			Dictionary<string, int> totals = Aggregate(cost);
			if (!CanAfford(totals))
			{
				return false;
			}
			foreach (KeyValuePair<string, int> pair in totals)
			{
				RemoveUnchecked(pair.Key, pair.Value);
			}
			Changed?.Invoke();
			return true;
		}

		public bool TryRemove(string id, int amount) => TrySpend(new[] { new ItemStack(id, amount) });

		/// <summary>Remove the total fraction rounded down, distributing remainders by stable item ID.</summary>
		public List<ItemStack> TakeFraction(float fraction, Func<string, bool> eligible)
		{
			List<ItemStack> taken = PreviewFraction(fraction, eligible);
			if (taken.Count > 0 && !TrySpend(taken))
			{
				return new List<ItemStack>();
			}
			return taken;
		}

		/// <summary>Select a fraction of eligible items without changing the inventory.</summary>
		public List<ItemStack> PreviewFraction(float fraction, Func<string, bool> eligible)
		{
			if (float.IsNaN(fraction) || float.IsInfinity(fraction) || fraction < 0f || fraction > 1f)
			{
				throw new ArgumentOutOfRangeException(nameof(fraction), "Fraction must be between zero and one.");
			}
			if (eligible == null)
			{
				throw new ArgumentNullException(nameof(eligible));
			}

			var counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
			long total = 0;
			foreach (string id in _ids)
			{
				if (id == null || counts.ContainsKey(id) || !eligible(id))
				{
					continue;
				}
				int count = Count(id);
				counts.Add(id, count);
				total += count;
			}

			long target = (long)Math.Floor(total * (double)fraction);
			long allocated = 0;
			var allocations = new Dictionary<string, int>(counts.Count, StringComparer.Ordinal);
			var remainders = new List<(string id, double value)>(counts.Count);
			foreach (KeyValuePair<string, int> pair in counts)
			{
				double exact = pair.Value * (double)fraction;
				int whole = (int)Math.Floor(exact);
				allocations.Add(pair.Key, whole);
				allocated += whole;
				remainders.Add((pair.Key, exact - whole));
			}

			remainders.Sort((left, right) =>
			{
				int remainderOrder = right.value.CompareTo(left.value);
				return remainderOrder != 0 ? remainderOrder : string.CompareOrdinal(left.id, right.id);
			});
			long extras = target - allocated;
			for (int index = 0; index < remainders.Count && extras > 0; index++, extras--)
			{
				allocations[remainders[index].id]++;
			}

			var taken = new List<ItemStack>();
			foreach (KeyValuePair<string, int> pair in counts)
			{
				int amount = allocations[pair.Key];
				if (amount > 0)
				{
					taken.Add(new ItemStack(pair.Key, amount));
				}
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
			var copy = new Inventory(_ids.Length, MaxStack, _itemMaxStacks);
			Array.Copy(_ids, copy._ids, _ids.Length);
			Array.Copy(_counts, copy._counts, _counts.Length);
			return copy;
		}

		private bool CanAddAll(Dictionary<string, int> totals)
		{
			if (totals == null)
			{
				return false;
			}

			Inventory probe = Clone();
			foreach (KeyValuePair<string, int> pair in totals)
			{
				if (!probe.TryAdd(pair.Key, pair.Value))
				{
					return false;
				}
			}
			return true;
		}

		private static Dictionary<string, int> Aggregate(IReadOnlyList<ItemStack> stacks)
		{
			if (stacks == null)
			{
				return null;
			}

			var totals = new Dictionary<string, int>();
			foreach (ItemStack stack in stacks)
			{
				if (string.IsNullOrEmpty(stack.Id) || stack.Count <= 0)
				{
					return null;
				}
				totals.TryGetValue(stack.Id, out int current);
				if (current > int.MaxValue - stack.Count)
				{
					return null;
				}
				totals[stack.Id] = current + stack.Count;
			}
			return totals;
		}

		private ItemStack[] NormalizeSlots(ItemStack[] slots)
		{
			if (slots == null || slots.Length != SlotCount)
			{
				throw new ArgumentException("Restored inventory must match its slot count.", nameof(slots));
			}

			bool needsMigration = false;
			for (int index = 0; index < slots.Length; index++)
			{
				ItemStack slot = slots[index];
				if (slot.Count < 0 || slot.Count > MaxStack
					|| (slot.Count > 0 && string.IsNullOrWhiteSpace(slot.Id)))
				{
					throw new ArgumentException($"Invalid stack in inventory slot {index}.", nameof(slots));
				}
				if (slot.Count == 0)
				{
					continue;
				}

				int itemMaxStack = GetMaxStack(slot.Id);
				if (itemMaxStack <= 0)
				{
					throw new ArgumentException($"Unknown item ID '{slot.Id}' in inventory slot {index}.", nameof(slots));
				}
				needsMigration |= slot.Count > itemMaxStack;
			}

			if (!needsMigration)
			{
				return slots;
			}

			var migrated = new Inventory(SlotCount, MaxStack, _itemMaxStacks);
			foreach (ItemStack slot in slots)
			{
				if (slot.Count > 0 && !migrated.TryAdd(slot.Id, slot.Count))
				{
					return slots;
				}
			}

			var normalized = new ItemStack[SlotCount];
			for (int index = 0; index < normalized.Length; index++)
			{
				normalized[index] = migrated.GetSlot(index);
			}
			return normalized;
		}
	}
}
