using System;
using System.Linq;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class SoundsTests
    {
        [Test]
        public void EverythingThatHappensMakesASound([Values] What what)
        {
            var sound = Sounds.For(what);
            var samples = Synth.Render(sound.Notes, sound.Seconds);

            Assert.That(samples.Max(Math.Abs), Is.InRange(0.03f, 0.95f));
            Assert.That(sound.Notes.Max(note => note.Start + note.Length), Is.LessThanOrEqualTo(sound.Seconds + 1e-4f), "A note is cut off.");
        }

        [Test]
        public void TheMusicLoopsWithoutAClickAndLeavesRoomForTheSounds()
        {
            var music = Synth.Render(Sounds.Music.Notes, Sounds.Music.Seconds, loop: true);

            Assert.That(Math.Abs(music[0] - music[music.Length - 1]), Is.LessThan(0.02f));
            Assert.That(music.Max(Math.Abs), Is.InRange(0.25f, 0.9f));
        }
    }
}
