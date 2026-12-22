using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>
	/// Compact sundial ring for the HUD clock: the upper half is day, the lower half is night, and a marker travels
	/// with <see cref="Phase"/> (0 dawn, 0.5 nightfall, 1 next dawn, as WorldClock.DayPhase). Colours and width come
	/// from USS custom properties so day/night themes stay in style sheets. Only repaints when the phase moves.
	/// </summary>
	[UxmlElement]
	public sealed partial class DayPhaseDial : VisualElement
	{
		private static readonly CustomStyleProperty<Color> DayColorProperty = new("--dial-day-color");
		private static readonly CustomStyleProperty<Color> NightColorProperty = new("--dial-night-color");
		private static readonly CustomStyleProperty<Color> TrackColorProperty = new("--dial-track-color");
		private static readonly CustomStyleProperty<Color> MarkerColorProperty = new("--dial-marker-color");
		private static readonly CustomStyleProperty<float> WidthProperty = new("--dial-width");

		private Color _dayColor = new(0.96f, 0.73f, 0.39f);
		private Color _nightColor = new(0.68f, 0.86f, 0.91f);
		private Color _trackColor = new(1f, 1f, 1f, 0.12f);
		private Color _markerColor = new(1f, 0.94f, 0.72f);
		private float _width = 4f;
		private float _phase;

		public DayPhaseDial()
		{
			pickingMode = PickingMode.Ignore;
			generateVisualContent += Draw;
			RegisterCallback<CustomStyleResolvedEvent>(OnStyleResolved);
		}

		/// <summary>Position in the day cycle, 0..1; the dial repaints only on a visible change.</summary>
		[UxmlAttribute]
		public float Phase
		{
			get => _phase;
			set
			{
				float clamped = Mathf.Repeat(value, 1f);
				if (Mathf.Abs(Mathf.DeltaAngle(clamped * 360f, _phase * 360f)) < 0.25f)
				{
					return;
				}
				_phase = clamped;
				MarkDirtyRepaint();
			}
		}

		private void OnStyleResolved(CustomStyleResolvedEvent evt)
		{
			ICustomStyle style = evt.customStyle;
			style.TryGetValue(DayColorProperty, out _dayColor);
			style.TryGetValue(NightColorProperty, out _nightColor);
			style.TryGetValue(TrackColorProperty, out _trackColor);
			style.TryGetValue(MarkerColorProperty, out _markerColor);
			style.TryGetValue(WidthProperty, out _width);
			MarkDirtyRepaint();
		}

		// Dawn sits on the left, noon on top, nightfall on the right and midnight at the bottom.
		private static float AngleOf(float phase) => 180f + 360f * phase;

		private void Draw(MeshGenerationContext context)
		{
			Rect rect = contentRect;
			float radius = Mathf.Min(rect.width, rect.height) * 0.5f - _width - 2f;
			if (radius <= 0f)
			{
				return;
			}
			Vector2 center = rect.center;
			Painter2D painter = context.painter2D;
			painter.lineCap = LineCap.Round;
			painter.lineWidth = _width;

			StrokeArc(painter, center, radius, 0f, 0.5f, Faded(_dayColor));
			StrokeArc(painter, center, radius, 0.5f, 1f, Faded(_nightColor));

			bool night = _phase >= 0.5f;
			float segmentStart = night ? 0.5f : 0f;
			if (_phase - segmentStart > 0.002f)
			{
				StrokeArc(painter, center, radius, segmentStart, _phase, night ? _nightColor : _dayColor);
			}

			float angle = AngleOf(_phase) * Mathf.Deg2Rad;
			Vector2 marker = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
			painter.fillColor = _markerColor;
			painter.BeginPath();
			painter.Arc(marker, _width * 1.1f, Angle.Degrees(0f), Angle.Degrees(360f));
			painter.Fill();
		}

		private Color Faded(Color color) => new(color.r, color.g, color.b, color.a * _trackColor.a);

		private static void StrokeArc(Painter2D painter, Vector2 center, float radius, float from, float to, Color color)
		{
			painter.strokeColor = color;
			painter.BeginPath();
			painter.Arc(center, radius, Angle.Degrees(AngleOf(from)), Angle.Degrees(AngleOf(to)));
			painter.Stroke();
		}
	}
}
