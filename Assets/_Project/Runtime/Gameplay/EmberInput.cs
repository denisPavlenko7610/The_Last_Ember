using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Gameplay
{
	/// <summary>Keyboard/mouse actions for P0 (GDD §9). Rebinding comes with the demo.</summary>
	public sealed class EmberInput : IDisposable
	{
		public EmberInput()
		{
			Move = new InputAction("Move", InputActionType.Value);
			Move.AddCompositeBinding("2DVector")
				.With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
				.With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
			Move.AddCompositeBinding("2DVector")
				.With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
				.With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
			Interact = Button("Interact", "<Keyboard>/e");
			Alternate = Button("Alternate", "<Keyboard>/f");
			Attack = Button("Attack", "<Mouse>/leftButton");
			Cancel = Button("Cancel", "<Mouse>/rightButton");
			Pulse = Button("Pulse", "<Keyboard>/space");
			Build = Button("Build", "<Keyboard>/b");
			Rotate = Button("Rotate", "<Keyboard>/r");
			Slot1 = Button("Slot1", "<Keyboard>/1");
			Slot2 = Button("Slot2", "<Keyboard>/2");
			Pause = Button("Pause", "<Keyboard>/escape");
			Inventory = Button("Inventory", "<Keyboard>/tab");
			foreach (InputAction action in All)
			{
				if (action != Move)
				{
					action.performed += OnPerformed;
				}
				action.Enable();
			}
		}

		private readonly HashSet<InputAction> _pressed = new();

		/// <summary>
		/// True once per press since the last call. Buffered from <c>performed</c> so presses are not lost
		/// when input is processed in a different update than the reader's frame.
		/// </summary>
		public bool Consume(InputAction action) => _pressed.Remove(action);

		/// <summary>Drop presses that arrived while nobody read them (e.g. during pause).</summary>
		public void ClearPresses() => _pressed.Clear();

		private void OnPerformed(InputAction.CallbackContext context) => _pressed.Add(context.action);

		public InputAction Move { get; }
		public InputAction Interact { get; }
		public InputAction Alternate { get; }
		public InputAction Attack { get; }
		public InputAction Cancel { get; }
		public InputAction Pulse { get; }
		public InputAction Build { get; }
		public InputAction Rotate { get; }
		public InputAction Slot1 { get; }
		public InputAction Slot2 { get; }
		public InputAction Pause { get; }
		public InputAction Inventory { get; }

		private InputAction[] All => new[]
		{
			Move, Interact, Alternate, Attack, Cancel, Pulse, Build, Rotate, Slot1, Slot2, Pause, Inventory
		};

		public static Vector2 PointerPosition => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
		public static float Scroll => Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;

		private static InputAction Button(string name, string binding)
		{
			var action = new InputAction(name, InputActionType.Button);
			action.AddBinding(binding);
			return action;
		}

		public void Dispose()
		{
			foreach (InputAction action in All)
			{
				action.performed -= OnPerformed;
				action.Disable();
				action.Dispose();
			}
		}
	}
}
