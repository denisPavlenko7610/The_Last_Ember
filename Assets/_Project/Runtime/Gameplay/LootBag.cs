using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using VContainer;

namespace LastEmber.Gameplay
{
	/// <summary>Dropped bag (death drop or enemy loot); picks up whole or not at all.</summary>
	public sealed class LootBag : MonoBehaviour, IInteractable
	{
		[SerializeField] private List<ItemStack> _stacks = new();
		private GameSession _session;
		private EmberText _text;

		public string InstanceId { get; set; } = System.Guid.NewGuid().ToString("N");
		public IReadOnlyList<ItemStack> Stacks => _stacks;

		public float InteractSeconds => 0.3f;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		public void SetContents(IEnumerable<ItemStack> stacks)
		{
			_stacks.Clear();
			_stacks.AddRange(stacks);
		}

		public PlayerAction Action => PlayerAction.Pickup;

		public bool TryGetPrompt(out string prompt)
		{
			prompt = _text.Get("interaction.pickup", _text.Stacks(_stacks));
			return _stacks.Count > 0;
		}

		public void Interact()
		{
			if (!_session.Inventory.TryAddAll(_stacks))
			{
				_session.Notify(_text.Get("interaction.full"));
				return;
			}
			_stacks.Clear();
			Destroy(gameObject);
		}

		private void Update() => transform.GetChild(0).localRotation = Quaternion.Euler(0f, Time.time * 40f, 0f);
	}
}
