using System;
using System.Linq;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>
	/// Authored quest chain (GDD §4.1, Narrative 02): ordered stages with stable IDs and text keys. World objects refer
	/// to a definition and a stage index; no quest graph, no scripting. Text is localized at display time.
	/// </summary>
	[CreateAssetMenu(menuName = "Last Ember/Quest", fileName = "Quest")]
	public sealed class QuestDefinition : ScriptableObject
	{
		[Tooltip("Stable save ID, e.g. q01. Never rename.")] public string Id;
		public string TitleKey;
		[Tooltip("Shown once when the last stage is reached.")] public string CompletedKey;
		public QuestStage[] Stages = Array.Empty<QuestStage>();

		public int Last => Stages.Length - 1;

		public QuestStage Stage(int index) => index >= 0 && index < Stages.Length ? Stages[index] : null;

		private void OnValidate()
		{
			if (string.IsNullOrWhiteSpace(Id))
			{
				Debug.LogError($"Quest '{name}' needs a stable Id.", this);
			}
			if (Stages.Select(s => s.Id).Distinct().Count() != Stages.Length)
			{
				Debug.LogError($"Quest '{name}' has duplicate stage IDs.", this);
			}
		}
	}

	[Serializable]
	public sealed class QuestStage
	{
		[Tooltip("Stable stage ID (available, remembered, part_obtained, restored).")] public string Id;
		[Tooltip("HUD objective while in this stage; empty hides it.")] public string ObjectiveKey;
		[Tooltip("Shown once at dawn while the chain waits in this stage.")] public string DawnKey;
	}
}
