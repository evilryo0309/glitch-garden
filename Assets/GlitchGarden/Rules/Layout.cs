using System;

namespace GlitchGarden
{
    /// <summary>
    /// Where the lanes and the plant cards are on a field. On a desktop home is at the left. On a phone it is at the
    /// bottom, with the cards under it, near the thumb. On a phone held sideways the cards stand in a column at the left.
    /// </summary>
    public sealed class Layout
    {
        private const float WideLane = 84f, WideCell = 88f, WideTop = 306f;
        private const float TallLane = 72f, TallTop = 70f, UnderHome = 186f;
        /// <summary>On a low field: the row for the status over the lanes, the free edge at the right, and where home is.</summary>
        private const float LowTop = 58f, LowEdge = 4f, LowRight = 16f, LowHome = 184f;

        public const float CardWidth = 88f, CardGap = 6f, CardEdge = 8f;

        public readonly Field Field;
        public readonly int Lanes;

        /// <summary>Size of a cell across its lane and along it.</summary>
        public readonly float LaneSize, CellSize;

        /// <summary>The line where the lanes end: an X on a desktop, a Y on a phone.</summary>
        public readonly float Home;

        public float CardHeight => Field.Low ? LowCard : Field.Tall ? 82f : 68f;
        private float LowCard => Math.Min(82f, (Field.Height - CardEdge * 2f + CardGap) / PlantType.Kinds.Count - CardGap);

        /// <summary>The middle of the lanes that run to the right.</summary>
        public float LanesY => Field.Low ? (LowTop + Field.Height - LowEdge) / 2f : WideTop;

        public Layout(Field field, int lanes)
        {
            Field = field;
            Lanes = lanes;
            if (field.Low)
            {
                LaneSize = Math.Min(TallLane, (field.Height - LowTop - LowEdge) / lanes);
                var room = field.Width - LowHome - LowRight;
                CellSize = Math.Min(WideCell, room / Garden.Cells);
                Home = LowHome + (room - CellSize * Garden.Cells) / 2f;
                return;
            }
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
            y = Field.Tall ? Home - at * CellSize : LanesY + across;
        }

        public bool Find(float x, float y, out int lane, out int cell)
        {
            var across = Field.Tall ? x - Field.Width / 2f : y - LanesY;
            var along = Field.Tall ? Home - y : x - Home;
            lane = (int)Math.Floor(across / LaneSize + Lanes / 2f);
            cell = (int)Math.Floor(along / CellSize);
            return lane >= 0 && lane < Lanes && cell >= 0 && cell < Garden.Cells;
        }

        /// <summary>The middle of a card.</summary>
        public void Card(PlantKind kind, out float x, out float y)
        {
            if (Field.Low)
            {
                x = CardEdge + CardWidth / 2f;
                y = CardEdge + CardHeight / 2f + (int)kind * (CardHeight + CardGap);
                return;
            }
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
