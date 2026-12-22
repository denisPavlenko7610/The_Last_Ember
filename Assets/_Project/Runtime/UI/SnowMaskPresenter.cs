using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.UI
{
	/// <summary>
	/// Uploads the authoritative thaw field as a global mask consumed by ground and prop shaders.
	/// Smooths between fixed heat ticks at the same thaw/refreeze rates. Never computes gameplay heat itself.
	/// </summary>
	public sealed class SnowMaskPresenter : MonoBehaviour
	{
		private static readonly int MaskId = Shader.PropertyToID("_EmberHeatMask");
		private static readonly int RectId = Shader.PropertyToID("_EmberHeatRect");

		private GameSession _session;
		private Texture2D _texture;
		private float[] _visual;
		private byte[] _bytes;

		[Inject]
		public void Construct(GameSession session) => _session = session;

		private void Start()
		{
			HeatGrid grid = _session.Heat;
			_texture = new Texture2D(grid.Width, grid.Height, TextureFormat.R8, false, true)
			{
				name = "EmberHeatMask",
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			_visual = new float[grid.Width * grid.Height];
			_bytes = new byte[_visual.Length];
			Shader.SetGlobalTexture(MaskId, _texture);
			Shader.SetGlobalVector(RectId, new Vector4(grid.Origin.x, grid.Origin.y,
				1f / (grid.Width * grid.CellSize), 1f / (grid.Height * grid.CellSize)));
			Upload();
		}

		private void LateUpdate()
		{
			if (_texture == null)
			{
				return;
			}
			HeatGrid grid = _session.Heat;
			float dt = Time.deltaTime;
			float up = dt / grid.ThawSeconds;
			float down = dt / grid.RefreezeSeconds;
			IReadOnlyList<float> thaw = grid.Thaw;
			for (int i = 0; i < _visual.Length; i++)
			{
				float target = thaw[i];
				float current = _visual[i];
				_visual[i] = target > current ? Mathf.Min(target, current + up) : Mathf.Max(target, current - down);
			}
			Upload();
		}

		private void Upload()
		{
			for (int i = 0; i < _visual.Length; i++)
			{
				_bytes[i] = (byte)(Mathf.Clamp01(_visual[i]) * 255f);
			}
			_texture.SetPixelData(_bytes, 0);
			_texture.Apply(false);
		}

		private void OnDestroy()
		{
			if (_texture != null)
			{
				if (Shader.GetGlobalTexture(MaskId) == _texture)
				{
					Shader.SetGlobalTexture(MaskId, Texture2D.blackTexture);
					Shader.SetGlobalVector(RectId, Vector4.zero);
				}
				Destroy(_texture);
			}
		}
	}
}
