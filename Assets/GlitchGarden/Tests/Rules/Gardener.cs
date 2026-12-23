using System;
using System.Collections.Generic;
using System.Linq;
using Kit;

namespace GlitchGarden.Tests
{
    /// <summary>A plain player: it acts twice a second, sees only what the screen shows, and plants at most one plant at a time.</summary>
    internal static class Gardener
    {
        private const float Step = 1f / 60f, ActEvery = 0.5f;
        private const int Longest = 240;

        /// <summary>Plays one level to its end.</summary>
        /// <param name="chime">True buys one chime for the middle of the garden, once the sundials pay for it.</param>
        public static Garden Play(Level level, uint seed, bool idle = false, bool chime = false)
        {
            var garden = new Garden(level, new Dice(seed));
            var log = new List<Happening>();
            var sinceAct = 0f;
            while (garden.Outcome == Outcome.Growing && garden.Time < Longest)
            {
                garden.Step(Step, log);
                sinceAct += Step;
                if (idle || sinceAct < ActEvery) continue;
                sinceAct = 0f;
                Act(garden, chime, log);
            }
            return garden;
        }

        private static void Act(Garden garden, bool chime, List<Happening> log)
        {
            var lanes = Enumerable.Range(0, garden.Lanes).ToList();
            var middle = garden.Lanes / 2;
            if (chime && Count(garden, PlantKind.Chime, middle) == 0 && garden.Plants.Count(plant => plant.Kind == PlantKind.Sundial) >= 3)
            {
                Try(garden, PlantKind.Chime, middle, 3, log);
                return;
            }
            // First a thorn for the lane that has the most glitch for each plant that hits it.
            var worst = lanes.OrderByDescending(lane => Threat(garden, lane) / (1 + Guards(garden, lane))).First();
            if (Threat(garden, worst) > 6f * Guards(garden, worst))
            {
                if (garden.Glitches.Any(glitch => glitch.Lane == worst && glitch.Kind == GlitchKind.Bulk) && Count(garden, PlantKind.Thorn, worst) > 0 && Count(garden, PlantKind.Stone, worst) == 0)
                    Try(garden, PlantKind.Stone, worst, 4, log);
                else Try(garden, PlantKind.Thorn, worst, 1, log);
                return;
            }
            var bare = lanes.FindIndex(lane => garden.PlantAt(lane, 0) == null);
            if (bare >= 0) Try(garden, PlantKind.Sundial, bare, 0, log);
            else Try(garden, PlantKind.Thorn, lanes.OrderBy(lane => Count(garden, PlantKind.Thorn, lane)).First(), 1, log);
        }

        private static float Threat(Garden garden, int lane) => garden.Glitches.Where(glitch => glitch.Lane == lane).Sum(glitch => (float)glitch.Health);

        private static int Guards(Garden garden, int lane) =>
            garden.Plants.Count(plant => plant.Kind == PlantKind.Thorn && plant.Lane == lane || plant.Kind == PlantKind.Chime && Math.Abs(plant.Lane - lane) <= 1);

        private static int Count(Garden garden, PlantKind kind, int lane) => garden.Plants.Count(plant => plant.Kind == kind && plant.Lane == lane);

        private static void Try(Garden garden, PlantKind kind, int lane, int from, List<Happening> log)
        {
            if (!garden.Offers(kind) || garden.Minutes < PlantType.Of(kind).Price) return;
            for (var cell = from; cell < Garden.Cells; cell++)
            {
                if (garden.PlantAt(lane, cell) != null) continue;
                garden.Plant(kind, lane, cell, log);
                return;
            }
        }
    }
}
