using System;

namespace GlitchGarden
{
    /// <summary>
    /// Where the lanes and the plant cards are on a field. On a desktop home is at the left. On a phone it is at the
    /// bottom, with the cards under it, near the thumb.
    /// </summary>
    public sealed class Layout
    {
        private const float WideLane = 84f, WideCell = 88f, WideTop = 306f;
        private const float TallLane = 72f, TallTop = 70f, UnderHome = 186f;

        public const float CardWidth = 88f, CardGap = 6f;

        public readonly Field Field;
        public readonly int Lanes;

        /// <summary>Size of a cell across its lane and along it.</summary>
        public readonly float LaneSize, CellSize;

        /// <summary>The line where the lanes end: an X on a desktop, a Y on a phone.</summary>
        public readonly float Home;

        public float CardHeight => Field.Tall ? 82f : 68f;

        public Layout(Field field, int lanes)
        {
            Field = field;
            Lanes = lanes;
            LaneSize = field.Tall ? TallLane : WideLane;
            CellSize = field.Tall ? (field.Height - TallTop - UnderHome) / Garden.Cells : WideCell;
            Home = field.Tall ? field.Height - UnderHome : 120f + (field.Width - 760f) * 0.5f;
        }

        /// <param name="lane">0 for the first lane.</param>
        /// <param name="at">In cells from home.</param>
        public void Place(float lane, float at, out float x, out float y)
        {
            var across = (lane - (Lanes - 1) / 2f) * LaneSize;
            x = Field.Tall ? Field.Width / 2f + across : Home + at * CellSize;
            y = Field.Tall ? Home - at * CellSize : WideTop + across;
        }

        public bool Find(float x, float y, out int lane, out int cell)
        {
            var across = Field.Tall ? x - Field.Width / 2f : y - WideTop;
            var along = Field.Tall ? Home - y : x - Home;
            lane = (int)Math.Floor(across / LaneSize + Lanes / 2f);
            cell = (int)Math.Floor(along / CellSize);
            return lane >= 0 && lane < Lanes && cell >= 0 && cell < Garden.Cells;
        }

        /// <summary>The middle of a card.</summary>
        public void Card(PlantKind kind, out float x, out float y)
        {
            var step = CardWidth + CardGap;
            var first = Field.Tall ? Field.Width / 2f - (PlantType.Kinds.Count - 1) / 2f * step : Home + CardWidth / 2f;
            x = first + (int)kind * step;
            y = Field.Tall ? Field.Height - 50f : 46f;
        }

        public PlantKind? CardAt(float x, float y)
        {
            foreach (var kind in PlantType.Kinds)
            {
                Card(kind, out var middleX, out var middleY);
                if (Math.Abs(x - middleX) <= CardWidth / 2f && Math.Abs(y - middleY) <= CardHeight / 2f) return kind;
            }
            return null;
        }

        /// <summary>The way an arrow key points, as steps in lanes and cells.</summary>
        public (int Lane, int Cell) Turn(int right, int down) => Field.Tall ? (right, -down) : (down, right);
    }
}
