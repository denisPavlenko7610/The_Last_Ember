using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Restore (GDD §4.1, §16): the human repairs a structure with an authored cost once the quest reaches the repair
	/// stage. Spending and advancing are one operation; a shortfall names what is missing and changes nothing. By day
	/// before the chain starts, inspecting the site starts the quest with its opening line.
	/// </summary>
	public sealed class QuestRestoreSite : MonoBehaviour, IInteractable
	{
		[SerializeField] private QuestDefinition _quest;
		[SerializeField] private int _repairStage = 2;
		[SerializeField] private ItemStack[] _cost = System.Array.Empty<ItemStack>();
		[Tooltip("Shown when inspected before the repair stage (quest.q01.start).")]
		[SerializeField] private string _inspectKey;
		[Tooltip("One-time atmospheric line after the repair (story.bridge.done).")]
		[SerializeField] private string _storyKey;

		private GameSession _session;
		private EmberText _text;

		private int Stage => _session.Quests.StageOf(_quest.Id);
		public System.Collections.Generic.IReadOnlyList<ItemStack> Cost => _cost;

		public PlayerAction Action => Stage == _repairStage ? PlayerAction.Restore : PlayerAction.Interact;
		public float InteractSeconds => Stage == _repairStage ? 1f : 0f;
		public ActionAvailability Availability
		{
			get
			{
				if (Stage != _repairStage)
				{
					return ActionAvailability.Available;
				}
				string shortfall = _session.Inventory.DescribeShortfall(_cost, _text.Item);
				return string.IsNullOrEmpty(shortfall)
					? ActionAvailability.Available
					: ActionAvailability.Unavailable(new LocalizedFeedback("build.need", shortfall));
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
			int stage = Stage;
			prompt = null;
			if (stage > _repairStage)
			{
				return false;
			}
			if (stage < _repairStage)
			{
				prompt = _text.Get("hud.prompt.interact", _text.Get("ui.action.inspect"));
				return true;
			}
			string action = _text.Get("hud.prompt.interact", _text.Get("ui.action.restore"));
			prompt = _text.Get("hud.prompt.cost", action, _text.Stacks(_cost));
			return true;
		}

		public CommandResult Interact()
		{
			int stage = Stage;
			if (stage < _repairStage)
			{
				_session.Notify(_text.Get(_inspectKey));
				// Inspecting by day starts the chain (Narrative 02, Q01); its objective names where to go at night.
				return _session.Quests.TryAdvance(_quest.Id, QuestLog.NotStarted, 0)
					? CommandResult.Succeeded()
					: CommandResult.NoChange();
			}
			if (stage > _repairStage)
			{
				return CommandResult.NoChange();
			}
			string shortfall = _session.Inventory.DescribeShortfall(_cost, _text.Item);
			if (!string.IsNullOrEmpty(shortfall))
			{
				return CommandResult.Denied(new LocalizedFeedback("build.need", shortfall));
			}
			if (!_session.Inventory.CanAfford(_cost) || !_session.Inventory.TrySpend(_cost))
			{
				return CommandResult.NoChange();
			}
			if (!_session.Quests.TryAdvance(_quest.Id, _repairStage, _repairStage + 1))
			{
				return CommandResult.NoChange();
			}
			if (!string.IsNullOrEmpty(_storyKey))
			{
				_session.NarrateOnce(_storyKey);
			}
			return CommandResult.Succeeded(default, CostDeltas());
		}

		private ItemDelta[] CostDeltas()
		{
			var deltas = new ItemDelta[_cost.Length];
			for (int i = 0; i < _cost.Length; i++)
			{
				deltas[i] = new ItemDelta(_cost[i].Id, -_cost[i].Count);
			}
			return deltas;
		}
	}
}
