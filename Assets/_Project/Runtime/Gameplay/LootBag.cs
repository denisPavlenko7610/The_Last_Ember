using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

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
		public ActionAvailability Availability => _session.Inventory.CanAddAll(_stacks)
			? ActionAvailability.Available
			: ActionAvailability.Unavailable(new LocalizedFeedback("interaction.full"));

		public bool TryGetPrompt(out string prompt)
		{
			prompt = _text.Get("interaction.pickup", _text.Stacks(_stacks));
			return _stacks.Count > 0;
		}

		public CommandResult Interact()
		{
			if (!_session.Inventory.TryAddAll(_stacks))
			{
				return CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			}
			var itemDeltas = new ItemDelta[_stacks.Count];
			for (int i = 0; i < _stacks.Count; i++)
			{
				itemDeltas[i] = new ItemDelta(_stacks[i].Id, _stacks[i].Count);
			}
			CommandResult result = CommandResult.Succeeded(
				new LocalizedFeedback("event.item.got", _text.Stacks(_stacks)), itemDeltas);
			_stacks.Clear();
			Destroy(gameObject);
			return result;
		}

		private void Update() => transform.GetChild(0).localRotation = Quaternion.Euler(0f, Time.time * 40f, 0f);
	}
}
