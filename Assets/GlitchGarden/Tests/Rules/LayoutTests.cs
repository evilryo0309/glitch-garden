using System;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class LayoutTests
    {
        private static Layout Phone(int lanes = 5) => new Layout(Field.Fit(390, 844), lanes);
        private static Layout Desktop(int lanes = 5) => new Layout(Field.Fit(1920, 1080), lanes);

        [Test]
        public void OnAPhoneGlitchesWalkDownTheScreen()
        {
            var phone = Phone();

            phone.Place(2, 6.5f, out var farX, out var farY);
            phone.Place(2, 0.5f, out var nearX, out var nearY);

            Assert.That(farX, Is.EqualTo(195f).Within(0.01f));
            Assert.That(nearX, Is.EqualTo(farX));
            Assert.That(nearY, Is.GreaterThan(farY + 400f));
        }

        [Test]
        public void OnADesktopGlitchesWalkToTheLeft()
        {
            var desktop = Desktop();

            desktop.Place(2, 6.5f, out var farX, out var farY);
            desktop.Place(2, 0.5f, out var nearX, out var nearY);

            Assert.That(nearY, Is.EqualTo(farY));
            Assert.That(nearX, Is.LessThan(farX - 400f));
        }

        [TestCase(390, 844)]
        [TestCase(390, 700)]
        [TestCase(768, 1024)]
        [TestCase(1920, 1080)]
        [TestCase(1024, 768)]
        [TestCase(2560, 1080)]
        public void EveryCellAndCardIsOnTheFieldAndFoundByATouchInItsMiddle(int width, int height)
        {
            var field = Field.Fit(width, height);
            foreach (var lanes in new[] { 3, 5 })
            {
                var layout = new Layout(field, lanes);
                for (var lane = 0; lane < lanes; lane++)
                for (var cell = 0; cell < Garden.Cells; cell++)
                {
                    layout.Place(lane, cell + 0.5f, out var x, out var y);
                    Assert.That(x, Is.InRange(30f, field.Width - 30f));
                    Assert.That(y, Is.InRange(30f, field.Height - 30f));
                    Assert.That(layout.Find(x, y, out var foundLane, out var foundCell), Is.True);
                    Assert.That((foundLane, foundCell), Is.EqualTo((lane, cell)));
                    Assert.That(layout.CardAt(x, y), Is.Null);
                }
                foreach (PlantKind kind in Enum.GetValues(typeof(PlantKind)))
                {
                    layout.Card(kind, out var x, out var y);
                    Assert.That(x, Is.InRange(Layout.CardWidth / 2f, field.Width - Layout.CardWidth / 2f));
                    Assert.That(layout.CardAt(x, y), Is.EqualTo(kind));
                    Assert.That(layout.Find(x, y, out _, out _), Is.False);
                }
            }
        }

        // Phones held sideways, with and without the bars of the page and of the browser.
        [TestCase(844, 390)]
        [TestCase(844, 346)]
        [TestCase(844, 296)]
        [TestCase(932, 430)]
        [TestCase(667, 331)]
        [TestCase(667, 287)]
        [TestCase(1000, 479)]
        public void OnAPhoneHeldSidewaysEveryCellAndCardIsBigEnoughForAThumb(int width, int height)
        {
            var field = Field.Fit(width, height);
            var pixel = View.Fit(width, height, field.Width, field.Height).Pixel;
            Assert.That((field.Low, field.Tall), Is.EqualTo((true, false)));
            foreach (var lanes in new[] { 3, 5 })
            {
                var layout = new Layout(field, lanes);
                Assert.That(Math.Min(layout.LaneSize, layout.CellSize) / pixel, Is.GreaterThanOrEqualTo(44f));
                Assert.That(Math.Min(Layout.CardWidth, layout.CardHeight) / pixel, Is.GreaterThanOrEqualTo(44f));
                for (var lane = 0; lane < lanes; lane++)
                for (var cell = 0; cell < Garden.Cells; cell++)
                {
                    layout.Place(lane, cell + 0.5f, out var x, out var y);
                    Assert.That(x, Is.InRange(layout.CellSize / 2f, field.Width - layout.CellSize / 2f));
                    Assert.That(y, Is.InRange(layout.LaneSize / 2f, field.Height - layout.LaneSize / 2f));
                    Assert.That(layout.Find(x, y, out var foundLane, out var foundCell), Is.True);
                    Assert.That((foundLane, foundCell), Is.EqualTo((lane, cell)));
                }
                foreach (var kind in PlantType.Kinds)
                {
                    layout.Card(kind, out var x, out var y);
                    Assert.That(x, Is.InRange(Layout.CardWidth / 2f, field.Width - Layout.CardWidth / 2f));
                    Assert.That(layout.CardAt(x, y), Is.EqualTo(kind));
                    Assert.That(layout.Find(x, y + layout.CardHeight / 2f, out _, out _), Is.False, "a card lies on the lanes");
                }
            }
        }

        [TestCase(844, 296)]
        [TestCase(844, 390)]
        [TestCase(667, 287)]
        public void OnAPhoneHeldSidewaysOneUnitIsOnePixel(int width, int height)
        {
            var field = Field.Fit(width, height);

            Assert.That(View.Fit(width, height, field.Width, field.Height).Pixel, Is.EqualTo(1f).Within(0.02f));
        }

        [TestCase(1440, 900)]
        [TestCase(1024, 768)]
        [TestCase(1000, 480)]
        [TestCase(390, 460)]
        public void NoOtherWindowIsLow(int width, int height) => Assert.That(Field.Fit(width, height).Low, Is.False);

        [Test]
        public void ACellOnAPhoneIsWideEnoughForAThumb()
        {
            Phone().Place(1, 0.5f, out var x, out var y);
            Phone().Place(2, 1.5f, out var nextX, out var nextY);

            Assert.That(nextX - x, Is.GreaterThanOrEqualTo(60f));
            Assert.That(y - nextY, Is.GreaterThanOrEqualTo(60f));
        }

        [Test]
        public void ATouchBesideTheGardenFindsNoCell()
        {
            Assert.That(Desktop(3).Find(500f, 110f, out _, out _), Is.False);
            Assert.That(Phone().Find(195f, 30f, out _, out _), Is.False);
        }

        [Test]
        public void TheArrowsMoveTheWayTheyPoint()
        {
            Assert.That(Desktop().Turn(1, 0), Is.EqualTo((0, 1)));
            Assert.That(Desktop().Turn(0, 1), Is.EqualTo((1, 0)));
            Assert.That(Phone().Turn(1, 0), Is.EqualTo((1, 0)));
            Assert.That(Phone().Turn(0, 1), Is.EqualTo((0, -1)));
        }
    }
}
