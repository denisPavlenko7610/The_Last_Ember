using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine;

namespace LastEmber.Tests.PlayMode
{
	public sealed class InteractionSelectorPlayModeTarget : MonoBehaviour, IInteractable
	{
		public string Prompt { get; set; }
		public float InteractSeconds => 0f;
		public PlayerAction Action => PlayerAction.Pickup;
		public ActionAvailability Availability => ActionAvailability.Available;

		public bool TryGetPrompt(out string prompt)
		{
			prompt = Prompt;
			return true;
		}

		public CommandResult Interact()
		{
			return CommandResult.Succeeded();
		}
	}
}