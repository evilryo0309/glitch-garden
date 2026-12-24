using System;

namespace GlitchGarden
{
    /// <summary>The size of the drawing, in the units of the style sheet: 960 x 540 on a desktop, 390 x 844 on a
    /// phone, and the pixels of the page on a phone held sideways. Y points down.</summary>
    public readonly struct Field
    {
        private const float WideHeight = 540f, NarrowestWide = 760f, WidestWide = 1200f;
        private const float TallWidth = 390f, ShortestTall = 760f, TallestTall = 844f;
        /// <summary>A wide window with fewer pixels than this is a phone held sideways.</summary>
        private const float LowUnder = 480f;
        private const float LowestLow = 280f, NarrowestLow = 640f;

        public readonly bool Tall;
        /// <summary>True on a phone held sideways, where the lanes and the cards need every pixel of the height.</summary>
        public readonly bool Low;
        public readonly float Width, Height;

        private Field(float width, float height, bool tall = false, bool low = false)
        {
            Tall = tall;
            Low = low;
            Width = width;
            Height = height;
        }

        /// <summary>The field that fills a window of this shape, or comes closest to it.</summary>
        /// <param name="pixelWidth">In pixels of the page, not of the screen.</param>
        public static Field Fit(float pixelWidth, float pixelHeight)
        {
            var shape = pixelWidth / pixelHeight;
            if (shape >= 1f && pixelHeight < LowUnder)
            {
                var low = Math.Max(LowestLow, pixelHeight);
                return new Field(Math.Clamp(low * shape, NarrowestLow, WidestWide), low, low: true);
            }
            if (shape >= 1f) return new Field(Math.Clamp(WideHeight * shape, NarrowestWide, WidestWide), WideHeight);
            var height = Math.Clamp(TallWidth / shape, ShortestTall, TallestTall);
            return new Field(Math.Max(TallWidth, height * shape), height, tall: true);
        }
    }
}
