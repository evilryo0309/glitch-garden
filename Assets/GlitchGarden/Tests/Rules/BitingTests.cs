using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class BitingTests
    {
        [Test]
        public void AGlitchStopsAtAPlantAndBitesIt()
        {
            var plot = Plot.With(GlitchKind.Blip);
            plot.Grow(PlantKind.Stone, 0, 3);

            plot.Run(20f);

            Assert.That(plot.Garden.Glitches.Single().At, Is.EqualTo(4.2f).Within(0.02f));
            Assert.That(plot.Garden.Plants.Single().Health, Is.EqualTo(30 - plot.Count(What.PlantBitten)));
            Assert.That(plot.Count(What.PlantBitten), Is.InRange(8, 10));
        }

        [Test]
        public void APlantInTheNextLaneStopsNobody()
        {
            var plot = new Plot(lanes: 2, arrivals: new Arrival(0f, GlitchKind.Blip));
            plot.Run(0.1f);
            plot.Grow(PlantKind.Stone, 1 - plot.Garden.Glitches.Single().Lane, 3);

            plot.Run(15f);

            Assert.That(plot.Garden.Glitches.Single().At, Is.LessThan(3f));
        }

        [TestCase(PlantKind.Sundial, 4)]
        [TestCase(PlantKind.Thorn, 5)]
        [TestCase(PlantKind.Stone, 30)]
        [TestCase(PlantKind.Chime, 6)]
        public void APlantFallsAtItsLastBiteAndTheGlitchWalksOn(PlantKind kind, int bites)
        {
            var plot = new Plot(lanes: 1, arrivals: new[] { new Arrival(0f, GlitchKind.Bulk), new Arrival(300f, GlitchKind.Blip) });
            // Close to home, so a thorn has no time to fell it.
            plot.Run(28f);
            plot.Grow(kind, 0, 0);

            plot.Run(60f);

            // A bulk bites for three.
            Assert.That(plot.Count(What.PlantBitten), Is.EqualTo((bites + 2) / 3 - 1));
            Assert.That(plot.Count(What.PlantDown), Is.EqualTo(1));
            Assert.That(plot.Garden.Plants, Is.Empty);
            Assert.That(plot.Garden.Lights, Is.EqualTo(2));
        }

        [Test]
        public void ABulkTakesSixteenHitsAndPaysMore()
        {
            var plot = Plot.With(GlitchKind.Bulk);
            plot.Grow(PlantKind.Thorn, 0, 0);

            plot.Run(40f);

            Assert.That(plot.Count(What.GlitchHit), Is.EqualTo(15));
            Assert.That(plot.Log.Single(happening => happening.What == What.GlitchDown).Points, Is.EqualTo(300));
        }

        [Test]
        public void ASkipJumpsOverOnePlantAndStopsAtTheNext()
        {
            var plot = Plot.With(GlitchKind.Skip);
            plot.Grow(PlantKind.Stone, 0, 5);
            plot.Grow(PlantKind.Stone, 0, 2);

            plot.Run(20f);

            Assert.That(plot.Count(What.GlitchJumped), Is.EqualTo(1));
            Assert.That(plot.Garden.PlantAt(0, 5).Health, Is.EqualTo(30));
            Assert.That(plot.Garden.PlantAt(0, 2).Health, Is.LessThan(30));
            Assert.That(plot.Garden.Glitches.Single().At, Is.EqualTo(3.2f).Within(0.02f));
        }

        [Test]
        public void ASkipLandsAtOnceBehindThePlantItJumped()
        {
            var plot = Plot.With(GlitchKind.Skip);
            plot.Grow(PlantKind.Stone, 0, 5);
            while (plot.Count(What.GlitchJumped) == 0) plot.Run(0.01f);

            Assert.That(plot.Garden.Glitches.Single().Jump, Is.EqualTo(0f).Within(0.05f));
            plot.Run(0.3f);
            Assert.That(plot.Garden.Glitches.Single().Jump, Is.EqualTo(0.5f).Within(0.05f));

            plot.Run(0.4f);
            Assert.That(plot.Garden.Glitches.Single().At, Is.InRange(4.7f, 5f));
            Assert.That(plot.Garden.Glitches.Single().Jump, Is.Zero);
        }
    }
}
