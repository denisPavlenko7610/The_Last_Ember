using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LastEmber.Core
{
	[Serializable]
	public struct QuestEntry
	{
		public string Id;
		public int Stage;
	}

	/// <summary>
	/// Current stage per quest; -1 = not started. Stages only move forward and only through <see cref="TryAdvance"/>,
	/// which the caller invokes in the same operation that grants or spends items. Restoring raises no events, so a load
	/// never replays toasts or rewards.
	/// </summary>
	public sealed class QuestLog
	{
		public const int NotStarted = -1;
		private readonly Dictionary<string, int> _stages = new(StringComparer.Ordinal);

		/// <summary>Quest ID, previous stage, new stage. Live transitions only.</summary>
		public event Action<string, int, int> Advanced;

		public int StageOf(string id) => id != null && _stages.TryGetValue(id, out int stage) ? stage : NotStarted;

		public bool IsAt(string id, int stage) => StageOf(id) == stage;

		/// <summary>Move from exactly <paramref name="from"/> to a later <paramref name="to"/>; false leaves state untouched.</summary>
		public bool TryAdvance(string id, int from, int to)
		{
			if (string.IsNullOrEmpty(id) || to <= from || StageOf(id) != from)
			{
				return false;
			}
			_stages[id] = to;
			Advanced?.Invoke(id, from, to);
			return true;
		}

		public QuestEntry[] Capture() => _stages.Select(pair => new QuestEntry { Id = pair.Key, Stage = pair.Value })
			.OrderBy(entry => entry.Id, StringComparer.Ordinal).ToArray();

		public void Restore(IEnumerable<QuestEntry> entries)
		{
			_stages.Clear();
			foreach (QuestEntry entry in entries ?? Array.Empty<QuestEntry>())
			{
				if (!string.IsNullOrEmpty(entry.Id) && entry.Stage > NotStarted)
				{
					_stages[entry.Id] = entry.Stage;
				}
			}
		}
	}

	/// <summary>One-time facts (first shift, seen lines, dawn notices) as stable IDs; saved, never localized text.</summary>
	public static class OnceFlags
	{
		public static bool Has(GameProgress progress, string id) => Array.IndexOf(progress.SeenStoryIds, id) >= 0;

		/// <summary>Marks the flag; true only the first time.</summary>
		public static bool TryMark(GameProgress progress, string id)
		{
			if (Has(progress, id))
			{
				return false;
			}
			progress.SeenStoryIds = progress.SeenStoryIds.Append(id).ToArray();
			return true;
		}
	}

	/// <summary>Display time for a non-blocking line (Narrative 01 §2): max(3, 1 + words / 3) s, at most 8 s.</summary>
	public static class ReadingTime
	{
		public static float Seconds(string text)
		{
			int words = string.IsNullOrWhiteSpace(text)
				? 0
				: text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;
			return Mathf.Clamp(1f + words / 3f, 3f, 8f);
		}
	}
}
