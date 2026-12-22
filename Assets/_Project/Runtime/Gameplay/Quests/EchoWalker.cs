using LastEmber.Core;
using RD.Audio;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// The night echo (GDD §4, §4.1): a translucent traveller walks an authored route while its quest waits in one stage,
	/// then vanishes at the end. Its position is a pure function of night time, so it needs no save data, replays every
	/// night until the trace is remembered, and the static trace it leaves stays available for the rest of the night.
	/// </summary>
	public sealed class EchoWalker : MonoBehaviour
	{
		private static readonly int SpeedId = Animator.StringToHash("Speed");

		[SerializeField] private QuestDefinition _quest;
		[SerializeField] private int _stage;
		[SerializeField] private Vector3[] _route = System.Array.Empty<Vector3>();
		[SerializeField, Min(0.1f)] private float _speed = 1.1f;
		[Tooltip("Seconds after night begins before the echo appears.")]
		[SerializeField, Min(0f)] private float _delaySeconds = 4f;
		[Tooltip("Pause at the end of the route before the echo fades.")]
		[SerializeField, Min(0f)] private float _endPauseSeconds = 3f;
		[SerializeField] private GameObject _visual;
		[SerializeField] private Animator _animator;
		[SerializeField] private AudioCue _appearanceCue;

		private GameSession _session;
		private AudioService _audio;
		private float _length;

		/// <summary>Night seconds after which the echo is gone and its trace is left behind.</summary>
		public float PassedAfter => _delaySeconds + _length / _speed + _endPauseSeconds;

		/// <summary>True when the echo has already passed tonight (the trace may be read).</summary>
		public bool HasPassedTonight => _session.Clock.IsNight && NightElapsed >= PassedAfter;

		private float NightElapsed => _session.Tuning.Weather.NightSeconds - _session.Clock.SecondsToDawn;

		[Inject]
		public void Construct(GameSession session, AudioService audio)
		{
			_session = session;
			_audio = audio;
		}

		private void Awake()
		{
			for (int i = 1; i < _route.Length; i++)
			{
				_length += Vector3.Distance(_route[i - 1], _route[i]);
			}
		}

		private void Update()
		{
			float t = NightElapsed - _delaySeconds;
			bool walking = _session.Clock.IsNight && _session.Quests.IsAt(_quest.Id, _stage) && t >= 0f
				&& t < PassedAfter - _delaySeconds && _route.Length > 1;
			if (_visual.activeSelf != walking)
			{
				_visual.SetActive(walking);
				if (walking && _appearanceCue != null)
				{
					_audio?.TryPlayAt(_appearanceCue, transform.position, out _);
				}
			}
			if (!walking)
			{
				return;
			}
			float distance = t * _speed;
			Vector3 position = _route[^1];
			Vector3 direction = _route[^1] - _route[^2];
			float speed = 0f;
			for (int i = 1; i < _route.Length; i++)
			{
				float segment = Vector3.Distance(_route[i - 1], _route[i]);
				if (distance <= segment)
				{
					position = Vector3.Lerp(_route[i - 1], _route[i], segment > 0f ? distance / segment : 1f);
					direction = _route[i] - _route[i - 1];
					speed = _speed;
					break;
				}
				distance -= segment;
			}
			direction.y = 0f;
			transform.SetPositionAndRotation(position,
				direction.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(direction) : transform.rotation);
			if (_animator != null)
			{
				_animator.SetFloat(SpeedId, speed, 0.1f, Time.deltaTime);
			}
		}
	}
}
