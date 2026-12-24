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
        public void ALookDrawsEveryScreen([ValueSource(nameof(Looks))] string path, [Values("tall", "wide", "low")] string shape, [Values] bool chinese)
        {
            var look = AssetDatabase.LoadAssetAtPath<Look>(path);
            var (width, height, ratio) = shape == "tall" ? (780, 1688, 2f) : shape == "low" ? (1688, 692, 2f) : (1920, 1080, 1f);
            var session = new Session(new[] { Cast, Cast, Cast, Cast }, Field.Fit(width / ratio, height / ratio), seed: 7, best: 0, calm: false);
            var stage = new Stage(session, chinese ? Words.Zh : Words.En, calm: false) { Touch = shape != "wide" };
            var painter = new Painter(Shader.Find("Kit/Paint"));
            var target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            var name = $"{look.name}-{shape}-{(chinese ? "zh" : "en")}";
            try
            {
                void Shoot(string moment) => Snap(painter, look, stage, target, ratio, $"{name}-{moment}");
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
                session.Halt();
                Shoot("paused");
                stage.Advance(Frame, default, PauseChoice.GoOn);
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

        private static void Snap(Painter painter, Look look, Stage stage, RenderTexture target, float ratio, string name)
        {
            var field = stage.Session.Layout.Field;
            RenderTexture.active = target;
            GL.Clear(true, true, Color.black);
            painter.Paint(View.Fit(target.width, target.height, field.Width, field.Height, ratio), () => look.Draw(painter, stage));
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
