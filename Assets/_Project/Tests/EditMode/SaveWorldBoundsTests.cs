using System.Reflection;
using LastEmber.Core;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class SaveWorldBoundsTests
	{
		private GameObject _playerRoot;
		private EmberTuning _tuning;
		private GameSession _session;

		[SetUp]
		public void SetUp()
		{
			_tuning = EmberTuningTestFactory.Create();
			_session = new GameSession(_tuning);
			_playerRoot = new GameObject("save-world-bounds-test-player");
			_playerRoot.SetActive(false);
		}

		[TearDown]
		public void TearDown()
		{
			if (_playerRoot != null)
			{
				Object.DestroyImmediate(_playerRoot);
			}
			EmberTuningTestFactory.Destroy(_tuning);
		}

		[Test]
		public void RoadsSaveUsesAuthoredRegionBoundsForExpandedForest()
		{
			_tuning.World.RegionBounds = new Rect(0f, 0f, 320f, 192f);
			var saves = new RoadsSaves(_session, _playerRoot.AddComponent<PlayerController>(), "unused");

			Assert.IsTrue(RoadsPositionIsInWorld(saves, new Vector3(300f, 0f, 180f)));
			Assert.IsFalse(RoadsPositionIsInWorld(saves, new Vector3(320.1f, 0f, 180f)));
		}

		[Test]
		public void ValleySaveUsesItsAuthoredRegionBounds()
		{
			var saves = new ValleySaves(_session, _playerRoot.AddComponent<PlayerController>(), "unused");

			Assert.IsTrue(ValleyPositionIsInWorld(saves, new Vector3(63.9f, 0f, 63.9f)));
			Assert.IsFalse(ValleyPositionIsInWorld(saves, new Vector3(64f, 0f, 63.9f)));
		}

		private static bool RoadsPositionIsInWorld(RoadsSaves saves, Vector3 position)
		{
			MethodInfo method = typeof(RoadsSaves).GetMethod("InWorld", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			return (bool)method.Invoke(method.IsStatic ? null : saves, new object[] { position });
		}

		private static bool ValleyPositionIsInWorld(ValleySaves saves, Vector3 position)
		{
			MethodInfo method = typeof(ValleySaves).GetMethod("InWorld", BindingFlags.NonPublic | BindingFlags.Instance);
			return (bool)method.Invoke(saves, new object[] { position });
		}
	}
}