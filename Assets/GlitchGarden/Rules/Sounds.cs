using System.Collections.Generic;
using Kit;

namespace GlitchGarden
{
    /// <summary>All sound in the game, written as notes. No sound file is needed.</summary>
    public static class Sounds
    {
        private static readonly IReadOnlyDictionary<What, Sound> All = new Dictionary<What, Sound>
        {
            [What.Picked] = new Sound(0.07f, new Note(Timbre.Triangle, 0f, 0.06f, 880f, volume: 0.16f)),
            [What.Planted] = new Sound(0.3f,
                new Note(Timbre.Sine, 0f, 0.14f, 150f, 70f, 0.5f),
                new Note(Timbre.Noise, 0f, 0.05f, 1800f, volume: 0.18f),
                new Note(Timbre.Triangle, 0.06f, 0.22f, 587.3f, 659.3f, 0.2f)),
            [What.Refused] = new Sound(0.2f,
                new Note(Timbre.Square, 0f, 0.08f, 150f, volume: 0.1f),
                new Note(Timbre.Square, 0.1f, 0.09f, 130f, volume: 0.1f)),
            [What.MinutesMade] = new Sound(0.3f,
                new Note(Timbre.Sine, 0f, 0.12f, 1174.7f, volume: 0.12f),
                new Note(Timbre.Sine, 0.08f, 0.2f, 1568f, volume: 0.12f)),
            [What.ThornFired] = new Sound(0.09f, new Note(Timbre.Triangle, 0f, 0.08f, 760f, 380f, 0.1f)),
            [What.ChimeRang] = new Sound(0.9f,
                new Note(Timbre.Sine, 0f, 0.88f, 587.3f, volume: 0.26f),
                new Note(Timbre.Sine, 0f, 0.6f, 1480f, volume: 0.1f),
                new Note(Timbre.Sine, 0f, 0.35f, 2217f, volume: 0.06f)),
            [What.GlitchHit] = new Sound(0.07f, new Note(Timbre.Noise, 0f, 0.05f, 5200f, volume: 0.12f), new Note(Timbre.Square, 0f, 0.05f, 420f, 300f, 0.05f)),
            [What.GlitchDown] = new Sound(0.4f,
                new Note(Timbre.Square, 0f, 0.04f, 520f, volume: 0.1f),
                new Note(Timbre.Square, 0.05f, 0.04f, 520f, volume: 0.1f),
                new Note(Timbre.Square, 0.1f, 0.12f, 390f, 90f, 0.12f),
                new Note(Timbre.Sine, 0f, 0.26f, 200f, 55f, 0.4f),
                new Note(Timbre.Triangle, 0.1f, 0.28f, 880f, volume: 0.12f)),
            [What.GlitchJumped] = new Sound(0.3f, new Note(Timbre.Triangle, 0f, 0.28f, 260f, 780f, 0.2f)),
            [What.PlantBitten] = new Sound(0.12f, new Note(Timbre.Noise, 0f, 0.05f, 900f, volume: 0.22f), new Note(Timbre.Noise, 0.06f, 0.05f, 700f, volume: 0.16f)),
            [What.PlantDown] = new Sound(0.45f,
                new Note(Timbre.Noise, 0f, 0.3f, 1300f, 250f, 0.3f),
                new Note(Timbre.Triangle, 0f, 0.42f, 392f, 110f, 0.26f)),
            [What.LightOut] = new Sound(0.8f,
                new Note(Timbre.Noise, 0f, 0.4f, 1000f, 150f, 0.36f),
                new Note(Timbre.Sine, 0f, 0.75f, 190f, 38f, 0.55f)),
            [What.LevelStarted] = new Sound(0.7f,
                new Note(Timbre.Triangle, 0f, 0.14f, 587.3f, volume: 0.18f),
                new Note(Timbre.Triangle, 0.14f, 0.14f, 740f, volume: 0.18f),
                new Note(Timbre.Triangle, 0.28f, 0.4f, 880f, volume: 0.22f)),
            [What.LevelCleared] = new Sound(1.2f,
                new Note(Timbre.Triangle, 0f, 0.3f, 587.3f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.12f, 0.3f, 740f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.24f, 0.3f, 880f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.36f, 0.8f, 1174.7f, volume: 0.24f),
                new Note(Timbre.Sine, 0.36f, 0.8f, 293.7f, volume: 0.22f)),
            [What.LevelLost] = new Sound(1.5f,
                new Note(Timbre.Triangle, 0.3f, 0.35f, 440f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.55f, 0.35f, 349.2f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.8f, 0.68f, 233.1f, volume: 0.26f)),
        };

        public static readonly Sound Music = Compose();

        public static Sound For(What what) => All[what];

        /// <summary>Eight bars for a music box over the tick of a clock. At the end of every fourth bar one note gets stuck, like a glitch.</summary>
        private static Sound Compose()
        {
            const float beat = 0.6f, eighth = beat / 2f;
            const int steps = 8;
            // D Bm G A D F#m G A, as the bass note and three notes above it.
            var chords = new[]
            {
                new[] { 73.4f, 440f, 587.3f, 740f }, new[] { 61.7f, 493.9f, 587.3f, 740f },
                new[] { 98f, 493.9f, 587.3f, 784f }, new[] { 110f, 440f, 554.4f, 659.3f },
                new[] { 73.4f, 440f, 587.3f, 880f }, new[] { 92.5f, 440f, 554.4f, 740f },
                new[] { 98f, 493.9f, 587.3f, 784f }, new[] { 110f, 440f, 554.4f, 659.3f },
            };
            var tune = new[] { 3, 1, 2, 1, 3, 2, 1, 2 };
            var notes = new List<Note>();
            for (var bar = 0; bar < chords.Length; bar++)
            for (var step = 0; step < steps; step++)
            {
                var at = (bar * steps + step) * eighth;
                var chord = chords[bar];
                if (step == 0 || step == 5) notes.Add(new Note(Timbre.Triangle, at, 0.5f, chord[0] * 2f, volume: 0.32f));
                if (step % 2 == 0) notes.Add(new Note(Timbre.Noise, at, 0.02f, step % 4 == 0 ? 6500f : 4000f, volume: 0.08f));
                if (bar % 4 == 3 && step >= 6)
                {
                    for (var i = 0; i < 4; i++) notes.Add(new Note(Timbre.Square, at + i * eighth / 4f, 0.05f, chord[3], volume: 0.05f));
                    continue;
                }
                notes.Add(new Note(Timbre.Sine, at, 0.28f, chord[tune[step]], volume: step % 4 == 0 ? 0.18f : 0.12f));
                if (step == 0) notes.Add(new Note(Timbre.Sine, at, 0.55f, chord[3] * 2f, volume: 0.05f));
            }
            return new Sound(chords.Length * steps * eighth, notes.ToArray());
        }
    }
}
