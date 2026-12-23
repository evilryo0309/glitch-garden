using System;

namespace GlitchGarden
{
    /// <summary>The size of the drawing, in the units of the style sheet: 960 x 540 on a desktop, 390 x 844 on a phone. Y points down.</summary>
    public readonly struct Field
    {
        private const float WideHeight = 540f, NarrowestWide = 760f, WidestWide = 1200f;
        private const float TallWidth = 390f, ShortestTall = 760f, TallestTall = 844f;

        public readonly bool Tall;
        public readonly float Width, Height;

        private Field(bool tall, float width, float height)
        {
            Tall = tall;
            Width = width;
            Height = height;
        }

        /// <summary>The field that fills a window of this shape, or comes closest to it.</summary>
        public static Field Fit(float pixelWidth, float pixelHeight)
        {
            var shape = pixelWidth / pixelHeight;
            if (shape >= 1f) return new Field(false, Math.Clamp(WideHeight * shape, NarrowestWide, WidestWide), WideHeight);
            var height = Math.Clamp(TallWidth / shape, ShortestTall, TallestTall);
            return new Field(true, Math.Max(TallWidth, height * shape), height);
        }
    }
}
