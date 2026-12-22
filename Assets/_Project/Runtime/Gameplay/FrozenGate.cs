using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Ice passage at G. Opens for good after 6 s of stationary heat on all three control cells.</summary>
	public sealed class FrozenGate : MonoBehaviour
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

		[SerializeField] private Vector2Int[] _controlCells = { new(33, 33), new(34, 33), new(35, 33) };
		[SerializeField] private Transform _ice;
		[SerializeField] private Collider _blocker;

		private GameSession _session;
		private EmberText _text;
		private GateLatch _latch;
		private Renderer[] _iceRenderers;
		private MaterialPropertyBlock _block;
		private float _sink;

		public GateLatch Latch => _latch;

		[Inject]
		public void Construct(GameSession session, EmberText text)
		{
			_session = session;
			_text = text;
		}

		private void Start()
		{
			_latch = new GateLatch("gate_g", _controlCells, _session.Tuning.Heat.GateStationaryWarmSeconds);
			_latch.Opened += OnOpened;
			_session.RegisterGate(_latch);
			_iceRenderers = _ice != null ? _ice.GetComponentsInChildren<Renderer>() : new Renderer[0];
			_block = new MaterialPropertyBlock();
		}

		public void Restore(bool open, float progress)
		{
			_latch.Restore(open, progress);
			_sink = open ? 3f : 0f;
			if (_blocker != null)
			{
				_blocker.enabled = !open;
			}
			if (_ice != null)
			{
				_ice.localPosition = Vector3.zero;
				_ice.localScale = Vector3.one;
				_ice.gameObject.SetActive(!open);
			}
		}

		private void OnOpened()
		{
			_session.Progress.GateOpened = true;
			if (_blocker != null)
			{
				_blocker.enabled = false;
			}
			_session.Notify(_text.Get("gameplay.gate.open"));
		}

		private void Update()
		{
			if (_latch == null || _ice == null)
			{
				return;
			}
			float ratio = _latch.Progress / _latch.RequiredSeconds;
			Color tint = Color.Lerp(new Color(0.75f, 0.9f, 1f, 1f), new Color(1f, 0.72f, 0.5f, 1f), ratio);
			foreach (Renderer target in _iceRenderers)
			{
				target.GetPropertyBlock(_block);
				_block.SetColor(BaseColorId, tint);
				target.SetPropertyBlock(_block);
			}
			if (_latch.IsOpen && _ice.gameObject.activeSelf)
			{
				_sink += Time.deltaTime;
				_ice.localPosition = new Vector3(0f, -_sink * 0.8f, 0f);
				_ice.localScale = Vector3.one * Mathf.Max(0.05f, 1f - _sink * 0.3f);
				if (_sink > 3f)
				{
					_ice.gameObject.SetActive(false);
				}
			}
		}
	}
}
