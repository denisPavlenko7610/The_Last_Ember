using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Unique key item that unlocks the Ancient Hearth.</summary>
	public sealed class SeedPickup : MonoBehaviour, IInteractable
	{
		private GameSession _session;
		private EmberText _text;

		public float InteractSeconds => 0.4f;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		public PlayerAction Action => PlayerAction.Pickup;
		public ActionAvailability Availability => _session.Progress.SeedAcquired
			? ActionAvailability.Unavailable(new LocalizedFeedback("ui.error.already_taken"))
			: ActionAvailability.Available;

		public bool TryGetPrompt(out string prompt)
		{
			prompt = _text.Get("interaction.seed");
			return !_session.Progress.SeedAcquired;
		}

		public CommandResult Interact()
		{
			if (_session.Progress.SeedAcquired)
			{
				return CommandResult.NoChange();
			}
			_session.Progress.SeedAcquired = true;
			gameObject.SetActive(false);
			return CommandResult.Succeeded(new LocalizedFeedback("interaction.seed.taken"));
		}
	}
}
