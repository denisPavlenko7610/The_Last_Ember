using UnityEngine;

namespace LastEmber.Core
{
	[CreateAssetMenu(menuName = "Last Ember/Tuning/Weather", fileName = "WeatherTuning")]
	public sealed class WeatherTuning : ScriptableObject
	{
		public float DaySeconds = 360f;
		public float NightSeconds = 240f;
		public float StormWarningSeconds = 20f;
		public float StormSeconds = 60f;
		public float EarliestStormSeconds = 180f;
		public float StormRepeatSeconds = 300f;
		[Tooltip("Last seconds of the day shown as dusk (GDD §7).")] public float DuskSeconds = 45f;
		[Tooltip("Clock time at session start; the Roads intro begins shortly before dusk (GDD §5).")] public float StartSeconds;
	}
}