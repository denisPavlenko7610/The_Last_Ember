using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class PlayerDodgePlayModeTests : InputTestFixture
	{
		private GameObject _playerRoot;
		private GameObject _wall;
		private GameObject _preview;
		private GameObject _lootBagPrefabObject;
		private GameObject _savedLootBagObject;
		private string _saveDirectory;
		private TestPrefabInstantiator _prefabInstantiator;
		private EmberTuning _tuning;
		private ItemCatalog _itemCatalog;
		private InputActionAsset _sourceAsset;
		private GameSession _session;
		private PauseService _pause;
		private PlayerController _player;

		[UnityTearDown]
		public IEnumerator Cleanup()
		{
			if (_wall != null)
			{
				Object.Destroy(_wall);
			}
			if (_preview != null)
			{
				Object.Destroy(_preview);
			}
			if (_lootBagPrefabObject != null)
			{
				Object.Destroy(_lootBagPrefabObject);
			}
			if (_savedLootBagObject != null)
			{
				Object.Destroy(_savedLootBagObject);
			}
			if (_prefabInstantiator != null)
			{
				foreach (GameObject instance in _prefabInstantiator.Instances)
				{
					if (instance != null)
					{
						Object.Destroy(instance);
					}
				}
			}
			if (_playerRoot != null)
			{
				Object.Destroy(_playerRoot);
			}
			_pause?.Dispose();
			yield return null;

			if (_sourceAsset != null)
			{
				Object.Destroy(_sourceAsset);
			}
			if (!string.IsNullOrEmpty(_saveDirectory) && Directory.Exists(_saveDirectory))
			{
				Directory.Delete(_saveDirectory, true);
			}
			DestroyTuning();
		}

		[UnityTest]
		public IEnumerator DodgeMovesInBothFormsAndKeepsItsCooldownWhenFormChanges()
		{
			CreatePlayer();
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			yield return null;
			_player.Input.Dodge.ApplyBindingOverride(0, "<Keyboard>/leftShift");

			Press(keyboard.leftShiftKey);
			yield return new WaitUntil(() => _player.DodgeCooldownRemaining > 0f);
			yield return new WaitForSeconds(0.35f);
			Assert.That(_playerRoot.transform.position.z, Is.EqualTo(2f).Within(0.12f));

			_session.Form.Transform(PlayerForm.Spirit);
			float cooldown = _player.DodgeCooldownRemaining;
			Release(keyboard.leftShiftKey);
			yield return null;
			Press(keyboard.leftShiftKey);
			yield return null;
			Assert.That(_player.DodgeCooldownRemaining, Is.GreaterThan(0f));
			Assert.That(_player.DodgeCooldownRemaining, Is.LessThan(cooldown));

			yield return new WaitUntil(() => _player.DodgeCooldownRemaining <= 0f);
			float beforeSpiritDodge = _playerRoot.transform.position.z;
			Release(keyboard.leftShiftKey);
			yield return null;
			Press(keyboard.leftShiftKey);
			yield return new WaitUntil(() => _player.DodgeCooldownRemaining > 0f);
			yield return new WaitForSeconds(0.35f);
			Assert.That(_playerRoot.transform.position.z - beforeSpiritDodge, Is.EqualTo(2f).Within(0.12f));
		}

		[UnityTest]
		public IEnumerator DodgeStopsAtAStaticWall()
		{
			CreatePlayer();
			_wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
			_wall.transform.SetPositionAndRotation(new Vector3(0f, 0.9f, 1f), Quaternion.identity);
			_wall.transform.localScale = new Vector3(4f, 2f, 0.2f);
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			yield return null;
			_player.Input.Dodge.ApplyBindingOverride(0, "<Keyboard>/leftShift");

			Press(keyboard.leftShiftKey);
			yield return new WaitUntil(() => _player.DodgeCooldownRemaining > 0f);
			yield return new WaitForSeconds(0.35f);

			Assert.That(_playerRoot.transform.position.z, Is.GreaterThan(0.2f));
			Assert.That(_playerRoot.transform.position.z, Is.LessThan(0.75f));
		}

		[UnityTest]
		public IEnumerator InventoryContextDisablesGameplayAndCancelsBuildPreview()
		{
			CreatePlayer();
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			Mouse mouse = InputSystem.AddDevice<Mouse>();
			yield return null;

			BuildController build = _playerRoot.AddComponent<BuildController>();
			typeof(PlayerController).GetField("_build", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_player, build);
			_preview = new GameObject("BuildGhost");
			typeof(BuildController).GetField("_ghost", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(build, _preview);
			Assert.IsTrue(build.IsActive);

			Press(keyboard.tabKey);
			yield return null;

			Assert.IsTrue(_player.InventoryOpen);
			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);
			Assert.AreEqual(1f, Time.timeScale, "Inventory must not pause world time.");
			Assert.IsFalse(build.IsActive);

			Press(mouse.leftButton);
			yield return null;
			Assert.IsFalse(_player.Input.Consume(_player.Input.Attack));
			Release(mouse.leftButton);
			Release(keyboard.tabKey);
			yield return null;

			Press(keyboard.tabKey);
			yield return null;

			Assert.IsFalse(_player.InventoryOpen);
			Assert.IsTrue(_player.Input.GameplayMap.enabled);
			Assert.IsFalse(_player.Input.Consume(_player.Input.Attack));
		}

		[UnityTest]
		public IEnumerator PausedContextDisablesGameplayButKeepsPauseInputAvailable()
		{
			CreatePlayer();
			Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
			Mouse mouse = InputSystem.AddDevice<Mouse>();
			yield return null;

			Press(keyboard.escapeKey);
			yield return null;

			Assert.IsTrue(_pause.IsPaused);
			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);
			Assert.AreEqual(0f, Time.timeScale, "Only explicit PauseService pause freezes world time.");

			Press(mouse.leftButton);
			yield return null;
			Assert.IsFalse(_player.Input.Consume(_player.Input.Attack));
			Release(mouse.leftButton);
			Release(keyboard.escapeKey);
			yield return null;

			Press(keyboard.escapeKey);
			yield return null;

			Assert.IsFalse(_pause.IsPaused);
			Assert.IsTrue(_player.Input.GameplayMap.enabled);
			Assert.AreEqual(1f, Time.timeScale);
			Assert.IsFalse(_player.Input.Consume(_player.Input.Attack));
		}

		[UnityTest]
		public IEnumerator PauseServiceChangesInputMapsImmediately()
		{
			CreatePlayer();
			yield return null;

			_pause.SetPaused(true);

			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);

			_pause.SetPaused(false);

			Assert.IsTrue(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);
		}

		[UnityTest]
		public IEnumerator SaveOperationBlocksAllInputAndRestoresThePausedContext()
		{
			CreatePlayer();
			yield return null;
			_pause.SetPaused(true);
			yield return null;

			_pause.SaveOperationInProgress = true;

			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsFalse(_player.Input.UIMap.enabled);

			_pause.SaveOperationInProgress = false;

			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);
		}

		[UnityTest]
		public IEnumerator SaveOperationStartedBeforePlayerInputInitializationBlocksInput()
		{
			CreatePlayer();
			_pause.SaveOperationInProgress = true;
			yield return null;

			Assert.IsFalse(_player.Input.GameplayMap.enabled);
			Assert.IsFalse(_player.Input.UIMap.enabled);

			_pause.SaveOperationInProgress = false;

			Assert.IsTrue(_player.Input.GameplayMap.enabled);
			Assert.IsTrue(_player.Input.UIMap.enabled);
		}

		[UnityTest]
		public IEnumerator DeathWithoutLootBagPrefabPreservesInventoryAndReportsNoLoss()
		{
			CreatePlayer();
			_tuning.DeathDropFraction = 0.25f;
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 4));
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Stone, 3));
			var returned = new List<IReadOnlyList<ItemStack>>();
			int deaths = 0;
			_session.ReturnedFromDeath += returned.Add;
			_session.Vitals.Died += () => deaths++;
			yield return null;

			Vector3 checkpoint = _session.Progress.Checkpoint;
			_session.Vitals.ApplyDamage(_session.Vitals.Health);
			yield return null;

			Assert.AreEqual(1, deaths);
			Assert.AreEqual(1, returned.Count);
			Assert.AreEqual(checkpoint, _playerRoot.transform.position);
			Assert.IsFalse(_session.Vitals.IsDead);
			Assert.AreEqual(4, _session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(3, _session.Inventory.Count(ItemIds.Stone));
			Assert.IsEmpty(returned[0]);
		}

		[UnityTest]
		public IEnumerator FailedLootBagCreationPreservesInventoryAndReportsNoLoss()
		{
			CreatePlayer();
			_tuning.DeathDropFraction = 0.25f;
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 4));
			_lootBagPrefabObject = new GameObject("LootBagPrefab");
			LootBag lootBagPrefab = _lootBagPrefabObject.AddComponent<LootBag>();
			new GameObject("Visual").transform.SetParent(_lootBagPrefabObject.transform, false);
			typeof(PlayerController).GetField("_lootBagPrefab", BindingFlags.Instance | BindingFlags.NonPublic)
				.SetValue(_player, lootBagPrefab);
			IReadOnlyList<ItemStack> returned = null;
			_session.ReturnedFromDeath += stacks => returned = stacks;
			yield return null;

			_session.Vitals.ApplyDamage(_session.Vitals.Health);
			yield return null;

			Assert.IsNotNull(returned);
			Assert.IsEmpty(returned);
			Assert.AreEqual(4, _session.Inventory.Count(ItemIds.Wood));
			Assert.IsFalse(_session.Vitals.IsDead);
		}

		[UnityTest]
		public IEnumerator ZeroDropFractionRespawnPreservesAllResources()
		{
			CreatePlayer();
			_tuning.DeathDropFraction = 0f;
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 4));
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Stone, 3));
			IReadOnlyList<ItemStack> returned = null;
			_session.ReturnedFromDeath += stacks => returned = stacks;
			yield return null;

			_session.Vitals.ApplyDamage(_session.Vitals.Health);
			yield return null;

			Assert.IsNotNull(returned);
			Assert.IsEmpty(returned);
			Assert.AreEqual(4, _session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(3, _session.Inventory.Count(ItemIds.Stone));
			Assert.IsFalse(_session.Vitals.IsDead);
		}

		[UnityTest]
		public IEnumerator RoadsSaveRestoresPreDeathInventoryAndLootWithoutDuplicates()
		{
			CreatePlayer();
			_tuning.DeathDropFraction = 0.25f;
			_prefabInstantiator = new TestPrefabInstantiator();
			_player.Construct(_session, _pause, _prefabInstantiator, null, _sourceAsset);
			CreateLootBagPrefab();
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 4));
			LootBag savedLootBag = CreateSavedLootBag();
			_saveDirectory = Path.Combine(Path.GetTempPath(), "LastEmberRoadsLoot_" + System.Guid.NewGuid().ToString("N"));

			return SaveDeathAndLoad();

			async Awaitable SaveDeathAndLoad()
			{
				await Awaitable.NextFrameAsync();
				var saves = new RoadsSaves(_session, _player, _saveDirectory);
				await saves.SaveAsync(CancellationToken.None);

				_session.Vitals.ApplyDamage(_session.Vitals.Health);
				await Awaitable.NextFrameAsync();
				Assert.AreEqual(3, _session.Inventory.Count(ItemIds.Wood));
				Assert.AreEqual(2, CurrentLootBags().Length);

				await saves.LoadAsync(CancellationToken.None);

				LootBag[] restoredBags = CurrentLootBags();
				Assert.AreEqual(4, _session.Inventory.Count(ItemIds.Wood));
				Assert.AreEqual(1, restoredBags.Length);
				Assert.AreEqual(savedLootBag.InstanceId, restoredBags[0].InstanceId);
				Assert.AreEqual(ItemIds.Stone, restoredBags[0].Stacks[0].Id);
				Assert.AreEqual(2, restoredBags[0].Stacks[0].Count);
			}
		}

		private void CreateLootBagPrefab()
		{
			_lootBagPrefabObject = new GameObject("LootBagPrefab");
			new GameObject("Visual").transform.SetParent(_lootBagPrefabObject.transform, false);
			LootBag lootBagPrefab = _lootBagPrefabObject.AddComponent<LootBag>();
			_lootBagPrefabObject.SetActive(false);
			typeof(PlayerController).GetField("_lootBagPrefab", BindingFlags.Instance | BindingFlags.NonPublic)
				.SetValue(_player, lootBagPrefab);
		}

		private LootBag CreateSavedLootBag()
		{
			_savedLootBagObject = new GameObject("SavedLootBag");
			new GameObject("Visual").transform.SetParent(_savedLootBagObject.transform, false);
			LootBag bag = _savedLootBagObject.AddComponent<LootBag>();
			bag.SetContents(new[] { new ItemStack(ItemIds.Stone, 2) });
			return bag;
		}

		private LootBag[] CurrentLootBags() => Object.FindObjectsByType<LootBag>()
			.Where(bag => bag.gameObject.scene == _playerRoot.scene).ToArray();

		private void CreatePlayer()
		{
			_tuning = ScriptableObject.CreateInstance<EmberTuning>();
			_tuning.World = ScriptableObject.CreateInstance<WorldTuning>();
			_tuning.Player = ScriptableObject.CreateInstance<PlayerTuning>();
			_tuning.Heat = ScriptableObject.CreateInstance<HeatTuning>();
			_tuning.Weather = ScriptableObject.CreateInstance<WeatherTuning>();
			_tuning.Sources = ScriptableObject.CreateInstance<SourceTuning>();
			_tuning.Enemy = ScriptableObject.CreateInstance<EnemyTuning>();
			_tuning.Forms = ScriptableObject.CreateInstance<FormTuning>();
			_tuning.Forms.Value = new FormTuningSettings { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human };
			_tuning.Sanctuary = ScriptableObject.CreateInstance<SanctuaryTuning>();
			_tuning.Inventory = ScriptableObject.CreateInstance<InventoryTuning>();
			_itemCatalog = ScriptableObject.CreateInstance<ItemCatalog>();
			_itemCatalog.Items = new[] { CreateItem(ItemIds.Wood), CreateItem(ItemIds.Stone) };
			_tuning.Inventory.ItemCatalog = _itemCatalog;
			_session = new GameSession(_tuning);
			_pause = new PauseService();
			_sourceAsset = EmberInput.CreateDefaultActionAsset();

			_playerRoot = new GameObject(nameof(PlayerDodgePlayModeTests));
			Rigidbody body = _playerRoot.AddComponent<Rigidbody>();
			body.useGravity = false;
			body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
			body.collisionDetectionMode = CollisionDetectionMode.Continuous;
			CapsuleCollider capsule = _playerRoot.AddComponent<CapsuleCollider>();
			capsule.height = 1.8f;
			capsule.radius = 0.35f;
			capsule.center = Vector3.up * 0.9f;
			_player = _playerRoot.AddComponent<PlayerController>();
			_player.Construct(_session, _pause, null, null, _sourceAsset);
		}

		private void DestroyTuning()
		{
			if (_tuning == null)
			{
				return;
			}
			Object.Destroy(_tuning.World);
			Object.Destroy(_tuning.Player);
			Object.Destroy(_tuning.Heat);
			Object.Destroy(_tuning.Weather);
			Object.Destroy(_tuning.Sources);
			Object.Destroy(_tuning.Enemy);
			Object.Destroy(_tuning.Forms);
			Object.Destroy(_tuning.Sanctuary);
			if (_itemCatalog != null)
			{
				foreach (ItemDefinition item in _itemCatalog.Items)
				{
					Object.Destroy(item);
				}
				Object.Destroy(_itemCatalog);
			}
			Object.Destroy(_tuning.Inventory);
			Object.Destroy(_tuning);
		}

		private static ItemDefinition CreateItem(string id)
		{
			ItemDefinition item = ScriptableObject.CreateInstance<ItemDefinition>();
			item.Id = id;
			item.NameKey = $"item.{id}";
			return item;
		}

		private sealed class TestPrefabInstantiator : IPrefabInstantiator
		{
			public readonly List<GameObject> Instances = new();

			public GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
			{
				GameObject instance = Object.Instantiate(prefab, position, rotation, parent);
				instance.SetActive(true);
				Instances.Add(instance);
				return instance;
			}

			public T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : MonoBehaviour
			{
				T instance = Object.Instantiate(prefab, position, rotation, parent);
				instance.gameObject.SetActive(true);
				Instances.Add(instance.gameObject);
				return instance;
			}
		}
	}
}