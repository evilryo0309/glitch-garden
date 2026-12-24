using System.Collections.Generic;
using Kit;

namespace GlitchGarden
{
    /// <summary>All a look needs to draw one frame: the session, and what recent moments still show.</summary>
    public sealed class Stage
    {
        /// <summary>The year of the first version. The dial shows it on the title.</summary>
        public const int FirstYear = 2018;

        private const float KeepEffects = 1.7f, ProgressFor = 0.7f, ShakeFor = 0.28f;

        private readonly Moments<Happening> effects = new Moments<Happening>(KeepEffects);
        private readonly Glide progress = new Glide(ProgressFor);
        private float sinceShock = ShakeFor;

        public readonly Session Session;
        public readonly Words Words;
        /// <summary>True when the player asked the system for reduced motion.</summary>
        public readonly bool Calm;

        /// <summary>The number on the dial: the minutes to spend.</summary>
        public readonly Odometer Digits = new Odometer(FirstYear);

        /// <summary>Seconds since the page opened. It never stops for a hit.</summary>
        public float Clock { get; private set; }

        /// <summary>True for a player who uses a finger, false for one with keys or a mouse.</summary>
        public bool Touch { get; set; }
        /// <summary>The line that explains the controls this player has.</summary>
        public string HowTo => Touch ? Words.HowToTouch : Words.HowToKeys;
        public bool Muted { get; set; }
        /// <summary>The button on the pause screen that a finger is on.</summary>
        public PauseChoice? PauseDown { get; set; }

        public IReadOnlyList<Moment<Happening>> Effects => effects.All;

        /// <summary>Share of the level's glitches that are gone, from 0 to 1.</summary>
        public float Progress => progress.Now;

        /// <summary>1 right after a light went out, 0 once the screen is still again.</summary>
        public float Shake
        {
            get
            {
                var left = Calm ? 0f : 1f - Curve.Clamp01(sinceShock / ShakeFor);
                return left * left;
            }
        }

        public Stage(Session session, Words words, bool calm)
        {
            Session = session;
            Words = words;
            Calm = calm;
        }

        public void Advance(float dt, in Controls controls, PauseChoice? choice = null)
        {
            Session.Advance(dt, controls, choice);
            if (Session.Pause.IsOn) return;

            Clock += dt;
            sinceShock += dt;
            effects.Tick(dt);
            progress.Tick(dt);
            Digits.Tick(dt);
            if (choice == PauseChoice.StartAgain || choice == PauseChoice.Title) ForgetHits();

            foreach (var happening in Session.Happenings)
            {
                effects.Add(happening);
                if (happening.What == What.LightOut) sinceShock = 0f;
            }
            progress.To(Session.Garden.Progress);
            Digits.Show(Session.Flow.Step == FlowStep.Title ? FirstYear : Session.Garden.Minutes);
        }

        private void ForgetHits()
        {
            effects.Clear();
            sinceShock = ShakeFor;
        }
    }
}
