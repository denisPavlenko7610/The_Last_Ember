using System;
using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;

namespace LastEmber.Gameplay
{
	internal sealed class PlayerCombatController
	{
		private readonly GameSession _session;
		private readonly Transform _transform;
		private readonly EmberVisual _visual;
		private readonly ParticleSystem _pulseBurst;
		private readonly Func<PlayerAction, bool> _permit;
		private readonly Action _attackPerformed;
		private float _attackCooldown;
		private float _pulseCooldown;
		private float _pulseRemaining;
		private HeatSource _pulseSource;

		public float PulseCooldownRemaining => _pulseCooldown;

		public PlayerCombatController(GameSession session, Transform transform, EmberVisual visual, ParticleSystem pulseBurst,
			Func<PlayerAction, bool> permit, Action attackPerformed)
		{
			_session = session;
			_transform = transform;
			_visual = visual;
			_pulseBurst = pulseBurst;
			_permit = permit;
			_attackPerformed = attackPerformed;
		}

		public void Tick(float deltaTime)
		{
			_attackCooldown = Mathf.Max(0f, _attackCooldown - deltaTime);
			_pulseCooldown = Mathf.Max(0f, _pulseCooldown - deltaTime);
			UpdatePulse(deltaTime);
		}

		public void TryAttack()
		{
			if (_attackCooldown > 0f || !_permit(PlayerAction.WeaponAttack))
			{
				return;
			}
			PlayerTuning tuning = _session.Tuning.Player;
			_attackCooldown = tuning.AttackCooldownSeconds;
			Vector3 aim = _transform.forward;
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				Vector3 offset = mote.transform.position - _transform.position;
				offset.y = 0f;
				if (offset.magnitude > tuning.AttackRangeMeters + 0.4f
					|| Vector3.Angle(aim, offset) > tuning.AttackConeDegrees * 0.5f)
				{
					continue;
				}
				mote.TakeDamage(tuning.AttackDamage, _transform.position);
			}
			_attackPerformed?.Invoke();
		}

		public void TryPulse()
		{
			PlayerTuning tuning = _session.Tuning.Player;
			if (_pulseCooldown > 0f || !_permit(PlayerAction.Pulse))
			{
				return;
			}
			if (!_session.Vitals.TrySpendWarmth(tuning.ImpulseCostWarmth))
			{
				_session.ReportCommand(CommandResult.Denied(new LocalizedFeedback("interaction.pulse.cold")));
				return;
			}
			_pulseCooldown = tuning.ImpulseCooldownSeconds;
			_pulseRemaining = tuning.ImpulseDurationSeconds;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _session.Heat.AddSource(WorldXZ.Of(_transform.position), tuning.ImpulseRadiusMeters,
				HeatSourceFlags.Pulse);
			_visual?.TriggerPulse();
			if (_pulseBurst != null)
			{
				_pulseBurst.Play();
			}
			foreach (FrostMote mote in new List<FrostMote>(FrostMote.Active))
			{
				if (Vector3.Distance(mote.transform.position, _transform.position) <= tuning.ImpulseRadiusMeters + 1.5f)
				{
					mote.WarmWithPulse(_transform.position);
				}
			}
		}

		public void CaptureMotion(PlayerSnapshot snapshot)
		{
			snapshot.PulseCooldown = _pulseCooldown;
			snapshot.PulseRemaining = _pulseSource == null ? 0f : _pulseRemaining;
			snapshot.PulseCenter = _pulseSource == null ? Vector2.zero : _pulseSource.Center;
			snapshot.AttackCooldown = _attackCooldown;
		}

		public void RestoreMotion(PlayerSnapshot snapshot)
		{
			_pulseCooldown = snapshot.PulseCooldown;
			_attackCooldown = snapshot.AttackCooldown;
			_pulseRemaining = snapshot.PulseRemaining;
			if (_pulseSource != null)
			{
				_session.Heat.RemoveSource(_pulseSource);
			}
			_pulseSource = _pulseRemaining > 0f
				? _session.Heat.AddSource(snapshot.PulseCenter, _session.Tuning.Player.ImpulseRadiusMeters, HeatSourceFlags.Pulse)
				: null;
		}

		private void UpdatePulse(float deltaTime)
		{
			if (_pulseSource == null)
			{
				return;
			}
			_pulseRemaining -= deltaTime;
			if (_pulseRemaining <= 0f)
			{
				_session.Heat.RemoveSource(_pulseSource);
				_pulseSource = null;
			}
		}
	}
}