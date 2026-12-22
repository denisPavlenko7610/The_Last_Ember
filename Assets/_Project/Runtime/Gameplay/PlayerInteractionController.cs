using System;
using LastEmber.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Gameplay
{
	internal sealed class PlayerInteractionController : IDisposable
	{
		private readonly GameSession _session;
		private readonly EmberInput _input;
		private readonly EmberText _text;
		private readonly Transform _transform;
		private readonly Rigidbody _body;
		private readonly Camera _camera;
		private readonly Func<PlayerAction, ActionAvailability> _formAvailability;
		private readonly Action _gathered;
		private readonly InteractionSelector _interactionSelector = new();
		private IInteractable _focus;
		private IInteractable _pending;
		private float _pendingRemaining;
		private float _pendingTotal;

		public string FocusPrompt { get; private set; }
		public ActionAvailability FocusAvailability { get; private set; } = ActionAvailability.Available;
		public float PendingProgress => _pending == null ? 0f : 1f - _pendingRemaining / Mathf.Max(0.01f, _pendingTotal);

		public PlayerInteractionController(GameSession session, EmberInput input, EmberText text, Transform transform,
			Rigidbody body, Camera camera, Func<PlayerAction, ActionAvailability> formAvailability, Action gathered)
		{
			_session = session;
			_input = input;
			_text = text;
			_transform = transform;
			_body = body;
			_camera = camera;
			_formAvailability = formAvailability;
			_gathered = gathered;
		}

		public void Update(float deltaTime)
		{
			_focus = FindFocus(out string prompt);
			FocusPrompt = _input.ResolveBindingTokens(prompt);
			if (_pending != null)
			{
				bool moved = _input.Move.ReadValue<Vector2>().sqrMagnitude > 0.01f;
				if (moved || _pending != _focus)
				{
					_pending = null;
				}
				else
				{
					_pendingRemaining -= deltaTime;
					if (_pendingRemaining <= 0f)
					{
						IInteractable done = _pending;
						_pending = null;
						if (Permit(done.Action, done.Availability))
						{
							_session.ReportCommand(Interact(done));
						}
					}
				}
			}
			if (_input.Consume(_input.Alternate) && _pending == null && _focus is IAlternateInteractable alternate
				&& alternate.TryGetAlternatePrompt(out _)
				&& Permit(alternate.AlternateAction, alternate.AlternateAvailability))
			{
				_session.ReportCommand(alternate.InteractAlternate());
			}
			bool interact = _input.Consume(_input.Interact);
			if (_pending == null && _focus != null && interact && Permit(_focus.Action, _focus.Availability))
			{
				if (_focus.InteractSeconds <= 0f)
				{
					_session.ReportCommand(Interact(_focus));
				}
				else
				{
					_pending = _focus;
					_pendingTotal = _pendingRemaining = _focus.InteractSeconds;
				}
			}
		}

		public void CancelPending() => _pending = null;

		public void Reset()
		{
			_focus = null;
			_pending = null;
			FocusPrompt = null;
			FocusAvailability = ActionAvailability.Available;
		}

		public void Dispose() => _interactionSelector.Clear();

		private IInteractable FindFocus(out string prompt)
		{
			float reach = _session.Tuning.Player.InteractionDistanceMeters;
			bool hasPointerRay = _camera != null && Mouse.current != null;
			Ray pointerRay = hasPointerRay ? _camera.ScreenPointToRay(EmberInput.PointerPosition) : default;
			IInteractable best = _interactionSelector.Select(_transform, _body, reach, pointerRay, hasPointerRay,
				out prompt);
			FocusAvailability = ActionAvailability.Available;
			if (best != null)
			{
				FocusAvailability = GetAvailability(best.Action, best.Availability);
				prompt = AppendReason(prompt, FocusAvailability);
			}
			if (best is IAlternateInteractable alternate && alternate.TryGetAlternatePrompt(out string second))
			{
				ActionAvailability availability = GetAvailability(alternate.AlternateAction, alternate.AlternateAvailability);
				prompt = string.IsNullOrEmpty(prompt) ? AppendReason(second, availability)
					: prompt + "\n" + AppendReason(second, availability);
			}
			return best;
		}

		private ActionAvailability GetAvailability(PlayerAction action, ActionAvailability actionAvailability)
		{
			ActionAvailability formAvailability = _formAvailability(action);
			return formAvailability.CanExecute ? actionAvailability : formAvailability;
		}

		private bool Permit(PlayerAction action, ActionAvailability actionAvailability)
		{
			ActionAvailability availability = GetAvailability(action, actionAvailability);
			if (availability.CanExecute)
			{
				return true;
			}
			_session.ReportCommand(CommandResult.Denied(availability.Reason));
			return false;
		}

		private string AppendReason(string prompt, ActionAvailability availability)
		{
			if (availability.CanExecute || availability.Reason.IsEmpty)
			{
				return prompt;
			}
			string reason = _text.Get(availability.Reason.Key, availability.Reason.Arguments);
			return string.IsNullOrEmpty(prompt) ? reason : prompt + "\n" + reason;
		}

		private CommandResult Interact(IInteractable interactable)
		{
			if (interactable is not ResourceNode node)
			{
				return interactable.Interact();
			}

			node.Gathered += OnGathered;
			try
			{
				return node.Interact();
			}
			finally
			{
				node.Gathered -= OnGathered;
			}
		}

		private void OnGathered() => _gathered?.Invoke();
	}
}