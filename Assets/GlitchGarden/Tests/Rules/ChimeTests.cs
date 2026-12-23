using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class ChimeTests
    {
        private static Plot Row() => new Plot(lanes: 5, arrivals: new Arrival(0f, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk));

        [Test]
        public void AChimeHitsItsOwnLaneAndTheTwoBesideIt()
        {
            var plot = Row();
            plot.Grow(PlantKind.Chime, 1, 6);

            while (plot.Count(What.ChimeRang) == 0) plot.Run(0.01f);

            var health = plot.Garden.Glitches.OrderBy(glitch => glitch.Lane).Select(glitch => glitch.Health);
            Assert.That(health, Is.EqualTo(new[] { 13, 13, 13, 16, 16 }));
        }

        [Test]
        public void AChimeIsSilentWhileNoGlitchIsNear()
        {
            var plot = Row();
            plot.Grow(PlantKind.Chime, 2, 0);

            plot.Run(10f);

            Assert.That(plot.Garden.Glitches.Min(glitch => glitch.At), Is.GreaterThan(4f));
            Assert.That(plot.Count(What.ChimeRang), Is.Zero);
        }

        [Test]
        public void AChimeCanFellSeveralGlitchesAtOnce()
        {
            var plot = new Plot(lanes: 3, arrivals: new Arrival(0f, GlitchKind.Blip, GlitchKind.Blip, GlitchKind.Blip));
            for (var lane = 0; lane < 3; lane++) plot.Grow(PlantKind.Stone, lane, 4);
            plot.Grow(PlantKind.Chime, 1, 3);

            plot.Run(20f);

            Assert.That(plot.Count(What.GlitchDown), Is.EqualTo(3));
            Assert.That(plot.Garden.Outcome, Is.EqualTo(Outcome.Cleared));
        }
    }
}
