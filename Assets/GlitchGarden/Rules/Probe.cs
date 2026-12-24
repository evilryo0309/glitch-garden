using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Kit;

namespace GlitchGarden
{
    /// <summary>Writes the game as JSON, so tools/play.mjs can play it in a real browser.</summary>
    public static class Probe
    {
        public static string Describe(Stage stage, in View view)
        {
            var session = stage.Session;
            var (garden, layout, hand) = (session.Garden, session.Layout, session.Hand);
            layout.Place(0, 0.5f, out var x, out var y);
            layout.Place(1, 0.5f, out var laneX, out var laneY);
            layout.Place(0, 1.5f, out var cellX, out var cellY);
            var cards = PlantType.Kinds.Where(garden.Offers).Select(kind => Card(kind, layout));
            var plants = garden.Plants.Select(plant => $"[\"{plant.Kind}\",{plant.Lane},{plant.Cell}]");
            var glitches = garden.Glitches.Select(glitch => $"[\"{glitch.Kind}\",{glitch.Lane},{Number(glitch.At)},{glitch.Health}]");
            return $"{{\"step\":\"{session.Flow.Step}\",\"howTo\":\"{stage.HowTo}\",\"level\":{session.Flow.Level},\"score\":{session.Score.Now}," +
                   $"\"minutes\":{garden.Minutes},\"lights\":{garden.Lights}," +
                   $"{PauseProbe.Describe(session.Pause, stage.Words.Pause, view, session.CanPause)}," +
                   $"\"width\":{Number(layout.Field.Width)},\"height\":{Number(layout.Field.Height)},\"lanes\":{garden.Lanes},\"cells\":{Garden.Cells}," +
                   $"\"origin\":{Pair(x, y)},\"lane\":{Pair(laneX - x, laneY - y)},\"cell\":{Pair(cellX - x, cellY - y)}," +
                   $"\"hand\":[\"{hand.Picked}\",{hand.Lane},{hand.Cell}],\"cards\":{List(cards)},\"plants\":{List(plants)},\"glitches\":{List(glitches)}}}";
        }

        private static string Card(PlantKind kind, Layout layout)
        {
            layout.Card(kind, out var x, out var y);
            return $"[\"{kind}\",{PlantType.Of(kind).Price},{Number(x)},{Number(y)}]";
        }

        private static string Pair(float x, float y) => List(new[] { Number(x), Number(y) });

        private static string Number(float value) => value.ToString("0.0", CultureInfo.InvariantCulture);

        private static string List(IEnumerable<string> items) => "[" + string.Join(",", items) + "]";
    }
}
