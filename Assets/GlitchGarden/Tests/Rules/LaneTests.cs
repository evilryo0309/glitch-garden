using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class LaneTests
    {
        [Test]
        public void AThornHoldsItsFireWhileItsLaneIsEmpty()
        {
            var plot = new Plot(lanes: 1, arrivals: new Arrival(30f, GlitchKind.Blip));
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(30f);

            Assert.That(plot.Count(What.ThornFired), Is.Zero);
        }

        [Test]
        public void AThornIgnoresAGlitchInAnotherLane()
        {
            var plot = new Plot(lanes: 2, arrivals: new Arrival(0f, GlitchKind.Blip));
            plot.Run(0.1f);
            var other = 1 - plot.Garden.Glitches.Single().Lane;
            plot.Grow(PlantKind.Thorn, other, 0);

            plot.Run(15f);

            Assert.That(plot.Count(What.ThornFired), Is.Zero);
        }

        [Test]
        public void AThornIgnoresAGlitchThatIsPastIt()
        {
            var plot = Plot.With(GlitchKind.Blip);
            plot.Run(12f);
            plot.Grow(PlantKind.Thorn, 0, 6);

            plot.Run(5f);

            Assert.That(plot.Garden.Glitches.Single().At, Is.LessThan(5f));
            Assert.That(plot.Count(What.ThornFired), Is.Zero);
        }

        [Test]
        public void TheFifthHitFellsABlip()
        {
            var plot = Plot.With(GlitchKind.Blip);
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(15f);

            Assert.That(plot.Count(What.GlitchHit), Is.EqualTo(4));
            var down = plot.Log.Single(happening => happening.What == What.GlitchDown);
            Assert.That(down.Points, Is.EqualTo(100));
            Assert.That(plot.Garden.Glitches, Is.Empty);
        }

        [Test]
        public void AShotStopsAtTheFirstGlitch()
        {
            var plot = new Plot(lanes: 1, arrivals: new[] { new Arrival(0f, GlitchKind.Blip), new Arrival(4f, GlitchKind.Blip) });
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(7f);

            Assert.That(plot.Count(What.GlitchHit), Is.GreaterThan(1));
            Assert.That(plot.Garden.Glitches.Select(glitch => glitch.Health), Is.EqualTo(new[] { 5 - plot.Count(What.GlitchHit), 5 }));
        }

        [Test]
        public void TheLevelIsWonWhenTheLastGlitchFalls()
        {
            var plot = new Plot(lanes: 1, arrivals: new[] { new Arrival(0f, GlitchKind.Blip), new Arrival(20f, GlitchKind.Blip) });
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(19f);
            Assert.That(plot.Count(What.GlitchDown), Is.EqualTo(1));
            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Growing));
            Assert.That(plot.Garden.Progress, Is.EqualTo(0.5f));

            plot.Run(20f);
            Assert.That(plot.Count(What.GlitchDown), Is.EqualTo(2));
            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Cleared));
            Assert.That(plot.Garden.Lights, Is.EqualTo(3));
        }

        [Test]
        public void ALevelWithALightOutCanStillBeWon()
        {
            var plot = new Plot(lanes: 1, arrivals: new[] { new Arrival(0f, GlitchKind.Blip), new Arrival(30f, GlitchKind.Blip) });
            plot.Run(29f);
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(20f);

            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Cleared));
            Assert.That(plot.Garden.Lights, Is.EqualTo(2));
        }
    }
}
