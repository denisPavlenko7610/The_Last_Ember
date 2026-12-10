using System;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>The two presentations of the one hero (GDD §3). Values are stored in saves; never renumber.</summary>
	public enum PlayerForm
	{
		Human = 0,
		Spirit = 1
	}

	/// <summary>Everything the hero can try; interactables and controllers ask <see cref="PlayerFormState.Check"/> first.</summary>
	public enum PlayerAction
	{
		Move,
		Pickup,
		Interact,
		Hearth,
		Rest,
		Save,
		UseItem,
		Dodge,
		Gather,
		Craft,
		Build,
		Plant,
		OpenCache,
		Restore,
		WeaponAttack,
		Pulse,
		RememberTrace
	}

	/// <summary>Legacy keeps the winter valley (one ember hero with every ability); Roads applies GDD §3.2.</summary>
	public enum FormRuleSet
	{
		Legacy = 0,
		Roads = 1
	}

	public enum FormCheck
	{
		Allowed,
		WrongForm,
		Transforming
	}

	[Serializable]
	public sealed class FormTuningSettings
	{
		public FormRuleSet Rules = FormRuleSet.Legacy;
		public PlayerForm StartForm = PlayerForm.Spirit;
		[Range(0.6f, 1f)] public float TransitionSeconds = 0.8f;
	}

	/// <summary>The single capability table (GDD §3.2). Shared state — HP, items, cooldowns — is not form-specific.</summary>
	public static class FormRules
	{
		public static bool Allows(FormRuleSet rules, PlayerForm form, PlayerAction action)
		{
			if (rules == FormRuleSet.Legacy)
			{
				return true;
			}
			return action switch
			{
				PlayerAction.Gather or PlayerAction.Craft or PlayerAction.Build or PlayerAction.Plant
					or PlayerAction.OpenCache or PlayerAction.Restore or PlayerAction.WeaponAttack => form == PlayerForm.Human,
				PlayerAction.Pulse or PlayerAction.RememberTrace => form == PlayerForm.Spirit,
				_ => true
			};
		}

		/// <summary>Actions that spend or create items or change the world; none may start mid-transformation (GDD §3.5).</summary>
		public static bool IsTransactional(PlayerAction action) => action is PlayerAction.Pickup or PlayerAction.Hearth
			or PlayerAction.UseItem or PlayerAction.Gather or PlayerAction.Craft or PlayerAction.Build
			or PlayerAction.Plant or PlayerAction.OpenCache or PlayerAction.Restore;
	}

	/// <summary>
	/// Logical form of the one player root. Changing form only swaps presentation and capabilities; position, vitals,
	/// inventory and cooldowns live elsewhere and are untouched. The transition runs on game time.
	/// </summary>
	public sealed class PlayerFormState
	{
		private readonly FormTuningSettings _tuning;
		private float _transitionRemaining;

		public PlayerFormState(FormTuningSettings tuning)
		{
			_tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
			Current = tuning.StartForm;
		}

		/// <summary>New form and whether to play the one-shot transformation (false after load or respawn).</summary>
		public event Action<PlayerForm, bool> Changed;

		public PlayerForm Current { get; private set; }
		public FormRuleSet Rules => _tuning.Rules;
		public float TransitionSeconds => _tuning.TransitionSeconds;
		public bool IsTransforming => _transitionRemaining > 0f;
		public float TransitionProgress => IsTransforming ? 1f - _transitionRemaining / TransitionSeconds : 1f;

		public bool Allows(PlayerAction action) => FormRules.Allows(Rules, Current, action);

		public FormCheck Check(PlayerAction action)
		{
			if (!Allows(action))
			{
				return FormCheck.WrongForm;
			}
			return IsTransforming && FormRules.IsTransactional(action) ? FormCheck.Transforming : FormCheck.Allowed;
		}

		/// <summary>Transform with the one-shot effect. Returns false when already in that form.</summary>
		public bool Transform(PlayerForm form)
		{
			if (form == Current)
			{
				return false;
			}
			Current = form;
			_transitionRemaining = TransitionSeconds;
			Changed?.Invoke(form, true);
			return true;
		}

		/// <summary>Set the form without an effect (load, respawn, scene start).</summary>
		public void Restore(PlayerForm form)
		{
			Current = form;
			_transitionRemaining = 0f;
			Changed?.Invoke(form, false);
		}

		public void Tick(float dt)
		{
			if (dt > 0f && _transitionRemaining > 0f)
			{
				_transitionRemaining = Mathf.Max(0f, _transitionRemaining - dt);
			}
		}
	}
}
