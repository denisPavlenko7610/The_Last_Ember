using LastEmber.Gameplay;
using UnityEngine;

namespace LastEmber.ArtLab
{
	/// <summary>
	/// ArtLab-only motion so trails, squash/stretch and locomotion clips can be judged in Play Mode: walks a target
	/// back and forth between two local points and feeds the visual's velocity/speed. Not a gameplay controller.
	/// </summary>
	public sealed class ArtLabWander : MonoBehaviour
	{
		private static readonly int SpeedId = Animator.StringToHash("Speed");

		[SerializeField] private Vector3 _from;
		[SerializeField] private Vector3 _to = new(3f, 0f, 0f);
		[SerializeField, Min(0.1f)] private float _speed = 1.6f;
		[SerializeField, Min(0f)] private float _pauseSeconds = 1.2f;
		[SerializeField] private Animator _animator;
		[SerializeField] private EmberVisual _ember;

		private Vector3 _origin;
		private bool _forward = true;
		private float _pause;

		private void Start() => _origin = transform.localPosition - _from;

		private void Update()
		{
			float dt = Time.deltaTime;
			Vector3 velocity = Vector3.zero;
			if (_pause > 0f)
			{
				_pause -= dt;
			}
			else
			{
				Vector3 target = _origin + (_forward ? _to : _from);
				Vector3 offset = target - transform.localPosition;
				float step = _speed * dt;
				if (offset.magnitude <= step)
				{
					transform.localPosition = target;
					_forward = !_forward;
					_pause = _pauseSeconds;
				}
				else
				{
					Vector3 direction = offset.normalized;
					transform.localPosition += direction * step;
					transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(direction), dt * 10f);
					velocity = direction * _speed;
				}
			}
			if (_animator != null)
			{
				_animator.SetFloat(SpeedId, velocity.magnitude, 0.1f, dt);
			}
			if (_ember != null)
			{
				_ember.SetVelocity(velocity);
			}
		}
	}
}
