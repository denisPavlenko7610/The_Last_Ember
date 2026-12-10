using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Fuel seconds of one campfire/lantern; adding fuel is atomic and capacity-checked.</summary>
	public sealed class FuelTank
	{
		public FuelTank(float maxSeconds, float initialSeconds)
		{
			MaxSeconds = maxSeconds;
			Seconds = Mathf.Clamp(initialSeconds, 0f, maxSeconds);
		}

		public float Seconds { get; private set; }
		public float MaxSeconds { get; }
		public bool HasFuel => Seconds > 0f;

		public bool CanAdd(float seconds) => seconds > 0f && Seconds + seconds <= MaxSeconds + 0.001f;

		public bool TryAdd(float seconds)
		{
			if (!CanAdd(seconds))
			{
				return false;
			}
			Seconds = Mathf.Min(MaxSeconds, Seconds + seconds);
			return true;
		}

		public void Tick(float dt) => Seconds = Mathf.Max(0f, Seconds - Mathf.Max(0f, dt));
	}
}