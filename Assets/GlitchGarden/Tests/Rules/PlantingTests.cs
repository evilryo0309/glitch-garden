using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class PlantingTests
    {
        [TestCase(PlantKind.Sundial, 15)]
        [TestCase(PlantKind.Thorn, 25)]
        [TestCase(PlantKind.Stone, 20)]
        [TestCase(PlantKind.Chime, 40)]
        public void APlantCostsItsPrice(PlantKind kind, int price)
        {
            var plot = new Plot(minutes: 100);

            Assert.That(plot.Grow(kind, 2, 3), Is.True);

            Assert.That(plot.Garden.Minutes, Is.EqualTo(100 - price));
            var plant = plot.Garden.Plants.Single();
            Assert.That((plant.Kind, plant.Lane, plant.Cell), Is.EqualTo((kind, 2, 3)));
            Assert.That(plot.Log.Single().What, Is.EqualTo(What.Planted));
        }

        [Test]
        public void TheLastMinutesCanBeSpent()
        {
            var plot = new Plot(minutes: 25);

            Assert.That(plot.Grow(PlantKind.Thorn, 0, 0), Is.True);

            Assert.That(plot.Garden.Minutes, Is.Zero);
        }

        [Test]
        public void APlantThatCostsTooMuchIsRefused()
        {
            var plot = new Plot(minutes: 24);

            Assert.That(plot.Grow(PlantKind.Thorn, 0, 0), Is.False);

            Assert.That(plot.Garden.Minutes, Is.EqualTo(24));
            Assert.That(plot.Garden.Plants, Is.Empty);
            Assert.That(plot.Log.Single().What, Is.EqualTo(What.Refused));
        }

        [Test]
        public void ACellHoldsOnePlant()
        {
            var plot = new Plot(minutes: 100);
            plot.Grow(PlantKind.Stone, 1, 1);

            Assert.That(plot.Grow(PlantKind.Thorn, 1, 1), Is.False);

            Assert.That(plot.Garden.Plants.Single().Kind, Is.EqualTo(PlantKind.Stone));
            Assert.That(plot.Garden.Minutes, Is.EqualTo(80));
        }

        [TestCase(-1, 0)]
        [TestCase(5, 0)]
        [TestCase(0, -1)]
        [TestCase(0, 7)]
        public void NothingGrowsOutsideTheGarden(int lane, int cell)
        {
            var plot = new Plot(minutes: 100);

            Assert.That(plot.Grow(PlantKind.Stone, lane, cell), Is.False);

            Assert.That(plot.Garden.Minutes, Is.EqualTo(100));
        }

        [Test]
        public void APlantTheLevelDoesNotOfferIsRefused()
        {
            var plot = new Plot(minutes: 100, plants: 2);

            Assert.That(plot.Grow(PlantKind.Thorn, 0, 0), Is.True);
            Assert.That(plot.Grow(PlantKind.Stone, 0, 1), Is.False);
        }
    }
}
