using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GlitchGarden.Tests
{
    /// <summary>Draws the screens with words at the sizes of real windows, and reads where the look puts the words and how large.</summary>
    public sealed class ReadingTests
    {
        private const float Frame = 1f / 60f;
        // A space has nothing in it, but the font gives it a box of two pixels.
        private const float SpaceBox = 2.5f;
        private const int HighestScore = 16750;
        /// <summary>Half of the drawing on a corner button, without the empty edge around it.</summary>
        private const float Icon = 13f;

        private static readonly string[] Looks = AssetDatabase.FindAssets("t:Look").Select(AssetDatabase.GUIDToAssetPath).ToArray();

        private static readonly (int Width, int Height)[] Windows =
        {
            (1440, 900), (1024, 768), (768, 1024),
            // Phones, with and without the bars of the page and of the browser.
            (390, 844), (360, 740), (390, 664), (360, 596),
            (844, 390), (844, 346), (844, 296), (932, 430), (667, 287),
        };

        public enum Moment { Title, News, HowTo, Cleared, Lost, Won }

        private static readonly Level Empty = new Level(5, 0, 4);
        private static readonly Level Deadly = new Level(5, 0, 4,
            new Arrival(0f, GlitchKind.Blip, GlitchKind.Blip, GlitchKind.Blip), new Arrival(1f, GlitchKind.Blip, GlitchKind.Blip, GlitchKind.Blip));

        private RenderTexture target;
        private Painter painter;

        [SetUp]
        public void OpenPainter()
        {
            painter = new Painter(Shader.Find("Kit/Paint"));
            target = new RenderTexture(16, 16, 0, RenderTextureFormat.ARGB32);
            RenderTexture.active = target;
        }

        [TearDown]
        public void ClosePainter()
        {
            RenderTexture.active = null;
            painter.Dispose();
            target.Release();
        }

        [Test]
        public void EveryLineOverTheGardenHasRoom(
            [ValueSource(nameof(Looks))] string path, [ValueSource(nameof(Windows))] (int, int) window, [Values] Moment moment, [Values] bool chinese)
        {
            var (layout, view, words) = Draw(path, window, PlayTo(moment, window, chinese));
            var lines = LinesOf(words.Where(box => moment == Moment.Title ? !InPlanet(box, layout.Field) : InGarden(box, layout)));

            Assert.That(lines.Count, Is.EqualTo(LinesAt(moment, layout.Field)), "two lines run into each other");
            Assert.That(lines.Min(line => line.xMin), Is.GreaterThan(view.Left + 8f * view.Pixel), "cut on the left");
            Assert.That(lines.Max(line => line.xMax), Is.LessThan(view.Right - 8f * view.Pixel), "cut on the right");
            Assert.That(lines[0].yMin, Is.GreaterThan(view.Top + 8f * view.Pixel), "cut at the top");
        }

        [Test]
        public void TheWordsInTheTopRowStandClearOfEachOther([ValueSource(nameof(Looks))] string path,
            [ValueSource(nameof(Windows))] (int, int) window, [Values(1, 2, 3, 4)] int level, [Values] bool chinese)
        {
            const float clear = 4f;
            var stage = PlayTo(Moment.HowTo, window, chinese, level);
            stage.Session.Score.Add(HighestScore - stage.Session.Score.Now);
            var (layout, view, _) = Draw(path, window, stage);

            var row = TopRow(layout);
            var pause = Rect.MinMaxRect(Corner.X(view, CornerButton.Pause) - Icon * view.Unit, view.Top, view.Right, Corner.Y(view) + Icon * view.Unit);
            var cards = CardsOf(layout);

            Assert.That(row.Length, Is.EqualTo(3), "the lights, the level name and the score");
            for (var i = 0; i < row.Length; i++)
            {
                Assert.That(row[i].yMin, Is.GreaterThan(view.Top), "cut at the top");
                Assert.That(Around(row[i], clear).Overlaps(pause), Is.False, $"{row[i]} is on the pause button at {pause}");
                Assert.That(cards.Any(row[i].Overlaps), Is.False, $"{row[i]} is on a card");
                for (var other = 0; other < i; other++)
                    Assert.That(Around(row[i], clear).Overlaps(row[other]), Is.False, $"{row[i]} is on {row[other]}");
            }
        }

        [Test]
        public void NothingIsTooSmallToRead([ValueSource(nameof(Looks))] string path, [ValueSource(nameof(Windows))] (int, int) window, [Values] Moment moment)
        {
            var (layout, view, words) = Draw(path, window, PlayTo(moment, window, chinese: true));
            // The font gives a line of 12 pixels a box over 12 pixels high, and a line of 16 pixels with Chinese in it a box over 17.
            foreach (var line in LinesOf(words)) Assert.That(line.height / view.Pixel, Is.GreaterThan(12f), $"{line}");
            if (moment != Moment.Title && moment != Moment.News && moment != Moment.HowTo) return;
            var hint = LinesOf(words.Where(box => moment == Moment.Title ? !InPlanet(box, layout.Field) : InGarden(box, layout))).Last();
            Assert.That(hint.height / view.Pixel, Is.GreaterThan(17f));
        }

        // The lanes of a low field are so close that a number over a sundial lands on the sundial of the next lane.
        [Test]
        public void OnAPhoneHeldSidewaysTheMinutesASundialPaysAreNotOnAPlant([ValueSource(nameof(Looks))] string path,
            [Values(390, 346, 296)] int height)
        {
            var window = (844, height);
            var stage = PlayTo(Moment.News, window, chinese: false, level: 4);
            var (session, lanes) = (stage.Session, Enumerable.Range(0, 5).ToArray());
            var log = new List<Happening>();
            foreach (var lane in lanes)
            {
                while (!session.Garden.Plant(PlantKind.Sundial, lane, 0, log)) stage.Advance(Frame, default);
                for (var i = 0; i < 12; i++) stage.Advance(Frame, default);
            }

            var seen = 0;
            for (var i = 0; i < 540; i++)
            {
                stage.Advance(Frame, default);
                if (!stage.Effects.Any(effect => effect.What.What == What.MinutesMade)) continue;
                var (layout, _, words) = Draw(path, window, stage);
                foreach (var box in words.Where(box => InGarden(box, layout)))
                {
                    seen++;
                    foreach (var lane in lanes)
                    {
                        layout.Place(lane, 0.5f, out var x, out var y);
                        var nearest = new Vector2(Mathf.Clamp(x, box.xMin, box.xMax), Mathf.Clamp(y, box.yMin, box.yMax));
                        Assert.That(Vector2.Distance(nearest, new Vector2(x, y)), Is.GreaterThan(24f * layout.LaneSize / 70f), $"{box} is on the sundial of lane {lane + 1}");
                    }
                }
            }
            Assert.That(seen, Is.GreaterThan(0));
        }

        private static int LinesAt(Moment moment, Field field)
        {
            switch (moment)
            {
                case Moment.Title: return field.Tall ? 5 : 4;
                case Moment.News:
                case Moment.Cleared: return 2;
                case Moment.HowTo: return 1;
                default: return 4;
            }
        }

        private static bool InPlanet(Rect box, Field field) => box.yMax > field.Height - (field.Tall ? 146f : field.Low ? 44f : 98f);

        private static bool InGarden(Rect box, Layout layout)
        {
            layout.Place(0, 0f, out var x, out var y);
            layout.Place(layout.Lanes - 1, Garden.Cells, out var farX, out var farY);
            float half = layout.LaneSize / 2f, middle = box.center.y;
            return layout.Field.Tall ? middle > farY && middle < y : middle > y - half && middle < farY + half && box.xMin > x;
        }

        private static Rect[] CardsOf(Layout layout) => PlantType.Kinds.Select(kind =>
        {
            layout.Card(kind, out var x, out var y);
            return new Rect(x - Layout.CardWidth / 2f, y - layout.CardHeight / 2f, Layout.CardWidth, layout.CardHeight);
        }).ToArray();

        private (Layout, View, IReadOnlyList<Rect>) Draw(string path, (int Width, int Height) window, Stage stage)
        {
            var layout = stage.Session.Layout;
            var view = View.Fit(window.Width, window.Height, layout.Field.Width, layout.Field.Height);
            painter.Paint(view, () => AssetDatabase.LoadAssetAtPath<Look>(path).Draw(painter, stage));
            return (layout, view, WordsOn(painter.Shapes));
        }

        private static Stage PlayTo(Moment moment, (int Width, int Height) window, bool chinese, int level = 1)
        {
            var last = moment == Moment.Lost ? Deadly : moment == Moment.Cleared || moment == Moment.Won ? Empty : Levels.All[level - 1];
            var levels = Enumerable.Repeat(Empty, level - 1).Append(last).Concat(moment == Moment.Won ? Array.Empty<Level>() : new[] { Empty }).ToArray();
            var field = Field.Fit(window.Width, window.Height);
            var stage = new Stage(new Session(levels, field, seed: 7, best: 0, calm: true), chinese ? Words.Zh : Words.En, calm: true) { Touch = field.Tall || field.Low };
            void Run(float seconds)
            {
                for (var left = seconds; left > 0f; left -= Frame) stage.Advance(Frame, default);
            }

            var flow = stage.Session.Flow;
            Run(1f);
            if (moment == Moment.Title) return stage;
            stage.Advance(Frame, new Controls(plant: true));
            while (flow.Level < level - 1) stage.Advance(Frame, default);
            if (moment == Moment.News) Run(1.5f);
            if (moment == Moment.HowTo) Run(4f);
            if (moment == Moment.News || moment == Moment.HowTo) return stage;
            while (flow.Step == FlowStep.Playing) stage.Advance(Frame, default);
            Run(1.8f);
            return stage;
        }

        // Every font has its own material, and material 0 holds the shapes. Two triangles make a letter.
        private static IReadOnlyList<Rect> WordsOn(Shapes shapes) => shapes.Batches.Where(batch => batch.Material != 0).SelectMany(batch => BoxesOf(shapes, batch)).ToArray();

        private static IEnumerable<Rect> BoxesOf(Shapes shapes, Batch batch)
        {
            for (var i = batch.Start; i < batch.Start + batch.Count; i += 3)
            {
                Vertex a = shapes.Vertices[shapes.Triangles[i]], b = shapes.Vertices[shapes.Triangles[i + 1]], c = shapes.Vertices[shapes.Triangles[i + 2]];
                if (a.Ink.A == 0) continue;
                var box = Rect.MinMaxRect(Mathf.Min(a.X, b.X, c.X), Mathf.Min(a.Y, b.Y, c.Y), Mathf.Max(a.X, b.X, c.X), Mathf.Max(a.Y, b.Y, c.Y));
                if (box.width > SpaceBox || box.height > SpaceBox) yield return box;
            }
        }

        /// <summary>The amber lights, and each text beside them in its own font.</summary>
        private Rect[] TopRow(Layout layout)
        {
            const int solid = 0;
            var (shapes, amber, cards) = (painter.Shapes, DialInk.Now, CardsOf(layout));
            // A garden of five lanes leaves the least room for the row.
            var most = new Layout(layout.Field, 5);
            most.Place(0, Garden.Cells, out _, out var farY);
            var bottom = layout.Field.Tall ? farY : farY - most.LaneSize / 2f;
            // The amber side of a wide dial reaches up at the left, behind the cards.
            var left = layout.Field.Tall ? 0f : layout.Home;
            bool InRow(Rect box) => box.center.y < bottom && box.center.x > left && !cards.Any(card => card.Contains(box.center));
            return shapes.Batches.Select(batch => batch.Material == solid
                    ? shapes.Triangles.GetRange(batch.Start, batch.Count).Select(corner => shapes.Vertices[corner])
                        .Where(v => (v.Ink.R, v.Ink.G, v.Ink.B) == (amber.R, amber.G, amber.B)).Select(v => Rect.MinMaxRect(v.X, v.Y, v.X, v.Y)).Where(InRow).ToArray()
                    : BoxesOf(shapes, batch).Where(InRow).ToArray())
                .Where(boxes => boxes.Length > 0)
                .Select(boxes => boxes.Aggregate(Union)).ToArray();
        }

        /// <summary>The words that stand side by side, from the top of the screen to the bottom.</summary>
        private static IReadOnlyList<Rect> LinesOf(IEnumerable<Rect> words)
        {
            var lines = new List<Rect>();
            foreach (var box in words.OrderBy(box => box.yMin))
            {
                var last = lines.Count - 1;
                if (last < 0 || box.yMin > lines[last].yMax) lines.Add(box);
                else lines[last] = Union(lines[last], box);
            }
            return lines;
        }

        private static Rect Union(Rect a, Rect b) =>
            Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));

        private static Rect Around(Rect box, float by) => Rect.MinMaxRect(box.xMin - by, box.yMin - by, box.xMax + by, box.yMax + by);
    }
}
