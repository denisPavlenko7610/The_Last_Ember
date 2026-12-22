using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Editor
{
	public sealed class UiLabWindow : EditorWindow
	{
		private const string CatalogFolder = "Assets/_Project/Editor/UI";
		private UiLabCatalog _catalog;
		private DropdownField _realScreenPicker;
		private VisualElement _realScreenPreview;
		private VisualElement _mockSnapshotPreview;
		private VisualElement _realScreenPanel;
		private VisualElement _mockSnapshotPanel;
		private Button _realTab;
		private Button _mockTab;

		[MenuItem("Last Ember/UI/UI Lab")]
		public static void Open()
		{
			UiLabWindow window = GetWindow<UiLabWindow>(true, "UI Lab", true);
			window.minSize = new Vector2(960, 720);
			Rect position = window.position;
			position.size = new Vector2(1120, 820);
			window.position = position;
		}

		private void CreateGUI()
		{
			rootVisualElement.Clear();
			_catalog = FindCatalog();
			if (_catalog == null)
			{
				rootVisualElement.Add(new Label("Create a UI Lab Catalog from Last Ember > UI to open the Lab."));
				return;
			}
			if (!_catalog.TryValidate(out string issue))
			{
				rootVisualElement.Add(new Label($"UI Lab catalog is invalid: {issue}"));
				return;
			}

			VisualElement windowRoot = _catalog.WindowLayout.Instantiate();
			rootVisualElement.Add(windowRoot);
			_realScreenPicker = windowRoot.Q<DropdownField>("real-source");
			_realScreenPreview = windowRoot.Q<VisualElement>("real-preview");
			_mockSnapshotPreview = windowRoot.Q<VisualElement>("mock-preview");
			_realScreenPanel = windowRoot.Q<VisualElement>("real-panel");
			_mockSnapshotPanel = windowRoot.Q<VisualElement>("mock-panel");
			_realTab = windowRoot.Q<Button>("real-tab");
			_mockTab = windowRoot.Q<Button>("mock-tab");

			_realScreenPicker.choices = _catalog.RealScreens.Select(entry => entry.Label).ToList();
			_realScreenPicker.SetValueWithoutNotify(_catalog.RealScreens[0].Label);
			_realScreenPicker.RegisterValueChangedCallback(_ => ShowSelectedRealScreen());
			_realTab.clicked += ShowRealScreens;
			_mockTab.clicked += ShowMockSnapshots;

			ShowSelectedRealScreen();
			_mockSnapshotPreview.Add(_catalog.MockSnapshots.Instantiate());
			ShowRealScreens();
		}

		private void ShowSelectedRealScreen()
		{
			if (_realScreenPreview == null || _realScreenPicker == null || _catalog == null)
			{
				return;
			}

			UiLabScreenEntry entry = _catalog.RealScreens.FirstOrDefault(screen => screen.Label == _realScreenPicker.value);
			if (entry == null)
			{
				return;
			}

			_realScreenPreview.Clear();
			VisualElement preview = entry.VisualTree.Instantiate();
			preview.style.flexGrow = 1;
			_realScreenPreview.Add(preview);
		}

		private void ShowRealScreens()
		{
			if (_realScreenPanel == null)
			{
				return;
			}
			_realScreenPanel.style.display = DisplayStyle.Flex;
			_mockSnapshotPanel.style.display = DisplayStyle.None;
			_realTab.EnableInClassList("ui-lab-tab--active", true);
			_mockTab.EnableInClassList("ui-lab-tab--active", false);
		}

		private void ShowMockSnapshots()
		{
			_mockSnapshotPanel.style.display = DisplayStyle.Flex;
			_realScreenPanel.style.display = DisplayStyle.None;
			_realTab.EnableInClassList("ui-lab-tab--active", false);
			_mockTab.EnableInClassList("ui-lab-tab--active", true);
		}

		private static UiLabCatalog FindCatalog()
		{
			string[] catalogGuids = AssetDatabase.FindAssets("t:UiLabCatalog", new[] { CatalogFolder });
			return catalogGuids.Length == 1
				? AssetDatabase.LoadAssetAtPath<UiLabCatalog>(AssetDatabase.GUIDToAssetPath(catalogGuids[0]))
				: null;
		}
	}
}