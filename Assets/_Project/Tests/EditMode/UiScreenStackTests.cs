using System.Collections.Generic;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace LastEmber.Tests
{
	public sealed class UiScreenStackTests
	{
		private readonly List<VisualElement> _focusRequests = new();
		private UiScreenStack _navigation;
		private VisualElement _home;
		private Button _homeFocus;
		private Button _settingsButton;
		private VisualElement _settings;
		private Button _settingsFocus;
		private Button _modalFocus;
		private Button _modalNextFocus;
		private VisualElement _modal;

		[SetUp]
		public void SetUp()
		{
			_focusRequests.Clear();
			_navigation = new UiScreenStack(_focusRequests.Add);
			_home = new VisualElement();
			_homeFocus = AddButton(_home);
			_settingsButton = AddButton(_home);
			_settings = new VisualElement();
			_settingsFocus = AddButton(_settings);
			_modal = new VisualElement();
			_modalFocus = AddButton(_modal);
			_modalNextFocus = AddButton(_modal);
			_navigation.SetRoot(_home, _homeFocus);
			_focusRequests.Clear();
		}

		[Test]
		public void CloseTop_ReturnsToPreviousScreenAndRestoresInitiatingFocus()
		{
			_navigation.PushScreen(_settings, _settingsButton, _settingsFocus);

			Assert.AreSame(_settings, _navigation.CurrentScreen);
			Assert.AreEqual(DisplayStyle.None, _home.style.display.value);
			Assert.AreEqual(DisplayStyle.Flex, _settings.style.display.value);
			Assert.AreSame(_settingsFocus, _focusRequests[^1]);

			Assert.IsTrue(_navigation.CloseTop());

			Assert.AreSame(_home, _navigation.CurrentScreen);
			Assert.AreEqual(DisplayStyle.Flex, _home.style.display.value);
			Assert.AreEqual(DisplayStyle.None, _settings.style.display.value);
			Assert.AreSame(_settingsButton, _focusRequests[^1]);
		}

		[Test]
		public void CloseTop_ClosesModalBeforePoppingScreenAndRestoresFocusAtEachLayer()
		{
			_navigation.PushScreen(_settings, _settingsButton, _settingsFocus);
			_navigation.PushModal(_modal, _settingsFocus, _modalFocus);

			Assert.AreSame(_modal, _navigation.CurrentModal);
			Assert.AreEqual(DisplayStyle.None, _settings.style.display.value);
			Assert.AreEqual(DisplayStyle.Flex, _modal.style.display.value);
			Assert.AreSame(_modalFocus, _focusRequests[^1]);

			Assert.IsTrue(_navigation.CloseTop());

			Assert.IsNull(_navigation.CurrentModal);
			Assert.AreSame(_settings, _navigation.CurrentScreen);
			Assert.AreEqual(DisplayStyle.Flex, _settings.style.display.value);
			Assert.AreEqual(DisplayStyle.None, _modal.style.display.value);
			Assert.AreSame(_settingsFocus, _focusRequests[^1]);

			Assert.IsTrue(_navigation.CloseTop());
			Assert.AreSame(_home, _navigation.CurrentScreen);
			Assert.AreSame(_settingsButton, _focusRequests[^1]);
		}

		[Test]
		public void CloseTop_AtRootReturnsFalse()
		{
			Assert.IsFalse(_navigation.CloseTop());
			Assert.AreSame(_home, _navigation.CurrentScreen);
		}

		[Test]
		public void CloseTop_UsesPreviousScreenDefaultWhenInitiatingControlCannotFocus()
		{
			_settingsButton.focusable = false;
			_navigation.PushScreen(_settings, _settingsButton, _settingsFocus);

			Assert.IsTrue(_navigation.CloseTop());

			Assert.AreSame(_homeFocus, _focusRequests[^1]);
		}

		[Test]
		public void PushScreen_WhileModalIsOpenThrowsWithoutChangingCurrentLayer()
		{
			_navigation.PushModal(_modal, _homeFocus, _modalFocus);

			Assert.Throws<System.InvalidOperationException>(
				() => _navigation.PushScreen(_settings, _homeFocus, _settingsFocus));
			Assert.AreSame(_home, _navigation.CurrentScreen);
			Assert.AreSame(_modal, _navigation.CurrentModal);
			Assert.AreEqual(DisplayStyle.Flex, _modal.style.display.value);
		}

		[Test]
		public void MoveModalFocus_CyclesForwardAndBackwardSkippingUnavailableControls()
		{
			Button disabled = AddButton(_modal);
			disabled.SetEnabled(false);
			Button hidden = AddButton(_modal);
			hidden.style.display = DisplayStyle.None;
			_navigation.PushModal(_modal, _homeFocus, _modalFocus);

			Assert.IsTrue(_navigation.MoveModalFocus(backwards: false));
			Assert.AreSame(_modalNextFocus, _focusRequests[^1]);
			Assert.IsTrue(_navigation.MoveModalFocus(backwards: false));
			Assert.AreSame(_modalFocus, _focusRequests[^1]);
			Assert.IsTrue(_navigation.MoveModalFocus(backwards: true));
			Assert.AreSame(_modalNextFocus, _focusRequests[^1]);
		}

		[Test]
		public void MoveModalFocus_WithoutModalDoesNotMoveFocus()
		{
			Assert.IsFalse(_navigation.MoveModalFocus(backwards: false));
			Assert.IsEmpty(_focusRequests);
		}

		[Test]
		public void MoveModalFocus_EmptyModalKeepsFocusInsideTheModal()
		{
			_modal.Clear();
			_navigation.PushModal(_modal, _homeFocus);

			Assert.IsTrue(_navigation.MoveModalFocus(backwards: false));

			Assert.IsTrue(_modal.focusable);
			Assert.AreSame(_modal, _focusRequests[^1]);
		}

		[Test]
		public void PauseInput_ClosesModalBeforeUnpausing()
		{
			var pause = new PauseService();
			try
			{
				pause.SetPaused(true);
				pause.BackHandler = () => true;

				pause.ToggleFromInput();

				Assert.IsTrue(pause.IsPaused);
				pause.BackHandler = () => false;
				pause.ToggleFromInput();
				Assert.IsFalse(pause.IsPaused);
			}
			finally
			{
				pause.SetPaused(false);
			}
		}

		private static Button AddButton(VisualElement parent)
		{
			var button = new Button();
			parent.Add(button);
			return button;
		}
	}
}