using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Looks at the changing thaw field and emits visual feedback without contributing gameplay heat.</summary>
	public sealed class ThawEffects : MonoBehaviour
	{
		[SerializeField] private ParticleSystem _steam;
		[SerializeField] private ParticleSystem _footprints;

		private GameSession _session;
		private PlayerController _player;
		private float[] _previousThaw;
		private Vector3 _lastStep;
		private int _nextCell;

		[Inject]
		public void Construct(GameSession session, PlayerController player)
		{
			_session = session;
			_player = player;
		}

		private void Start()
		{
			_previousThaw = new float[_session.Heat.Thaw.Count];
			_lastStep = _player.transform.position;
			_session.HeatTicked += EmitSteam;
		}

		private void OnDestroy()
		{
			if (_session != null)
			{
				_session.HeatTicked -= EmitSteam;
			}
		}

		private void EmitSteam()
		{
			HeatGrid grid = _session.Heat;
			Vector2 player = WorldXZ.Of(_player.transform.position);
			int count = _previousThaw.Length;
			int emitted = 0;
			for (int i = 0; i < count; i++)
			{
				int cell = (_nextCell + i) % count;
				float thaw = grid.Thaw[cell];
				float change = thaw - _previousThaw[cell];
				_previousThaw[cell] = thaw;
				if (emitted >= 10 || thaw < 0.25f || thaw > 0.8f || change <= 0.02f || cell % 3 != 0)
				{
					continue;
				}
				Vector2 point = grid.CellCenter(cell % grid.Width, cell / grid.Width);
				if ((point - player).sqrMagnitude > 225f)
				{
					continue;
				}
				var puff = new ParticleSystem.EmitParams
				{
					position = new Vector3(point.x, 0.1f, point.y),
					velocity = new Vector3(0.18f, 0.62f, -0.12f)
				};
				_steam.Emit(puff, 1);
				emitted++;
			}
			_nextCell = (_nextCell + 97) % count;
		}

		private void LateUpdate()
		{
			if (Time.deltaTime <= 0f)
			{
				return;
			}
			Vector3 position = _player.transform.position;
			Vector2 delta = WorldXZ.Of(position - _lastStep);
			if (delta.sqrMagnitude > 4f)
			{
				_footprints.Clear();
				_lastStep = position;
				return;
			}
			if (delta.sqrMagnitude < 0.42f * 0.42f)
			{
				return;
			}
			_lastStep = position;
			if (_session.Heat.SampleThaw(WorldXZ.Of(position)) >= 0.55f)
			{
				return;
			}
			var step = new ParticleSystem.EmitParams
			{
				position = new Vector3(position.x, 0.032f, position.z),
				rotation = Mathf.Atan2(delta.x, delta.y) * Mathf.Rad2Deg
			};
			_footprints.Emit(step, 1);
		}
	}
}
