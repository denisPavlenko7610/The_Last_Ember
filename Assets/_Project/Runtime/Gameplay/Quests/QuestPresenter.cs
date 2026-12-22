using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Quest text around the world operations: the one current objective, short toasts on live stage changes, the
	/// night that opens a chain and the dawn notice of a waiting stage. Text is resolved from keys every frame, so a
	/// language switch changes no state; loads call <see cref="Resync"/> and raise no toasts.
	/// </summary>
	public sealed class QuestPresenter : MonoBehaviour
	{
		[Tooltip("Chains in display priority; the first started, unfinished one owns the objective line.")]
		[SerializeField] private QuestDefinition[] _quests = System.Array.Empty<QuestDefinition>();
		[Tooltip("Chains that open by themselves at the first night (Q01).")]
		[SerializeField] private QuestDefinition[] _openAtNight = System.Array.Empty<QuestDefinition>();

		private GameSession _session;
		private EmberText _text;
		private bool _wasNight;
		private bool _synced;

		/// <summary>Localized objective of the current chain; empty when there is none.</summary>
		public string Objective
		{
			get
			{
				foreach (QuestDefinition quest in _quests)
				{
					QuestStage stage = quest.Stage(_session.Quests.StageOf(quest.Id));
					if (stage != null && !string.IsNullOrEmpty(stage.ObjectiveKey))
					{
						return _text.Get(stage.ObjectiveKey);
					}
				}
				return string.Empty;
			}
		}

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Start() => _session.Quests.Advanced += OnAdvanced;

		private void OnDestroy()
		{
			if (_session != null)
			{
				_session.Quests.Advanced -= OnAdvanced;
			}
		}

		/// <summary>Adopt the current phase without announcing it (scene start, load).</summary>
		public void Resync() => _synced = false;

		private void Update()
		{
			bool night = _session.Clock.IsNight;
			if (!_synced)
			{
				_synced = true;
				_wasNight = night;
			}
			if (night)
			{
				foreach (QuestDefinition quest in _openAtNight)
				{
					_session.Quests.TryAdvance(quest.Id, QuestLog.NotStarted, 0);
				}
			}
			else if (_wasNight)
			{
				foreach (QuestDefinition quest in _quests)
				{
					QuestStage stage = quest.Stage(_session.Quests.StageOf(quest.Id));
					if (stage != null && !string.IsNullOrEmpty(stage.DawnKey))
					{
						_session.Notify(_text.Get(stage.DawnKey));
					}
				}
			}
			_wasNight = night;
		}

		private void OnAdvanced(string id, int from, int to)
		{
			QuestDefinition quest = System.Array.Find(_quests, q => q.Id == id);
			if (quest == null)
			{
				return;
			}
			string title = _text.Get(quest.TitleKey);
			if (to >= quest.Last)
			{
				_session.Notify(_text.Get("ui.quest.completed", title));
				if (!string.IsNullOrEmpty(quest.CompletedKey))
				{
					_session.Notify(_text.Get(quest.CompletedKey));
				}
				return;
			}
			_session.Notify(_text.Get(from == QuestLog.NotStarted ? "ui.quest.new" : "ui.quest.updated", title));
		}
	}
}
