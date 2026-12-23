using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;

namespace GlitchGarden.Tests
{
    public sealed class SessionTests
    {
        private const float Frame = 1f / 60f;
        private static readonly Controls Press = new Controls(plant: true);

        // One lane and one blip, which a thorn fells in about ten seconds.
        private static readonly Level Easy = new Level(1, 50, 2, new Arrival(0f, GlitchKind.Blip));
        private static readonly Level Deadly = new Level(1, 50, 2, new Arrival(0f, GlitchKind.Blip), new Arrival(1f, GlitchKind.Blip), new Arrival(2f, GlitchKind.Blip));

        private static Session Open(bool calm, params Level[] levels) => new Session(levels, Field.Fit(1920, 1080), seed: 1, best: 0, calm);

        private static Session Start(params Level[] levels)
        {
            var session = Open(false, levels);
            session.Advance(Frame, Press);
            return session;
        }

        private static List<Happening> Play(Session session, float seconds)
        {
            var log = new List<Happening>();
            for (var left = seconds; left > 0f; left -= Frame)
            {
                session.Advance(Frame, default);
                log.AddRange(session.Happenings);
            }
            return log;
        }

        private static void Defend(Session session)
        {
            session.Advance(Frame, new Controls(pick: PlantKind.Thorn));
            session.Advance(Frame, new Controls(plant: true));
        }

        [Test]
        public void ThePressThatStartsTheGamePlantsNothing()
        {
            var session = Open(false, Easy);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Title));

            session.Advance(Frame, Press);

            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Playing));
            Assert.That(session.Garden.Plants, Is.Empty);
            Assert.That(session.Happenings.Select(happening => happening.What), Is.EqualTo(new[] { What.LevelStarted }));
        }

        [Test]
        public void TheTimeStandsStillOnTheTitle()
        {
            var session = Open(false, Easy);

            Play(session, 5f);

            Assert.That(session.Garden.Time, Is.Zero);
        }

        [Test]
        public void AGlitchPaysItsPointsAndEachLightLeftPaysAtTheEnd()
        {
            var session = Start(Easy, Easy);
            Defend(session);

            var log = Play(session, 9.5f);

            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Cleared));
            // 100 for the blip, and 3 x 500 for the lights.
            Assert.That(session.Score.Now, Is.EqualTo(1600));
            Assert.That(log.Single(happening => happening.What == What.LevelCleared).Points, Is.EqualTo(1500));
        }

        [Test]
        public void TheNextLevelStartsWithAnEmptyGardenAndTheScoreSoFar()
        {
            var session = Start(Easy, Easy);
            Defend(session);
            Play(session, 14f);

            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Playing));
            Assert.That(session.Flow.Level, Is.EqualTo(1));
            Assert.That(session.Garden.Plants, Is.Empty);
            Assert.That(session.Hand.Picked, Is.EqualTo(PlantKind.Sundial));
            Assert.That(session.Score.Now, Is.EqualTo(1600));
        }

        [Test]
        public void ALostLevelStartsAgainWithTheScoreItBeganWith()
        {
            var session = Start(Easy, Deadly);
            Defend(session);
            Play(session, 14f);

            var log = Play(session, 30f);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Lost));
            Assert.That(log.Count(happening => happening.What == What.LevelLost), Is.EqualTo(1));

            session.Advance(Frame, Press);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Playing));
            Assert.That(session.Flow.Level, Is.EqualTo(1));
            Assert.That(session.Garden.Lights, Is.EqualTo(3));
            Assert.That(session.Score.Now, Is.EqualTo(1600));
        }

        [Test]
        public void ANewGameAfterAWinStartsFromZero()
        {
            var session = Start(Easy);
            Defend(session);
            Play(session, 12f);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Won));

            session.Advance(Frame, Press);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Title));
            session.Advance(Frame, Press);

            Assert.That(session.Score.Now, Is.Zero);
            Assert.That(session.Score.Best, Is.EqualTo(1600));
        }

        [TestCase(false, 0.12f)]
        [TestCase(true, 0f)]
        public void ALightThatGoesOutHoldsTheWorldUnlessThePlayerAskedForCalm(bool calm, float held)
        {
            var session = Open(calm, new Level(1, 50, 2, new Arrival(0f, GlitchKind.Blip), new Arrival(100f, GlitchKind.Blip)));
            session.Advance(Frame, Press);
            while (session.Garden.Lights == 3) session.Advance(Frame, default);
            var before = session.Garden.Time;

            Play(session, 1f);

            Assert.That(session.Garden.Time - before, Is.EqualTo(1f - held).Within(0.03f));
        }

        [Test]
        public void ALongFrameDoesNotSkipTheGame()
        {
            var session = Start(Deadly);

            session.Advance(60f, default);

            Assert.That(session.Garden.Time, Is.LessThan(0.2f));
        }

        [Test]
        public void ATurnedPhoneKeepsTheGardenAndTurnsTheLanes()
        {
            var session = Start(Easy);
            Defend(session);

            session.Resize(Field.Fit(390, 844));

            Assert.That(session.Layout.Field.Tall, Is.True);
            Assert.That(session.Garden.Plants.Count, Is.EqualTo(1));
        }
    }
}
