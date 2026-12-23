using System.Collections.Generic;

namespace GlitchGarden
{
    /// <summary>Glitches that set out together, each in its own lane.</summary>
    public readonly struct Arrival
    {
        /// <summary>Seconds after the level began.</summary>
        public readonly float Time;
        public readonly IReadOnlyList<GlitchKind> Glitches;

        public Arrival(float time, params GlitchKind[] glitches)
        {
            Time = time;
            Glitches = glitches;
        }
    }

    public sealed class Level
    {
        public readonly int Lanes;
        /// <summary>What the player can spend at the start.</summary>
        public readonly int Minutes;
        /// <summary>How many kinds of plant the level offers, in the order of <see cref="PlantKind"/>.</summary>
        public readonly int Plants;
        public readonly IReadOnlyList<Arrival> Arrivals;

        public Level(int lanes, int minutes, int plants, params Arrival[] arrivals)
        {
            Lanes = lanes;
            Minutes = minutes;
            Plants = plants;
            Arrivals = arrivals;
        }
    }

    public static class Levels
    {
        private const GlitchKind Blip = GlitchKind.Blip, Bulk = GlitchKind.Bulk, Skip = GlitchKind.Skip;

        public static readonly IReadOnlyList<Level> All = new[]
        {
            new Level(lanes: 3, minutes: 50, plants: 2,
                new Arrival(8f, Blip),
                new Arrival(18f, Blip),
                new Arrival(27f, Blip),
                new Arrival(36f, Blip, Blip),
                new Arrival(46f, Blip),
                new Arrival(53f, Blip, Blip),
                new Arrival(62f, Blip, Blip, Blip)),

            new Level(lanes: 5, minutes: 60, plants: 3,
                new Arrival(8f, Blip),
                new Arrival(16f, Blip),
                new Arrival(24f, Blip, Blip),
                new Arrival(33f, Bulk),
                new Arrival(43f, Blip, Blip),
                new Arrival(52f, Bulk, Blip),
                new Arrival(62f, Blip, Blip, Blip),
                new Arrival(72f, Bulk, Blip, Blip)),

            new Level(lanes: 5, minutes: 70, plants: 4,
                new Arrival(8f, Blip),
                new Arrival(15f, Skip),
                new Arrival(22f, Blip, Blip),
                new Arrival(30f, Skip, Skip),
                new Arrival(38f, Bulk, Blip),
                new Arrival(46f, Skip, Skip, Skip),
                new Arrival(54f, Blip, Blip, Blip, Blip),
                new Arrival(63f, Bulk, Skip, Skip),
                new Arrival(72f, Blip, Blip, Blip, Skip, Skip)),

            new Level(lanes: 5, minutes: 80, plants: 4,
                new Arrival(7f, Blip, Blip),
                new Arrival(15f, Skip, Blip),
                new Arrival(23f, Bulk),
                new Arrival(30f, Skip, Skip, Blip),
                new Arrival(38f, Bulk, Blip),
                new Arrival(46f, Blip, Blip, Blip),
                new Arrival(53f, Bulk, Skip, Skip),
                new Arrival(61f, Skip, Skip, Blip),
                new Arrival(70f, Bulk, Bulk, Blip, Blip, Blip),
                new Arrival(76f, Skip, Skip, Skip, Skip)),
        };
    }
}
