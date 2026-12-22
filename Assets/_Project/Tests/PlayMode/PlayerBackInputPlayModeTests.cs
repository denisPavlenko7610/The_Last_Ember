using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Tests.PlayMode
{
	public sealed class PlayerBackInputPlayModeTests : InputTestFixture
	{
		private const string TestBindingsKey = "last-ember.tests.input-bindings.back-playmode";

		private GameObject _owner;
		private GameObject _preview;
		private InputActionAsset _sourceAsset;
		private EmberInput _input;
		private PlayerController _player;
		private BuildController _build;
		private PauseService _pause;

		public override void TearDown()
		{
			_input?.Dispose();
			if (_owner != null)
			{
				Object.Destroy(_owner);
			}
			if (_preview != null)
			{
				Object.Destroy(_preview);
			}
			if (_sourceAsset != null)
			{
				Object.Destroy(_sourceAsset);
			}
			_pause?.Dispose();
			PlayerPrefs.DeleteKey(TestBindingsKey);
			base.TearDown();
		}

		[Test]
		public void EscapeCancelsBuildPreviewWithoutPausingOrLeakingGameplayPresses()
		{
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			Mouse mouse = InputSystem.AddDevice<Mouse>();
			CreatePlayer(inventoryOpen: false);
			_preview = new GameObject("BuildPreview");
			SetField(_build, "_ghost", _preview);
			Press(mouse.leftButton);
			Assert.IsTrue(_input.Consume(_input.Attack), "The test must begin with a buffered gameplay press.");
			Release(mouse.leftButton);
			Press(mouse.leftButton);
			Press(keyboard.escapeKey);

			InvokePlayerUpdate();

			Assert.IsFalse(_build.IsActive);
			Assert.IsFalse(_pause.IsPaused, "Back should cancel the preview before opening Pause.");
			Assert.IsFalse(_input.Consume(_input.Attack), "Buffered gameplay presses must be discarded with Back.");
		}

		[Test]
		public void EscapeClosesInventoryWithoutPausing()
		{
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			CreatePlayer(inventoryOpen: true);
			Press(keyboard.escapeKey);

			InvokePlayerUpdate();

			Assert.IsFalse(_player.InventoryOpen);
			Assert.IsFalse(_pause.IsPaused, "Back should close Inventory before opening Pause.");
			Assert.IsTrue(_input.IsGameplayEnabled);
		}

		private void CreatePlayer(bool inventoryOpen)
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			_sourceAsset = EmberInput.CreateDefaultActionAsset();
			_owner = new GameObject(nameof(PlayerBackInputPlayModeTests));
			_player = _owner.AddComponent<PlayerController>();
			_player.enabled = false;
			_build = _owner.AddComponent<BuildController>();
			_build.enabled = false;
			_input = new EmberInput(_sourceAsset, bindingsKey: TestBindingsKey);
			_pause = new PauseService();
			SetProperty(_player, nameof(PlayerController.Input), _input);
			SetField(_player, "_pause", _pause);
			SetField(_player, "_build", _build);
			SetProperty(_player, nameof(PlayerController.InventoryOpen), inventoryOpen);
			_input.SetGameplayEnabled(!inventoryOpen);
		}

		private void InvokePlayerUpdate() =>
			typeof(PlayerController).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic)
				.Invoke(_player, null);

		private static void SetProperty<T>(object target, string propertyName, T value) =>
			target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)
				.GetSetMethod(nonPublic: true).Invoke(target, new object[] { value });

		private static void SetField(object target, string fieldName, object value) =>
			target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
	}
}