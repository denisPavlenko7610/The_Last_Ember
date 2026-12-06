using LastEmber.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Gameplay
{
	/// <summary>Keeps a bounded number of motes at authored points: one by day, up to three at night or in a storm.</summary>
	public sealed class MoteSpawner : MonoBehaviour
	{
		[SerializeField] private FrostMote _prefab;
		[SerializeField] private Transform[] _points;
		[SerializeField] private float _checkSeconds = 6f;

		private GameSession _session;
		private PlayerController _player;
		private IObjectResolver _resolver;
		private float _timer = 3f;

		[Inject]
		public void Construct(GameSession session, PlayerController player, IObjectResolver resolver)
		{
			_session = session;
			_player = player;
			_resolver = resolver;
		}

		private void Update()
		{
			_timer -= Time.deltaTime;
			if (_timer > 0f || _prefab == null || _points == null || _points.Length == 0)
			{
				return;
			}
			_timer = _checkSeconds;
			int cap = _session.Clock.IsNight || _session.Clock.Weather != WeatherState.Clear
				? _session.Tuning.Enemy.MaxActiveAttackers
				: 1;
			if (FrostMote.Active.Count >= cap)
			{
				return;
			}
			int start = Random.Range(0, _points.Length);
			for (int i = 0; i < _points.Length; i++)
			{
				Transform point = _points[(start + i) % _points.Length];
				Vector3 position = point.position;
				if (Vector3.Distance(position, _player.transform.position) < _session.Tuning.Enemy.MinSpawnDistance
					|| _session.Heat.SampleStationary(WorldXZ.Of(position)) > 0.2f)
				{
					continue;
				}
				_resolver.Instantiate(_prefab, position, Quaternion.identity);
				return;
			}
		}
	}
}
