using System;
using System.Collections.Generic;
using FootballLegacy.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace FootballLegacy.Editor.MatchLab
{
    internal sealed class MatchPitch : VisualElement
    {
        private const float LengthMm = 105000, WidthMm = 68000, Padding = 20;
        private static readonly Color Chalk = new Color32(194, 234, 214, 174);
        private static readonly Color Vision = new Color32(102, 244, 223, 210);
        private static readonly Color Target = new Color32(255, 216, 90, 255);
        private static readonly Color Mark = new Color32(255, 141, 122, 255);
        private static readonly Color Aim = new Color32(214, 192, 255, 255);
        private readonly Button[] markers = new Button[22];
        private readonly VisualElement ball;
        private MatchFrame frame;
        private int selected = -1;
        private bool vision, targets, marking, offside, aim;
        private Rect field;
        private float scale;

        public MatchPitch(Action<int> select)
        {
            AddToClassList("pitch");
            for (int i = 0; i < markers.Length; i++)
            {
                int index = i;
                var marker = new Button(() => select(index)) { name = "player-" + i };
                marker.AddToClassList("marker");
                Add(marker);
                markers[i] = marker;
            }
            ball = new VisualElement { name = "football", pickingMode = PickingMode.Ignore };
            Add(ball);
            RegisterCallback<GeometryChangedEvent>(_ => PositionMarkers());
            generateVisualContent += context => Paint(context.painter2D);
        }

        internal static Color TeamColor(PlayerFrame p) => new Color32((byte)(p.Color >> 24),
            (byte)(p.Color >> 16), (byte)(p.Color >> 8), (byte)p.Color);

        internal static bool Rated(PlayerFrame p) => p.Active && p.Options[(int)p.Action] > -1000;

        internal static float HalfAngle(PlayerFrame p)
        {
            var length = new Vector2(p.LookX, p.LookY).magnitude;
            return Mathf.Acos(Mathf.Clamp(p.ViewCos / Mathf.Max(1, length), -1, 1)) * Mathf.Rad2Deg;
        }

        public void ShowLayers(bool vision, bool targets, bool marking, bool offside, bool aim)
        {
            this.vision = vision;
            this.targets = targets;
            this.marking = marking;
            this.offside = offside;
            this.aim = aim;
            MarkDirtyRepaint();
        }

        public void Display(MatchFrame next, int index, IReadOnlyList<string> names)
        {
            bool changed = selected != index;
            selected = index;
            frame = next;
            foreach (var p in frame.Players)
            {
                var marker = markers[p.Index];
                marker.style.display = p.Active ? DisplayStyle.Flex : DisplayStyle.None;
                marker.EnableInClassList("selected", p.Index == selected);
                marker.text = p.Number.ToString();
                marker.tooltip = names[p.Index];
                var color = TeamColor(p);
                marker.style.backgroundColor = color;
                marker.style.color = color.linear.grayscale > 0.18f ? Color.black : Color.white;
            }
            if (changed)
            {
                markers[selected].BringToFront();
                ball.BringToFront();
            }
            PositionMarkers();
        }

        private Vector2 Point(float x, float y) => field.position + new Vector2(x, y) * scale;
        private Vector2 Point(PlayerFrame p) => Point(p.X, p.Y);

        private void PositionMarkers()
        {
            if (frame == null) return;
            var area = contentRect;
            scale = Mathf.Min((area.width - 2 * Padding) / LengthMm, (area.height - 2 * Padding) / WidthMm);
            if (!(scale > 0)) return;
            var size = new Vector2(LengthMm, WidthMm) * scale;
            field = new Rect(area.center - size * .5f, size);
            foreach (var p in frame.Players)
            {
                var center = Point(p);
                markers[p.Index].style.left = center.x - 12;
                markers[p.Index].style.top = center.y - 12;
            }
            var location = Point(frame.BallX, frame.BallY);
            // Den Ball auf dem Trikot am Rand zeigen, damit die Rückennummer frei bleibt.
            if (frame.Owner >= 0 && (location - Point(frame.Players[frame.Owner])).sqrMagnitude < 64)
                location += new Vector2(8, 8);
            ball.style.left = location.x - 5;
            ball.style.top = location.y - 5;
            MarkDirtyRepaint();
        }

        private void Paint(Painter2D ink)
        {
            if (frame == null || !(scale > 0)) return;
            PitchLines(ink);
            var focus = frame.Players[selected];
            if (vision && focus.Active) Sight(ink, focus);
            if (offside)
            {
                // Verschiedene Strichlängen unterscheiden die Seiten auch ohne Farbe.
                Dash(ink, Point(frame.HomeOffsideX, 0), Point(frame.HomeOffsideX, WidthMm),
                    new Color32(253, 244, 165, 255), 9, 2);
                Dash(ink, Point(frame.AwayOffsideX, 0), Point(frame.AwayOffsideX, WidthMm),
                    new Color32(150, 207, 255, 255), 4, 2);
            }
            foreach (var p in frame.Players)
            {
                if (!p.Active) continue;
                bool chosen = p.Index == selected;
                var from = Point(p);
                if (marking && p.Mark >= 0 && frame.Players[p.Mark].Active)
                    Dash(ink, from, Point(frame.Players[p.Mark]), chosen ? Mark : (Color)new Color32(255, 141, 122, 145),
                        5, chosen ? 3 : 1.4f);
                if (targets)
                {
                    var to = Point(p.TargetX, p.TargetY);
                    var color = chosen ? Target : (Color)new Color32(255, 216, 90, 123);
                    Line(ink, from, to, color, chosen ? 2.5f : 1);
                    if ((to - from).sqrMagnitude > 144) Circle(ink, to, chosen ? 4 : 2, color, true);
                }
            }
            if (aim && Rated(focus))
            {
                var end = Point(focus.AimX, focus.AimY);
                Dash(ink, Point(focus), end, Aim, 7, 2.5f);
                Circle(ink, end, 6, Aim);
            }
        }

        private void PitchLines(Painter2D ink)
        {
            for (int i = 0; i < 10; i++)
            {
                var grass = i % 2 == 0 ? new Color32(27, 83, 69, 255) : new Color32(30, 91, 75, 255);
                Box(ink, Point(i * 10500, 0), Point(i * 10500 + 10500, WidthMm), grass, true);
            }
            Box(ink, field.min, field.max, Chalk);
            Line(ink, Point(52500, 0), Point(52500, WidthMm), Chalk);
            Circle(ink, field.center, 9150 * scale, Chalk);
            Circle(ink, field.center, 2, Chalk, true);
            foreach (int side in new[] { 0, 1 })
            {
                float goal = side * LengthMm;
                int direction = side == 0 ? 1 : -1;
                Box(ink, Point(goal, 13840), Point(goal + direction * 16500, 54160), Chalk);
                Box(ink, Point(goal, 24840), Point(goal + direction * 5500, 43160), Chalk);
                Box(ink, Point(goal, 30340), Point(goal - direction * 2000, 37660), Chalk);
                var spot = Point(goal + direction * 11000, 34000);
                Circle(ink, spot, 2, Chalk, true);
                float center = side * 180;
                ink.BeginPath();
                ink.Arc(spot, 9150 * scale, Angle.Degrees(center - 53), Angle.Degrees(center + 53));
                Stroke(ink, Chalk, 1);
            }
        }

        // Sichtkegel ohne künstliche Reichweite. Die beiden Randstrahlen und alle
        // dazwischenliegenden Feldecken begrenzen genau den sichtbaren Ausschnitt.
        private void Sight(Painter2D ink, PlayerFrame p)
        {
            var eye = Point(p);
            float half = HalfAngle(p);
            float start = Mathf.Atan2(p.LookY, p.LookX) * Mathf.Rad2Deg - half;
            var first = Boundary(start);
            var last = Boundary(start + half * 2);
            var corners = new List<(float angle, Vector2 point)>(4);
            Include(field.min);
            Include(new Vector2(field.xMax, field.yMin));
            Include(field.max);
            Include(new Vector2(field.xMin, field.yMax));
            corners.Sort((a, b) => a.angle.CompareTo(b.angle));
            ink.BeginPath();
            ink.MoveTo(eye);
            ink.LineTo(first);
            foreach (var corner in corners) ink.LineTo(corner.point);
            ink.LineTo(last);
            ink.ClosePath();
            ink.fillColor = new Color32(102, 244, 223, 36);
            ink.Fill();
            Line(ink, eye, first, Vision);
            Line(ink, eye, last, Vision);
            Line(ink, eye, eye + new Vector2(p.LookX, p.LookY).normalized * 23, Vision, 3);

            void Include(Vector2 point)
            {
                Vector2 delta = point - eye;
                float angle = Mathf.Repeat(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg - start, 360);
                if (angle > 0 && angle < 2 * half) corners.Add((angle, point));
            }

            Vector2 Boundary(float angle)
            {
                float dx = Mathf.Cos(angle * Mathf.Deg2Rad), dy = Mathf.Sin(angle * Mathf.Deg2Rad);
                float x = Mathf.Abs(dx) < 1e-6f ? float.PositiveInfinity :
                    ((dx > 0 ? field.xMax : field.xMin) - eye.x) / dx;
                float y = Mathf.Abs(dy) < 1e-6f ? float.PositiveInfinity :
                    ((dy > 0 ? field.yMax : field.yMin) - eye.y) / dy;
                return eye + new Vector2(dx, dy) * Mathf.Min(x, y);
            }
        }

        private static void Box(Painter2D ink, Vector2 a, Vector2 b, Color color, bool filled = false)
        {
            ink.BeginPath();
            ink.MoveTo(a);
            ink.LineTo(new Vector2(b.x, a.y));
            ink.LineTo(b);
            ink.LineTo(new Vector2(a.x, b.y));
            ink.ClosePath();
            if (filled) { ink.fillColor = color; ink.Fill(); }
            else Stroke(ink, color, 1);
        }

        private static void Circle(Painter2D ink, Vector2 center, float radius, Color color, bool filled = false)
        {
            ink.BeginPath();
            ink.Arc(center, radius, Angle.Degrees(0), Angle.Degrees(360));
            ink.ClosePath();
            if (filled) { ink.fillColor = color; ink.Fill(); }
            else Stroke(ink, color, 1.4f);
        }

        private static void Dash(Painter2D ink, Vector2 a, Vector2 b, Color color, float dash, float width)
        {
            float length = Vector2.Distance(a, b);
            if (length < .01f) return;
            var unit = (b - a) / length;
            ink.BeginPath();
            for (float d = 0; d < length; d += dash + 4)
            {
                ink.MoveTo(a + d * unit);
                ink.LineTo(a + Mathf.Min(length, d + dash) * unit);
            }
            Stroke(ink, color, width);
        }

        private static void Line(Painter2D ink, Vector2 a, Vector2 b, Color color, float width = 1)
        {
            if ((a - b).sqrMagnitude < .01f) return;
            ink.BeginPath();
            ink.MoveTo(a);
            ink.LineTo(b);
            Stroke(ink, color, width);
        }

        private static void Stroke(Painter2D ink, Color color, float width)
        {
            ink.strokeColor = color;
            ink.lineWidth = width;
            ink.Stroke();
        }
    }
}
