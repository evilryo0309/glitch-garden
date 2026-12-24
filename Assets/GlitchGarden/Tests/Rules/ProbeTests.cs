using System.Globalization;
using System.Threading;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class ProbeTests
    {
        [Test]
        public void ItWritesTheGameAsJson()
        {
            var before = Thread.CurrentThread.CurrentCulture;
            try
            {
                // A culture with a decimal comma would break the JSON.
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                var level = new Level(3, 65, 2, new Arrival(0f, GlitchKind.Bulk), new Arrival(9f, GlitchKind.Blip));
                var session = new Session(new[] { level }, Field.Fit(390, 844), seed: 1, best: 0, calm: false);
                var stage = new Stage(session, Words.En, calm: false) { Touch = true };
                stage.Advance(1f / 60f, new Controls(plant: true));
                stage.Advance(1f / 60f, new Controls(plant: true));

                var text = Probe.Describe(stage, View.Fit(390f, 844f, 390f, 844f));

                Assert.That(text, Does.StartWith(
                    "{\"step\":\"Playing\",\"howTo\":\"Tap a plant, then tap a cell\",\"level\":0,\"score\":0,\"minutes\":50,\"lights\":3," +
                    "\"paused\":null,\"buttons\":{\"Sound\":[360,30,56,56],\"Pause\":[304,30,56,56]}," +
                    "\"width\":390.0,\"height\":844.0,\"lanes\":3,\"cells\":7,\"origin\":[123.0,616.0],\"lane\":[72.0,0.0],\"cell\":[0.0,-84.0]," +
                    "\"hand\":[\"Sundial\",1,1],\"cards\":[[\"Sundial\",15,54.0,794.0],[\"Thorn\",25,148.0,794.0]]," +
                    "\"plants\":[[\"Sundial\",1,1]],"));
                Assert.That(text, Does.Match("\"glitches\":\\[\\[\"Bulk\",[012],8\\.0,16\\]\\]\\}$"));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = before;
            }
        }
    }
}
