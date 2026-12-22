using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastEmber.Editor
{
	[Serializable]
	public sealed class ItemIconRenderEntry
	{
		[SerializeField] private string _stableId;
		[SerializeField] private GameObject _sourceModel;
		[SerializeField] private Texture2D _renderedIcon;

		public ItemIconRenderEntry()
		{
		}

		public ItemIconRenderEntry(string stableId, GameObject sourceModel)
		{
			_stableId = stableId;
			_sourceModel = sourceModel;
		}

		public string StableId => _stableId;
		public GameObject SourceModel => _sourceModel;
		public Texture2D RenderedIcon => _renderedIcon;

		internal void SetRenderedIcon(Texture2D icon) => _renderedIcon = icon;
	}

	[CreateAssetMenu(fileName = "ItemIconRenderCatalog", menuName = "Last Ember/UI/Item Icon Render Catalog")]
	public sealed class ItemIconRenderCatalog : ScriptableObject
	{
		[SerializeField] private List<ItemIconRenderEntry> _entries = new();

		public IReadOnlyList<ItemIconRenderEntry> Entries => _entries;

		public void SetEntries(IEnumerable<ItemIconRenderEntry> entries)
		{
			if (entries == null)
			{
				throw new ArgumentNullException(nameof(entries));
			}

			_entries = new List<ItemIconRenderEntry>(entries);
		}

		public bool TryValidate(out string issue)
		{
			if (_entries == null || _entries.Count == 0)
			{
				issue = "The catalog must contain at least one item.";
				return false;
			}

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (ItemIconRenderEntry entry in _entries)
			{
				if (entry == null || !IsValidStableId(entry.StableId))
				{
					issue = "Every entry needs a lowercase stable ID using only a-z, 0-9, period, underscore or hyphen.";
					return false;
				}
				if (!ids.Add(entry.StableId))
				{
					issue = $"Duplicate item ID '{entry.StableId}'.";
					return false;
				}
				if (entry.SourceModel == null)
				{
					issue = $"Item '{entry.StableId}' has no source model.";
					return false;
				}
			}

			issue = null;
			return true;
		}

		private static bool IsValidStableId(string stableId)
		{
			if (string.IsNullOrEmpty(stableId))
			{
				return false;
			}

			foreach (char character in stableId)
			{
				bool isLowercaseLetter = character >= 'a' && character <= 'z';
				bool isDigit = character >= '0' && character <= '9';
				if (!isLowercaseLetter && !isDigit && character != '.' && character != '_' && character != '-')
				{
					return false;
				}
			}

			return true;
		}
	}
}