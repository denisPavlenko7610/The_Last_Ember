using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Retrieve (GDD §4.1): a material cache opened by the human once its quest reaches the remembered stage. Granting the
	/// item and advancing the stage are one operation: a full bag leaves the item in the cache (GDD §13.1). Before the
	/// trace it only hints at its purpose and never reveals the content; afterwards it is empty.
	/// </summary>
	public sealed class QuestCache : MonoBehaviour, IInteractable
	{
		[SerializeField] private QuestDefinition _quest;
		[Tooltip("Stage in which the cache can be opened; it advances to the next.")]
		[SerializeField] private int _openStage = 1;
		[SerializeField] private string _itemId = ItemIds.BridgePart;
		[SerializeField, Min(1)] private int _count = 1;
		[Tooltip("Hint shown while the cache is not known yet (quest.q01.blocked).")]
		[SerializeField] private string _blockedKey;

		private GameSession _session;
		private EmberText _text;

		private int Stage => _session.Quests.StageOf(_quest.Id);

		public PlayerAction Action => Stage == _openStage ? PlayerAction.OpenCache : PlayerAction.Interact;
		public float InteractSeconds => Stage == _openStage ? _session.Tuning.Player.GatherSeconds : 0f;
		public ActionAvailability Availability
		{
			get
			{
				int stage = Stage;
				if (stage > _openStage)
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("ui.error.already_taken"));
				}
				return stage == _openStage && !_session.Inventory.CanAdd(_itemId, _count)
					? ActionAvailability.Unavailable(new LocalizedFeedback("interaction.full"))
					: ActionAvailability.Available;
			}
		}

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		public bool TryGetPrompt(out string prompt)
		{
			prompt = _text.Get("hud.prompt.interact", _text.Get(Stage == _openStage ? "ui.action.open" : "ui.action.inspect"));
			return true;
		}

		public CommandResult Interact()
		{
			int stage = Stage;
			if (stage < _openStage)
			{
				_session.Notify(_text.Get(_blockedKey));
				return CommandResult.NoChange();
			}
			if (stage > _openStage)
			{
				return CommandResult.Denied(new LocalizedFeedback("ui.error.already_taken"));
			}
			if (!_session.Inventory.CanAdd(_itemId, _count))
			{
				return CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			}
			// One synchronous operation: the stage was checked above, so the item and the stage change together. The item
			// line comes before the quest toast that the stage change raises (same order as the trace).
			if (!_session.Inventory.TryAdd(_itemId, _count))
			{
				return CommandResult.Denied(new LocalizedFeedback("interaction.full"));
			}
			_session.Notify(_text.Get("event.item.got", _text.Stack(new ItemStack(_itemId, _count))));
			_session.Quests.TryAdvance(_quest.Id, _openStage, _openStage + 1);
			return CommandResult.Succeeded(default, new ItemDelta(_itemId, _count));
		}
	}
}
