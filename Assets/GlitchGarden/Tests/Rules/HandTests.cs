using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class HandTests
    {
        private Garden garden;
        private Layout layout;
        private Hand hand;
        private List<Happening> log;

        [SetUp]
        public void Open()
        {
            garden = new Garden(new Level(5, 100, 3, new Arrival(100f, GlitchKind.Blip)), new Dice(1));
            layout = new Layout(Field.Fit(390, 844), 5);
            hand = new Hand(lane: 2);
            log = new List<Happening>();
        }

        private void Tap(PlantKind card)
        {
            layout.Card(card, out var x, out var y);
            hand.Act(Controls.Tap(x, y), layout, garden, log);
        }

        private void Tap(int lane, int cell)
        {
            layout.Place(lane, cell + 0.5f, out var x, out var y);
            hand.Act(Controls.Tap(x, y), layout, garden, log);
        }

        [Test]
        public void ATapOnACardThenOnACellPlantsIt()
        {
            Tap(PlantKind.Thorn);
            Tap(3, 2);

            var plant = garden.Plants.Single();
            Assert.That((plant.Kind, plant.Lane, plant.Cell), Is.EqualTo((PlantKind.Thorn, 3, 2)));
            Assert.That(garden.Minutes, Is.EqualTo(75));
            Assert.That(log.Select(happening => happening.What), Is.EqualTo(new[] { What.Picked, What.Planted }));
        }

        [Test]
        public void TheFirstPlantIsInTheHandFromTheStart()
        {
            Tap(0, 0);

            Assert.That(garden.Plants.Single().Kind, Is.EqualTo(PlantKind.Sundial));
        }

        [Test]
        public void TheHandKeepsItsPlantForTheNextCell()
        {
            Tap(PlantKind.Thorn);
            Tap(0, 1);
            Tap(1, 1);

            Assert.That(garden.Plants.Select(plant => plant.Kind), Is.EqualTo(new[] { PlantKind.Thorn, PlantKind.Thorn }));
        }

        [Test]
        public void ACardTheLevelDoesNotOfferCannotBePicked()
        {
            Tap(PlantKind.Chime);

            Assert.That(hand.Picked, Is.EqualTo(PlantKind.Sundial));
            Assert.That(log, Is.Empty);
        }

        [Test]
        public void ATapBesideEverythingDoesNothing()
        {
            hand.Act(Controls.Tap(195f, 20f), layout, garden, log);

            Assert.That(garden.Plants, Is.Empty);
            Assert.That(log, Is.Empty);
        }

        [Test]
        public void TheKeysPickMoveAndPlant()
        {
            hand.Act(new Controls(pick: PlantKind.Stone), layout, garden, log);
            hand.Act(new Controls(right: 1), layout, garden, log);
            hand.Act(new Controls(down: -1), layout, garden, log);
            hand.Act(new Controls(plant: true), layout, garden, log);

            var plant = garden.Plants.Single();
            // The hand waits over the middle lane, one cell from home.
            Assert.That((plant.Kind, plant.Lane, plant.Cell), Is.EqualTo((PlantKind.Stone, 3, 2)));
        }

        [Test]
        public void TheKeysCannotLeaveTheGarden()
        {
            for (var i = 0; i < 20; i++) hand.Act(new Controls(right: -1, down: 1), layout, garden, log);

            Assert.That((hand.Lane, hand.Cell), Is.EqualTo((0, 0)));
        }

        [Test]
        public void TheMouseMovesTheHandWithoutPlanting()
        {
            layout.Place(4, 5.5f, out var x, out var y);

            hand.Act(Controls.Over(x, y), layout, garden, log);

            Assert.That((hand.Lane, hand.Cell), Is.EqualTo((4, 5)));
            Assert.That(garden.Plants, Is.Empty);
        }
    }
}
