using System.Collections;
using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class BuildControllerLifecyclePlayModeTests
	{
		private GameObject _owner;
		private GameObject _preview;

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			if (_owner != null)
			{
				Object.Destroy(_owner);
			}
			if (_preview != null)
			{
				Object.Destroy(_preview);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator DisablingControllerDestroysOwnedBuildPreview()
		{
			_owner = new GameObject(nameof(BuildControllerLifecyclePlayModeTests));
			BuildController controller = _owner.AddComponent<BuildController>();
			_owner.GetComponent<PlayerController>().enabled = false;
			_preview = new GameObject("BuildGhost");
			typeof(BuildController).GetField("_ghost", BindingFlags.Instance | BindingFlags.NonPublic)
				.SetValue(controller, _preview);

			controller.enabled = false;

			Assert.That(controller.IsActive, Is.False);
			yield return null;
			Assert.That(_preview == null, Is.True);
		}
	}
}