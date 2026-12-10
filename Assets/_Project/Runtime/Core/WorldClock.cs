using System;
using UnityEngine;

namespace LastEmber.Core
{
	public enum WeatherState
	{
		Clear,
		Warning,
		Storm
	}

	/// <summary>Game clock: day/night and announced storms. Advances only with game time (pause stops it).</summary>
	public sealed class WorldClock
	{
		private readonly WeatherTuning _tuning;
		private float _nextStormAt = float.PositiveInfinity;

		public WorldClock(WeatherTuning tuning) => _tuning = tuning;

		public event Action<WeatherState> WeatherChanged;
		public float Elapsed { get; private set; }
		public WeatherState Weather { get; private set; }
		public float WeatherRemaining { get; private set; }
		public bool StormsUnlocked { get; private set; }
		public float CycleSeconds => _tuning.DaySeconds + _tuning.NightSeconds;
		public float CycleTime => Elapsed % CycleSeconds;
		public bool IsNight => CycleTime >= _tuning.DaySeconds;
		public bool IsDusk => !IsNight && CycleTime >= _tuning.DaySeconds - _tuning.DuskSeconds;
		public float SecondsToNight => IsNight ? 0f : _tuning.DaySeconds - CycleTime;
		public float SecondsToDawn => IsNight ? CycleSeconds - CycleTime : 0f;
		public int DayIndex => Mathf.FloorToInt(Elapsed / CycleSeconds);

		/// <summary>0 at dawn, 0.5 at dusk-to-night transition, 1 at the next dawn (piecewise by day/night lengths).</summary>
		public float DayPhase => IsNight
			? 0.5f + 0.5f * (CycleTime - _tuning.DaySeconds) / _tuning.NightSeconds
			: 0.5f * CycleTime / _tuning.DaySeconds;

		public float NextStormAt => StormsUnlocked ? _nextStormAt : 0f;

		public void Restore(float elapsed, WeatherState weather, float remaining, bool stormsUnlocked, float nextStormAt)
		{
			Elapsed = elapsed;
			Weather = weather;
			WeatherRemaining = remaining;
			StormsUnlocked = stormsUnlocked;
			_nextStormAt = stormsUnlocked ? nextStormAt : float.PositiveInfinity;
		}

		public void UnlockStorms()
		{
			if (StormsUnlocked)
			{
				return;
			}
			StormsUnlocked = true;
			_nextStormAt = Mathf.Max(_tuning.EarliestStormSeconds, Elapsed + 15f);
		}

		public void Tick(float dt)
		{
			if (dt <= 0f)
			{
				return;
			}
			Elapsed += dt;
			WeatherRemaining = Mathf.Max(0f, WeatherRemaining - dt);
			switch (Weather)
			{
				case WeatherState.Clear when Elapsed >= _nextStormAt:
					SetWeather(WeatherState.Warning, _tuning.StormWarningSeconds);
					break;
				case WeatherState.Warning when WeatherRemaining <= 0f:
					SetWeather(WeatherState.Storm, _tuning.StormSeconds);
					break;
				case WeatherState.Storm when WeatherRemaining <= 0f:
					_nextStormAt = Elapsed + _tuning.StormRepeatSeconds;
					SetWeather(WeatherState.Clear, 0f);
					break;
			}
		}

		private void SetWeather(WeatherState state, float duration)
		{
			Weather = state;
			WeatherRemaining = duration;
			WeatherChanged?.Invoke(state);
		}
	}
}