using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The prepared hearth of the P0 shelter. Interact lights it once for free, then takes one log at a time;
	/// Alternate at night is the conscious form choice (GDD §3.1). State lives in <see cref="Sanctuary"/>.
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
		public ActionAvailability Availability
		{
			get
			{
				Sanctuary sanctuary = _session.Sanctuary;
				if (!sanctuary.PlayerInside || !sanctuary.EverLit)
				{
					return ActionAvailability.Available;
				}
				if (!sanctuary.Hearth.CanAdd(sanctuary.WoodFuelSeconds))
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("interaction.hearth.full",
						Mathf.CeilToInt(sanctuary.Hearth.Seconds)));
				}
				return _session.Inventory.Count(ItemIds.Wood) > 0
					? ActionAvailability.Available
					: ActionAvailability.Unavailable(new LocalizedFeedback("interaction.wood.need"));
			}
		}
		public ActionAvailability AlternateAvailability
		{
			get
			{
				if (_session.Forms == null || !_session.Clock.IsNight || !_session.Sanctuary.PlayerInside)
				{
					return ActionAvailability.Available;
				}
				return _session.Form.Current == PlayerForm.Spirit && !_session.Sanctuary.IsProtected
					? ActionAvailability.Unavailable(new LocalizedFeedback(_session.Sanctuary.IsLit
						? "ui.error.sanctuary_required" : "interaction.hearth.out"))
					: ActionAvailability.Available;
			}
		}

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
				prompt = _text.Get("hud.prompt.interact", _text.Get("ui.action.ignite"));
			}
			else if (!sanctuary.IsLit)
			{
				prompt = _text.Get("interaction.hearth.relight", Mathf.RoundToInt(sanctuary.WoodFuelSeconds));
			}
			else
			{
				prompt = _text.Get("interaction.hearth.fuel", Mathf.RoundToInt(sanctuary.WoodFuelSeconds), left);
			}
			return true;
		}

		public CommandResult Interact()
		{
			Sanctuary sanctuary = _session.Sanctuary;
			if (!sanctuary.PlayerInside)
			{
				return CommandResult.NoChange();
			}
			if (sanctuary.TryLightPrepared())
			{
				return CommandResult.Succeeded(new LocalizedFeedback("event.hearth.lit"));
			}
			ActionAvailability availability = Availability;
			if (!availability.CanExecute)
			{
				return CommandResult.Denied(availability.Reason);
			}
			// Spend and refuel as one operation: check the wood first, then commit both.
			if (sanctuary.TryAddWood())
			{
				return _session.Inventory.TryRemove(ItemIds.Wood, 1)
					? CommandResult.Succeeded(default, new ItemDelta(ItemIds.Wood, -1))
					: CommandResult.NoChange();
			}
			return CommandResult.NoChange();
		}

		public bool TryGetAlternatePrompt(out string prompt)
		{
			prompt = null;
			if (_session.Forms == null || !_session.Clock.IsNight || !_session.Sanctuary.PlayerInside)
			{
				return false;
			}
			bool human = _session.Form.Current == PlayerForm.Human;
			prompt = _text.Get("hud.prompt.alternate", _text.Get(human ? "ui.action.spirit" : "ui.action.human"));
			return true;
		}

		public CommandResult InteractAlternate()
		{
			if (_session.Forms == null)
			{
				return CommandResult.NoChange();
			}
			PlayerForm target = _session.Form.Current == PlayerForm.Human ? PlayerForm.Spirit : PlayerForm.Human;
			FormRequest result = _session.Forms.Request(target, _session.Clock.IsNight, _session.Sanctuary.IsProtected);
			return result switch
			{
				FormRequest.DeniedByDay => CommandResult.Denied(new LocalizedFeedback("interaction.hearth.day")),
				FormRequest.DeniedUnprotected => CommandResult.Denied(new LocalizedFeedback(_session.Sanctuary.IsLit
					? "ui.error.sanctuary_required" : "interaction.hearth.out")),
				FormRequest.AlreadyInForm => CommandResult.NoChange(),
				_ => CommandResult.Succeeded()
			};
		}
	}
}
