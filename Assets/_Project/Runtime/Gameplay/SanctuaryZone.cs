using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The authored footprint of the P0 shelter (GDD §3.1): a box in this transform's space. The one source of truth for
	/// "inside"; lights and visuals never decide it. A small exit margin keeps the boundary from flickering, and the
	/// shelter's roof renderers switch to shadows-only while the player is inside so the interior reads from above.
	/// </summary>
	[DefaultExecutionOrder(50)]
	public sealed class SanctuaryZone : MonoBehaviour
	{
		[SerializeField] private Vector3 _size = new(4f, 3f, 4f);
		[SerializeField, Min(0f)] private float _exitMargin = 0.3f;
		[SerializeField] private Renderer[] _cutaway;

		private GameSession _session;
		private Transform _player;
		private bool _cut;

		public Vector3 Size => _size;

		[Inject]
		public void Construct(GameSession session, PlayerController player)
		{
			_session = session;
			_player = player.transform;
		}

		private void Update() => Refresh();

		/// <summary>Re-evaluate "inside" now (after a load or teleport) instead of waiting for the next frame.</summary>
		public void Refresh()
		{
			Vector3 local = transform.InverseTransformPoint(_player.position);
			bool wasInside = _session.Sanctuary.PlayerInside;
			float margin = wasInside ? _exitMargin : 0f;
			bool inside = Mathf.Abs(local.x) <= _size.x * 0.5f + margin && Mathf.Abs(local.z) <= _size.z * 0.5f + margin;
			_session.Sanctuary.PlayerInside = inside;
			if (inside != _cut)
			{
				_cut = inside;
				foreach (Renderer target in _cutaway)
				{
					target.shadowCastingMode = inside
						? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly
						: UnityEngine.Rendering.ShadowCastingMode.On;
				}
			}
		}

		private void OnDrawGizmos()
		{
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.color = new Color(1f, 0.7f, 0.3f, 0.35f);
			Gizmos.DrawWireCube(new Vector3(0f, _size.y * 0.5f, 0f), _size);
		}
	}
}
