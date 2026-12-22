using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using LastEmber.Core;
using RD.Save;
using UnityEngine;
using RD.DependencyInjection;
using Object = UnityEngine.Object;

namespace LastEmber.Gameplay
{
	public sealed class ValleySaves
	{
		private const int SchemaVersion = 1;
		private const int GenerationVersion = 1;
		private const string Region = RegionIds.ValleyP0;
		private const string Slot = "valley";
		private const int MaxObjects = 4096;

		private readonly GameSession _session;
		private readonly PlayerController _player;
		private readonly BuildController _build;
		private readonly FileSaveStorage _storage;
		private readonly UnityJsonSaveSerializer _serializer = new(prettyPrint: true);
		private readonly SaveStore _store;
		private readonly string _directory;

		[Inject]
		public ValleySaves(GameSession session, PlayerController player) : this(session, player, SaveDirectory) { }

		public ValleySaves(GameSession session, PlayerController player, string directory)
		{
			_session = session;
			_player = player;
			_build = player.GetComponent<BuildController>();
			_directory = directory;
			_storage = new FileSaveStorage(directory);
			_store = new SaveStore(_storage, _serializer);
		}

		private static string SaveDirectory => Path.Combine(Application.persistentDataPath, "Saves", "P0");
		public static bool HasSave => File.Exists(Path.Combine(SaveDirectory, Slot + ".json"))
			|| File.Exists(Path.Combine(SaveDirectory, Slot + ".json.bak"));
		public static bool ContinueRequested { get; set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetContinueRequested()
		{
			ContinueRequested = false;
		}

		public async Awaitable SaveAsync(CancellationToken cancellation)
		{
			ValleySnapshot snapshot = Capture();
			Validate(snapshot);
			// A damaged or incompatible primary is never overwritten: if the backup is valid the primary is set aside and the
			// backup restored, so this write rotates a valid copy into .bak; with no valid copy the check below refuses.
			string rejected = SaveSlotRecovery.RecoverPrimary(_directory, Slot, IsValidPayload);
			if (rejected != null)
			{
				Debug.LogWarning($"Damaged save kept aside as {Path.GetFileName(rejected)}; the backup became the primary copy.");
			}
			try
			{
				string primary = await _storage.ReadAsync(Slot, cancellation);
				await Awaitable.MainThreadAsync();
				Validate(_serializer.Deserialize<ValleySnapshot>(primary));
			}
			catch (FileNotFoundException)
			{
				await Awaitable.MainThreadAsync();
				if (await _store.ExistsAsync(Slot, cancellation))
				{
					await _store.LoadAsync<ValleySnapshot>(Slot, Validate, cancellation);
				}
			}
			await _store.SaveAsync(Slot, snapshot, cancellation);
		}

		public async Awaitable LoadAsync(CancellationToken cancellation)
		{
			ValleySnapshot snapshot = await _store.LoadAsync<ValleySnapshot>(Slot, Validate, cancellation);
			cancellation.ThrowIfCancellationRequested();
			Apply(snapshot);
		}

		private ValleySnapshot Capture()
		{
			PlayerVitals vitals = _session.Vitals;
			WorldClock clock = _session.Clock;
			GameProgress progress = _session.Progress;
			var player = new PlayerSnapshot
			{
				Health = vitals.Health,
				Warmth = vitals.Warmth,
				IsWarm = vitals.IsWarm,
				SecondsSinceDamage = vitals.SecondsSinceDamage,
				Slots = Enumerable.Range(0, _session.Inventory.SlotCount).Select(_session.Inventory.GetSlot).ToArray()
			};
			_player.CaptureMotion(player);
			return new ValleySnapshot
			{
				SchemaVersion = SchemaVersion,
				RegionId = Region,
				WorldSeed = _session.Tuning.WorldSeed,
				GenerationVersion = GenerationVersion,
				TuningVersion = _session.Tuning.TuningVersion,
				Profile = _session.Profile,
				Player = player,
				Clock = new ClockSnapshot
				{
					Elapsed = clock.Elapsed,
					Weather = clock.Weather,
					Remaining = clock.WeatherRemaining,
					StormsUnlocked = clock.StormsUnlocked,
					NextStormAt = clock.NextStormAt
				},
				Progress = new GameProgress
				{
					Checkpoint = progress.Checkpoint,
					FirstResin = progress.FirstResin,
					SeedAcquired = progress.SeedAcquired,
					SeedConsumed = progress.SeedConsumed,
					GateOpened = progress.GateOpened,
					HearthActivated = progress.HearthActivated,
					SourcesBuilt = progress.SourcesBuilt,
					SeenStoryIds = (string[])progress.SeenStoryIds.Clone()
				},
				GateProgress = _session.Gates.Single().Progress,
				HeatTickRemainder = _session.HeatTickRemainder,
				Thaw = _session.Heat.Thaw.ToArray(),
				Resources = SceneObjects<ResourceNode>().OrderBy(node => node.PlacementId, StringComparer.Ordinal)
					.Select(node => new ResourceSnapshot { PlacementId = node.PlacementId, RespawnRemaining = node.RespawnRemaining }).ToArray(),
				Buildings = Buildings().Select(source => new BuildingSnapshot
				{
					InstanceId = source.InstanceId,
					DefinitionId = source.DefinitionId,
					Position = source.transform.position,
					Yaw = source.transform.eulerAngles.y,
					Fuel = source.Tank?.Seconds ?? 0,
					HasBeenLit = source.HasBeenLit
				}).ToArray(),
				Loot = SceneObjects<LootBag>().Where(bag => bag.Stacks.Count > 0).Select(bag => new LootSnapshot
				{
					InstanceId = bag.InstanceId,
					Position = bag.transform.position,
					Stacks = bag.Stacks.ToArray()
				}).ToArray()
			};
		}

		private void Apply(ValleySnapshot snapshot)
		{
			var oldBuildings = Buildings();
			var oldBags = SceneObjects<LootBag>().Where(bag => bag.gameObject.activeSelf).ToArray();
			var resources = SceneObjects<ResourceNode>().ToDictionary(node => node.PlacementId);
			var gate = SceneObjects<FrozenGate>().Single();
			var hearth = SceneObjects<AncientHearth>().Single();
			var seed = SceneObjects<SeedPickup>().Single();
			var definitions = _build.Buildables.ToDictionary(definition => definition.Id);
			var newBuildings = new List<HeatEmitter>();
			var newBags = new List<LootBag>();

			// Stage prefab creation before touching the existing world or applying any snapshot state.
			try
			{
				foreach (BuildingSnapshot data in snapshot.Buildings)
				{
					HeatEmitter source = _build.SpawnBuilding(definitions[data.DefinitionId], data.Position,
						Quaternion.Euler(0f, data.Yaw, 0f), data.InstanceId);
					newBuildings.Add(source);
					source.RestoreFuel(data.Fuel, data.HasBeenLit);
				}
				foreach (LootSnapshot data in snapshot.Loot)
				{
					LootBag bag = _player.SpawnLoot(data.Position, data.Stacks);
					newBags.Add(bag);
					bag.InstanceId = data.InstanceId;
				}
			}
			catch
			{
				foreach (HeatEmitter source in newBuildings)
				{
					source.RemoveFromWorld();
				}
				foreach (LootBag bag in newBags)
				{
					Retire(bag);
				}
				throw;
			}

			foreach (HeatEmitter source in oldBuildings)
			{
				source.RemoveFromWorld();
			}
			foreach (LootBag bag in oldBags)
			{
				Retire(bag);
			}
			foreach (FrostMote mote in SceneObjects<FrostMote>())
			{
				Retire(mote);
			}
			foreach (ResourceSnapshot data in snapshot.Resources)
			{
				resources[data.PlacementId].Restore(data.RespawnRemaining);
			}

			GameProgress progress = _session.Progress;
			progress.Checkpoint = snapshot.Progress.Checkpoint;
			progress.FirstResin = snapshot.Progress.FirstResin;
			progress.SeedAcquired = snapshot.Progress.SeedAcquired;
			progress.SeedConsumed = snapshot.Progress.SeedConsumed;
			progress.GateOpened = snapshot.Progress.GateOpened;
			progress.HearthActivated = snapshot.Progress.HearthActivated;
			progress.SourcesBuilt = snapshot.Progress.SourcesBuilt;
			progress.SeenStoryIds = snapshot.Progress.SeenStoryIds ?? Array.Empty<string>();
			gate.Restore(progress.GateOpened, snapshot.GateProgress);
			hearth.Restore(progress.HearthActivated);
			seed.gameObject.SetActive(!progress.SeedAcquired);

			ClockSnapshot clock = snapshot.Clock;
			_session.Clock.Restore(clock.Elapsed, clock.Weather, clock.Remaining, clock.StormsUnlocked, clock.NextStormAt);
			_session.Profile = snapshot.Profile;
			PlayerSnapshot player = snapshot.Player;
			_session.Vitals.Restore(player.Health, player.Warmth, player.IsWarm, player.SecondsSinceDamage);
			_player.RestoreMotion(player);
			_session.RestoreHeat(snapshot.Thaw, snapshot.HeatTickRemainder);
			_session.Inventory.RestoreSlots(player.Slots);
			Physics.SyncTransforms();
		}

		private bool IsValidPayload(string payload)
		{
			try
			{
				Validate(_serializer.Deserialize<ValleySnapshot>(payload));
				return true;
			}
			catch (InvalidSaveDataException)
			{
				return false;
			}
		}

		private void Validate(ValleySnapshot snapshot)
		{
			Require(snapshot != null && snapshot.SchemaVersion == SchemaVersion, "Unsupported save version.");
			Require(snapshot.RegionId == Region && snapshot.WorldSeed == _session.Tuning.WorldSeed
				&& snapshot.GenerationVersion == GenerationVersion && snapshot.TuningVersion == _session.Tuning.TuningVersion,
				"This save belongs to a different valley or tuning version.");
			Require(Enum.IsDefined(snapshot.Profile), "Unknown cold profile.");
			PlayerSnapshot player = snapshot.Player;
			GameProgress progress = snapshot.Progress;
			ClockSnapshot clock = snapshot.Clock;
			PlayerTuning tuning = _session.Tuning.Player;
			Require(player != null && InWorld(player.Position) && float.IsFinite(player.Yaw)
				&& player.Health > 0f && InRange(player.Health, tuning.MaxHp) && InRange(player.Warmth, tuning.MaxWarmth)
				&& InRange(player.SecondsSinceDamage) && InRange(player.AttackCooldown, tuning.AttackCooldownSeconds)
				&& InRange(player.DodgeCooldown, tuning.DodgeCooldownSeconds)
				&& InRange(player.PulseRemaining, tuning.ImpulseDurationSeconds) && InRange(player.PulseCooldown, tuning.ImpulseCooldownSeconds)
				&& (player.PulseRemaining == 0f || InWorld(new Vector3(player.PulseCenter.x, 0f, player.PulseCenter.y))),
				"Invalid player state.");
			Require(_session.Inventory.CanRestoreSlots(player.Slots), "Invalid inventory.");

			Require(progress != null && InWorld(progress.Checkpoint) && progress.SourcesBuilt >= 0
				&& progress.SeedConsumed == progress.HearthActivated && (!progress.SeedConsumed || progress.SeedAcquired),
				"Invalid valley progress.");
			Require(progress.SeenStoryIds == null || (progress.SeenStoryIds.Length <= 256
				&& progress.SeenStoryIds.All(id => !string.IsNullOrWhiteSpace(id) && id.Length <= 96)), "Invalid story flags.");
			Require(clock != null && InRange(clock.Elapsed) && Enum.IsDefined(clock.Weather)
				&& InRange(clock.NextStormAt) && clock.StormsUnlocked == progress.FirstResin
				&& (clock.StormsUnlocked || clock.Weather == WeatherState.Clear)
				&& InRange(clock.Remaining, clock.Weather switch
				{
					WeatherState.Warning => _session.Tuning.Weather.StormWarningSeconds,
					WeatherState.Storm => _session.Tuning.Weather.StormSeconds,
					_ => 0f
				}), "Invalid world clock.");
			float gateTime = _session.Gates.Single().RequiredSeconds;
			Require(InRange(snapshot.GateProgress, gateTime)
				&& progress.GateOpened == (snapshot.GateProgress == gateTime), "Invalid gate state.");
			Require(snapshot.Thaw != null && snapshot.Thaw.Length == _session.Heat.Thaw.Count
				&& snapshot.Thaw.All(value => InRange(value, 1f))
				&& InRange(snapshot.HeatTickRemainder) && snapshot.HeatTickRemainder < _session.Tuning.Heat.TickSeconds,
				"Invalid heat field.");

			var nodes = SceneObjects<ResourceNode>().ToDictionary(node => node.PlacementId);
			Require(snapshot.Resources != null && snapshot.Resources.Length == nodes.Count, "Missing resource nodes.");
			var resourceIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (ResourceSnapshot data in snapshot.Resources)
			{
				Require(resourceIds.Add(data.PlacementId), "Invalid or duplicate resource node.");
				SaveContentCompatibility.RequireKnownResourcePlacement(data.PlacementId, nodes);
				Require(InRange(data.RespawnRemaining, nodes[data.PlacementId].RespawnSeconds),
					$"Invalid respawn timer for resource placement ID '{data.PlacementId}'.");
			}

			Require(snapshot.Buildings != null && snapshot.Buildings.Length <= MaxObjects
				&& snapshot.Buildings.Length == progress.SourcesBuilt, "Invalid building count.");
			Require(snapshot.Loot != null && snapshot.Loot.Length <= MaxObjects
				&& (snapshot.Loot.Length == 0 || _player.CanSpawnLoot), "Invalid loot count.");
			var definitions = _build.Buildables.ToDictionary(definition => definition.Id);
			var instanceIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (BuildingSnapshot data in snapshot.Buildings)
			{
				Require(Guid.TryParseExact(data.InstanceId, "N", out _) && instanceIds.Add(data.InstanceId)
					&& InWorld(data.Position) && float.IsFinite(data.Yaw) && data.DefinitionId != null
					&& definitions.ContainsKey(data.DefinitionId), "Invalid building ID, definition or position.");
				HeatEmitter prefab = definitions[data.DefinitionId].Prefab.GetComponent<HeatEmitter>();
				float capacity = prefab.Kind == HeatEmitterKind.Campfire
					? _session.Tuning.Sources.CampfireMaxFuelSeconds : _session.Tuning.Sources.LanternMaxFuelSeconds;
				Require(prefab.IsFueled && InRange(data.Fuel, capacity) && (data.Fuel == 0f || data.HasBeenLit),
					"Invalid saved fuel.");
			}
			foreach (LootSnapshot data in snapshot.Loot)
			{
				Require(Guid.TryParseExact(data.InstanceId, "N", out _) && instanceIds.Add(data.InstanceId)
					&& InWorld(data.Position) && data.Stacks != null && data.Stacks.Length > 0
					&& data.Stacks.Length <= _session.Inventory.SlotCount && data.Stacks.All(ValidStack), "Invalid loot bag.");
			}
		}

		private T[] SceneObjects<T>() where T : MonoBehaviour =>
			Object.FindObjectsByType<T>(FindObjectsInactive.Include)
				.Where(component => component.gameObject.scene == _player.gameObject.scene).ToArray();

		private HeatEmitter[] Buildings() =>
			SceneObjects<HeatEmitter>().Where(source => source.DefinitionId != null && source.gameObject.activeSelf).ToArray();

		private bool InWorld(Vector3 position) => float.IsFinite(position.x) && float.IsFinite(position.z)
			&& float.IsFinite(position.y) && Mathf.Abs(position.y) < 10f
			&& _session.Tuning.World.ContainsWorldXZ(position);

		private static bool InRange(float value, float max = float.MaxValue) =>
			float.IsFinite(value) && value >= 0f && value <= max;

		private static bool ValidStack(ItemStack stack) => ItemIds.IsOrdinary(stack.Id) && stack.Count > 0;
		private static void Retire(MonoBehaviour component)
		{
			component.gameObject.SetActive(false);
			Object.Destroy(component.gameObject);
		}

		private static void Require(bool condition, string message)
		{
			if (!condition)
			{
				throw new InvalidSaveDataException(message);
			}
		}
	}
}
