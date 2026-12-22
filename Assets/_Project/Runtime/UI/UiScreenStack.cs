using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>Manages authored UI screens and a single modal layer, restoring the initiating focus on close.</summary>
	public sealed class UiScreenStack
	{
		private readonly Stack<Entry> _screens = new();
		private readonly Stack<Entry> _modals = new();
		private readonly Action<VisualElement> _focus;
		private VisualElement _keyboardLayer;
		private VisualElement _lastFocused;

		public UiScreenStack(Action<VisualElement> focus = null)
		{
			_focus = focus ?? FocusElement;
		}

		public VisualElement CurrentScreen => _screens.Count == 0 ? null : _screens.Peek().Element;
		public VisualElement CurrentModal => _modals.Count == 0 ? null : _modals.Peek().Element;
		public Func<bool> BackHandler { get; set; }

		public bool CancelPointerCapture() => ReleasePointerCaptures(_keyboardLayer);

		public void SetRoot(VisualElement screen, VisualElement initialFocus = null)
		{
			RequireScreen(screen);
			ReleasePointerCaptures(_keyboardLayer);
			foreach (Entry entry in _screens)
			{
				SetVisible(entry.Element, false);
			}
			foreach (Entry entry in _modals)
			{
				SetVisible(entry.Element, false);
			}
			_screens.Clear();
			_modals.Clear();
			_screens.Push(new Entry(screen, null, initialFocus));
			SetVisible(screen, true);
			SetKeyboardLayer(screen);
			RequestFocus(initialFocus, null);
		}

		public void PushScreen(VisualElement screen, VisualElement returnFocus, VisualElement initialFocus = null)
		{
			RequireScreen(screen);
			if (_screens.Count == 0)
			{
				throw new InvalidOperationException("Set a root screen before pushing another screen.");
			}
			if (_modals.Count > 0)
			{
				throw new InvalidOperationException("Close the active modal before pushing a screen.");
			}
			if (ReferenceEquals(CurrentScreen, screen))
			{
				throw new InvalidOperationException("The active screen cannot be pushed onto itself.");
			}

			ReleasePointerCaptures(CurrentScreen);
			SetVisible(CurrentScreen, false);
			_screens.Push(new Entry(screen, returnFocus, initialFocus));
			SetVisible(screen, true);
			SetKeyboardLayer(screen);
			RequestFocus(initialFocus, null);
		}

		public void PushModal(VisualElement modal, VisualElement returnFocus, VisualElement initialFocus = null)
		{
			RequireScreen(modal);
			if (_screens.Count == 0)
			{
				throw new InvalidOperationException("Set a root screen before opening a modal.");
			}
			if (_modals.Count > 0)
			{
				throw new InvalidOperationException("Only one modal may be active at a time.");
			}
			if (ReferenceEquals(CurrentScreen, modal))
			{
				throw new InvalidOperationException("The active screen cannot also be its modal.");
			}

			ReleasePointerCaptures(CurrentScreen);
			SetVisible(CurrentScreen, false);
			SetVisible(modal, true);
			_modals.Push(new Entry(modal, returnFocus, initialFocus));
			SetKeyboardLayer(modal);
			RequestFocus(initialFocus, null);
		}

		/// <summary>Closes the modal first; if none is open, returns to the previous screen.</summary>
		public bool CloseTop()
		{
			if (_modals.Count > 0)
			{
				ReleasePointerCaptures(CurrentModal);
				Entry closingModal = _modals.Pop();
				SetVisible(closingModal.Element, false);
				Entry underlying = _screens.Peek();
				SetVisible(underlying.Element, true);
				SetKeyboardLayer(underlying.Element);
				RequestFocus(closingModal.ReturnFocus, underlying.InitialFocus);
				return true;
			}

			if (_screens.Count < 2)
			{
				return false;
			}

			ReleasePointerCaptures(CurrentScreen);
			Entry closingScreen = _screens.Pop();
			SetVisible(closingScreen.Element, false);
			Entry previousScreen = _screens.Peek();
			SetVisible(previousScreen.Element, true);
			SetKeyboardLayer(previousScreen.Element);
			RequestFocus(closingScreen.ReturnFocus, previousScreen.InitialFocus);
			return true;
		}

		/// <summary>Moves focus cyclically within the active modal, skipping hidden and disabled controls.</summary>
		public bool MoveModalFocus(bool backwards)
		{
			VisualElement modal = CurrentModal;
			if (modal == null)
			{
				return false;
			}

			var focusableElements = new List<VisualElement>();
			CollectFocusableElements(modal, focusableElements);
			if (focusableElements.Count == 0)
			{
				modal.focusable = true;
				RequestFocus(modal, null);
				return true;
			}

			VisualElement current = GetFocusedElement(modal);
			int currentIndex = focusableElements.IndexOf(current);
			int nextIndex = currentIndex < 0
				? (backwards ? focusableElements.Count - 1 : 0)
				: (currentIndex + (backwards ? -1 : 1) + focusableElements.Count) % focusableElements.Count;
			RequestFocus(focusableElements[nextIndex], null);
			return true;
		}

		private static void RequireScreen(VisualElement screen)
		{
			if (screen == null)
			{
				throw new ArgumentNullException(nameof(screen));
			}
		}

		private void RequestFocus(VisualElement preferred, VisualElement fallback)
		{
			if (CanFocus(preferred))
			{
				_lastFocused = preferred;
				_focus(preferred);
				ScrollIntoView(preferred);
			}
			else if (CanFocus(fallback))
			{
				_lastFocused = fallback;
				_focus(fallback);
				ScrollIntoView(fallback);
			}
		}

		private void SetKeyboardLayer(VisualElement layer)
		{
			if (ReferenceEquals(_keyboardLayer, layer))
			{
				return;
			}

			if (_keyboardLayer != null)
			{
				_keyboardLayer.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
				_keyboardLayer.UnregisterCallback<FocusInEvent>(OnFocusIn);
			}

			_keyboardLayer = layer;
			_lastFocused = null;
			if (_keyboardLayer == null)
			{
				return;
			}

			_keyboardLayer.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
			_keyboardLayer.RegisterCallback<FocusInEvent>(OnFocusIn);
		}

		private void OnKeyDown(KeyDownEvent evt)
		{
			if (evt.keyCode == KeyCode.Escape && BackHandler != null
				&& (CancelPointerCapture() || BackHandler()))
			{
				StopKeyEvent(evt);
				return;
			}

			if (evt.keyCode != KeyCode.Tab || _modals.Count == 0 || !MoveModalFocus(evt.shiftKey))
			{
				return;
			}

			StopKeyEvent(evt);
		}

		private static bool ReleasePointerCaptures(VisualElement scope)
		{
			if (scope == null)
			{
				return false;
			}

			bool released = false;
			var elements = new Stack<VisualElement>();
			elements.Push(scope);
			while (elements.Count > 0)
			{
				VisualElement element = elements.Pop();
				for (int pointerId = 0; pointerId < PointerId.maxPointers; pointerId++)
				{
					if (element.HasPointerCapture(pointerId))
					{
						element.ReleasePointer(pointerId);
						released = true;
					}
				}

				foreach (VisualElement child in element.Children())
				{
					elements.Push(child);
				}
			}

			return released;
		}

		private static void StopKeyEvent(KeyDownEvent evt)
		{
			evt.StopPropagation();
			evt.StopImmediatePropagation();
		}

		private void OnFocusIn(FocusInEvent evt)
		{
			if (evt.target is VisualElement focused && IsWithin(focused, _keyboardLayer))
			{
				_lastFocused = focused;
				ScrollIntoView(focused);
			}
		}

		private VisualElement GetFocusedElement(VisualElement scope)
		{
			VisualElement focused = scope.panel?.focusController.focusedElement as VisualElement;
			if (CanFocus(focused) && IsWithin(focused, scope))
			{
				return focused;
			}

			return CanFocus(_lastFocused) && IsWithin(_lastFocused, scope) ? _lastFocused : null;
		}

		private static void CollectFocusableElements(VisualElement element, List<VisualElement> result)
		{
			if (CanFocus(element))
			{
				result.Add(element);
			}

			foreach (VisualElement child in element.Children())
			{
				CollectFocusableElements(child, result);
			}
		}

		private static bool IsWithin(VisualElement element, VisualElement ancestor)
		{
			for (VisualElement current = element; current != null; current = current.parent)
			{
				if (ReferenceEquals(current, ancestor))
				{
					return true;
				}
			}

			return false;
		}

		private static void ScrollIntoView(VisualElement element)
		{
			for (VisualElement ancestor = element.parent; ancestor != null; ancestor = ancestor.parent)
			{
				if (ancestor is ScrollView scrollView)
				{
					scrollView.ScrollTo(element);
				}
			}
		}

		private static bool CanFocus(VisualElement element)
		{
			if (element == null || !element.focusable || !element.enabledInHierarchy)
			{
				return false;
			}

			for (VisualElement ancestor = element; ancestor != null; ancestor = ancestor.parent)
			{
				if (ancestor.resolvedStyle.display == DisplayStyle.None)
				{
					return false;
				}
			}

			return true;
		}

		private static void SetVisible(VisualElement element, bool visible)
		{
			element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
		}

		private static void FocusElement(VisualElement element)
		{
			element.schedule.Execute(() =>
			{
				if (CanFocus(element))
				{
					element.Focus();
					ScrollIntoView(element);
				}
			});
		}

		private sealed class Entry
		{
			public Entry(VisualElement element, VisualElement returnFocus, VisualElement initialFocus)
			{
				Element = element;
				ReturnFocus = returnFocus;
				InitialFocus = initialFocus;
			}

			public VisualElement Element { get; }
			public VisualElement ReturnFocus { get; }
			public VisualElement InitialFocus { get; }
		}
	}
}