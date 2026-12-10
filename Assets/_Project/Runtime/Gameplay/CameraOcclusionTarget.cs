using UnityEngine;
using UnityEngine.Rendering;

namespace LastEmber.Gameplay
{
	/// <summary>Renderers hidden only while this authored group obstructs the gameplay camera's view of its target.</summary>
	public sealed class CameraOcclusionTarget : MonoBehaviour
	{
		[SerializeField] private Renderer[] _renderers = System.Array.Empty<Renderer>();

		private bool[] _originalForceRenderingOff;
		private bool _isOccluded;

		public bool IsOccluded => _isOccluded;

		private void OnDisable() => SetOccluded(false);

		public void SetOccluded(bool occluded)
		{
			if ((!_isOccluded && !occluded) || _renderers == null)
			{
				return;
			}
			if (_originalForceRenderingOff == null || _originalForceRenderingOff.Length != _renderers.Length)
			{
				_originalForceRenderingOff = new bool[_renderers.Length];
			}

			bool enteringOcclusion = occluded && !_isOccluded;
			_isOccluded = occluded;
			for (int i = 0; i < _renderers.Length; i++)
			{
				Renderer renderer = _renderers[i];
				if (renderer == null)
				{
					continue;
				}

				if (enteringOcclusion)
				{
					_originalForceRenderingOff[i] = renderer.forceRenderingOff;
				}
				// SanctuaryZone already hides its cutaway renderers and keeps their shadows.
				renderer.forceRenderingOff = _originalForceRenderingOff[i] ||
					(occluded && renderer.shadowCastingMode != ShadowCastingMode.ShadowsOnly);
			}
		}
	}
}