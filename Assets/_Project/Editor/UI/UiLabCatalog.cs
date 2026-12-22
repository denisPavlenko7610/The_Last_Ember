using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Editor
{
	[Serializable]
	public sealed class UiLabScreenEntry
	{
		[SerializeField] private string _label;
		[SerializeField] private VisualTreeAsset _visualTree;

		public string Label => _label;
		public VisualTreeAsset VisualTree => _visualTree;

		public UiLabScreenEntry()
		{
		}

		public UiLabScreenEntry(string label, VisualTreeAsset visualTree)
		{
			_label = label;
			_visualTree = visualTree;
		}
	}

	[CreateAssetMenu(fileName = "UiLabCatalog", menuName = "Last Ember/UI/UI Lab Catalog")]
	public sealed class UiLabCatalog : ScriptableObject
	{
		[SerializeField] private VisualTreeAsset _windowLayout;
		[SerializeField] private List<UiLabScreenEntry> _realScreens = new();
		[SerializeField] private VisualTreeAsset _mockSnapshots;

		public VisualTreeAsset WindowLayout => _windowLayout;
		public IReadOnlyList<UiLabScreenEntry> RealScreens => _realScreens;
		public VisualTreeAsset MockSnapshots => _mockSnapshots;

		public void SetAssets(VisualTreeAsset windowLayout, IEnumerable<UiLabScreenEntry> realScreens,
			VisualTreeAsset mockSnapshots)
		{
			if (realScreens == null)
			{
				throw new ArgumentNullException(nameof(realScreens));
			}

			_windowLayout = windowLayout;
			_realScreens = new List<UiLabScreenEntry>(realScreens);
			_mockSnapshots = mockSnapshots;
		}

		public bool TryValidate(out string issue)
		{
			if (_windowLayout == null || _mockSnapshots == null || _realScreens == null || _realScreens.Count == 0)
			{
				issue = "The UI Lab needs a window layout, at least one real screen and a mock snapshot gallery.";
				return false;
			}

			var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var realAssets = new HashSet<VisualTreeAsset>();
			foreach (UiLabScreenEntry entry in _realScreens)
			{
				if (entry == null || string.IsNullOrWhiteSpace(entry.Label) || entry.VisualTree == null)
				{
					issue = "Every real screen needs a label and a UXML asset.";
					return false;
				}
				if (!labels.Add(entry.Label))
				{
					issue = $"Duplicate UI Lab screen label '{entry.Label}'.";
					return false;
				}
				if (!realAssets.Add(entry.VisualTree))
				{
					issue = $"Real UXML '{entry.VisualTree.name}' is listed more than once.";
					return false;
				}
				if (entry.VisualTree == _mockSnapshots || entry.VisualTree == _windowLayout)
				{
					issue = "Real screens, the Lab window and mock snapshots must use separate UXML assets.";
					return false;
				}
			}

			if (_mockSnapshots == _windowLayout)
			{
				issue = "The Lab window and mock snapshots must use separate UXML assets.";
				return false;
			}

			issue = null;
			return true;
		}
	}
}