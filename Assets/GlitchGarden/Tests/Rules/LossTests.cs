using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class LossTests
    {
        [Test]
        public void AGlitchSetsOutAtItsTimeFromBeyondTheLastCell()
        {
            var plot = new Plot(arrivals: new Arrival(5f, GlitchKind.Blip));

            plot.Run(4.9f);
            Assert.That(plot.Garden.Glitches, Is.Empty);

            plot.Run(0.2f);
            Assert.That(plot.Garden.Glitches.Single().At, Is.InRange(7.5f, 8f));
        }

        [Test]
        public void GlitchesOfOneArrivalTakeDifferentLanes()
        {
            var plot = new Plot(lanes: 3, arrivals: new Arrival(0f, GlitchKind.Blip, GlitchKind.Blip, GlitchKind.Blip));

            plot.Run(1f);

            Assert.That(plot.Garden.Glitches.Select(glitch => glitch.Lane), Is.EquivalentTo(new[] { 0, 1, 2 }));
        }

        [Test]
        public void AGlitchThatWalksHomePutsOutALight()
        {
            var plot = new Plot(arrivals: new[] { new Arrival(0f, GlitchKind.Blip), new Arrival(200f, GlitchKind.Blip) });
            Assert.That(plot.Garden.Lights, Is.EqualTo(3));

            plot.Run(60f);

            Assert.That(plot.Garden.Lights, Is.EqualTo(2));
            Assert.That(plot.Garden.Glitches, Is.Empty);
            Assert.That(plot.Count(What.LightOut), Is.EqualTo(1));
            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Growing));
        }

        [Test]
        public void TheThirdLightOutLosesTheLevel()
        {
            var walk = Enumerable.Range(0, 4).Select(i => new Arrival(i * 3f, GlitchKind.Blip)).ToArray();
            var plot = new Plot(arrivals: walk);

            plot.Run(60f);

            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Lost));
            Assert.That(plot.Garden.Lights, Is.Zero);
            Assert.That(plot.Count(What.LightOut), Is.EqualTo(3));
        }

        [Test]
        public void ALostGardenTakesNoMorePlants()
        {
            var walk = Enumerable.Range(0, 3).Select(i => new Arrival(i, GlitchKind.Blip)).ToArray();
            var plot = new Plot(minutes: 100, arrivals: walk);
            plot.Run(60f);
            var minutes = plot.Garden.Minutes;

            Assert.That(plot.Grow(PlantKind.Thorn, 0, 0), Is.False);

            Assert.That(plot.Garden.Minutes, Is.EqualTo(minutes));
        }
    }
}
