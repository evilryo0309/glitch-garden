using System;
using System.IO;
using System.Linq;
using Kit;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GlitchGarden.Tests
{
    /// <summary>Plays a whole game with each look and draws every screen into Logs/looks, so a new look can be seen without a build.</summary>
    public sealed class LookTests
    {
        private const float Frame = 1f / 60f;

        private static readonly string[] Looks = AssetDatabase.FindAssets("t:Look").Select(AssetDatabase.GUIDToAssetPath).ToArray();

        // The last level with all plants and a little of each glitch, so one game shows the whole cast.
        private static readonly Level Cast = new Level(5, 400, 4,
            new Arrival(0f, GlitchKind.Blip, GlitchKind.Bulk, GlitchKind.Skip),
            new Arrival(4f, GlitchKind.Blip, GlitchKind.Skip),
            new Arrival(9f, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk, GlitchKind.Bulk));

        [Test]
        public void ALookDrawsEveryScreen([ValueSource(nameof(Looks))] string path, [Values] bool tall, [Values] bool chinese)
        {
            var look = AssetDatabase.LoadAssetAtPath<Look>(path);
            var (width, height) = tall ? (780, 1688) : (1920, 1080);
            var session = new Session(new[] { Cast, Cast, Cast, Cast }, Field.Fit(width, height), seed: 7, best: 0, calm: false);
            var stage = new Stage(session, chinese ? Words.Zh : Words.En, calm: false) { Touch = tall };
            var painter = new Painter(Shader.Find("Kit/Paint"));
            var target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            var name = $"{look.name}-{(tall ? "tall" : "wide")}-{(chinese ? "zh" : "en")}";
            try
            {
                void Shoot(string moment) => Snap(painter, look, stage, target, $"{name}-{moment}");
                void Run(float seconds)
                {
                    for (var left = seconds; left > 0f; left -= Frame) stage.Advance(Frame, default);
                }
                void Grow(PlantKind kind, int lane, int cell)
                {
                    stage.Advance(Frame, new Controls(pick: kind));
                    session.Layout.Place(lane, cell + 0.5f, out var x, out var y);
                    stage.Advance(Frame, Controls.Tap(x, y));
                }

                Run(1f);
                Shoot("title");
                stage.Advance(Frame, new Controls(plant: true));
                Run(0.25f);
                Shoot("opening");
                Run(1.5f);
                Shoot("started");
                Run(2f);
                Shoot("howto");
                for (var lane = 0; lane < 5; lane++) Grow(PlantKind.Sundial, lane, 0);
                foreach (var lane in new[] { 1, 3 }) Grow(PlantKind.Thorn, lane, 1);
                Grow(PlantKind.Chime, 2, 3);
                foreach (var lane in new[] { 0, 2, 4 }) Grow(PlantKind.Stone, lane, 4);
                while (session.Score.Now == 0) stage.Advance(Frame, default);
                Run(0.2f);
                Shoot("kill");
                while (session.Garden.Plants.All(plant => plant.Kind != PlantKind.Stone || plant.Health > 14)) stage.Advance(Frame, default);
                Shoot("bitten");
                while (session.Garden.Lights == 3) stage.Advance(Frame, default);
                Run(0.2f);
                Shoot("light");
                while (session.Flow.Step == FlowStep.Playing) stage.Advance(Frame, default);
                Run(1.5f);
                Shoot("lost");

                Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Lost));
            }
            finally
            {
                painter.Dispose();
                target.Release();
            }
        }

        [Test]
        public void OnAPhoneTheLevelNameStandsClearOfTheLightsAndTheScore([ValueSource(nameof(Looks))] string path, [Values] bool chinese,
            [Values(1, 2, 3, 4)] int level, [Values("780x1688", "720x1600")] string screen)
        {
            const int highestScore = 16750;
            const float clear = 8f;
            var size = screen.Split('x').Select(int.Parse).ToArray();
            var empty = new Level(5, 0, 4);
            var levels = Enumerable.Repeat(empty, level - 1).Append(Levels.All[level - 1]).ToArray();
            var session = new Session(levels, Field.Fit(size[0], size[1]), seed: 7, best: 0, calm: true);
            session.Advance(Frame, new Controls(plant: true));
            while (session.Flow.Level < level - 1) session.Advance(Frame, default);
            session.Score.Add(highestScore - session.Score.Now);
            var stage = new Stage(session, chinese ? Words.Zh : Words.En, calm: true) { Touch = true };
            var painter = new Painter(Shader.Find("Kit/Paint"));
            var target = new RenderTexture(size[0], size[1], 0, RenderTextureFormat.ARGB32);
            try
            {
                Snap(painter, AssetDatabase.LoadAssetAtPath<Look>(path), stage, target, $"top-row-{screen}-{(chinese ? "zh" : "en")}-{level}");

                var row = TopRow(painter);
                Assert.That(row.Length, Is.EqualTo(3), "the lights, the level name and the score");
                Assert.That(row[1].Start - row[0].End, Is.GreaterThanOrEqualTo(clear), "from the lights to the level name");
                Assert.That(row[2].Start - row[1].End, Is.GreaterThanOrEqualTo(clear), "from the level name to the score");
            }
            finally
            {
                painter.Dispose();
                target.Release();
            }
        }

        /// <summary>From where to where the amber lights and each text reach along the top of the screen, from left to right.</summary>
        private static (float Start, float End)[] TopRow(Painter painter)
        {
            const int solid = 0;
            var (shapes, bottom, amber) = (painter.Shapes, painter.View.Top + 60f, DialInk.Now);
            return shapes.Batches
                .Select(batch => shapes.Triangles.GetRange(batch.Start, batch.Count).Select(corner => shapes.Vertices[corner])
                    .Where(v => v.Y < bottom && (batch.Material != solid || (v.Ink.R, v.Ink.G, v.Ink.B) == (amber.R, amber.G, amber.B)))
                    .Select(v => v.X).ToArray())
                .Where(across => across.Length > 0)
                .Select(across => (Start: across.Min(), End: across.Max()))
                .OrderBy(part => part.Start).ToArray();
        }

        private static void Snap(Painter painter, Look look, Stage stage, RenderTexture target, string name)
        {
            var field = stage.Session.Layout.Field;
            RenderTexture.active = target;
            GL.Clear(true, true, Color.black);
            painter.Paint(View.Fit(target.width, target.height, field.Width, field.Height), () => look.Draw(painter, stage));
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            RenderTexture.active = null;
            Directory.CreateDirectory("Logs/looks");
            File.WriteAllBytes($"Logs/looks/{name}.png", picture.EncodeToPNG());

            var colors = picture.GetPixels32().Distinct().Take(20).Count();
            UnityEngine.Object.DestroyImmediate(picture);
            Assert.That(colors, Is.EqualTo(20), $"{name} is close to empty");
            Assert.That(painter.Shapes.Vertices.Any(v => float.IsNaN(v.X) || float.IsNaN(v.Y)), Is.False, name);
        }
    }
}
