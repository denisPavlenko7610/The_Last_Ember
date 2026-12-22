using System;
using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Gatherable node with a stable placement ID, full-yield pickup and timed respawn.</summary>
	public sealed class ResourceNode : MonoBehaviour, IInteractable, IInteractionFocusVisual
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

		[SerializeField] private string _placementId;
		[SerializeField] private string _itemId = ItemIds.Wood;
		[SerializeField] private int _yield = 3;
		[SerializeField] private float _respawnSeconds = 120f;
		[SerializeField] private bool _requiresThaw;
		[SerializeField] private GameObject _visual;
		[SerializeField] private Color _frozenTint = new(0.62f, 0.78f, 1f, 1f);

		private GameSession _session;
		private EmberText _text;
		private Renderer[] _renderers;
		private MaterialPropertyBlock _block;
		private bool _available = true;
		private bool _interactionFocused;
		private float _respawnRemaining;

		public string PlacementId => _placementId;
		public event Action Gathered;
		public bool IsThawedResin => _requiresThaw && !IsFrozen;
		public float RespawnRemaining => _respawnRemaining;
		public float RespawnSeconds => _respawnSeconds;

		public void Restore(float remaining)
		{
			SetAvailable(remaining == 0f);
			_respawnRemaining = remaining;
		}

		public float InteractSeconds => _session.Tuning.Player.GatherSeconds;
		private bool IsFrozen => _requiresThaw
			&& _session.Heat.SampleThaw(WorldXZ.Of(transform.position)) < _session.Tuning.Heat.ResinMinThaw;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Awake()
		{
			_renderers = _visual != null ? _visual.GetComponentsInChildren<Renderer>() : new Renderer[0];
			_block = new MaterialPropertyBlock();
		}

		private void Update()
		{
			if (!_available)
			{
				_respawnRemaining -= Time.deltaTime;
				if (_respawnRemaining <= 0f)
				{
					SetAvailable(true);
				}
			}
			if (_available && (_requiresThaw || _interactionFocused))
			{
				ApplyVisualTint();
			}
		}

		public void SetInteractionFocused(bool focused)
		{
			if (_interactionFocused == focused)
			{
				return;
			}
			_interactionFocused = focused;
			ApplyVisualTint();
		}

		private void ApplyVisualTint()
		{
			if (!_available)
			{
				return;
			}

			Color tint = Color.white;
			if (_requiresThaw)
			{
				float thaw = _session.Heat.SampleThaw(WorldXZ.Of(transform.position));
				tint = Color.Lerp(_frozenTint, Color.white,
					Mathf.InverseLerp(0.2f, _session.Tuning.Heat.ResinMinThaw, thaw));
			}
			if (_interactionFocused)
			{
				tint = Color.Lerp(tint, InteractionSelector.FocusColor, 0.4f);
			}

			foreach (Renderer target in _renderers)
			{
				if (target == null)
				{
					continue;
				}
				target.GetPropertyBlock(_block);
				_block.SetColor(BaseColorId, tint);
				target.SetPropertyBlock(_block);
			}
		}

		public PlayerAction Action => PlayerAction.Gather;
		public ActionAvailability Availability
		{
			get
			{
				if (!_available)
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("ui.error.already_taken"));
				}
				if (IsFrozen)
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("interaction.frozen", _text.Item(_itemId)));
				}
				return _session.Inventory.CanAdd(_itemId, _yield)
					? ActionAvailability.Available
					: ActionAvailability.Unavailable(new LocalizedFeedback("interaction.full"));
			}
		}

		public bool TryGetPrompt(out string prompt)
		{
			if (!_available)
			{
				prompt = null;
				return false;
			}
			prompt = _text.Get("interaction.gather", _text.Item(_itemId), _yield);
			return true;
		}

		public CommandResult Interact()
		{
			if (!_available)
			{
				return CommandResult.NoChange();
			}
			ActionAvailability availability = Availability;
			if (!availability.CanExecute)
			{
				return CommandResult.Denied(availability.Reason);
			}
			if (!_session.Inventory.TryAdd(_itemId, _yield))
			{
				return CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			}
			if (_itemId == ItemIds.Resin)
			{
				_session.MarkFirstResin();
			}
			SetAvailable(false);
			Gathered?.Invoke();
			string actualAmount = $"{_yield} × {_text.Item(_itemId)}";
			return CommandResult.Succeeded(new LocalizedFeedback("event.item.got", actualAmount),
				new ItemDelta(_itemId, _yield));
		}

		private void SetAvailable(bool available)
		{
			_available = available;
			_respawnRemaining = available ? 0f : _respawnSeconds;
			if (_visual != null)
			{
				_visual.SetActive(available);
			}
		}
	}
}
