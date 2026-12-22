using System;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.UI
{
	/// <summary>
	/// World presentation of a quest stage: each authored object is active while the stage is inside its range (e.g. the
	/// broken crossing and its blocker before the repair, the span after it, the remembered mark until the cache is
	/// opened). Derived from the quest state every frame, so loads and repairs need no separate visual bookkeeping.
	/// </summary>
	public sealed class QuestStageView : MonoBehaviour
	{
		[Serializable]
		private struct Range
		{
			public GameObject Target;
			[Tooltip("-1 = not started.")] public int MinStage;
			public int MaxStage;
		}

		[SerializeField] private QuestDefinition _quest;
		[SerializeField] private Range[] _ranges = Array.Empty<Range>();

		private GameSession _session;

		[Inject]
		public void Construct(GameSession session) => _session = session;

		private void Start() => Apply();

		private void Update() => Apply();

		private void Apply()
		{
			if (_session == null)
			{
				return;
			}
			int stage = _session.Quests.StageOf(_quest.Id);
			foreach (Range range in _ranges)
			{
				bool active = stage >= range.MinStage && stage <= range.MaxStage;
				if (range.Target != null && range.Target.activeSelf != active)
				{
					range.Target.SetActive(active);
				}
			}
		}
	}
}
