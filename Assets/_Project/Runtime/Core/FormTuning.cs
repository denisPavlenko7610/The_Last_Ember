using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Forms", fileName = "FormTuning")]
	public sealed class FormTuning : ScriptableObject
	{
		public FormTuningSettings Value = new();
	}
}