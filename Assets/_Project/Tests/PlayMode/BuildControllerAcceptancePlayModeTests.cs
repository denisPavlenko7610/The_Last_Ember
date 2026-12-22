using System;
using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace LastEmber.Tests.PlayMode
{
	public sealed class BuildControllerAcceptancePlayModeTests
	{
		private const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		private EmberTuning _tuning;
		private ItemCatalog _itemCatalog;
		private ItemDefinition _wood;
		private GameSession _session;
		private PauseService _pause;
		private GameObject _playerRoot;
		private GameObject _buildPrefab;
		private GameObject _preview;
		private InputActionAsset _inputActions;
		private PlayerController _player;
		private BuildController _build;
		private BuildableDefinition _definition;

		[SetUp]
		public void SetUp()
		{
			CreateSession();
			CreatePlayer();
			CreateBuildable();
		}

		[TearDown]
		public void TearDown()
		{
			Time.timeScale = 1f;
			_pause?.Dispose();
			if (_preview != null)
			{
				Object.DestroyImmediate(_preview);
			}
			if (_playerRoot != null)
			{
				Object.DestroyImmediate(_playerRoot);
			}
			if (_buildPrefab != null)
			{
				Object.DestroyImmediate(_buildPrefab);
			}
			if (_definition != null)
			{
				Object.DestroyImmediate(_definition);
			}
			if (_inputActions != null)
			{
				Object.DestroyImmediate(_inputActions);
			}
			DestroyTuning();
		}

		[Test]
		public void PlacementValidationRejectsOutOfBoundsDistanceAndBlockers()
		{
			ActionAvailability outside = Validate(new Vector3(0.5f, 0f, 4f));
			Assert.IsFalse(outside.CanExecute);
			Assert.AreEqual("build.outside", outside.Reason.Key);

			ActionAvailability tooFar = Validate(new Vector3(20f, 0f, 4f));
			Assert.IsFalse(tooFar.CanExecute);
			Assert.AreEqual("build.distance", tooFar.Reason.Key);

			var blocker = new GameObject("placement-blocker");
			blocker.transform.position = new Vector3(8f, 0.75f, 4f);
			blocker.AddComponent<BoxCollider>();
			Physics.SyncTransforms();
			ActionAvailability blocked = Validate(new Vector3(8f, 0f, 4f));
			Assert.IsFalse(blocked.CanExecute);
			Assert.AreEqual("build.blocked", blocked.Reason.Key);
			Object.DestroyImmediate(blocker);
			Physics.SyncTransforms();

			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 1));

			Assert.IsTrue(Validate(new Vector3(8f, 0f, 4f)).CanExecute);
		}

		[Test]
		public void PlacementRestoresCostWhenPrefabInstantiationThrows()
		{
			Assert.IsTrue(_session.Inventory.TryAdd(ItemIds.Wood, 1));

			TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() =>
				Invoke(_build, "TryPlace", new Vector3(8f, 0f, 4f), Quaternion.identity));

			Assert.IsInstanceOf<InvalidOperationException>(exception.InnerException);
			Assert.AreEqual(1, _session.Inventory.Count(ItemIds.Wood));
			Assert.AreEqual(0, _session.Progress.SourcesBuilt);
		}

		[Test]
		public void PauseCancelsActiveBuildPreview()
		{
			StartPlayer();
			BeginPreview();

			_pause.SetPaused(true);

			Assert.IsTrue(_pause.IsPaused);
			Assert.IsFalse(_build.IsActive);
		}

		[Test]
		public void FormChangeToSpiritCancelsActiveBuildPreview()
		{
			StartPlayer();
			BeginPreview();

			Assert.IsTrue(_session.Form.Transform(PlayerForm.Spirit));

			Assert.IsFalse(_build.IsActive);
		}

		private void CreateSession()
		{
			_tuning = ScriptableObject.CreateInstance<EmberTuning>();
			_tuning.World = ScriptableObject.CreateInstance<WorldTuning>();
			_tuning.World.WorldSize = new Vector2Int(64, 64);
			_tuning.World.RegionBounds = new Rect(0f, 0f, 64f, 64f);
			_tuning.Player = ScriptableObject.CreateInstance<PlayerTuning>();
			_tuning.Heat = ScriptableObject.CreateInstance<HeatTuning>();
			_tuning.Weather = ScriptableObject.CreateInstance<WeatherTuning>();
			_tuning.Sources = ScriptableObject.CreateInstance<SourceTuning>();
			_tuning.Enemy = ScriptableObject.CreateInstance<EnemyTuning>();
			_tuning.Forms = ScriptableObject.CreateInstance<FormTuning>();
			_tuning.Forms.Value = new FormTuningSettings { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human };
			_tuning.Sanctuary = ScriptableObject.CreateInstance<SanctuaryTuning>();
			_tuning.Inventory = ScriptableObject.CreateInstance<InventoryTuning>();
			_tuning.Inventory.Slots = 4;
			_tuning.Inventory.PlacementMaxDistance = 5f;
			_itemCatalog = ScriptableObject.CreateInstance<ItemCatalog>();
			_wood = ScriptableObject.CreateInstance<ItemDefinition>();
			_wood.Id = ItemIds.Wood;
			_wood.NameKey = "item.wood";
			_itemCatalog.Items = new[] { _wood };
			_tuning.Inventory.ItemCatalog = _itemCatalog;
			_session = new GameSession(_tuning);
			_pause = new PauseService();
		}

		private void CreatePlayer()
		{
			_playerRoot = new GameObject(nameof(BuildControllerAcceptancePlayModeTests));
			_playerRoot.transform.position = new Vector3(4f, 0f, 4f);
			Rigidbody body = _playerRoot.AddComponent<Rigidbody>();
			body.useGravity = false;
			body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
			CapsuleCollider capsule = _playerRoot.AddComponent<CapsuleCollider>();
			capsule.height = 1.8f;
			capsule.radius = 0.35f;
			capsule.center = Vector3.up * 0.9f;
			Type characterType = typeof(PlayerController).GetField("_character", InstanceFields).FieldType;
			_playerRoot.AddComponent(characterType);
			_player = _playerRoot.AddComponent<PlayerController>();
			_player.enabled = false;
			_build = _playerRoot.AddComponent<BuildController>();
			_inputActions = EmberInput.CreateDefaultActionAsset();
			_player.Construct(_session, _pause, null, null, _inputActions);
			SetField(_player, "_build", _build);
		}

		private void CreateBuildable()
		{
			_buildPrefab = new GameObject("buildable-test-prefab");
			_definition = ScriptableObject.CreateInstance<BuildableDefinition>();
			_definition.Id = "test_buildable";
			_definition.Cost = new[] { new ItemStack(ItemIds.Wood, 1) };
			_definition.Prefab = _buildPrefab;
			SetField(_build, "_buildables", new[] { _definition });
			_build.Construct(_session, new ThrowingPrefabInstantiator(), null);
		}

		private void StartPlayer()
		{
			Invoke(_player, "Start");
		}

		private void BeginPreview()
		{
			Invoke(_build, "Begin", 0);
			_preview = (GameObject)GetField(_build, "_ghost");
			Assert.IsNotNull(_preview);
			Assert.IsTrue(_build.IsActive);
		}

		private ActionAvailability Validate(Vector3 center) => (ActionAvailability)Invoke(
			_build, "Validate", center, Vector2Int.one);

		private void DestroyTuning()
		{
			if (_tuning == null)
			{
				return;
			}
			Object.DestroyImmediate(_tuning.World);
			Object.DestroyImmediate(_tuning.Player);
			Object.DestroyImmediate(_tuning.Heat);
			Object.DestroyImmediate(_tuning.Weather);
			Object.DestroyImmediate(_tuning.Sources);
			Object.DestroyImmediate(_tuning.Enemy);
			Object.DestroyImmediate(_tuning.Forms);
			Object.DestroyImmediate(_tuning.Sanctuary);
			Object.DestroyImmediate(_wood);
			Object.DestroyImmediate(_itemCatalog);
			Object.DestroyImmediate(_tuning.Inventory);
			Object.DestroyImmediate(_tuning);
		}

		private static object Invoke(object target, string methodName, params object[] arguments) =>
			target.GetType().GetMethod(methodName, InstanceFields).Invoke(target, arguments);

		private static object GetField(object target, string fieldName) =>
			target.GetType().GetField(fieldName, InstanceFields).GetValue(target);

		private static void SetField(object target, string fieldName, object value) =>
			target.GetType().GetField(fieldName, InstanceFields).SetValue(target, value);

		private sealed class ThrowingPrefabInstantiator : IPrefabInstantiator
		{
			public GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null) =>
				throw new InvalidOperationException("Test spawn failure.");

			public T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null)
				where T : MonoBehaviour => throw new InvalidOperationException("Test spawn failure.");
		}
	}
}