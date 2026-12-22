using System;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>Renders the authored inventory grid from the active model's slots and stable item IDs.</summary>
	public sealed class InventoryPanelPresenter : IDisposable
	{
		private readonly Inventory _inventory;
		private readonly EmberText _text;
		private readonly TemplateContainer _screen;
		private readonly VisualElement _grid;
		private readonly Label _title;
		private readonly Label _capacity;
		private readonly Label _empty;
		private readonly Label _full;
		private readonly Button[] _slots;
		private readonly Label[] _names;
		private readonly Label[] _quantities;
		private bool _visible;
		private bool _disposed;

		public InventoryPanelPresenter(Inventory inventory, EmberText text, TemplateContainer screen)
		{
			_inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
			_text = text ?? throw new ArgumentNullException(nameof(text));
			_screen = screen ?? throw new ArgumentNullException(nameof(screen));
			_grid = screen.Q<VisualElement>("inventory-grid");
			_title = screen.Q<Label>("inventory-title");
			_capacity = screen.Q<Label>("inventory-capacity");
			_empty = screen.Q<Label>("inventory-empty");
			_full = screen.Q<Label>("inventory-full");
			TemplateContainer slotTemplateInstance = screen.Q<TemplateContainer>("inventory-slot-template");
			VisualTreeAsset slotTemplate = slotTemplateInstance != null ? slotTemplateInstance.templateSource : null;
			if (_grid == null || _title == null || _capacity == null || _empty == null || _full == null || slotTemplate == null)
			{
				throw new InvalidOperationException("The authored inventory panel is missing a required binding.");
			}

			_slots = new Button[_inventory.SlotCount];
			_names = new Label[_inventory.SlotCount];
			_quantities = new Label[_inventory.SlotCount];
			for (int index = 0; index < _inventory.SlotCount; index++)
			{
				TemplateContainer slotContainer = slotTemplate.Instantiate();
				Button slot = slotContainer.Q<Button>("item-slot");
				Label name = slot != null ? slot.Q<Label>("item-name") : null;
				Label quantity = slot != null ? slot.Q<Label>("item-quantity") : null;
				if (slot == null || name == null || quantity == null)
				{
					throw new InvalidOperationException("The authored inventory slot is missing a required binding.");
				}

				slot.focusable = false;
				slot.pickingMode = PickingMode.Ignore;
				slotContainer.AddToClassList("inventory-grid__slot");
				_grid.Add(slotContainer);
				_slots[index] = slot;
				_names[index] = name;
				_quantities[index] = quantity;
			}

			_screen.style.display = DisplayStyle.None;
			_inventory.Changed += OnInventoryChanged;
			Refresh();
		}

		public void SetVisible(bool visible)
		{
			if (_visible == visible)
			{
				return;
			}

			_visible = visible;
			_screen.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
			if (visible)
			{
				Refresh();
			}
		}

		public void Refresh()
		{
			int occupiedSlots = 0;
			bool isFull = true;
			for (int index = 0; index < _slots.Length; index++)
			{
				ItemStack item = _inventory.GetSlot(index);
				bool hasItem = !string.IsNullOrEmpty(item.Id) && item.Count > 0;
				if (hasItem)
				{
					occupiedSlots++;
					isFull &= item.Count >= _inventory.GetMaxStack(item.Id);
					_slots[index].userData = item.Id;
					_names[index].text = _text.Item(item.Id);
					_quantities[index].text = item.Count.ToString();
				}
				else
				{
					isFull = false;
					_slots[index].userData = null;
					_names[index].text = string.Empty;
					_quantities[index].text = string.Empty;
				}

				_slots[index].EnableInClassList("ui-item-slot--empty", !hasItem);
				_slots[index].EnableInClassList("ui-item-slot--stacked", hasItem);
			}

			_title.text = _text.Get("ui.inventory.title");
			_capacity.text = _text.Get("ui.inventory.capacity", occupiedSlots, _inventory.SlotCount);
			_empty.text = _text.Get("ui.inventory.empty");
			_full.text = _text.Get("ui.inventory.full");
			_empty.style.display = occupiedSlots == 0 ? DisplayStyle.Flex : DisplayStyle.None;
			_full.style.display = isFull ? DisplayStyle.Flex : DisplayStyle.None;
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}

			_disposed = true;
			_inventory.Changed -= OnInventoryChanged;
		}

		private void OnInventoryChanged() => Refresh();
	}
}