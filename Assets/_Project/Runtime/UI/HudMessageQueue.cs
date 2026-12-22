using System;
using System.Collections.Generic;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>Shared transient message handling for gameplay HUDs.</summary>
	public sealed class HudMessageQueue
	{
		private const float PendingNotificationWindow = 0.25f;

		private readonly VisualElement _list;
		private readonly VisualTreeAsset _template;
		private readonly EmberText _text;
		private readonly float _messageSeconds;
		private readonly int _maxMessages;
		private readonly List<Entry> _entries = new();

		public HudMessageQueue(VisualElement list, VisualTreeAsset template, EmberText text, float messageSeconds, int maxMessages)
		{
			_list = list ?? throw new ArgumentNullException(nameof(list));
			_template = template ?? throw new ArgumentNullException(nameof(template));
			_text = text ?? throw new ArgumentNullException(nameof(text));
			_messageSeconds = Mathf.Max(0.5f, messageSeconds);
			_maxMessages = Mathf.Max(1, maxMessages);
		}

		public void Add(string text, float now)
		{
			Prune(now);
			if (!string.IsNullOrEmpty(text))
			{
				CreateEntry(text, now);
			}
		}

		public void Add(CommandResult result, float now)
		{
			Prune(now);
			List<ItemStack> gains = result.Status == CommandResultStatus.Succeeded
				? GetPositiveDeltas(result.ItemDeltas)
				: new List<ItemStack>();
			if (gains.Count > 0)
			{
				AddReceipt(gains, now);
				return;
			}
			if (result.Feedback.IsEmpty)
			{
				return;
			}

			string message = _text.Get(result.Feedback.Key, result.Feedback.Arguments);
			if (result.Status == CommandResultStatus.Denied)
			{
				Entry existing = FindDenial(result.Feedback);
				if (existing != null)
				{
					existing.Label.text = message;
					existing.ExpiresAt = now + _messageSeconds;
					return;
				}
			}

			Entry entry = CreateEntry(message, now);
			if (result.Status == CommandResultStatus.Denied)
			{
				entry.Denial = result.Feedback;
			}
		}

		public void Update(float now) => Prune(now);

		public void Clear()
		{
			foreach (Entry entry in _entries)
			{
				entry.Label.RemoveFromHierarchy();
			}
			_entries.Clear();
		}

		private void AddReceipt(List<ItemStack> gains, float now)
		{
			string receipt = FormatReceipt(gains);
			Entry pending = FindPendingReceipt(receipt, now);
			Entry active = FindActiveReceipt();
			if (active != null)
			{
				if (pending != null)
				{
					Remove(pending);
				}
				MergeGains(active, gains);
				active.Label.text = FormatReceipt(active);
				active.ExpiresAt = now + _messageSeconds;
				return;
			}

			if (pending == null)
			{
				pending = CreateEntry(receipt, now);
			}
			pending.IsReceipt = true;
			MergeGains(pending, gains);
			pending.Label.text = FormatReceipt(pending);
			pending.ExpiresAt = now + _messageSeconds;
		}

		private string FormatReceipt(IEnumerable<ItemStack> gains) =>
			_text.Get("event.item.got", _text.Stacks(gains));

		private string FormatReceipt(Entry entry)
		{
			var gains = new List<ItemStack>(entry.ItemOrder.Count);
			foreach (string itemId in entry.ItemOrder)
			{
				gains.Add(new ItemStack(itemId, entry.ItemCounts[itemId]));
			}
			return FormatReceipt(gains);
		}

		private static List<ItemStack> GetPositiveDeltas(IReadOnlyList<ItemDelta> deltas)
		{
			var totals = new Dictionary<string, long>(StringComparer.Ordinal);
			var itemOrder = new List<string>();
			foreach (ItemDelta delta in deltas)
			{
				if (!totals.ContainsKey(delta.ItemId))
				{
					itemOrder.Add(delta.ItemId);
					totals.Add(delta.ItemId, 0L);
				}
				totals[delta.ItemId] += delta.Amount;
			}

			var gains = new List<ItemStack>();
			foreach (string itemId in itemOrder)
			{
				long total = totals[itemId];
				if (total <= 0)
				{
					continue;
				}
				int count = (int)Math.Min(total, int.MaxValue);
				gains.Add(new ItemStack(itemId, count));
			}
			return gains;
		}

		private static void MergeGains(Entry entry, IEnumerable<ItemStack> gains)
		{
			foreach (ItemStack gain in gains)
			{
				if (!entry.ItemCounts.TryGetValue(gain.Id, out int current))
				{
					entry.ItemOrder.Add(gain.Id);
					current = 0;
				}
				entry.ItemCounts[gain.Id] = current + gain.Count;
			}
		}

		private Entry FindActiveReceipt()
		{
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				if (_entries[i].IsReceipt)
				{
					return _entries[i];
				}
			}
			return null;
		}

		private Entry FindPendingReceipt(string text, float now)
		{
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				Entry entry = _entries[i];
				float age = now - entry.CreatedAt;
				if (!entry.IsReceipt && !entry.Denial.HasValue && entry.Label.text == text
					&& age >= 0f && age <= PendingNotificationWindow)
				{
					return entry;
				}
			}
			return null;
		}

		private Entry FindDenial(LocalizedFeedback feedback)
		{
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				if (_entries[i].Denial.HasValue && _entries[i].Denial.Value.Equals(feedback))
				{
					return _entries[i];
				}
			}
			return null;
		}

		private Entry CreateEntry(string message, float now)
		{
			Label label = _template.Instantiate().Q<Label>();
			if (label == null)
			{
				throw new InvalidOperationException("HUD message template must contain a Label.");
			}
			label.text = message;
			_list.Add(label);
			var entry = new Entry(label, now, now + _messageSeconds);
			_entries.Add(entry);
			while (_entries.Count > _maxMessages)
			{
				Remove(_entries[0]);
			}
			return entry;
		}

		private void Prune(float now)
		{
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				if (now >= _entries[i].ExpiresAt)
				{
					Remove(_entries[i]);
				}
			}
		}

		private void Remove(Entry entry)
		{
			entry.Label.RemoveFromHierarchy();
			_entries.Remove(entry);
		}

		private sealed class Entry
		{
			public Entry(Label label, float createdAt, float expiresAt)
			{
				Label = label;
				CreatedAt = createdAt;
				ExpiresAt = expiresAt;
			}

			public Label Label { get; }
			public float CreatedAt { get; }
			public float ExpiresAt { get; set; }
			public bool IsReceipt { get; set; }
			public LocalizedFeedback? Denial { get; set; }
			public Dictionary<string, int> ItemCounts { get; } = new(StringComparer.Ordinal);
			public List<string> ItemOrder { get; } = new();
		}
	}
}