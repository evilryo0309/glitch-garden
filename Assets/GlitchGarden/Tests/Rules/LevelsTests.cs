using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class LevelsTests
    {
        private static readonly int[] EachLevel = Enumerable.Range(0, Levels.All.Count).ToArray();

        [Test]
        public void ThereAreFourLevels() => Assert.That(Levels.All.Count, Is.EqualTo(4));

        [TestCaseSource(nameof(EachLevel))]
        public void APlainPlayerWinsNearlyEveryTime(int level)
        {
            var games = Enumerable.Range(1, 20).Select(seed => Gardener.Play(Levels.All[level], (uint)seed)).ToList();
            var won = games.Count(garden => garden.Outcome == Outcome.Cleared);
            TestContext.Out.WriteLine($"OUT: level {level + 1}: won {won} of 20, lights {games.Average(garden => garden.Lights):0.0}, {games.Average(garden => garden.Time):0} s");

            Assert.That(won, Is.GreaterThanOrEqualTo(18));
        }

        [TestCase(2)]
        [TestCase(3)]
        public void AChimeIsWorthItsPrice(int level)
        {
            int LightsLeft(bool chime) => Enumerable.Range(1, 40).Sum(seed => Gardener.Play(Levels.All[level], (uint)seed, chime: chime).Lights);
            int with = LightsLeft(true), without = LightsLeft(false);
            TestContext.Out.WriteLine($"OUT: chime level {level + 1}: {with} lights with it, {without} without");

            Assert.That(with, Is.GreaterThan(without));
        }

        [TestCaseSource(nameof(EachLevel))]
        public void APlayerWhoDoesNothingLoses(int level)
        {
            for (uint seed = 1; seed <= 5; seed++)
                Assert.That(Gardener.Play(Levels.All[level], seed, idle: true).Outcome, Is.EqualTo(Outcome.Lost));
        }

        [TestCaseSource(nameof(EachLevel))]
        public void AnArrivalNeverNeedsMoreLanesThanThereAre(int level)
        {
            Assert.That(Levels.All[level].Arrivals.Max(arrival => arrival.Glitches.Count), Is.LessThanOrEqualTo(Levels.All[level].Lanes));
        }

        [Test]
        public void EachLevelBringsMoreGlitchThanTheOneBefore()
        {
            var weights = Levels.All.Select(level => level.Arrivals.Sum(arrival => arrival.Glitches.Sum(kind => GlitchType.Of(kind).Health)));
            Assert.That(weights, Is.Ordered.Ascending);
        }
    }
}
