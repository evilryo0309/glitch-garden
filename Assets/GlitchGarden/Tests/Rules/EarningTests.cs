using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class EarningTests
    {
        private static readonly Arrival Later = new Arrival(500f, GlitchKind.Blip);

        [Test]
        public void EverySecondEarnsAMinute()
        {
            var plot = new Plot(minutes: 0, arrivals: Later);

            plot.Run(10.5f);

            Assert.That(plot.Garden.Minutes, Is.EqualTo(10));
        }

        [Test]
        public void ASundialEarnsFiveMoreEveryEightSeconds()
        {
            var plot = new Plot(minutes: 15, arrivals: Later);
            plot.Grow(PlantKind.Sundial, 0, 0);

            plot.Run(7.5f);
            Assert.That(plot.Garden.Minutes, Is.EqualTo(7));

            plot.Run(9f);
            Assert.That(plot.Garden.Minutes, Is.EqualTo(16 + 2 * 5));
            Assert.That(plot.Count(What.MinutesMade), Is.EqualTo(2));
        }
    }
}
