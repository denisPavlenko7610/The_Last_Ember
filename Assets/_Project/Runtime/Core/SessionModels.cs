using System;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Player warmth and health with hysteresis on the warm state (contracts §3).</summary>
	public sealed class PlayerVitals
	{
		private readonly PlayerTuning _tuning;
		private float _sinceDamage;

		public PlayerVitals(PlayerTuning tuning)
		{
			_tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
			Restore();
		}

		public event Action Died;
		public float Warmth { get; private set; }
		public float Health { get; private set; }
		public float MaxWarmth => _tuning.MaxWarmth;
		public float MaxHealth => _tuning.MaxHp;
		public bool IsWarm { get; private set; }
		public bool IsDead { get; private set; }
		public bool IsFreezing => Warmth <= 0f;

		public void Tick(float dt, float stationaryHeat, float permanentHeat, bool storm, ColdProfile profile, HeatTuning heat)
		{
			if (IsDead || dt <= 0f)
			{
				return;
			}
			if (!IsWarm && stationaryHeat >= heat.EnterWarmAt)
			{
				IsWarm = true;
			}
			else if (IsWarm && stationaryHeat < heat.ExitWarmAt)
			{
				IsWarm = false;
			}

			Warmth = IsWarm
				? Mathf.Min(MaxWarmth, Warmth + profile.WarmRecovery * dt)
				: Mathf.Max(0f, Warmth - (storm ? profile.StormRate : profile.ColdRate) * dt);

			_sinceDamage += dt;
			if (Warmth <= 0f)
			{
				Health = Mathf.Max(0f, Health - _tuning.ColdDamagePerSecond * dt);
				_sinceDamage = 0f;
			}
			else if (permanentHeat >= heat.EnterWarmAt && _sinceDamage >= _tuning.HealDelaySeconds)
			{
				Health = Mathf.Min(MaxHealth, Health + _tuning.HealPerSecondAtPermanentHearth * dt);
			}
			CheckDeath();
		}

		public void ApplyDamage(float amount)
		{
			if (IsDead || amount <= 0f)
			{
				return;
			}
			Health = Mathf.Max(0f, Health - amount);
			_sinceDamage = 0f;
			CheckDeath();
		}

		public bool TrySpendWarmth(float amount)
		{
			if (IsDead || Warmth < amount)
			{
				return false;
			}
			Warmth -= amount;
			return true;
		}

		public float SecondsSinceDamage => _sinceDamage;

		public void Restore(float health, float warmth, bool isWarm, float secondsSinceDamage)
		{
			Health = health;
			Warmth = warmth;
			IsWarm = isWarm;
			IsDead = false;
			_sinceDamage = secondsSinceDamage;
		}

		public void Restore()
		{
			Warmth = _tuning.MaxWarmth;
			Health = _tuning.MaxHp;
			IsDead = false;
			IsWarm = false;
			_sinceDamage = 0f;
		}

		private void CheckDeath()
		{
			if (Health <= 0f && !IsDead)
			{
				IsDead = true;
				Died?.Invoke();
			}
		}
	}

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

	/// <summary>Frozen passage: opens permanently after continuous stationary warmth on every control cell.</summary>
	public sealed class GateLatch
	{
		public GateLatch(string id, Vector2Int[] controlCells, float requiredSeconds)
		{
			Id = id;
			ControlCells = controlCells;
			RequiredSeconds = requiredSeconds;
		}

		public event Action Opened;
		public string Id { get; }
		public Vector2Int[] ControlCells { get; }
		public float RequiredSeconds { get; }
		public float Progress { get; private set; }
		public bool IsOpen { get; private set; }
		public int WarmCells { get; private set; }

		public void Tick(float dt, HeatGrid grid, float enterWarmAt)
		{
			if (IsOpen)
			{
				return;
			}
			WarmCells = 0;
			foreach (Vector2Int cell in ControlCells)
			{
				if (grid.StationaryAt(cell.x, cell.y) >= enterWarmAt)
				{
					WarmCells++;
				}
			}
			Progress = WarmCells == ControlCells.Length ? Progress + dt : 0f;
			if (Progress >= RequiredSeconds)
			{
				ForceOpen();
			}
		}

		public void Restore(bool open, float progress)
		{
			IsOpen = open;
			Progress = progress;
			WarmCells = open ? ControlCells.Length : 0;
		}

		public void ForceOpen()
		{
			if (IsOpen)
			{
				return;
			}
			IsOpen = true;
			Progress = RequiredSeconds;
			Opened?.Invoke();
		}
	}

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

	/// <summary>Permanent progress flags; death never rolls them back.</summary>
	[Serializable]
	public sealed class GameProgress
	{
		public bool FirstResin;
		public bool SeedAcquired;
		public bool SeedConsumed;
		public bool GateOpened;
		public bool HearthActivated;
		public int SourcesBuilt;
		public string[] SeenStoryIds = Array.Empty<string>();
		public Vector3 Checkpoint;
	}
}
