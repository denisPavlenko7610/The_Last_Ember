using System.Collections;
using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;
using RD.MapCamera;
using RD.TopDown;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class CameraOcclusionPlayModeTests
	{
		private GameObject _cameraObject;
		private GameObject _player;
		private GameObject _occluder;
		private GameObject _unmarkedTrigger;
		private GameObject _otherOccluder;

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			if (_cameraObject != null)
			{
				Object.Destroy(_cameraObject);
			}
			if (_player != null)
			{
				Object.Destroy(_player);
			}
			if (_occluder != null)
			{
				Object.Destroy(_occluder);
			}
			if (_unmarkedTrigger != null)
			{
				Object.Destroy(_unmarkedTrigger);
			}
			if (_otherOccluder != null)
			{
				Object.Destroy(_otherOccluder);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator MarkedObstructionHidesRenderersWithoutDisablingPhysicsAndRestoresWhenClear()
		{
			(Camera camera, TopDownFollowCamera follow, CameraOcclusionPresenter presenter) = CreateCamera();
			yield return null;

			CameraOcclusionTarget target = CreateOccluder(
				GetRayMidpoint(camera, follow),
				out Renderer renderer,
				out Collider collider
			);

			yield return null;

			Assert.That(target.IsOccluded, Is.True);
			Assert.That(renderer.forceRenderingOff, Is.True);
			Assert.That(renderer.enabled, Is.True);
			Assert.That(collider.enabled, Is.True);

			renderer.enabled = false;
			_occluder.transform.position = Vector3.right * 100f;
			Physics.SyncTransforms();
			yield return null;

			Assert.That(target.IsOccluded, Is.False);
			Assert.That(renderer.forceRenderingOff, Is.False);
			Assert.That(renderer.enabled, Is.False);
			Assert.That(collider.enabled, Is.True);
			Assert.That(presenter.enabled, Is.True);
		}

		[UnityTest]
		public IEnumerator UnmarkedTriggerIsIgnoredAndDisablingPresenterRestoresOcclusion()
		{
			(Camera camera, TopDownFollowCamera follow, CameraOcclusionPresenter presenter) = CreateCamera();
			yield return null;

			Vector3 midpoint = GetRayMidpoint(camera, follow);
			_unmarkedTrigger = new GameObject("UnmarkedTrigger");
			_unmarkedTrigger.transform.position = midpoint;
			BoxCollider trigger = _unmarkedTrigger.AddComponent<BoxCollider>();
			trigger.isTrigger = true;

			yield return null;

			Assert.That(trigger.enabled, Is.True);
			CameraOcclusionTarget target = CreateOccluder(midpoint, out Renderer renderer, out Collider collider);
			yield return null;

			Assert.That(target.IsOccluded, Is.True);
			presenter.enabled = false;

			Assert.That(target.IsOccluded, Is.False);
			Assert.That(renderer.forceRenderingOff, Is.False);
			Assert.That(collider.enabled, Is.True);
			Assert.That(trigger.enabled, Is.True);
		}

		[UnityTest]
		public IEnumerator OrthographicCameraHidesOnlyObstructionsAtThePlayersScreenPosition()
		{
			(Camera camera, TopDownFollowCamera follow, _) = CreateCamera();
			follow.enabled = false;
			camera.orthographic = true;
			camera.transform.SetPositionAndRotation(new Vector3(0f, 1f, -10f), Quaternion.identity);
			_player.transform.position = Vector3.right * 5f;

			CameraOcclusionTarget target = CreateOccluder(new Vector3(5f, 1f, -5f), out _, out _);
			_otherOccluder = _occluder;
			CameraOcclusionTarget clear = CreateOccluder(new Vector3(2.5f, 1f, -5f), out Renderer renderer, out _);

			Physics.SyncTransforms();
			yield return null;

			Assert.That(target.IsOccluded, Is.True);
			Assert.That(clear.IsOccluded, Is.False);
			Assert.That(renderer.forceRenderingOff, Is.False);
		}

		[UnityTest]
		public IEnumerator ShelterCutawayKeepsItsShadowsWhileTheCameraObstructionRemains()
		{
			(Camera camera, TopDownFollowCamera follow, _) = CreateCamera();
			yield return null;

			CameraOcclusionTarget target = CreateOccluder(GetRayMidpoint(camera, follow), out Renderer roof, out _);
			yield return null;

			Assert.That(roof.forceRenderingOff, Is.True);

			roof.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
			yield return null;

			Assert.That(target.IsOccluded, Is.True);
			Assert.That(roof.forceRenderingOff, Is.False);

			roof.shadowCastingMode = ShadowCastingMode.On;
			yield return null;

			Assert.That(target.IsOccluded, Is.True);
			Assert.That(roof.forceRenderingOff, Is.True);
		}

		private (Camera camera, TopDownFollowCamera follow, CameraOcclusionPresenter presenter) CreateCamera()
		{
			_cameraObject = new GameObject("OcclusionCamera");
			_cameraObject.SetActive(false);
			Camera camera = _cameraObject.AddComponent<Camera>();
			_cameraObject.AddComponent<StrategyCamera>();
			TopDownFollowCamera follow = _cameraObject.AddComponent<TopDownFollowCamera>();
			CameraOcclusionPresenter presenter = _cameraObject.AddComponent<CameraOcclusionPresenter>();
			_player = new GameObject("OcclusionPlayer");
			_cameraObject.SetActive(true);
			follow.Target = _player.transform;
			return (camera, follow, presenter);
		}

		private CameraOcclusionTarget CreateOccluder(Vector3 position, out Renderer renderer, out Collider collider)
		{
			_occluder = GameObject.CreatePrimitive(PrimitiveType.Cube);
			_occluder.SetActive(false);
			_occluder.transform.position = position;
			_occluder.transform.localScale = Vector3.one * 2f;
			renderer = _occluder.GetComponent<Renderer>();
			collider = _occluder.GetComponent<Collider>();
			CameraOcclusionTarget target = _occluder.AddComponent<CameraOcclusionTarget>();
			target.GetType().GetField("_renderers", BindingFlags.Instance | BindingFlags.NonPublic)
				.SetValue(target, new[] { renderer });
			_occluder.SetActive(true);
			return target;
		}

		private static Vector3 GetRayMidpoint(Camera camera, TopDownFollowCamera follow)
		{
			Vector3 target = follow.Target.position + Vector3.up;
			return Vector3.Lerp(camera.transform.position, target, 0.5f);
		}
	}
}