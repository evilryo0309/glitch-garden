using System;
using System.Collections.Generic;
using System.Linq;
using Kit;

namespace GlitchGarden
{
    public enum Outcome { Growing, Cleared, Lost }

    /// <summary>
    /// One level from its first plant to its end. It knows nothing about Unity, the screen or the clock on the wall.
    /// A place in a lane is counted in cells from home.
    /// </summary>
    public sealed class Garden
    {
        public const int Cells = 7;
        public const int AllLights = 3;

        /// <summary>How near a glitch gets to a plant before it stops to bite.</summary>
        internal const float BiteFrom = 0.7f;

        private readonly Level level;
        private readonly Dice dice;
        private readonly List<Plant> plants = new List<Plant>();
        private readonly List<Glitch> glitches = new List<Glitch>();
        private readonly List<Shot> shots = new List<Shot>();
        private readonly int[] visits;
        private readonly int total;

        private int arrived, gone;
        private float earned;

        public Outcome Outcome { get; private set; }
        public float Time { get; private set; }
        public int Lanes => level.Lanes;
        public int Minutes { get; private set; }
        /// <summary>The lamps at home. Each glitch that gets there puts one out.</summary>
        public int Lights { get; private set; } = AllLights;

        public IReadOnlyList<Plant> Plants => plants;
        public IReadOnlyList<Glitch> Glitches => glitches;
        public IReadOnlyList<Shot> Shots => shots;

        /// <summary>Share of the level's glitches that came and went, from 0 to 1.</summary>
        public float Progress => (float)gone / total;

        public Garden(Level level, Dice dice)
        {
            this.level = level;
            this.dice = dice;
            Minutes = level.Minutes;
            visits = new int[level.Lanes];
            total = level.Arrivals.Sum(arrival => arrival.Glitches.Count);
        }

        /// <returns>False when it refused.</returns>
        public bool Plant(PlantKind kind, int lane, int cell, List<Happening> log)
        {
            var price = PlantType.Of(kind).Price;
            var allowed = Outcome == Outcome.Growing && Offers(kind) && Holds(lane, cell) && PlantAt(lane, cell) == null && Minutes >= price;
            log.Add(new Happening(allowed ? What.Planted : What.Refused, lane, cell + 0.5f));
            if (!allowed) return false;
            Minutes -= price;
            plants.Add(new Plant(kind, lane, cell));
            return true;
        }

        public bool Offers(PlantKind kind) => (int)kind < level.Plants;

        public Plant PlantAt(int lane, int cell) => plants.Find(plant => plant.Lane == lane && plant.Cell == cell);

        private bool Holds(int lane, int cell) => lane >= 0 && lane < Lanes && cell >= 0 && cell < Cells;

        public void Step(float dt, List<Happening> log)
        {
            if (Outcome != Outcome.Growing) return;
            Time += dt;
            Earn(dt);
            Arrive();
            foreach (var plant in plants) Work(plant, dt, log);
            MoveShots(dt, log);
            foreach (var glitch in glitches) Walk(glitch, dt, log);
            GetHome(log);
            if (Outcome == Outcome.Growing && gone == total) Outcome = Outcome.Cleared;
        }

        private void Earn(float dt)
        {
            earned += dt;
            if (earned < 1f) return;
            earned -= 1f;
            Minutes++;
        }

        private void Arrive()
        {
            while (arrived < level.Arrivals.Count && level.Arrivals[arrived].Time <= Time)
            {
                var taken = new HashSet<int>();
                foreach (var kind in level.Arrivals[arrived].Glitches)
                {
                    var lane = PickLane(taken);
                    taken.Add(lane);
                    visits[lane]++;
                    glitches.Add(new Glitch(kind, lane));
                }
                arrived++;
            }
        }

        /// <summary>A lane at random from the ones with the fewest visits, so no lane is left alone and none is flooded.</summary>
        private int PickLane(ICollection<int> taken)
        {
            var free = Enumerable.Range(0, Lanes).Where(lane => !taken.Contains(lane)).ToList();
            var fewest = free.Min(lane => visits[lane]);
            var quiet = free.Where(lane => visits[lane] == fewest).ToList();
            return quiet[dice.Pick(quiet.Count)];
        }

        private void Work(Plant plant, float dt, List<Happening> log)
        {
            plant.Age += dt;
            plant.SinceWork += dt;
            plant.SinceBitten += dt;
            if (plant.SinceWork < plant.Type.Every) return;
            switch (plant.Kind)
            {
                case PlantKind.Sundial:
                    Minutes += PlantType.SundialMinutes;
                    log.Add(new Happening(What.MinutesMade, plant.Lane, plant.At));
                    break;
                case PlantKind.Thorn when glitches.Exists(glitch => glitch.Lane == plant.Lane && glitch.At > plant.At && glitch.At <= Cells):
                    shots.Add(new Shot(plant.Lane, plant.At));
                    log.Add(new Happening(What.ThornFired, plant.Lane, plant.At));
                    break;
                case PlantKind.Chime when glitches.Exists(plant.Reaches):
                    log.Add(new Happening(What.ChimeRang, plant.Lane, plant.At));
                    foreach (var glitch in glitches.FindAll(plant.Reaches)) Hurt(glitch, PlantType.ChimeHits, log);
                    break;
                default:
                    return;
            }
            plant.SinceWork = 0f;
        }

        private void MoveShots(float dt, List<Happening> log)
        {
            for (var i = shots.Count - 1; i >= 0; i--)
            {
                var shot = shots[i] = shots[i].Moved(dt);
                var hit = glitches.Find(glitch => glitch.Lane == shot.Lane && Math.Abs(glitch.At - shot.At) <= Glitch.Radius);
                if (hit != null) Hurt(hit, 1, log);
                if (hit != null || shot.At > Cells + 0.5f) shots.RemoveAt(i);
            }
        }

        private void Hurt(Glitch glitch, int hits, List<Happening> log)
        {
            glitch.Health -= hits;
            glitch.SinceHit = 0f;
            if (glitch.Health > 0)
            {
                log.Add(new Happening(What.GlitchHit, glitch.Lane, glitch.At));
                return;
            }
            log.Add(new Happening(What.GlitchDown, glitch.Lane, glitch.At, glitch.Type.Points));
            glitches.Remove(glitch);
            gone++;
        }

        private void Walk(Glitch glitch, float dt, List<Happening> log)
        {
            glitch.SinceHit += dt;
            if (glitch.JumpTo is float landing)
            {
                glitch.At = Math.Max(landing, glitch.At - Glitch.JumpPace * dt);
                if (glitch.At <= landing) glitch.JumpTo = null;
                return;
            }
            var ahead = plants.Find(plant => plant.Lane == glitch.Lane && glitch.At > plant.At && glitch.At - plant.At <= BiteFrom);
            if (ahead == null)
            {
                glitch.SinceBite = 0f;
                glitch.At -= glitch.Type.Pace * dt;
            }
            else if (glitch.CanJump) Jump(glitch, ahead, log);
            else Bite(glitch, ahead, dt, log);
        }

        private static void Jump(Glitch glitch, Plant over, List<Happening> log)
        {
            glitch.CanJump = false;
            glitch.JumpTo = over.At - Glitch.LandsBehind;
            log.Add(new Happening(What.GlitchJumped, glitch.Lane, glitch.At));
        }

        private void Bite(Glitch glitch, Plant plant, float dt, List<Happening> log)
        {
            glitch.SinceBite += dt;
            if (glitch.SinceBite < Glitch.BiteEvery) return;
            glitch.SinceBite = 0f;
            plant.Health -= glitch.Type.Bite;
            plant.SinceBitten = 0f;
            log.Add(new Happening(plant.Health > 0 ? What.PlantBitten : What.PlantDown, plant.Lane, plant.At));
            if (plant.Health <= 0) plants.Remove(plant);
        }

        private void GetHome(List<Happening> log)
        {
            for (var i = glitches.Count - 1; i >= 0; i--)
            {
                if (glitches[i].At > 0f) continue;
                Lights--;
                log.Add(new Happening(What.LightOut, glitches[i].Lane));
                glitches.RemoveAt(i);
                gone++;
                if (Lights > 0) continue;
                Outcome = Outcome.Lost;
                return;
            }
        }
    }
}
