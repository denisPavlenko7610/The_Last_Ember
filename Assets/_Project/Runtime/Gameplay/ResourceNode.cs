using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using VContainer;

namespace LastEmber.Gameplay
{
	/// <summary>Gatherable node with a stable placement ID, full-yield pickup and timed respawn.</summary>
	public sealed class ResourceNode : MonoBehaviour, IInteractable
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
		private float _respawnRemaining;

		public string PlacementId => _placementId;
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
			if (_requiresThaw && _available)
			{
				float thaw = _session.Heat.SampleThaw(WorldXZ.Of(transform.position));
				Color tint = Color.Lerp(_frozenTint, Color.white, Mathf.InverseLerp(0.2f, _session.Tuning.Heat.ResinMinThaw, thaw));
				foreach (Renderer target in _renderers)
				{
					target.GetPropertyBlock(_block);
					_block.SetColor(BaseColorId, tint);
					target.SetPropertyBlock(_block);
				}
			}
		}

		public PlayerAction Action => PlayerAction.Gather;

		public bool TryGetPrompt(out string prompt)
		{
			if (!_available)
			{
				prompt = null;
				return false;
			}
			prompt = IsFrozen
				? _text.Get("interaction.frozen", _text.Item(_itemId))
				: _text.Get("interaction.gather", _text.Item(_itemId), _yield);
			return true;
		}

		public void Interact()
		{
			if (!_available)
			{
				return;
			}
			if (IsFrozen)
			{
				_session.Notify(_text.Get("interaction.frozen", _text.Item(_itemId)));
				return;
			}
			if (!_session.Inventory.TryAdd(_itemId, _yield))
			{
				_session.Notify(_text.Get("interaction.full"));
				return;
			}
			if (_itemId == ItemIds.Resin)
			{
				_session.MarkFirstResin();
			}
			SetAvailable(false);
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
