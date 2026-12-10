using System.Collections.Generic;
using RD.TopDown;
using UnityEngine;

namespace LastEmber.Gameplay
{
	[DefaultExecutionOrder(100)]
	[RequireComponent(typeof(Camera), typeof(TopDownFollowCamera))]
	public sealed class CameraOcclusionPresenter : MonoBehaviour
	{
		private const int HitBufferSize = 64;

		[SerializeField] private Camera _camera;
		[SerializeField] private TopDownFollowCamera _followCamera;
		[SerializeField, Min(0f)] private float _castRadius = 0.1f;
		[SerializeField, Min(0f)] private float _targetHeight = 1f;
		[SerializeField] private LayerMask _occlusionLayers = ~0;

		private RaycastHit[] _hits = new RaycastHit[HitBufferSize];
		private HashSet<CameraOcclusionTarget> _occluded = new();
		private HashSet<CameraOcclusionTarget> _nextOccluded = new();

		private void Awake()
		{
			_camera ??= GetComponent<Camera>();
			_followCamera ??= GetComponent<TopDownFollowCamera>();
		}

		private void LateUpdate()
		{
			Transform target = _followCamera != null ? _followCamera.Target : null;
			if (_camera == null || target == null)
			{
				RestoreOccluded();
				return;
			}

			Vector3 targetPoint = target.position + Vector3.up * _targetHeight;
			Vector3 viewportPoint = _camera.WorldToViewportPoint(targetPoint);
			Ray sightline = _camera.ViewportPointToRay(viewportPoint);
			float distance = Vector3.Dot(targetPoint - sightline.origin, sightline.direction);
			if (distance <= Mathf.Epsilon)
			{
				RestoreOccluded();
				return;
			}

			int hitCount = CastSightline(sightline, distance);
			_nextOccluded.Clear();
			for (int i = 0; i < hitCount; i++)
			{
				Collider hit = _hits[i].collider;
				CameraOcclusionTarget obstruction = hit != null
					? hit.GetComponentInParent<CameraOcclusionTarget>()
					: null;
				if (obstruction != null && obstruction.isActiveAndEnabled)
				{
					_nextOccluded.Add(obstruction);
				}
			}

			foreach (CameraOcclusionTarget obstruction in _occluded)
			{
				if (obstruction != null && !_nextOccluded.Contains(obstruction))
				{
					obstruction.SetOccluded(false);
				}
			}
			foreach (CameraOcclusionTarget obstruction in _nextOccluded)
			{
				obstruction.SetOccluded(true);
			}

			(_occluded, _nextOccluded) = (_nextOccluded, _occluded);
		}

		private int CastSightline(Ray sightline, float distance)
		{
			while (true)
			{
				int count = _castRadius > 0f
					? Physics.SphereCastNonAlloc(
						sightline,
						_castRadius,
						_hits,
						distance,
						_occlusionLayers,
						QueryTriggerInteraction.Collide
					)
					: Physics.RaycastNonAlloc(
						sightline,
						_hits,
						distance,
						_occlusionLayers,
						QueryTriggerInteraction.Collide
					);
				if (count < _hits.Length)
				{
					return count;
				}

				// A full NonAlloc buffer may omit any hit, including the obstruction in front of the player.
				System.Array.Resize(ref _hits, _hits.Length * 2);
			}
		}

		private void OnDisable() => RestoreOccluded();

		private void RestoreOccluded()
		{
			foreach (CameraOcclusionTarget obstruction in _occluded)
			{
				if (obstruction != null)
				{
					obstruction.SetOccluded(false);
				}
			}
			_occluded.Clear();
			_nextOccluded.Clear();
		}
	}
}