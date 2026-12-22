using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Inspect/Remember (GDD §4.1): the static trace an echo leaves at night. Only the spirit can remember it; doing so
	/// advances the quest one stage. Visible and focusable only at night, in its stage, after the echo has passed.
	/// </summary>
	public sealed class QuestTrace : MonoBehaviour, IInteractable
	{
		[SerializeField] private QuestDefinition _quest;
		[SerializeField] private int _stage;
		[SerializeField] private EchoWalker _echo;
		[SerializeField] private GameObject _visual;
		[Tooltip("One-time atmospheric line when remembered (story.bridge.echo).")]
		[SerializeField] private string _storyKey;
		[Tooltip("Distance at which the spirit first notices the trace (ui.info.spirit).")]
		[SerializeField, Min(0f)] private float _noticeMeters = 9f;

		private GameSession _session;
		private EmberText _text;
		private PlayerController _player;

		public PlayerAction Action => PlayerAction.RememberTrace;
		public float InteractSeconds => 0.6f;
		public ActionAvailability Availability => ActionAvailability.Available;
		public bool IsReadable => _session.Quests.IsAt(_quest.Id, _stage) && _echo.HasPassedTonight;

		[Inject]
		public void Construct(GameSession session, EmberText text, PlayerController player)
		{
			_session = session;
			_text = text;
			_player = player;
		}

		private void Update()
		{
			bool readable = IsReadable;
			if (_visual.activeSelf != readable)
			{
				_visual.SetActive(readable);
			}
			if (readable && _session.Form.Current == PlayerForm.Spirit
				&& Vector3.Distance(_player.transform.position, transform.position) <= _noticeMeters)
			{
				_session.NarrateOnce(StoryEventIds.SpiritTraceNotice);
			}
		}

		public bool TryGetPrompt(out string prompt)
		{
			prompt = IsReadable ? _text.Get("hud.prompt.interact", _text.Get("ui.action.remember")) : null;
			return prompt != null;
		}

		public CommandResult Interact()
		{
			if (!IsReadable)
			{
				return CommandResult.NoChange();
			}
			// The feedback of the act comes before the quest toast it causes.
			_session.Notify(_text.Get("ui.info.remembered"));
			_session.Quests.TryAdvance(_quest.Id, _stage, _stage + 1);
			if (!string.IsNullOrEmpty(_storyKey))
			{
				_session.NarrateOnce(_storyKey);
			}
			return CommandResult.Succeeded();
		}
	}
}
