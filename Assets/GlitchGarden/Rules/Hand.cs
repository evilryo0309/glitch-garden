using System;
using System.Collections.Generic;

namespace GlitchGarden
{
    /// <summary>The plant the player holds, and the cell it is over.</summary>
    public sealed class Hand
    {
        public PlantKind Picked { get; private set; }
        public int Lane { get; private set; }
        public int Cell { get; private set; } = 1;

        public Hand(int lane = 0) => Lane = lane;

        public void Act(in Controls controls, Layout layout, Garden garden, List<Happening> log)
        {
            if (controls.Pick is PlantKind wanted) Pick(wanted, garden, log);
            var (lanes, cells) = layout.Turn(controls.Right, controls.Down);
            Lane = Math.Clamp(Lane + lanes, 0, garden.Lanes - 1);
            Cell = Math.Clamp(Cell + cells, 0, Garden.Cells - 1);

            var onCell = true;
            if (controls.Pointer is (float x, float y))
            {
                if (controls.Tapped && layout.CardAt(x, y) is PlantKind card) Pick(card, garden, log);
                onCell = layout.Find(x, y, out var lane, out var cell);
                if (onCell) (Lane, Cell) = (lane, cell);
            }
            if (controls.Plant || controls.Tapped && onCell) garden.Plant(Picked, Lane, Cell, log);
        }

        private void Pick(PlantKind kind, Garden garden, List<Happening> log)
        {
            if (!garden.Offers(kind)) return;
            Picked = kind;
            log.Add(new Happening(What.Picked));
        }
    }
}
