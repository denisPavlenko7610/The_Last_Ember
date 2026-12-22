using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>
	/// Session state for one P0 run: heat, clock, inventory, vitals and progress.
	/// Plain C#; the scene composition supplies tuning and drives <see cref="Advance"/>.
	/// </summary>
	public sealed class GameSession
	{
		private const int MaxCatchUpTicks = 4;
		private readonly List<GateLatch> _gates = new();
		private float _accumulator;

		public GameSession(EmberTuning tuning)
		{
			Tuning = tuning != null ? tuning : throw new ArgumentNullException(nameof(tuning));
			Tuning.ValidateRequiredReferences();
			Heat = new HeatGrid(tuning.WorldSize.x, tuning.WorldSize.y, Vector2.zero, 1f,
				tuning.Heat.ThawSeconds, tuning.Heat.RefreezeSeconds);
			Clock = new WorldClock(tuning.Weather);
			Inventory = new Inventory(tuning.InventorySlots, tuning.MaxStack, tuning.Inventory.ItemCatalog);
			Vitals = new PlayerVitals(tuning.Player);
			Form = new PlayerFormState(tuning.Forms.Value);
			Sanctuary = new Sanctuary(tuning.Sanctuary);
			if (tuning.Forms.Value.Rules == FormRuleSet.Roads)
			{
				Forms = new FormDirector(Form, tuning.Sanctuary.ExposureSeconds);
			}
			if (tuning.Weather.StartSeconds > 0f)
			{
				Clock.Restore(tuning.Weather.StartSeconds, WeatherState.Clear, 0f, false, 0f);
			}
			Profile = tuning.ActiveProfile;
		}

		public event Action<string> Notified;
		public event Action<CommandResult> CommandReported;
		public event Action<IReadOnlyList<ItemStack>> ReturnedFromDeath;

		/// <summary>Atmospheric line by text key: non-blocking, below warnings (Narrative 01 §2).</summary>
		public event Action<string> Narrated;
		public event Action HeatTicked;

		public EmberTuning Tuning { get; }
		public HeatGrid Heat { get; }
		public WorldClock Clock { get; }
		public Inventory Inventory { get; }
		public PlayerVitals Vitals { get; }
		public PlayerFormState Form { get; }

		/// <summary>Clock- and shelter-driven form rule; null for the legacy valley, where the form never changes.</summary>
		public FormDirector Forms { get; }

		public Sanctuary Sanctuary { get; }
		public GameProgress Progress { get; } = new();
		public QuestLog Quests { get; } = new();
		public IReadOnlyList<GateLatch> Gates => _gates;
		public ColdProfileId Profile { get; set; }
		public ColdProfile ActiveProfile => Tuning.GetProfile(Profile);
		public bool WarmthIsRelevant => ActiveProfile.ColdRate > 0f || ActiveProfile.StormRate > 0f
			|| Tuning.Player.ImpulseCostWarmth > 0f || Tuning.Sources.IgniteWarmthCost > 0f;
		public bool IsStorm => Clock.Weather == WeatherState.Storm;

		public void RegisterGate(GateLatch gate) => _gates.Add(gate);

		public void Notify(string message) => Notified?.Invoke(message);

		public void ReportReturnedFromDeath(IReadOnlyList<ItemStack> dropped) =>
			ReturnedFromDeath?.Invoke(dropped ?? Array.Empty<ItemStack>());

		public CommandResult ReportCommand(CommandResult result)
		{
			CommandReported?.Invoke(result);
			return result;
		}

		/// <summary>Show a one-time story line once per save: the flag is the key itself.</summary>
		public void NarrateOnce(string key)
		{
			if (OnceFlags.TryMark(Progress, key))
			{
				Narrated?.Invoke(key);
			}
		}

		/// <summary>Advance by scaled game time; heat runs on a fixed tick with bounded catch-up.</summary>
		public void Advance(float dt)
		{
			if (dt <= 0f)
			{
				return;
			}
			Clock.Tick(dt);
			Form.Tick(dt);
			Sanctuary.Tick(dt);
			Forms?.Tick(dt, Clock.IsNight, Sanctuary.IsProtected);
			float step = Tuning.Heat.TickSeconds;
			_accumulator = Mathf.Min(_accumulator + dt, step * MaxCatchUpTicks);
			while (_accumulator >= step)
			{
				_accumulator -= step;
				Heat.Tick(step);
				foreach (GateLatch gate in _gates)
				{
					gate.Tick(step, Heat, Tuning.Heat.EnterWarmAt);
				}
				HeatTicked?.Invoke();
			}
		}

		public float HeatTickRemainder => _accumulator;

		public void RestoreHeat(float[] thaw, float tickRemainder)
		{
			_accumulator = tickRemainder;
			Heat.RestoreThaw(thaw);
		}

		public void MarkFirstResin()
		{
			if (Progress.FirstResin)
			{
				return;
			}
			Progress.FirstResin = true;
			Clock.UnlockStorms();
		}
	}
}
