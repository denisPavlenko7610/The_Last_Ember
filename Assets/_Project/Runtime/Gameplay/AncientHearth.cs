using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using VContainer;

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

		public bool TryGetPrompt(out string prompt)
		{
			if (_session.Progress.HearthActivated)
			{
				prompt = null;
				return false;
			}
			string shortfall = _session.Inventory.DescribeShortfall(Cost, _text.Item);
			if (!_session.Progress.SeedAcquired)
			{
				string seed = _text.Item(ItemIds.EmberSeed);
				shortfall = string.IsNullOrEmpty(shortfall) ? seed : shortfall + ", " + seed;
			}
			prompt = string.IsNullOrEmpty(shortfall)
				? _text.Get("interaction.hearth")
				: _text.Get("interaction.hearth.need", shortfall);
			return true;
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

		public void Interact()
		{
			GameProgress progress = _session.Progress;
			if (progress.HearthActivated)
			{
				return;
			}
			if (!progress.SeedAcquired || progress.SeedConsumed)
			{
				_session.Notify(_text.Get("interaction.hearth.need", _text.Item(ItemIds.EmberSeed)));
				return;
			}
			if (!_session.Inventory.TrySpend(Cost))
			{
				_session.Notify(_text.Get("interaction.hearth.need", _session.Inventory.DescribeShortfall(Cost, _text.Item)));
				return;
			}
			progress.SeedConsumed = true;
			progress.HearthActivated = true;
			progress.Checkpoint = transform.position + new Vector3(0f, 0f, -3f);
			Restore(true);
			if (_awakenBurst != null)
			{
				_awakenBurst.Play();
			}
			_session.Notify(_text.Get("interaction.hearth.awake"));
		}
	}
}
