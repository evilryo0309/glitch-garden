using System.Collections.Generic;
using System.Linq;
using Kit;

namespace GlitchGarden.Tests
{
    /// <summary>A small garden for one test, and a record of what happened in it.</summary>
    internal sealed class Plot
    {
        private const float Step = 1f / 120f;

        public readonly Garden Garden;
        public readonly List<Happening> Log = new List<Happening>();

        public Plot(int minutes = 500, int plants = 4, int lanes = 5, params Arrival[] arrivals)
        {
            Garden = new Garden(new Level(lanes, minutes, plants, arrivals), new Dice(1));
        }

        /// <summary>One lane, and one glitch that sets out at once.</summary>
        public static Plot With(GlitchKind kind) => new Plot(lanes: 1, arrivals: new Arrival(0f, kind));

        public bool Grow(PlantKind kind, int lane, int cell) => Garden.Plant(kind, lane, cell, Log);

        public void Run(float seconds)
        {
            for (var step = 0; step < seconds / Step; step++) Garden.Step(Step, Log);
        }

        public int Count(What what) => Log.Count(happening => happening.What == what);
    }
}
