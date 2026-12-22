using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>
	/// Ring around an ability glyph: full when ready, sweeping back to full while a model cooldown runs.
	/// <see cref="Ready"/> is the fraction already recovered (1 = ready). Colours come from USS custom properties.
	/// </summary>
	[UxmlElement]
	public sealed partial class RadialCooldown : VisualElement
	{
		private static readonly CustomStyleProperty<Color> FillColorProperty = new("--ring-fill-color");
		private static readonly CustomStyleProperty<Color> TrackColorProperty = new("--ring-track-color");
		private static readonly CustomStyleProperty<float> WidthProperty = new("--ring-width");

		private Color _fillColor = new(0.96f, 0.73f, 0.39f);
		private Color _trackColor = new(1f, 1f, 1f, 0.12f);
		private float _width = 3f;
		private float _ready = 1f;

		public RadialCooldown()
		{
			pickingMode = PickingMode.Ignore;
			generateVisualContent += Draw;
			RegisterCallback<CustomStyleResolvedEvent>(OnStyleResolved);
		}

		[UxmlAttribute]
		public float Ready
		{
			get => _ready;
			set
			{
				float clamped = Mathf.Clamp01(value);
				// Skip sub-pixel steps, but always land exactly on empty/full so the ready state is never off by a sliver.
				bool endpoint = clamped is 0f or 1f;
				if (clamped == _ready || (!endpoint && Mathf.Abs(clamped - _ready) < 0.004f))
				{
					return;
				}
				_ready = clamped;
				MarkDirtyRepaint();
			}
		}

		private void OnStyleResolved(CustomStyleResolvedEvent evt)
		{
			ICustomStyle style = evt.customStyle;
			style.TryGetValue(FillColorProperty, out _fillColor);
			style.TryGetValue(TrackColorProperty, out _trackColor);
			style.TryGetValue(WidthProperty, out _width);
			MarkDirtyRepaint();
		}

		private void Draw(MeshGenerationContext context)
		{
			Rect rect = contentRect;
			float radius = Mathf.Min(rect.width, rect.height) * 0.5f - _width * 0.5f - 1f;
			if (radius <= 0f)
			{
				return;
			}
			Painter2D painter = context.painter2D;
			painter.lineWidth = _width;
			painter.lineCap = LineCap.Butt;

			painter.strokeColor = _trackColor;
			painter.BeginPath();
			painter.Arc(rect.center, radius, Angle.Degrees(0f), Angle.Degrees(360f));
			painter.Stroke();

			if (_ready <= 0f)
			{
				return;
			}
			painter.strokeColor = _fillColor;
			painter.BeginPath();
			painter.Arc(rect.center, radius, Angle.Degrees(-90f), Angle.Degrees(-90f + 360f * _ready));
			painter.Stroke();
		}
	}
}
