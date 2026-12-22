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
	/// <summary>
	/// The Forgotten Roads slot (GDD §13, R05): <c>Saves/Roads/roads.json</c> with a <c>.bak</c>, separate from the winter
	/// valley slot. Stores facts — clock, hearth, quest stages, one-time flags, items, position, logical form — never
	/// localized text or toast queues. Load restores the world first, then lets <see cref="FormDirector"/> settle the form
	/// against the clock and the shelter without a transformation effect or a fresh grace period.
	/// </summary>
	public sealed class RoadsSaves
	{
		private const int SchemaVersion = 2;
		private const int MaxLootBags = 4096;
		private const string Region = RegionIds.RoadsP0;
		private const string Slot = "roads";

		private readonly GameSession _session;
		private readonly PlayerController _player;
		private readonly FileSaveStorage _storage;
		private readonly UnityJsonSaveSerializer _serializer = new(prettyPrint: true);
		private readonly SaveStore _store;
		private readonly string _directory;

		[Inject]
		public RoadsSaves(GameSession session, PlayerController player) : this(session, player, SaveDirectory) { }

		public RoadsSaves(GameSession session, PlayerController player, string directory)
		{
			_session = session;
			_player = player;
			_directory = directory;
			_storage = new FileSaveStorage(directory);
			_store = new SaveStore(_storage, _serializer);
		}

		public static string SaveDirectory => Path.Combine(Application.persistentDataPath, "Saves", "Roads");
		public static bool HasSave => File.Exists(Path.Combine(SaveDirectory, Slot + ".json"))
			|| File.Exists(Path.Combine(SaveDirectory, Slot + ".json.bak"));
		/// <summary>Set by the main menu's Continue entry; the Roads HUD loads the slot once on scene start.</summary>
		public static bool ContinueRequested { get; set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetContinueRequested()
		{
			ContinueRequested = false;
		}

		public async Awaitable SaveAsync(CancellationToken cancellation)
		{
			RoadsSnapshot snapshot = Capture();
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
				Validate(_serializer.Deserialize<RoadsSnapshot>(primary));
			}
			catch (FileNotFoundException)
			{
				await Awaitable.MainThreadAsync();
				if (await _store.ExistsAsync(Slot, cancellation))
				{
					await _store.LoadAsync<RoadsSnapshot>(Slot, Validate, cancellation);
				}
			}
			await _store.SaveAsync(Slot, snapshot, cancellation);
		}

		public async Awaitable LoadAsync(CancellationToken cancellation)
		{
			RoadsSnapshot snapshot = await _store.LoadAsync<RoadsSnapshot>(Slot, Validate, cancellation);
			cancellation.ThrowIfCancellationRequested();
			Apply(snapshot);
		}

		private RoadsSnapshot Capture()
		{
			PlayerVitals vitals = _session.Vitals;
			var player = new PlayerSnapshot
			{
				Health = vitals.Health,
				Warmth = vitals.Warmth,
				IsWarm = vitals.IsWarm,
				SecondsSinceDamage = vitals.SecondsSinceDamage,
				Slots = Enumerable.Range(0, _session.Inventory.SlotCount).Select(_session.Inventory.GetSlot).ToArray()
			};
			_player.CaptureMotion(player);
			return new RoadsSnapshot
			{
				SchemaVersion = SchemaVersion,
				RegionId = Region,
				WorldSeed = _session.Tuning.WorldSeed,
				TuningVersion = _session.Tuning.TuningVersion,
				Player = player,
				ClockElapsed = _session.Clock.Elapsed,
				Form = _session.Form.Current,
				HearthEverLit = _session.Sanctuary.EverLit,
				HearthFuel = _session.Sanctuary.Hearth.Seconds,
				Quests = _session.Quests.Capture(),
				Flags = (string[])_session.Progress.SeenStoryIds.Clone(),
				Resources = SceneObjects<ResourceNode>().OrderBy(node => node.PlacementId, StringComparer.Ordinal)
					.Select(node => new ResourceSnapshot { PlacementId = node.PlacementId, RespawnRemaining = node.RespawnRemaining })
					.ToArray(),
				Loot = SceneObjects<LootBag>().Where(bag => bag.Stacks.Count > 0).Select(bag => new LootSnapshot
				{
					InstanceId = bag.InstanceId,
					Position = bag.transform.position,
					Stacks = bag.Stacks.ToArray()
				}).ToArray()
			};
		}

		private void Apply(RoadsSnapshot snapshot)
		{
			LootBag[] oldBags = SceneObjects<LootBag>().Where(bag => bag.gameObject.activeSelf).ToArray();
			var newBags = new List<LootBag>();
			try
			{
				foreach (LootSnapshot data in snapshot.Loot ?? Array.Empty<LootSnapshot>())
				{
					LootBag bag = _player.SpawnLoot(data.Position, data.Stacks);
					newBags.Add(bag);
					bag.InstanceId = data.InstanceId;
				}
			}
			catch
			{
				foreach (LootBag bag in newBags)
				{
					Retire(bag);
				}
				throw;
			}

			// World first (clock, hearth, quests, items), then the body, then the form (GDD §3.5).
			_session.Clock.Restore(snapshot.ClockElapsed, WeatherState.Clear, 0f, false, 0f);
			_session.Sanctuary.Restore(snapshot.HearthEverLit, snapshot.HearthFuel);
			_session.Quests.Restore(snapshot.Quests);
			_session.Progress.SeenStoryIds = snapshot.Flags ?? Array.Empty<string>();
			Dictionary<string, ResourceNode> nodes = SceneObjects<ResourceNode>().ToDictionary(node => node.PlacementId);
			foreach (ResourceSnapshot data in snapshot.Resources)
			{
				nodes[data.PlacementId].Restore(data.RespawnRemaining);
			}
			PlayerSnapshot player = snapshot.Player;
			_session.Inventory.RestoreSlots(player.Slots);
			_session.Vitals.Restore(player.Health, player.Warmth, player.IsWarm, player.SecondsSinceDamage);
			_player.RestoreMotion(player);
			foreach (SanctuaryZone zone in SceneObjects<SanctuaryZone>())
			{
				zone.Refresh();
			}
			_session.Form.Restore(snapshot.Form);
			_session.Forms?.RequestResolve();
			foreach (QuestPresenter presenter in SceneObjects<QuestPresenter>())
			{
				presenter.Resync();
			}
			foreach (LootBag bag in oldBags)
			{
				Retire(bag);
			}
		}

		private bool IsValidPayload(string payload)
		{
			try
			{
				Validate(_serializer.Deserialize<RoadsSnapshot>(payload));
				return true;
			}
			catch (InvalidSaveDataException)
			{
				return false;
			}
		}

		private void Validate(RoadsSnapshot snapshot)
		{
			Migrate(snapshot);
			Require(snapshot.SchemaVersion == SchemaVersion && snapshot.RegionId == Region,
				"Unsupported Roads save version or region.");
			Require(snapshot.WorldSeed == _session.Tuning.WorldSeed, "Save belongs to another world seed.");
			PlayerSnapshot player = snapshot.Player;
			PlayerTuning tuning = _session.Tuning.Player;
			Require(player != null && InWorld(player.Position) && float.IsFinite(player.Yaw)
				&& player.Health > 0f && InRange(player.Health, tuning.MaxHp) && InRange(player.Warmth, tuning.MaxWarmth)
				&& InRange(player.SecondsSinceDamage) && InRange(player.PulseCooldown, tuning.ImpulseCooldownSeconds)
				&& InRange(player.PulseRemaining, tuning.ImpulseDurationSeconds)
				&& InRange(player.AttackCooldown, tuning.AttackCooldownSeconds)
				&& InRange(player.DodgeCooldown, tuning.DodgeCooldownSeconds), "Invalid player state.");
			Require(_session.Inventory.CanRestoreSlots(player.Slots), "Invalid inventory.");
			Require(InRange(snapshot.ClockElapsed) && Enum.IsDefined(snapshot.Form)
				&& InRange(snapshot.HearthFuel, _session.Tuning.Sanctuary.MaxFuelSeconds)
				&& (snapshot.HearthFuel == 0f || snapshot.HearthEverLit), "Invalid clock, form or hearth.");
			Require(snapshot.Quests != null && snapshot.Quests.Length <= 64
				&& snapshot.Quests.All(q => !string.IsNullOrWhiteSpace(q.Id) && q.Stage >= 0 && q.Stage < 32)
				&& snapshot.Quests.Select(q => q.Id).Distinct(StringComparer.Ordinal).Count() == snapshot.Quests.Length,
				"Invalid quest state.");
			Require(snapshot.Flags == null || (snapshot.Flags.Length <= 256
				&& snapshot.Flags.All(id => !string.IsNullOrWhiteSpace(id) && id.Length <= 96)), "Invalid one-time flags.");
			Dictionary<string, ResourceNode> nodes = SceneObjects<ResourceNode>().ToDictionary(node => node.PlacementId);
			// Older saves may list fewer nodes than the scene (sources added later start full); repeated IDs fail.
			Require(snapshot.Resources != null && snapshot.Resources.Length <= nodes.Count
				&& snapshot.Resources.Select(data => data.PlacementId).Distinct(StringComparer.Ordinal).Count() == snapshot.Resources.Length,
				"Invalid resource nodes.");
			foreach (ResourceSnapshot data in snapshot.Resources)
			{
				SaveContentCompatibility.RequireKnownResourcePlacement(data.PlacementId, nodes);
				Require(InRange(data.RespawnRemaining, nodes[data.PlacementId].RespawnSeconds),
					$"Invalid respawn timer for resource placement ID '{data.PlacementId}'.");
			}

			LootSnapshot[] loot = snapshot.Loot ?? Array.Empty<LootSnapshot>();
			Require(loot.Length <= MaxLootBags && (loot.Length == 0 || _player.CanSpawnLoot), "Invalid loot count.");
			var instanceIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (LootSnapshot data in loot)
			{
				Require(Guid.TryParseExact(data.InstanceId, "N", out _) && instanceIds.Add(data.InstanceId)
					&& InWorld(data.Position) && data.Stacks != null && data.Stacks.Length > 0
					&& data.Stacks.Length <= _session.Inventory.SlotCount && data.Stacks.All(ValidStack), "Invalid loot bag.");
			}
		}

		private static void Migrate(RoadsSnapshot snapshot)
		{
			Require(snapshot != null, "Invalid Roads save.");
			switch (snapshot.SchemaVersion)
			{
				case 1:
					snapshot.Loot ??= Array.Empty<LootSnapshot>();
					snapshot.SchemaVersion = SchemaVersion;
					return;
				case SchemaVersion:
					return;
				default:
					Require(false, "Unsupported Roads save version.");
					return;
			}
		}

		private T[] SceneObjects<T>() where T : MonoBehaviour =>
			Object.FindObjectsByType<T>(FindObjectsInactive.Include)
				.Where(component => component.gameObject.scene == _player.gameObject.scene).ToArray();

		private bool InWorld(Vector3 position) => float.IsFinite(position.x) && float.IsFinite(position.y)
			&& float.IsFinite(position.z) && Mathf.Abs(position.y) < 10f
			&& _session.Tuning.World.ContainsWorldXZ(position);

		private static bool InRange(float value, float max = float.MaxValue) =>
			float.IsFinite(value) && value >= 0f && value <= max;

		private static bool ValidStack(ItemStack stack) => ItemIds.IsOrdinary(stack.Id) && stack.Count > 0;

		private static void Retire(LootBag bag)
		{
			bag.gameObject.SetActive(false);
			Object.Destroy(bag.gameObject);
		}

		private static void Require(bool condition, string message)
		{
			if (!condition)
			{
				throw new InvalidSaveDataException(message);
			}
		}
	}

	[Serializable]
	internal sealed class RoadsSnapshot
	{
		public int SchemaVersion;
		public string RegionId;
		public int WorldSeed;
		public string TuningVersion;
		public PlayerSnapshot Player;
		public float ClockElapsed;
		public PlayerForm Form;
		public bool HearthEverLit;
		public float HearthFuel;
		public QuestEntry[] Quests;
		public string[] Flags;
		public ResourceSnapshot[] Resources;
		public LootSnapshot[] Loot;
	}
}
