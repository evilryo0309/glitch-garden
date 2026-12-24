using Kit;
using UnityEngine;

namespace GlitchGarden
{
    /// <summary>
    /// The dial: the round date dial of the portfolio site is the planet the garden belongs to, and it counts the minutes
    /// the player can spend. Amber is the player. Bright purple is the enemy.
    /// </summary>
    [CreateAssetMenu(menuName = "Looks/Dial")]
    public sealed class DialLook : Look
    {
        private const float Hole = 31f;

        [Tooltip("Anybody, 118% wide: the numbers and English titles.")]
        [SerializeField] private Font wide;
        [Tooltip("Anybody, 100% wide: the points at a hit.")]
        [SerializeField] private Font narrow;
        [SerializeField] private Font serif;
        [SerializeField] private Font sans;

        public override void Draw(Painter painter, Stage stage)
        {
            var frame = new DialFrame(painter, stage);
            DrawSky(frame);
            if (frame.Flow.Step == FlowStep.Title) DrawTitle(frame);
            else DrawGame(frame);
            DrawIris(frame);
            DrawButtons(frame);
        }

        private void DrawGame(in DialFrame frame)
        {
            var (shapes, effects) = (frame.Shapes, frame.Stage.Effects);
            shapes.Push(frame.ShakeX, frame.ShakeY);
            DrawBed(frame);
            DrawPlanet(frame, frame.Planet);
            foreach (var effect in effects) DrawBehind(frame, effect);
            foreach (var plant in frame.Garden.Plants) DrawPlant(frame, plant);
            foreach (var shot in frame.Garden.Shots) DrawShot(frame, shot);
            for (var i = 0; i < frame.Garden.Glitches.Count; i++) DrawGlitch(frame, frame.Garden.Glitches[i], i);
            foreach (var effect in effects) DrawInFront(frame, effect);
            shapes.Pop();

            DrawCards(frame);
            DrawStatus(frame);
            DrawWords(frame);
        }

        /// <summary>A dial that is partly on screen.</summary>
        private readonly struct Planet
        {
            public readonly float X, Y, Radius;
            /// <summary>The angle of the side that is on screen, and how far to each side of it the hand travels.</summary>
            public readonly float Facing, Half;
            public readonly float DigitsX, DigitsY, DigitsSize, DigitsWidth;

            public Planet(float rimX, float rimY, float radius, float facing, float half, float digitsIn, float digitsSize, float digitsWidth)
            {
                float outX = Mathf.Cos(facing), outY = Mathf.Sin(facing);
                (X, Y, Radius, Facing, Half) = (rimX - outX * radius, rimY - outY * radius, radius, facing, half);
                (DigitsX, DigitsY, DigitsSize, DigitsWidth) = (rimX - outX * digitsIn, rimY - outY * digitsIn, digitsSize, digitsWidth);
            }
        }

        /// <summary>What every part of one frame needs.</summary>
        private readonly struct DialFrame
        {
            public readonly Painter Painter;
            public readonly Stage Stage;
            public readonly float ShakeX, ShakeY;

            public DialFrame(Painter painter, Stage stage)
            {
                Painter = painter;
                Stage = stage;
                ShakeX = Mathf.Sin(stage.Clock * 95f) * 8f * stage.Shake;
                ShakeY = Mathf.Cos(stage.Clock * 71f) * 8f * stage.Shake;
            }

            public Shapes Shapes => Painter.Shapes;
            public View View => Painter.View;
            public Session Session => Stage.Session;
            public LevelFlow Flow => Session.Flow;
            public Garden Garden => Session.Garden;
            public Layout Layout => Session.Layout;
            public Field Field => Layout.Field;
            public Words Words => Stage.Words;

            public float Middle => Field.Width / 2f;
            /// <summary>The clock for idle motion. It stands still for a player who asked for calm.</summary>
            public float Idle => Stage.Calm ? 0f : Stage.Clock;
            /// <summary>The way out of home, along the lanes.</summary>
            public float Aim => Field.Tall ? Dial.Up : 0f;

            /// <summary>How large the plants and glitches are. The lanes of a phone held sideways are low.</summary>
            public float Cast => Mathf.Min(1f, Layout.LaneSize / 70f);

            /// <summary>The planet at the end of the lanes: at the left on a desktop, at the bottom on a phone.</summary>
            public Planet Planet
            {
                get
                {
                    var rim = Layout.Home + (Field.Tall ? 8f : -8f);
                    if (Field.Tall) return new Planet(Middle, rim, Field.Width * 1.6f, Dial.Up, 0.32f, 44f, 40f, 180f);
                    if (Field.Low)
                    {
                        const float cards = Layout.CardEdge + Layout.CardWidth;
                        return new Planet(rim, Layout.LanesY, 720f, 0f, 0.4f, (rim - cards) / 2f, 30f, rim - cards - 22f);
                    }
                    return new Planet(rim, Layout.LanesY, 720f, 0f, 0.4f, Mathf.Min(rim / 2f + 4f, 96f), 46f, Mathf.Min(rim - 24f, 150f));
                }
            }

            public void Place(float lane, float at, out float x, out float y) => Layout.Place(lane, at, out x, out y);
        }

        private static void DrawSky(in DialFrame frame)
        {
            var (shapes, view) = (frame.Shapes, frame.View);
            shapes.Poly(DialInk.Night, view.Left - 9f, view.Top - 9f, view.Right + 9f, view.Top - 9f, view.Right + 9f, view.Bottom + 9f, view.Left - 9f, view.Bottom + 9f);
            float width = view.Right - view.Left, height = view.Bottom - view.Top;
            for (var i = 0; i < 30; i++)
                shapes.Disc(view.Left + Curve.Scatter(i) * width, view.Top + Curve.Scatter(i, 2) * height, i % 3 == 0 ? 1.5f : 1.1f, DialInk.Orbit);
        }

        private static void DrawBed(in DialFrame frame)
        {
            var (shapes, layout, hand) = (frame.Shapes, frame.Layout, frame.Session.Hand);
            var garden = frame.Garden;
            var playing = frame.Flow.Step == FlowStep.Playing;
            var hole = Hole * frame.Cast;
            var canPay = garden.Minutes >= PlantType.Of(hand.Picked).Price;
            for (var lane = 0; lane < garden.Lanes; lane++)
            {
                frame.Place(lane, 0.35f, out var fromX, out var fromY);
                frame.Place(lane, Garden.Cells - 0.5f, out var toX, out var toY);
                shapes.Pill(fromX, fromY, toX, toY, layout.LaneSize - 8f * frame.Cast, DialInk.Disc);
                for (var cell = 0; cell < Garden.Cells; cell++)
                {
                    frame.Place(lane, cell + 0.5f, out var x, out var y);
                    shapes.Disc(x, y, hole, DialInk.Night);
                    var open = playing && canPay && garden.PlantAt(lane, cell) == null;
                    shapes.Ring(x, y, hole, 1.5f, open ? DialInk.Tick : DialInk.Orbit);
                }
            }
            if (!playing || frame.Stage.Touch) return;
            frame.Place(hand.Lane, hand.Cell + 0.5f, out var handX, out var handY);
            shapes.Ring(handX, handY, hole + 1f, 3f, canPay ? DialInk.Now : DialInk.ThenDark);
        }

        // Amber climbs over the planet as the glitches go, and the digits turn dark where it has passed.
        private void DrawPlanet(in DialFrame frame, in Planet planet)
        {
            var shapes = frame.Shapes;
            float x = planet.X, y = planet.Y, radius = planet.Radius;
            var from = planet.Facing - planet.Half;
            var hand = from + frame.Stage.Progress * planet.Half * 2f;

            shapes.Disc(x, y, radius, DialInk.Disc);
            shapes.Pie(x, y, radius, from - 0.5f, hand, DialInk.Now);

            float normalX = -Mathf.Sin(hand), normalY = Mathf.Cos(hand), offset = -(normalX * x + normalY * y);
            shapes.Clip(normalX, normalY, offset);
            DrawDigits(frame, planet, DialInk.Light);
            shapes.Unclip();
            shapes.Clip(-normalX, -normalY, -offset);
            DrawDigits(frame, planet, DialInk.OnNow);
            shapes.Unclip();

            shapes.Ring(x, y, radius, 1.5f, DialInk.Tick);
            for (var i = -30; i <= 30; i++)
                Dial.TickMark(shapes, x, y, planet.Facing + i * planet.Half / 26f, radius - (i % 5 == 0 ? 11f : 6f), radius, 1.5f, DialInk.Tick);
            Dial.TickMark(shapes, x, y, hand, radius - 200f, radius, 3f, DialInk.Light);
        }

        private void DrawDigits(in DialFrame frame, in Planet planet, Ink ink) =>
            Dial.Digits(frame.Painter, wide, frame.Stage.Digits, planet.DigitsX, planet.DigitsY, planet.DigitsSize, planet.DigitsWidth, ink);

        private static void DrawPlant(in DialFrame frame, Plant plant)
        {
            var shapes = frame.Shapes;
            frame.Place(plant.Lane, plant.At, out var x, out var y);
            var health = (float)plant.Health / plant.Type.Health;
            var bitten = plant.SinceBitten < 0.12f;
            var shiver = bitten && !frame.Stage.Calm ? Mathf.Sin(frame.Stage.Clock * 80f) * 3f : 0f;
            shapes.Push(x + shiver, y, 0f, frame.Cast * (frame.Stage.Calm ? 1f : Curve.Out(plant.Age / 0.3f)));
            if (health < 1f) shapes.Arc(0f, 0f, Hole, Dial.Up, Dial.Up + Dial.Turn * health, 4f, DialInk.Now);
            DialCast.Plant(shapes, plant.Kind, frame.Aim, plant.SinceWork, health, bitten ? DialInk.Light : DialInk.Now);
            shapes.Pop();
        }

        private static void DrawShot(in DialFrame frame, in Shot shot)
        {
            frame.Place(shot.Lane, shot.At, out var tailX, out var tailY);
            frame.Place(shot.Lane, shot.At + 0.25f, out var x, out var y);
            frame.Shapes.Pill(tailX, tailY, x, y, 6f * frame.Cast, DialInk.Light);
        }

        private static void DrawGlitch(in DialFrame frame, Glitch glitch, int index)
        {
            var shapes = frame.Shapes;
            // Beyond the last cell only a light shows, so the player knows which lane is next.
            frame.Place(glitch.Lane, Garden.Cells + 0.12f, out var gateX, out var gateY);
            var inside = Curve.Clamp01((Garden.Cells + 0.1f - glitch.At) / 0.35f);
            if (inside < 1f) shapes.Disc(gateX, gateY, (6f + 2f * Mathf.Sin(frame.Idle * 12f)) * (1f - inside), DialInk.Then);
            if (inside <= 0f) return;

            var bite = Curve.Smooth(Curve.Seg(glitch.SinceBite, 0.75f, 1f)) * 0.12f;
            frame.Place(glitch.Lane, glitch.At - bite, out var x, out var y);
            var jump = Mathf.Sin(glitch.Jump * Mathf.PI);
            if (jump > 0f) shapes.Disc(x, y, 20f * frame.Cast * (1f - jump * 0.4f), DialInk.Night.Fade(0.6f));
            var pop = glitch.SinceHit < 0.1f && !frame.Stage.Calm ? 1.12f : 1f;
            var bob = Mathf.Sin(frame.Idle * 6f + glitch.Lane * 1.7f) * 1.5f;
            shapes.Push(x, y + bob - jump * 26f * frame.Cast, 0f, frame.Cast * inside * pop * (1f + jump * 0.25f));
            DialCast.Glitch(shapes, glitch.Kind, glitch.Health, frame.Idle, glitch.Lane * 3 + index % 2, glitch.SinceHit < 0.07f);
            shapes.Pop();
        }

        private static void DrawBehind(in DialFrame frame, in Moment<Happening> effect)
        {
            var (shapes, what, age) = (frame.Shapes, effect.What, effect.Age);
            frame.Place(what.Lane, what.At, out var x, out var y);
            switch (what.What)
            {
                case What.Planted:
                    Opening(shapes, x, y, age, 24f * frame.Cast, 48f * frame.Cast, DialInk.Now);
                    return;
                case What.Refused:
                    Opening(shapes, x, y, age, 30f * frame.Cast, 34f * frame.Cast, DialInk.Then);
                    return;
                case What.ChimeRang:
                    for (var i = 0; i < 3; i++) Opening(shapes, x, y, age - i * 0.09f, 26f, Plant.ChimeReach * frame.Layout.CellSize - i * 26f, DialInk.Now);
                    return;
                case What.GlitchHit:
                    shapes.Push(x, y, 0f, 0.7f * frame.Cast);
                    Dial.Hit(shapes, 0f, 0f, age);
                    shapes.Pop();
                    return;
                case What.GlitchDown:
                    Dial.Burst(shapes, x, y, age, frame.Cast * ScaleOf(what), DialInk.Now);
                    return;
                case What.PlantDown:
                    Dial.Burst(shapes, x, y, age, 0.5f * frame.Cast, DialInk.Then);
                    return;
                case What.LightOut:
                    Dial.Burst(shapes, x, y, age, 1.3f * frame.Cast, DialInk.Then);
                    return;
            }
        }

        /// <summary>A ring that opens and fades.</summary>
        private static void Opening(Shapes shapes, float x, float y, float age, float from, float to, Ink ink)
        {
            var share = age / 0.45f;
            if (share <= 0f || share >= 1f) return;
            shapes.Ring(x, y, Curve.Mix(from, to, Curve.Out(share)), 5f * (1f - share), ink);
        }

        private void DrawInFront(in DialFrame frame, in Moment<Happening> effect)
        {
            var (what, age) = (effect.What, effect.Age);
            frame.Place(what.Lane, what.At, out var x, out var y);
            var calm = frame.Stage.Calm;
            switch (what.What)
            {
                case What.MinutesMade:
                    // The low lanes have no room between two sundials, so there it goes beside its own.
                    if (frame.Field.Low) Rising(frame, PlantType.SundialMinutes, x + frame.Layout.CellSize / 2f, y + 28f, age, DialInk.Now);
                    else Rising(frame, PlantType.SundialMinutes, x, y, age, DialInk.Now);
                    return;
                case What.PlantDown when !calm:
                    Dial.Shards(frame.Shapes, x, y, age, effect.Number, 24f, 0.6f * frame.Cast, DialInk.Now);
                    return;
                case What.GlitchDown:
                    if (!calm) Dial.Shards(frame.Shapes, x, y, age, effect.Number, 26f, frame.Cast * ScaleOf(what), DialInk.Then);
                    Rising(frame, what.Points, x, y, age - 0.09f, DialInk.Light);
                    return;
            }
        }

        private void Rising(in DialFrame frame, int more, float x, float y, float age, Ink ink)
        {
            if (age < 0f || age > 0.8f) return;
            More(frame, more, x, y - 20f * frame.Cast - 14f * Curve.Out(age / 0.8f), 22f, ink.Fade(1f - Curve.Seg(age, 0.6f, 0.8f)));
        }

        // The plus of this font is as small as a dot, so it is drawn here.
        private void More(in DialFrame frame, int more, float x, float baseline, float size, Ink ink)
        {
            float half = size * 0.2f, middle = baseline - size * 0.35f;
            var plus = x - frame.Painter.Measure(narrow, more.ToString(), size) / 2f - half * 0.6f;
            frame.Shapes.Line(plus - half, middle, plus + half, middle, size * 0.13f, ink);
            frame.Shapes.Line(plus, middle - half, plus, middle + half, size * 0.13f, ink);
            frame.Painter.Text(narrow, more.ToString(), x + half * 1.2f, baseline, size, ink);
        }

        private static float ScaleOf(in Happening down) => down.Points >= 300 ? 0.95f : 0.62f;

        private void DrawCards(in DialFrame frame)
        {
            var (shapes, layout, garden) = (frame.Shapes, frame.Layout, frame.Garden);
            foreach (var kind in PlantType.Kinds)
            {
                if (!garden.Offers(kind)) continue;
                layout.Card(kind, out var x, out var y);
                var price = PlantType.Of(kind).Price;
                var paid = Curve.Clamp01((float)garden.Minutes / price);
                var picked = frame.Session.Hand.Picked == kind;
                float halfWidth = Layout.CardWidth / 2f, halfHeight = layout.CardHeight / 2f;

                shapes.Push(x, y);
                Plate(shapes, halfWidth, halfHeight, picked ? DialInk.Light : DialInk.Orbit);
                Plate(shapes, halfWidth - (picked ? 3f : 1.5f), halfHeight - (picked ? 3f : 1.5f), DialInk.Night);
                var ink = paid < 1f ? DialInk.Tick : DialInk.Now;
                shapes.Push(-20f, -9f, 0f, 0.66f);
                // The ring closes as the minutes for this plant come in.
                if (paid < 1f) shapes.Arc(0f, 0f, 32f, Dial.Up, Dial.Up + Dial.Turn * paid, 4f, DialInk.Now);
                DialCast.Plant(shapes, kind, frame.Aim, 9f, 1f, ink);
                shapes.Pop();
                frame.Painter.Text(wide, price.ToString(), 23f, 0f, 20f, paid < 1f ? DialInk.Light.Fade(0.6f) : DialInk.Light);
                Body(frame, frame.Words.PlantNames[(int)kind], 0f, halfHeight - 8f, frame.View.AtLeast(13f, 12f), DialInk.Light.Fade(0.8f));
                shapes.Pop();
            }
        }

        private static void Plate(Shapes shapes, float halfWidth, float halfHeight, Ink ink)
        {
            const float cut = 9f;
            shapes.Poly(ink, cut - halfWidth, -halfHeight, halfWidth - cut, -halfHeight, halfWidth, cut - halfHeight, halfWidth, halfHeight - cut,
                halfWidth - cut, halfHeight, cut - halfWidth, halfHeight, -halfWidth, halfHeight - cut, -halfWidth, cut - halfHeight);
        }

        private void DrawStatus(in DialFrame frame)
        {
            const float scoreSize = 17f, lightsApart = 25f;
            var (view, field, unit) = (frame.View, frame.Field, frame.View.Unit);
            var nameSize = view.AtLeast(15f, 12f);
            var level = frame.Flow.Level;
            var name = string.Format(frame.Words.Level, level + 1) + "  " + frame.Words.LevelNames[level];
            var half = frame.Painter.Measure(sans, name, nameSize) / 2f;

            // The buttons take the corner, so on an upright phone the name goes under the lights and the score.
            var pause = Corner.X(view, CornerButton.Pause) - Corner.Size(view) / 2f;
            var y = field.Tall ? view.Top + 19f : Corner.Y(view);
            var lights = field.Tall ? view.Left + 24f : field.Low ? frame.Layout.Home + 22f : pause - 138f;
            var score = field.Tall ? (lights + lightsApart * 2f + pause) / 2f + 4f : pause - 33f;
            var (nameX, nameY) = field.Tall ? (view.Left + 13f + half, y + 16f + nameSize)
                : field.Low ? ((lights + lightsApart * 2f + score - 35f) / 2f, y + 5f * unit)
                : (view.Right - 140f, y + 40f);

            for (var i = 0; i < Garden.AllLights; i++) DrawLight(frame.Shapes, lights + i * lightsApart, y, i < frame.Garden.Lights);
            frame.Painter.Text(wide, frame.Session.Score.Now.ToString(), score, y + 6f, scoreSize, DialInk.Light);
            Body(frame, name, nameX, nameY, nameSize, DialInk.Light.Fade(0.75f));
        }

        private static void DrawLight(Shapes shapes, float x, float y, bool on)
        {
            if (on) shapes.Disc(x, y, 11f, DialInk.Now.Fade(0.25f));
            shapes.Disc(x, y, 7f, on ? DialInk.Now : DialInk.ThenDark);
            if (on) shapes.Disc(x, y, 3f, DialInk.Light);
        }

        private void DrawWords(in DialFrame frame)
        {
            var (words, age) = (frame.Words, frame.Flow.Age);
            frame.Place((frame.Garden.Lanes - 1) / 2f, Garden.Cells / 2f, out var x, out var y);
            switch (frame.Flow.Step)
            {
                case FlowStep.Playing when age < 3.2f:
                    var fade = 1f - Curve.Seg(age, 2.8f, 3.2f);
                    Band(frame, y - 4f, 58f, fade);
                    Title(frame, words.LevelNames[frame.Flow.Level], x, y, 46f, age - 0.25f, DialInk.Light.Fade(fade));
                    Hint(frame, words.LevelNews[frame.Flow.Level], x, y + 34f, 15f, DialInk.Now.Fade(fade * Curve.Seg(age, 0.5f, 0.8f)));
                    return;
                case FlowStep.Playing when frame.Flow.Level == 0 && frame.Garden.Plants.Count == 0:
                    Band(frame, y - 4f, 26f, 1f);
                    Hint(frame, frame.Stage.HowTo, x, y + 2f, 16f, DialInk.Light);
                    return;
                case FlowStep.Cleared:
                    Band(frame, y - 4f, 62f, Curve.Seg(age, 0.3f, 0.6f));
                    Title(frame, words.Cleared, x, y, 50f, age - 0.5f, DialInk.Light);
                    if (age > 0.8f) More(frame, frame.Session.LightsBonus, x, y + 40f, 26f, DialInk.Now);
                    return;
                case FlowStep.Lost:
                    DrawEnd(frame, x, y, words.Lost, words.TryAgain);
                    return;
                case FlowStep.Won:
                    DrawEnd(frame, x, y, words.Won, words.PlayAgain);
                    return;
            }
        }

        /// <summary>A dark strip over the garden, so words on it can be read.</summary>
        private static void Band(in DialFrame frame, float y, float half, float share)
        {
            var view = frame.View;
            var left = frame.Field.Tall ? view.Left : frame.Layout.Home;
            frame.Shapes.Poly(DialInk.Night.Fade(0.9f * share), left, y - half, view.Right, y - half, view.Right, y + half, left, y + half);
        }

        private void DrawEnd(in DialFrame frame, float x, float y, string title, string again)
        {
            var (words, age, score) = (frame.Words, frame.Flow.Age, frame.Session.Score);
            Band(frame, y, 104f, Curve.Seg(age, 0.3f, 0.6f));
            Title(frame, title, x, y - 40f, 46f, age - 0.5f, DialInk.Light);
            if (age < LevelFlow.EndRest) return;
            frame.Painter.Text(wide, score.Now.ToString(), x, y + 8f, 34f, DialInk.Light);
            Body(frame, score.IsRecord ? words.Record : words.Best + "  " + score.Best, x, y + 32f, frame.View.AtLeast(15f, 16f), score.IsRecord ? DialInk.Now : DialInk.Light.Fade(0.8f));
            Headline(frame, again, x, y + 76f, 26f, DialInk.Now);
        }

        private void DrawTitle(in DialFrame frame)
        {
            var (words, field, x) = (frame.Words, frame.Field, frame.Middle);
            var tall = field.Tall;
            var rim = field.Height - (tall ? 146f : field.Low ? 44f : 98f);
            var planet = tall ? new Planet(x, rim, field.Width * 1.44f, Dial.Up, 0.36f, 78f, 78f, 360f)
                : field.Low ? new Planet(x, rim, 1250f, Dial.Up, 0.4f, 25f, 25f, 200f)
                : new Planet(x, rim, 1250f, Dial.Up, 0.4f, 52f, 58f, 400f);
            DrawPlanet(frame, planet);
            var apart = tall ? 88f : 150f;
            for (var i = 0; i < PlantType.Kinds.Count; i++)
            {
                var side = (i - 1.5f) * apart;
                var y = planet.Y - Mathf.Sqrt(planet.Radius * planet.Radius - side * side) - 32f;
                frame.Shapes.Push(x + side, y);
                DialCast.Plant(frame.Shapes, PlantType.Kinds[i], Dial.Up, Mathf.Repeat(frame.Idle, 8f), 1f, DialInk.Now);
                frame.Shapes.Pop();
            }
            foreach (var kind in GlitchType.Kinds) DrawTitleGlitch(frame, kind);

            var start = rim - (tall ? 134f : field.Low ? 106f : 112f);
            var small = frame.View.AtLeast(15f, 16f);
            if (tall)
            {
                for (var i = 0; i < Words.NameLines.Count; i++) frame.Painter.Text(wide, Words.NameLines[i], x, start - 142f + i * 50f, 55f, DialInk.Light);
                Body(frame, words.Subtitle, x, start - 58f, small, DialInk.Then);
            }
            else
            {
                frame.Painter.Text(wide, Words.Name, x, start - (field.Low ? 66f : 82f), field.Low ? 44f : 62f, DialInk.Light);
                Body(frame, words.Subtitle, x, start - (field.Low ? 40f : 50f), 16f, DialInk.Then);
            }
            Headline(frame, words.Start, x, start, 28f, DialInk.Now);
            Body(frame, frame.Stage.HowTo, x, start + 13f + small, small, DialInk.Light.Fade(0.8f));
        }

        private static void DrawTitleGlitch(in DialFrame frame, GlitchKind kind)
        {
            var step = (int)kind - 1;
            var (field, bob) = (frame.Field, Mathf.Sin(frame.Idle * 1.3f + step) * 7f);
            var (x, y) = field.Tall ? (frame.Middle + step * 114f, 170f) : (frame.Middle + step * 195f, 84f);
            // A low title has no free row, so they stand at its two sides.
            if (field.Low) (x, y) = (step < 0 ? 46f : field.Width - 46f - (step == 0 ? 0f : 46f), step == 0 ? 100f : step < 0 ? 62f : 170f);
            frame.Shapes.Push(x, y + bob, 0f, field.Low ? 0.9f : 1.1f);
            DialCast.Glitch(frame.Shapes, kind, GlitchType.Of(kind).Health, frame.Idle, (int)kind, false);
            frame.Shapes.Pop();
        }

        /// <summary>A headline that rises into place.</summary>
        private void Title(in DialFrame frame, string text, float x, float baseline, float size, float age, Ink ink)
        {
            if (age <= 0f) return;
            var share = frame.Stage.Calm ? 1f : Curve.Out(age / 0.6f);
            Headline(frame, text, x, baseline + (1f - share) * 26f, size, ink.Fade(share * ink.A / 255f));
        }

        private void Headline(in DialFrame frame, string text, float x, float baseline, float size, Ink ink) =>
            frame.Painter.Text(frame.Words.Chinese ? serif : wide, text, x, baseline, frame.Words.Chinese ? size : size * 0.72f, ink);

        private void Body(in DialFrame frame, string text, float x, float baseline, float size, Ink ink) =>
            frame.Painter.Text(sans, text, x, baseline, size, ink);

        /// <summary>A line over the lanes, at least 16 pixels high where that fits between the edges of the screen.</summary>
        private void Hint(in DialFrame frame, string text, float x, float baseline, float size, Ink ink)
        {
            size = frame.View.AtLeast(size, 16f);
            var room = 2f * (Mathf.Min(x - frame.View.Left, frame.View.Right - x) - 10f * frame.View.Pixel);
            Body(frame, text, x, baseline, size * Mathf.Min(1f, room / frame.Painter.Measure(sans, text, size)), ink);
        }

        private static void DrawIris(in DialFrame frame)
        {
            var flow = frame.Flow;
            if (frame.Stage.Calm || flow.Step != FlowStep.Title && flow.Step != FlowStep.Playing) return;
            var planet = frame.Planet;
            Dial.Iris(frame.Painter, planet.DigitsX, planet.DigitsY, flow.Age / Dial.IrisFor);
        }

        private void DrawButtons(in DialFrame frame)
        {
            var (session, words, stage) = (frame.Session, frame.Words, frame.Stage);
            var panel = new PausePanel(frame.Painter, words.Chinese ? serif : wide, sans, words.Chinese);
            if (session.Pause.IsOn) panel.Screen(PauseScreen.Lay(session.Pause, words.Pause, frame.View), stage.PauseDown);
            else if (session.CanPause) panel.PauseButton();
            panel.SoundButton(stage.Muted);
        }
    }
}
