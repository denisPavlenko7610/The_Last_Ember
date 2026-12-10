using System;
using System.Collections.Generic;
using System.Threading;
using RD.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Gameplay
{
	/// <summary>Keyboard/mouse actions for P0 (GDD §11); binding overrides persist in player settings.</summary>
	public sealed class EmberInput : IDisposable
	{
		private const string DefaultBindingsKey = "last-ember.settings.input-bindings";

		private readonly InputActionAsset _asset;
		private readonly InputServices _services;

		public EmberInput(InputActionAsset sourceAsset, bool enableMaps = true, string bindingsKey = DefaultBindingsKey)
		{
			if (sourceAsset == null)
			{
				throw new ArgumentNullException(nameof(sourceAsset));
			}
			_asset = UnityEngine.Object.Instantiate(sourceAsset);
			GameplayMap = _asset.FindActionMap("Gameplay", true);
			UIMap = _asset.FindActionMap("UI", true);
			Move = GameplayMap.FindAction("Move", true);
			Interact = GameplayMap.FindAction("Interact", true);
			Alternate = GameplayMap.FindAction("Alternate", true);
			Attack = GameplayMap.FindAction("Attack", true);
			Cancel = GameplayMap.FindAction("Cancel", true);
			Pulse = GameplayMap.FindAction("Pulse", true);
			Dodge = GameplayMap.FindAction("Dodge", true);
			Build = GameplayMap.FindAction("Build", true);
			Rotate = GameplayMap.FindAction("Rotate", true);
			Slot1 = GameplayMap.FindAction("Slot1", true);
			Slot2 = GameplayMap.FindAction("Slot2", true);
			Pause = UIMap.FindAction("Pause", true);
			Inventory = UIMap.FindAction("Inventory", true);
			foreach (InputAction action in All)
			{
				if (action != Move)
				{
					action.performed += OnPerformed;
				}
			}
			_services = InputServices.Attach(_asset, bindingsKey);
			_services.Bindings.TryLoad();
			if (enableMaps)
			{
				GameplayMap.Enable();
				UIMap.Enable();
			}
		}

		public static InputActionAsset CreateDefaultActionAsset()
		{
			InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
			var gameplay = new InputActionMap("Gameplay");
			var ui = new InputActionMap("UI");
			asset.AddActionMap(gameplay);
			asset.AddActionMap(ui);

			InputAction move = gameplay.AddAction("Move", InputActionType.Value);
			move.AddCompositeBinding("2DVector")
				.With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
				.With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
			move.AddCompositeBinding("2DVector")
				.With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
				.With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
			Button(gameplay, "Interact", "<Keyboard>/e");
			Button(gameplay, "Alternate", "<Keyboard>/f");
			Button(gameplay, "Attack", "<Mouse>/leftButton");
			Button(gameplay, "Cancel", "<Mouse>/rightButton");
			Button(gameplay, "Pulse", "<Keyboard>/space");
			Button(gameplay, "Dodge", "<Keyboard>/leftShift");
			Button(gameplay, "Build", "<Keyboard>/b");
			Button(gameplay, "Rotate", "<Keyboard>/r");
			Button(gameplay, "Slot1", "<Keyboard>/1");
			Button(gameplay, "Slot2", "<Keyboard>/2");
			Button(ui, "Pause", "<Keyboard>/escape");
			Button(ui, "Inventory", "<Keyboard>/tab");
			return asset;
		}

		private readonly HashSet<InputAction> _pressed = new();

		/// <summary>
		/// True once per press since the last call. Buffered from <c>performed</c> so presses are not lost
		/// when input is processed in a different update than the reader's frame.
		/// </summary>
		public bool Consume(InputAction action) => _pressed.Remove(action);

		/// <summary>Drop presses that arrived while nobody read them (e.g. during pause).</summary>
		public void ClearPresses() => _pressed.Clear();

		public void SetGameplayEnabled(bool enabled)
		{
			if (GameplayMap.enabled == enabled)
			{
				return;
			}

			ClearPresses();
			if (enabled)
			{
				GameplayMap.Enable();
			}
			else
			{
				GameplayMap.Disable();
			}
			ClearPresses();
		}

		private void OnPerformed(InputAction.CallbackContext context) => _pressed.Add(context.action);

		public InputAction Move { get; }
		public InputAction Interact { get; }
		public InputAction Alternate { get; }
		public InputAction Attack { get; }
		public InputAction Cancel { get; }
		public InputAction Pulse { get; }
		public InputAction Dodge { get; }
		public InputAction Build { get; }
		public InputAction Rotate { get; }
		public InputAction Slot1 { get; }
		public InputAction Slot2 { get; }
		public InputAction Pause { get; }
		public InputAction Inventory { get; }
		public InputActionMap GameplayMap { get; }
		public InputActionMap UIMap { get; }
		public bool IsRebinding => _services.Rebinding.IsRebinding;

		public string GetBindingDisplayString(string actionName, int bindingIndex) =>
			FindAction(actionName).GetBindingDisplayString(bindingIndex);

		public bool TrySaveBindings() => _services.Bindings.TrySave();

		public bool TryResetBindings() => _services.Bindings.TryReset();

		public async Awaitable<bool> RebindAsync(
			string actionName,
			int bindingIndex,
			CancellationToken cancellationToken = default
		)
		{
			InputAction action = FindAction(actionName);
			if (bindingIndex < 0 || bindingIndex >= action.bindings.Count)
			{
				throw new ArgumentOutOfRangeException(nameof(bindingIndex));
			}

			string previousOverrides = _asset.SaveBindingOverridesAsJson();
			string bindingPath = action.bindings[bindingIndex].effectivePath;
			string devicePath = bindingPath != null && bindingPath.StartsWith("<Mouse>/", StringComparison.OrdinalIgnoreCase)
				? "<Mouse>"
				: "<Keyboard>";
			InputRebindResult result = await _services.Rebinding.RebindAsync(new InputRebindRequest
			{
				Action = action,
				BindingIndex = bindingIndex,
				CancellationToken = cancellationToken,
				ConfigureOperation = operation => operation.WithControlsHavingToMatchPath(devicePath)
			});
			if (result != InputRebindResult.Applied)
			{
				return false;
			}
			if (TrySaveBindings())
			{
				return true;
			}

			_asset.RemoveAllBindingOverrides();
			_asset.LoadBindingOverridesFromJson(previousOverrides, true);
			return false;
		}

		private InputAction[] All => new[]
		{
			Move, Interact, Alternate, Attack, Cancel, Pulse, Dodge, Build, Rotate, Slot1, Slot2, Pause, Inventory
		};

		public static Vector2 PointerPosition => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
		public static float Scroll => Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;

		private InputAction FindAction(string actionName)
		{
			if (string.IsNullOrWhiteSpace(actionName))
			{
				throw new ArgumentException("An input action name is required.", nameof(actionName));
			}
			return _asset.FindAction(actionName, true);
		}

		private static InputAction Button(InputActionMap map, string name, string binding)
		{
			var action = map.AddAction(name, InputActionType.Button);
			action.AddBinding(binding);
			return action;
		}

		public void Dispose()
		{
			foreach (InputAction action in All)
			{
				action.performed -= OnPerformed;
			}
			_pressed.Clear();
			_services.Dispose();
			_asset.Disable();
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(_asset);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(_asset);
			}
		}
	}
}
