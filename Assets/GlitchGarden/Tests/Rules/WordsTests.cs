using System.Linq;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class WordsTests
    {
        private static readonly Words[] Languages = { Words.Zh, Words.En };

        [TestCaseSource(nameof(Languages))]
        public void EveryLevelHasANameAndALineAboutWhatIsNew(Words words)
        {
            Assert.That(words.LevelNames.Count(name => name.Length > 0), Is.EqualTo(Levels.All.Count));
            Assert.That(words.LevelNews.Count(line => line.Length > 0), Is.EqualTo(Levels.All.Count));
        }

        [TestCaseSource(nameof(Languages))]
        public void EveryPlantHasAName(Words words) => Assert.That(words.PlantNames.Count(name => name.Length > 0), Is.EqualTo(4));
    }
}
