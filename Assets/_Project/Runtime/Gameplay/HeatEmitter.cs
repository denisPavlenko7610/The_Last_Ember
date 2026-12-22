using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	public enum HeatEmitterKind
	{
		Starter,
		Campfire,
		Lantern,
		AncientHearth
	}

	/// <summary>Scene heat source. Registers one source in the authoritative grid; visuals follow its lit state.</summary>
	public sealed class HeatEmitter : MonoBehaviour, IInteractable
	{
		[SerializeField] private HeatEmitterKind _kind;
		[SerializeField] private GameObject _flame;
		[SerializeField] private Light _light;
		[SerializeField] private float _lightIntensity = 3f;

		private GameSession _session;
		private EmberText _text;
		private HeatSource _source;
		private FuelTank _tank;
		private bool _hearthLit;
		private bool _hasBeenLit;
		private float _flickerSeed;
		private float _lastIgnitionAt = float.NegativeInfinity;

		public HeatEmitterKind Kind => _kind;
		public string InstanceId { get; private set; }
		public string DefinitionId { get; private set; }
		public bool HasBeenLit => _hasBeenLit;

		public void SetPlacement(string definitionId, string instanceId)
		{
			DefinitionId = definitionId;
			InstanceId = instanceId;
		}

		public void RestoreFuel(float seconds, bool hasBeenLit)
		{
			InitializeSource();
			_tank = new FuelTank(_tank.MaxSeconds, seconds);
			_hasBeenLit = hasBeenLit;
			Refresh();
		}

		public void RemoveFromWorld()
		{
			if (_source != null)
			{
				_session.Heat.RemoveSource(_source);
				_source = null;
			}
			gameObject.SetActive(false);
			Destroy(gameObject);
		}

		public bool IsLit => _source != null && _source.Active;
		public float HeatRadius => _source?.Radius ?? 0f;
		public bool RecentlyLit => Time.time - _lastIgnitionAt <= 8f;

		public void DrainFuel(float seconds)
		{
			_tank?.Tick(seconds);
			Refresh();
		}

		public bool IsFueled => _kind is HeatEmitterKind.Campfire or HeatEmitterKind.Lantern;
		public FuelTank Tank => _tank;
		public float InteractSeconds => 0f;
		public ActionAvailability Availability
		{
			get
			{
				if (!IsFueled || _tank == null)
				{
					return ActionAvailability.Available;
				}
				float fuel = FuelPerWood;
				if (!_tank.CanAdd(fuel))
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("interaction.fuel.full", SourceName,
						Mathf.CeilToInt(_tank.Seconds)));
				}
				if (_session.Inventory.Count(ItemIds.Wood) < 1)
				{
					return ActionAvailability.Unavailable(new LocalizedFeedback("interaction.wood.need"));
				}
				float warmthCost = IgnitionCost;
				return warmthCost > 0f && !CanIgnite(warmthCost)
					? ActionAvailability.Unavailable(new LocalizedFeedback("interaction.ignite.cold", SourceName,
						RequiredWarmth(warmthCost)))
					: ActionAvailability.Available;
			}
		}

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Start() => InitializeSource();

		private void InitializeSource()
		{
			if (_source != null)
			{
				return;
			}
			SourceTuning tuning = _session.Tuning.Sources;
			float radius = _kind switch
			{
				HeatEmitterKind.Campfire => tuning.CampfireRadius,
				HeatEmitterKind.Lantern => tuning.LanternRadius,
				HeatEmitterKind.AncientHearth => tuning.AncientHearthRadius,
				_ => tuning.StarterRadius
			};
			bool permanent = _kind is HeatEmitterKind.Starter or HeatEmitterKind.AncientHearth;
			_source = _session.Heat.AddSource(WorldXZ.Of(transform.position), radius,
				permanent ? HeatSourceFlags.Permanent : HeatSourceFlags.None);
			if (_kind == HeatEmitterKind.Campfire)
			{
				_tank = new FuelTank(tuning.CampfireMaxFuelSeconds, 0f);
			}
			else if (_kind == HeatEmitterKind.Lantern)
			{
				_tank = new FuelTank(tuning.LanternMaxFuelSeconds, 0f);
			}
			if (_light != null && _light.type == LightType.Point)
			{
				float height = _light.transform.position.y - transform.position.y;
				_light.range = Mathf.Sqrt(radius * radius + height * height);
			}
			_flickerSeed = Random.value * 10f;
			Refresh();
		}

		private void OnDestroy()
		{
			if (_source != null)
			{
				_session?.Heat.RemoveSource(_source);
			}
		}

		public void Ignite() => SetHearthLit(true);

		public void SetHearthLit(bool lit)
		{
			_hearthLit = lit;
			Refresh();
		}

		private void Update()
		{
			if (_source == null)
			{
				return;
			}
			_tank?.Tick(Time.deltaTime);
			Refresh();
			if (_light != null && _light.enabled)
			{
				float t = Time.time * 7f + _flickerSeed;
				_light.intensity = _lightIntensity * (0.88f + 0.08f * Mathf.Sin(t) + 0.04f * Mathf.Sin(t * 2.7f));
			}
		}

		private void Refresh()
		{
			_source.Active = _kind switch
			{
				HeatEmitterKind.Starter => true,
				HeatEmitterKind.AncientHearth => _hearthLit,
				_ => _tank != null && _tank.HasFuel
			};
			if (_flame != null && _flame.activeSelf != _source.Active)
			{
				_flame.SetActive(_source.Active);
			}
			if (_light != null)
			{
				_light.enabled = _source.Active;
			}
		}

		public PlayerAction Action => PlayerAction.Hearth;

		public bool TryGetPrompt(out string prompt)
		{
			prompt = null;
			if (!IsFueled || _tank == null)
			{
				return false;
			}
			float fuelPerWood = FuelPerWood;
			string name = SourceName;
			float warmthCost = IgnitionCost;
			if (warmthCost > 0f)
			{
				prompt = _text.Get("interaction.ignite", name, warmthCost);
				return true;
			}
			string state = _tank.HasFuel ? _text.Get("interaction.fuel.time", Mathf.CeilToInt(_tank.Seconds)) : _text.Get("interaction.fuel.unlit");
			prompt = _text.Get("interaction.fuel", name, fuelPerWood, state);
			return true;
		}

		private string SourceName => _text.Building(_kind == HeatEmitterKind.Campfire ? BuildableIds.Campfire : BuildableIds.Lantern);

		private float FuelPerWood => _kind == HeatEmitterKind.Campfire
			? _session.Tuning.Sources.CampfireWoodFuelSeconds
			: _session.Tuning.Sources.LanternWoodFuelSeconds;

		private float IgnitionCost => _hasBeenLit ? 0f : Mathf.Max(0f, _session.Tuning.Sources.IgniteWarmthCost);

		private float RequiredWarmth(float cost) => Mathf.Max(cost, _session.Tuning.Sources.MinIgniteWarmth);

		private bool CanIgnite(float cost) => !_session.Vitals.IsDead && _session.Vitals.Warmth >= RequiredWarmth(cost);

		public CommandResult Interact()
		{
			if (!IsFueled || _tank == null)
			{
				return CommandResult.NoChange();
			}
			float fuel = FuelPerWood;
			ActionAvailability availability = Availability;
			if (!availability.CanExecute)
			{
				return CommandResult.Denied(availability.Reason);
			}
			float warmthCost = IgnitionCost;
			if (warmthCost > 0f && (!CanIgnite(warmthCost) || !_session.Vitals.TrySpendWarmth(warmthCost)))
			{
				return CommandResult.Denied(new LocalizedFeedback("interaction.ignite.cold", SourceName,
					RequiredWarmth(warmthCost)));
			}
			if (!_tank.HasFuel)
			{
				_lastIgnitionAt = Time.time;
			}
			_tank.TryAdd(fuel);
			_hasBeenLit = true;
			_session.Inventory.TryRemove(ItemIds.Wood, 1);
			Refresh();
			return CommandResult.Succeeded(default, new ItemDelta(ItemIds.Wood, -1));
		}
	}
}
