using System;

namespace LastEmber.Core
{
	/// <summary>
	/// The one authored P0 shelter (GDD §3.1): protected = the player is inside its footprint and its hearth burns.
	/// Shelter from attacks is a separate question; this only decides which form the night allows.
	/// </summary>
	public sealed class Sanctuary
	{
		private readonly SanctuaryTuning _tuning;

		public Sanctuary(SanctuaryTuning tuning)
		{
			_tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
			Hearth = new FuelTank(tuning.MaxFuelSeconds, 0f);
		}

		public FuelTank Hearth { get; private set; }
		public bool EverLit { get; private set; }
		public bool PlayerInside { get; set; }
		public bool IsLit => Hearth.HasFuel;
		public bool IsProtected => PlayerInside && IsLit;
		public float WoodFuelSeconds => _tuning.WoodFuelSeconds;

		/// <summary>The prepared hearth lights once without materials (GDD §16).</summary>
		public bool TryLightPrepared()
		{
			if (EverLit)
			{
				return false;
			}
			EverLit = true;
			Hearth.TryAdd(Math.Min(_tuning.PreparedFuelSeconds, _tuning.MaxFuelSeconds));
			return true;
		}

		/// <summary>Adds one log; the caller spends the wood only when this returns true.</summary>
		public bool TryAddWood() => Hearth.TryAdd(_tuning.WoodFuelSeconds) && (EverLit = true);

		public void Tick(float dt) => Hearth.Tick(dt);

		public void Restore(bool everLit, float fuelSeconds)
		{
			EverLit = everLit;
			Hearth = new FuelTank(_tuning.MaxFuelSeconds, fuelSeconds);
		}
	}

	public enum FormRequest
	{
		Changed,
		AlreadyInForm,
		DeniedByDay,
		DeniedUnprotected
	}

	/// <summary>
	/// GDD §3.1 / §3.5 form rule. Day is always human; night begins as the spirit unless the human stands in a protected
	/// shelter; a human who loses protection at night has a short, cancellable grace before becoming the spirit; the
	/// spirit returns to human shape only by choice at a burning hearth, and at dawn. After load or respawn the form is
	/// resolved instantly (no grace, no transformation effect).
	/// </summary>
	public sealed class FormDirector
	{
		private readonly PlayerFormState _form;
		private readonly float _graceSeconds;
		private bool _wasNight;
		private bool _resolvePending = true;

		public FormDirector(PlayerFormState form, float graceSeconds)
		{
			_form = form ?? throw new ArgumentNullException(nameof(form));
			_graceSeconds = Math.Max(0f, graceSeconds);
		}

		/// <summary>Seconds of continuous exposure so far; above zero the HUD warns at once.</summary>
		public float Exposure { get; private set; }
		public bool IsWarning => Exposure > 0f;
		public float ExposureRemaining => Math.Max(0f, _graceSeconds - Exposure);

		/// <summary>Snap to the allowed form on the next tick (load, respawn, scene start).</summary>
		public void RequestResolve() => _resolvePending = true;

		public void Tick(float dt, bool night, bool isProtected)
		{
			if (_resolvePending)
			{
				_resolvePending = false;
				_wasNight = night;
				Exposure = 0f;
				_form.Restore(!night ? PlayerForm.Human : !isProtected ? PlayerForm.Spirit : _form.Current);
				return;
			}
			if (!night)
			{
				Exposure = 0f;
				_wasNight = false;
				_form.Transform(PlayerForm.Human);
				return;
			}
			if (!_wasNight)
			{
				// Met the night outside a burning shelter: the change starts at once (GDD §3.5).
				_wasNight = true;
				Exposure = 0f;
				if (!isProtected)
				{
					_form.Transform(PlayerForm.Spirit);
				}
				return;
			}
			if (_form.Current == PlayerForm.Human && !isProtected)
			{
				Exposure += Math.Max(0f, dt);
				if (Exposure >= _graceSeconds)
				{
					Exposure = 0f;
					_form.Transform(PlayerForm.Spirit);
				}
				return;
			}
			Exposure = 0f;
		}

		/// <summary>A conscious choice at the hearth.</summary>
		public FormRequest Request(PlayerForm target, bool night, bool isProtected)
		{
			if (!night)
			{
				return FormRequest.DeniedByDay;
			}
			if (target == _form.Current)
			{
				return FormRequest.AlreadyInForm;
			}
			if (target == PlayerForm.Human && !isProtected)
			{
				return FormRequest.DeniedUnprotected;
			}
			Exposure = 0f;
			_form.Transform(target);
			return FormRequest.Changed;
		}
	}
}
