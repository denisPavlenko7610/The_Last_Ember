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
		public event Action Damaged;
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
			Damaged?.Invoke();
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
}
