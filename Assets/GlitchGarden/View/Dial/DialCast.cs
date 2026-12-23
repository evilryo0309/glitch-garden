using Kit;
using UnityEngine;

namespace GlitchGarden
{
    /// <summary>
    /// The plants and the glitches of the dial look, each drawn around 0, 0 about 28 units wide on every side. Plants are
    /// small instruments in amber. Glitches are stacks of purple bars that slipped, like a picture that did not load.
    /// </summary>
    internal static class DialCast
    {
        /// <param name="aim">Angle of the lane, away from home.</param>
        /// <param name="sinceWork">Seconds since it last fired, rang or paid.</param>
        /// <param name="health">From 0 to 1.</param>
        public static void Plant(Shapes shapes, PlantKind kind, float aim, float sinceWork, float health, Ink ink)
        {
            switch (kind)
            {
                case PlantKind.Sundial:
                    Sundial(shapes, sinceWork / PlantType.Of(kind).Every, ink);
                    return;
                case PlantKind.Thorn:
                    Thorn(shapes, aim, 1f - Curve.Clamp01(sinceWork / 0.2f), ink);
                    return;
                case PlantKind.Stone:
                    Stone(shapes, health, ink);
                    return;
                case PlantKind.Chime:
                    Chime(shapes, sinceWork, ink);
                    return;
            }
        }

        private static void Sundial(Shapes shapes, float full, Ink ink)
        {
            var hand = Dial.Up + Dial.Turn * Curve.Clamp01(full);
            shapes.Disc(0f, 0f, 24f, ink);
            shapes.Disc(0f, 0f, 19f, DialInk.OnNow);
            shapes.Pie(0f, 0f, 16f, Dial.Up, hand, ink);
            for (var i = 0; i < 8; i++) Dial.TickMark(shapes, 0f, 0f, i / 8f * Dial.Turn, 24f, 29f, 4f, ink);
            Dial.TickMark(shapes, 0f, 0f, hand, 0f, 17f, 3f, DialInk.Light);
            shapes.Disc(0f, 0f, 3f, DialInk.Light);
        }

        // A ball of spikes. The light one points down the lane, and kicks back at each shot.
        private static void Thorn(Shapes shapes, float aim, float kick, Ink ink)
        {
            shapes.Push(-Mathf.Cos(aim) * 5f * kick, -Mathf.Sin(aim) * 5f * kick, aim);
            for (var i = 1; i < 10; i++) Spike(shapes, i / 10f * Dial.Turn, 27f, 6f, ink);
            shapes.Disc(0f, 0f, 18f, ink);
            shapes.Disc(0f, 0f, 9f, DialInk.OnNow);
            Spike(shapes, 0f, 33f, 9f, DialInk.Light);
            shapes.Pop();
        }

        private static void Spike(Shapes shapes, float angle, float length, float half, Ink ink)
        {
            shapes.Push(0f, 0f, angle);
            shapes.Poly(ink, length, 0f, 8f, half, 8f, -half);
            shapes.Pop();
        }

        private static readonly float[] StoneRim = { -12f, -26f, 12f, -26f, 26f, -11f, 26f, 13f, 14f, 26f, -13f, 26f, -26f, 12f, -26f, -12f };

        private static void Stone(Shapes shapes, float health, Ink ink)
        {
            shapes.Poly(ink, StoneRim);
            shapes.Push(0f, 0f, 0f, 0.74f);
            shapes.Poly(DialInk.OnNow, StoneRim);
            shapes.Pop();
            shapes.Push(0f, 0f, 0f, 0.58f);
            shapes.Poly(ink, StoneRim);
            shapes.Pop();
            if (health < 0.8f) Crack(shapes, -8f, -25f, -3f, -8f, -12f, 4f);
            if (health < 0.55f) Crack(shapes, 26f, 2f, 9f, 5f, 4f, 16f);
            if (health < 0.3f) Crack(shapes, -20f, 22f, -6f, 9f, 6f, -14f);
        }

        private static void Crack(Shapes shapes, float x1, float y1, float x2, float y2, float x3, float y3)
        {
            shapes.Line(x1, y1, x2, y2, 4f, DialInk.OnNow);
            shapes.Line(x2, y2, x3, y3, 3f, DialInk.OnNow);
        }

        private static void Chime(Shapes shapes, float sinceRing, Ink ink)
        {
            var swing = Mathf.Sin(sinceRing * 26f) * 0.4f * (1f - Curve.Clamp01(sinceRing / 0.8f));
            shapes.Push(0f, -24f, swing);
            shapes.Disc(-swing * 14f, 44f, 6f, DialInk.Light);
            shapes.Disc(0f, 0f, 5f, ink);
            shapes.Pie(0f, 20f, 17f, Mathf.PI, Dial.Turn, ink);
            shapes.Poly(ink, -17f, 19f, 17f, 19f, 25f, 40f, -25f, 40f);
            shapes.Line(-20f, 33f, 20f, 33f, 3f, DialInk.OnNow);
            shapes.Pop();
        }

        private static readonly float[] BlipBars = { 30f, 44f, 50f, 46f, 34f };
        private static readonly float[] BulkBars = { 46f, 58f, 62f, 62f, 62f, 58f, 62f, 54f };
        private static readonly float[] SkipBars = { 14f, 24f, 30f, 26f, 20f, 12f };

        /// <param name="clock">Seconds. A clock that stands still keeps the bars still.</param>
        /// <param name="number">Tells glitches of one kind apart.</param>
        public static void Glitch(Shapes shapes, GlitchKind kind, int health, float clock, int number, bool flash)
        {
            var bars = kind == GlitchKind.Blip ? BlipBars : kind == GlitchKind.Bulk ? BulkBars : SkipBars;
            var height = kind == GlitchKind.Blip ? 10f : kind == GlitchKind.Bulk ? 7.4f : 8f;
            var full = GlitchType.Of(kind).Health;
            var left = Mathf.CeilToInt((float)health * bars.Length / full);
            var beat = Mathf.FloorToInt(clock * 7f) + number * 13;
            var top = -bars.Length * height / 2f;
            for (var i = 0; i < bars.Length; i++)
            {
                var slip = (Curve.Scatter(beat + i, number) - 0.5f) * 9f;
                if (Curve.Scatter(beat, i) > 0.9f) slip *= 2.6f;
                var y = top + i * height;
                // Bars go out from both ends, so the eyes stay to the last.
                if (Place(i, bars.Length) >= left)
                {
                    Bar(shapes, slip * 1.6f, y + height * 0.35f, bars[i] * 0.7f, 2f, DialInk.ThenDark);
                    continue;
                }
                Bar(shapes, slip + 6f, y, bars[i], height, DialInk.ThenDark);
                Bar(shapes, slip, y, bars[i], height - 1f, flash ? DialInk.Light : DialInk.Then);
            }
            Eyes(shapes, kind);
        }

        /// <summary>0 for the bar in the middle, more for the ones further out.</summary>
        private static int Place(int bar, int bars)
        {
            var away = bar - bars / 2;
            return away >= 0 ? away * 2 : -away * 2 - 1;
        }

        private static void Bar(Shapes shapes, float x, float y, float width, float height, Ink ink) =>
            shapes.Poly(ink, x - width / 2f, y, x + width / 2f, y, x + width / 2f, y + height, x - width / 2f, y + height);

        private static void Eyes(Shapes shapes, GlitchKind kind)
        {
            switch (kind)
            {
                case GlitchKind.Blip:
                    Eye(shapes, -9f, -4f, 9f);
                    Eye(shapes, 9f, -4f, 9f);
                    return;
                case GlitchKind.Bulk:
                    Eye(shapes, -14f, -7f, 9f);
                    Eye(shapes, 14f, -7f, 9f);
                    Bar(shapes, 0f, 9f, 30f, 5f, DialInk.Night);
                    return;
                case GlitchKind.Skip:
                    Eye(shapes, 0f, -5f, 11f);
                    return;
            }
        }

        private static void Eye(Shapes shapes, float x, float y, float size)
        {
            float half = size / 2f;
            // Lower at the nose, so it looks cross.
            float left = x > 0f ? y : y - half, right = x > 0f ? y - half : y;
            shapes.Poly(DialInk.Night, x - half, left, x + half, right, x + half, y + half, x - half, y + half);
            shapes.Disc(x, y + size * 0.2f, size * 0.2f, DialInk.Light);
        }
    }
}
