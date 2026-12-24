using System.Linq;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class StageTests
    {
        private const float Frame = 1f / 60f;
        private static readonly Controls Press = new Controls(plant: true);

        private static Stage Open(bool calm = false)
        {
            var level = new Level(1, 50, 2, new Arrival(0f, GlitchKind.Blip), new Arrival(200f, GlitchKind.Blip));
            return new Stage(new Session(new[] { level }, Field.Fit(1920, 1080), seed: 1, best: 0, calm), Words.En, calm);
        }

        [Test]
        public void TheDialShowsTheYearOnTheTitleAndRollsToTheMinutes()
        {
            var stage = Open();
            Assert.That(stage.Digits.Now, Is.EqualTo(2018));

            stage.Advance(Frame, Press);

            Assert.That((stage.Digits.Before, stage.Digits.Now), Is.EqualTo((2018, 50)));
            Assert.That(stage.Digits.Share, Is.LessThan(1f));
        }

        [TestCase(true, "Tap a plant, then tap a cell")]
        [TestCase(false, "Click a plant, then a cell. Or keys: 1-4, arrows, space")]
        public void ThePlayerReadsHowToPlayWithWhatIsAtHand(bool touch, string howTo)
        {
            var stage = Open();
            stage.Touch = touch;

            Assert.That(stage.HowTo, Is.EqualTo(howTo));
        }

        [TestCase(false, 1f)]
        [TestCase(true, 0f)]
        public void ALightThatGoesOutShakesTheScreenUnlessThePlayerAskedForCalm(bool calm, float shake)
        {
            var stage = Open(calm);
            stage.Advance(Frame, Press);
            while (stage.Session.Garden.Lights == 3) stage.Advance(Frame, default);

            Assert.That(stage.Shake, Is.EqualTo(shake));
            Assert.That(stage.Effects.Single(effect => effect.What.What == What.LightOut).Age, Is.Zero);

            for (var i = 0; i < 180; i++) stage.Advance(Frame, default);
            Assert.That(stage.Shake, Is.Zero);
            Assert.That(stage.Effects, Is.Empty);
        }

        [Test]
        public void TheHandOfTheDialGlidesToTheShareOfGlitchesGone()
        {
            var stage = Open();
            stage.Advance(Frame, Press);
            Assert.That(stage.Progress, Is.Zero);
            while (stage.Session.Garden.Lights == 3) stage.Advance(Frame, default);

            for (var i = 0; i < 60; i++) stage.Advance(Frame, default);

            Assert.That(stage.Progress, Is.EqualTo(0.5f).Within(0.01f));
        }

        [Test]
        public void NothingMovesBehindThePauseScreen()
        {
            var stage = Open();
            stage.Advance(Frame, Press);
            while (stage.Session.Garden.Lights == 3) stage.Advance(Frame, default);
            var (clock, age, shake) = (stage.Clock, stage.Effects[0].Age, stage.Shake);

            stage.Session.Halt();
            for (var i = 0; i < 60; i++) stage.Advance(Frame, default);

            Assert.That((stage.Clock, stage.Effects[0].Age, stage.Shake), Is.EqualTo((clock, age, shake)));
        }

        [Test]
        public void ALevelThatStartsAgainShowsNoOldHits()
        {
            var stage = Open();
            stage.Advance(Frame, Press);
            while (stage.Session.Garden.Lights == 3) stage.Advance(Frame, default);

            stage.Session.Halt();
            stage.Advance(Frame, default, PauseChoice.StartAgain);

            Assert.That(stage.Effects.Select(effect => effect.What.What), Is.EqualTo(new[] { What.LevelStarted }));
            Assert.That(stage.Shake, Is.Zero);
        }
    }
}
