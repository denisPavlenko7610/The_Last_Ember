using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Ancient hearth: one-time activation with stone, resin and the seed; permanent checkpoint afterwards.</summary>
	[RequireComponent(typeof(HeatEmitter))]
	public sealed class AncientHearth : MonoBehaviour, IInteractable
	{
		private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
		private MaterialPropertyBlock _runeProperties;
		private static readonly ItemStack[] Cost = { new(ItemIds.Stone, 5), new(ItemIds.Resin, 3) };

		[SerializeField] private Renderer[] _runes;
		[SerializeField] private ParticleSystem _awakenBurst;

		private GameSession _session;
		private EmberText _text;
		private HeatEmitter _emitter;

		public float InteractSeconds => 1f;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Awake()
		{
			_emitter = GetComponent<HeatEmitter>();
			_runeProperties = new MaterialPropertyBlock();
		}

		public PlayerAction Action => PlayerAction.Hearth;
		public ActionAvailability Availability
		{
			get
			{
				string shortfall = MissingRequirements();
				return string.IsNullOrEmpty(shortfall)
					? ActionAvailability.Available
					: ActionAvailability.Unavailable(new LocalizedFeedback("interaction.hearth.need", shortfall));
			}
		}

		public bool TryGetPrompt(out string prompt)
		{
			if (_session.Progress.HearthActivated)
			{
				prompt = null;
				return false;
			}
			prompt = _text.Get("interaction.hearth");
			return true;
		}

		private string MissingRequirements()
		{
			string shortfall = _session.Inventory.DescribeShortfall(Cost, _text.Item);
			if (!_session.Progress.SeedAcquired || _session.Progress.SeedConsumed)
			{
				string seed = _text.Item(ItemIds.EmberSeed);
				shortfall = string.IsNullOrEmpty(shortfall) ? seed : shortfall + ", " + seed;
			}
			return shortfall;
		}

		public void Restore(bool lit)
		{
			_emitter.SetHearthLit(lit);
			foreach (Renderer rune in _runes)
			{
				rune.GetPropertyBlock(_runeProperties);
				_runeProperties.SetColor(EmissionId, lit ? new Color(1f, 0.55f, 0.15f) * 1.6f
					: rune.sharedMaterial.GetColor(EmissionId));
				rune.SetPropertyBlock(_runeProperties);
			}
		}

		public CommandResult Interact()
		{
			GameProgress progress = _session.Progress;
			if (progress.HearthActivated)
			{
				return CommandResult.NoChange();
			}
			ActionAvailability availability = Availability;
			if (!availability.CanExecute)
			{
				return CommandResult.Denied(availability.Reason);
			}
			if (!_session.Inventory.TrySpend(Cost))
			{
				string shortfall = _session.Inventory.DescribeShortfall(Cost, _text.Item);
				return CommandResult.Denied(string.IsNullOrEmpty(shortfall)
					? new LocalizedFeedback("ui.error.materials")
					: new LocalizedFeedback("interaction.hearth.need", shortfall));
			}
			progress.SeedConsumed = true;
			progress.HearthActivated = true;
			progress.Checkpoint = transform.position + new Vector3(0f, 0f, -3f);
			Restore(true);
			if (_awakenBurst != null)
			{
				_awakenBurst.Play();
			}
			return CommandResult.Succeeded(new LocalizedFeedback("interaction.hearth.awake"),
				new ItemDelta(ItemIds.Stone, -5), new ItemDelta(ItemIds.Resin, -3));
		}
	}
}
