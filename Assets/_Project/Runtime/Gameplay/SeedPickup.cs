using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using VContainer;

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

		public bool TryGetPrompt(out string prompt)
		{
			prompt = _text.Get("interaction.seed");
			return !_session.Progress.SeedAcquired;
		}

		public void Interact()
		{
			if (_session.Progress.SeedAcquired)
			{
				return;
			}
			_session.Progress.SeedAcquired = true;
			_session.Notify(_text.Get("interaction.seed.taken"));
			gameObject.SetActive(false);
		}
	}
}
