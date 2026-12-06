using LastEmber.Core;
using UnityEngine;
using VContainer;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The prepared hearth of the P0 shelter. [E] lights it once for free, then takes one log at a time;
	/// [F] at night is the conscious form choice (GDD §3.1). State lives in <see cref="Sanctuary"/>.
	/// </summary>
	public sealed class ShelterHearth : MonoBehaviour, IInteractable, IAlternateInteractable
	{
		[SerializeField] private GameObject _flame;
		[SerializeField] private Light _light;
		[SerializeField] private ParticleSystem _sparks;

		private GameSession _session;
		private EmberText _text;
		private float _lightIntensity = 1f;
		private bool _shownLit = true;

		public PlayerAction Action => PlayerAction.Hearth;
		public PlayerAction AlternateAction => PlayerAction.Hearth;
		public float InteractSeconds => 0f;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Awake()
		{
			if (_light != null)
			{
				_lightIntensity = _light.intensity;
			}
		}

		private void Update()
		{
			bool lit = _session.Sanctuary.IsLit;
			if (_light != null && lit)
			{
				_light.intensity = _lightIntensity * (0.9f + 0.1f * Mathf.PerlinNoise(Time.time * 3f, 0.37f));
			}
			if (lit == _shownLit)
			{
				return;
			}
			_shownLit = lit;
			if (_flame != null)
			{
				_flame.SetActive(lit);
			}
			if (_light != null)
			{
				_light.enabled = lit;
			}
			if (_sparks != null)
			{
				if (lit)
				{
					_sparks.Play(true);
				}
				else
				{
					_sparks.Stop(true);
				}
			}
		}

		public bool TryGetPrompt(out string prompt)
		{
			Sanctuary sanctuary = _session.Sanctuary;
			// The hearth is tended from inside the house; the focus sphere alone would reach it through the wall.
			if (!sanctuary.PlayerInside)
			{
				prompt = null;
				return false;
			}
			int left = Mathf.CeilToInt(sanctuary.Hearth.Seconds);
			if (!sanctuary.EverLit)
			{
				prompt = _text.Get("hud.prompt.e", _text.Get("ui.action.ignite"));
			}
			else if (!sanctuary.IsLit)
			{
				prompt = _text.Get("interaction.hearth.relight", Mathf.RoundToInt(sanctuary.WoodFuelSeconds));
			}
			else if (sanctuary.Hearth.CanAdd(sanctuary.WoodFuelSeconds))
			{
				prompt = _text.Get("interaction.hearth.fuel", Mathf.RoundToInt(sanctuary.WoodFuelSeconds), left);
			}
			else
			{
				prompt = _text.Get("interaction.hearth.full", left);
			}
			return true;
		}

		public void Interact()
		{
			Sanctuary sanctuary = _session.Sanctuary;
			if (!sanctuary.PlayerInside)
			{
				return;
			}
			if (sanctuary.TryLightPrepared())
			{
				_session.Notify(_text.Get("event.hearth.lit"));
				return;
			}
			if (!sanctuary.Hearth.CanAdd(sanctuary.WoodFuelSeconds))
			{
				_session.Notify(_text.Get("interaction.hearth.full", Mathf.CeilToInt(sanctuary.Hearth.Seconds)));
				return;
			}
			// Spend and refuel as one operation: check the wood first, then commit both.
			if (_session.Inventory.Count(ItemIds.Wood) < 1)
			{
				_session.Notify(_text.Get("interaction.wood.need"));
				return;
			}
			if (sanctuary.TryAddWood())
			{
				_session.Inventory.TryRemove(ItemIds.Wood, 1);
			}
		}

		public bool TryGetAlternatePrompt(out string prompt)
		{
			prompt = null;
			if (_session.Forms == null || !_session.Clock.IsNight || !_session.Sanctuary.PlayerInside)
			{
				return false;
			}
			bool human = _session.Form.Current == PlayerForm.Human;
			if (!human && !_session.Sanctuary.IsProtected)
			{
				prompt = _text.Get(_session.Sanctuary.IsLit ? "ui.error.sanctuary_required" : "interaction.hearth.out");
				return true;
			}
			prompt = _text.Get("hud.prompt.f", _text.Get(human ? "ui.action.spirit" : "ui.action.human"));
			return true;
		}

		public void InteractAlternate()
		{
			if (_session.Forms == null)
			{
				return;
			}
			PlayerForm target = _session.Form.Current == PlayerForm.Human ? PlayerForm.Spirit : PlayerForm.Human;
			FormRequest result = _session.Forms.Request(target, _session.Clock.IsNight, _session.Sanctuary.IsProtected);
			switch (result)
			{
				case FormRequest.DeniedByDay:
					_session.Notify(_text.Get("interaction.hearth.day"));
					break;
				case FormRequest.DeniedUnprotected:
					_session.Notify(_text.Get(_session.Sanctuary.IsLit ? "ui.error.sanctuary_required" : "interaction.hearth.out"));
					break;
			}
		}
	}
}
