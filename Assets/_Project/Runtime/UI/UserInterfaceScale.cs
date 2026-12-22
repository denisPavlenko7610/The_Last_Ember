using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	public sealed class UserInterfaceScale
	{
		public const float MinimumScale = 0.8f;
		public const float MaximumScale = 1.5f;
		public const float DefaultScale = 1f;

		private PanelSettings _panelSettings;
		private float _scale = DefaultScale;

		public float Scale => _scale;

		public void Attach(PanelSettings panelSettings)
		{
			_panelSettings = panelSettings != null
				? panelSettings
				: throw new ArgumentNullException(nameof(panelSettings));
			Apply();
		}

		public void SetScale(float scale)
		{
			if (float.IsNaN(scale) || float.IsInfinity(scale))
			{
				throw new ArgumentOutOfRangeException(nameof(scale), scale, "UI scale must be finite.");
			}

			_scale = Mathf.Clamp(scale, MinimumScale, MaximumScale);
			Apply();
		}

		private void Apply()
		{
			if (_panelSettings != null)
			{
				_panelSettings.scale = _scale;
			}
		}
	}
}