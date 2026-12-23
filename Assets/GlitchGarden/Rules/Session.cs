using System;
using System.Collections.Generic;
using Kit;

namespace GlitchGarden
{
    /// <summary>A whole visit: the title, the levels in order, the score, and the pause after a hard hit.</summary>
    public sealed class Session
    {
        private const int PointsPerLight = 500;
        private const float Step = 1f / 120f;
        private const float LongestFrame = 0.1f;
        private const float HoldOnDown = 0.03f, HoldOnLightOut = 0.12f;

        private readonly IReadOnlyList<Level> levels;
        private readonly Dice dice;
        private readonly bool calm;
        private readonly HitStop hitStop = new HitStop();
        private readonly List<Happening> happenings = new List<Happening>();

        private Field field;
        private float owed;
        private int scoreAtStart;

        public LevelFlow Flow { get; }
        public ScoreBoard Score { get; }
        public Garden Garden { get; private set; }
        public Layout Layout { get; private set; }
        public Hand Hand { get; private set; }

        /// <summary>What the lights still on are worth when the level is cleared.</summary>
        public int LightsBonus => Garden.Lights * PointsPerLight;

        /// <summary>What happened during the last <see cref="Advance"/>.</summary>
        public IReadOnlyList<Happening> Happenings => happenings;

        /// <param name="calm">True when the player asked the system for reduced motion.</param>
        public Session(IReadOnlyList<Level> levels, Field field, uint seed, int best, bool calm)
        {
            this.levels = levels;
            this.field = field;
            this.calm = calm;
            dice = new Dice(seed);
            Flow = new LevelFlow(levels.Count);
            Score = new ScoreBoard(best);
            Open();
        }

        public void Resize(Field next)
        {
            field = next;
            Layout = new Layout(field, Garden.Lanes);
        }

        public void Advance(float dt, in Controls controls)
        {
            dt = Math.Min(dt, LongestFrame);
            happenings.Clear();
            var before = Flow.Step;
            Flow.Tick(dt);
            if (controls.Pressed) Flow.Press();
            if (Flow.Step != before) Enter();
            else if (Flow.Step == FlowStep.Playing) Hand.Act(controls, Layout, Garden, happenings);
            if (Flow.Step == FlowStep.Playing) Grow(dt);
        }

        private void Enter()
        {
            if (Flow.Step != FlowStep.Playing) return;
            if (Flow.Level == 0) Score.ReturnTo(0);
            else if (Garden.Outcome == Outcome.Lost) Score.ReturnTo(scoreAtStart);
            scoreAtStart = Score.Now;
            Open();
            happenings.Add(new Happening(What.LevelStarted));
        }

        private void Open()
        {
            Garden = new Garden(levels[Flow.Level], dice);
            Layout = new Layout(field, Garden.Lanes);
            Hand = new Hand(Garden.Lanes / 2);
            owed = 0f;
        }

        private void Grow(float dt)
        {
            owed += hitStop.Pass(dt);
            while (owed >= Step && Flow.Step == FlowStep.Playing)
            {
                owed -= Step;
                var from = happenings.Count;
                Garden.Step(Step, happenings);
                for (var i = from; i < happenings.Count; i++) Answer(happenings[i]);
                Judge();
            }
        }

        private void Answer(in Happening happening)
        {
            Score.Add(happening.Points);
            if (calm) return;
            if (happening.What == What.GlitchDown) hitStop.Hold(HoldOnDown);
            if (happening.What == What.LightOut) hitStop.Hold(HoldOnLightOut);
        }

        private void Judge()
        {
            if (Garden.Outcome == Outcome.Lost)
            {
                Flow.Lose();
                happenings.Add(new Happening(What.LevelLost));
            }
            else if (Garden.Outcome == Outcome.Cleared)
            {
                Flow.Clear();
                Score.Add(LightsBonus);
                happenings.Add(new Happening(What.LevelCleared, points: LightsBonus));
            }
        }
    }
}
