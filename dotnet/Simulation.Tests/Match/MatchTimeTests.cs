using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchFactory TimedFactory(int halfMinutes)
        {
            var rows = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "MatchRules.txt"));
            int rule = Array.FindIndex(rows, line => line.StartsWith("rules|", StringComparison.Ordinal));
            rows[rule] = $"rules|{halfMinutes}|1|5|3";
            return new MatchFactory(Data.Value.World, rows, Data.Value.RoleText);
        }

        [Test]
        public void PlayerUrgencyAndCoachingUseTheSameClockAfterTheBreak()
        {
            var match = Game(91);
            match.Step();
            match.Stop(0, Restart.KickOff, 52500, 34000);
            while (match.Period == 1 && match.Tick < 66000) match.Step();
            int halfStart = match.Tick;
            Assert.That(halfStart, Is.GreaterThan(54000));
            while (match.Tick < halfStart + 30000 && match.Step()) { }
            Assert.That(match.CoachCheckMinute, Is.EqualTo(70));
            Assert.That(match.TacticalTick, Is.EqualTo(70 * 1200));
            Assert.That(match.Tick, Is.EqualTo(halfStart + 30000));
        }

        [Test]
        public void MatchClockChecksCoachesOnLocalMinutesAfterFirstHalfDelays()
        {
            var match = Game(91);
            match.Step();
            match.Stop(0, Restart.KickOff, 52500, 34000);
            // Ein Wechsel dauert 300 Schritte. Damit hängt der Versatz zur
            // vollen Minute nicht allein von der Anzahl der Tore ab.
            QueueFieldPlayer(match, 0);
            while (match.Period == 1 && match.Tick < 66000) match.Step();
            int halfStart = match.Tick;
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Change && e.Success), Is.True);
            Assert.That(match.Period, Is.EqualTo(2));
            Assert.That(halfStart % 1200, Is.Not.Zero);
            foreach (int minute in new[] { 55, 70, 80 })
            {
                int at = halfStart + (minute - 45) * 1200;
                while (match.Tick < at - 1 && match.Step()) { }
                Assert.That(match.CoachCheckMinute, Is.Null);
                match.Step();
                Assert.That(match.CoachCheckMinute, Is.EqualTo(minute));
                match.Step();
                Assert.That(match.CoachCheckMinute, Is.Null);
            }
        }

        [Test]
        public void MatchClockUsesActualPeriodDurationsDuringExtraTime()
        {
            var factory = TimedFactory(2);
            for (ulong seed = 1; seed <= 10; seed++)
            {
                var match = factory.Create(seed, knockout: true);
                while (match.Period < 4 && match.Tick < 15000 && match.Step()) { }
                if (match.Period != 4) continue;
                match.Stop(0, Restart.KickOff, 52500, 34000);
                match.Step();
                match.Stop(0, Restart.KickOff, 52500, 34000);
                for (int i = 1; i < 1200; i++) match.Step();
                Assert.That(match.Period, Is.EqualTo(4));
                Assert.That(match.CoachCheckMinute, Is.EqualTo(6));
                return;
            }
            Assert.Fail("Keine Testpartie erreichte den vierten Abschnitt.");
        }

        [TestCase(Restart.ThrowIn, false, 0)]
        [TestCase(Restart.ThrowIn, true, 300)]
        [TestCase(Restart.KickOff, false, 480)]
        public void MatchClockIncludesOnlyRealAdditionalDelaysDuringAddedTime(Restart second, bool change, int extra)
        {
            var match = TimedFactory(1).Create(35);
            match.Step();
            match.Stop(0, Restart.KickOff, 52500, 34000);
            while (match.Tick < 1200) match.Step();
            Assert.That(match.Period, Is.EqualTo(1));
            match.Stop(0, second, 52500, second == Restart.ThrowIn ? 0 : 34000);
            if (change) QueueFieldPlayer(match, 0);
            while (match.Period == 1 && match.Tick <= 2300) match.Step();
            if (change) Assert.That(match.Events.Any(e => e.Kind == EventKind.Change && e.Success), Is.True);
            Assert.That(match.Period, Is.EqualTo(2));
            Assert.That(match.Tick, Is.EqualTo(1200 + 480 + extra));
        }

        private static void QueueFieldPlayer(MatchEngine match, int side)
        {
            var roster = Data.Value.Lineup(1 + side, 0);
            int reserve = Enumerable.Range(11, 14).First(i =>
                Data.Value.World.Person(roster[i]).Profile.PrimaryPosition != Position.Goalkeeper);
            match.Queue(new MatchCommand(match.Tick, side, 1, reserve));
        }

        private static int TimeToRelease(int side, Restart type, int tempo, int timeWasting,
            bool substitution = false, bool blocked = false, bool noOption = false, TeamPlan? change = null)
        {
            var plan = new TeamPlan { Tempo = tempo, TimeWasting = timeWasting };
            var match = Data.Value.Create(new MatchSetup(41) { Home = plan, Away = plan });
            match.Step();
            int x = type == Restart.GoalKick ? side == 0 ? 5500 : 99500 : 52500;
            if (type == Restart.Corner) x = side == 0 ? 105000 : 0;
            int y = type is Restart.ThrowIn or Restart.Corner ? 0 : 34000;
            int taker = side * 11 + (type == Restart.GoalKick ? 0 : 6);
            match.Players[taker].X = x;
            match.Players[taker].Y = y;
            match.Stop(side, type, x, y, taker);
            if (substitution) QueueFieldPlayer(match, side);
            if (change != null) match.Queue(new MatchCommand(match.Tick + 10, side, change));
            if (noOption)
            {
                foreach (var teamMate in match.Players.Where(p => p.Side == side && !p.Keeper && p.Index != taker))
                {
                    teamMate.X = teamMate.TargetX = 96000;
                    teamMate.Y = teamMate.TargetY = 3400 + teamMate.Index * 2500;
                    teamMate.VX = teamMate.VY = 0;
                }
            }
            if (blocked)
            {
                var rival = match.Players[(1 - side) * 11 + 10];
                rival.X = rival.TargetX = x + 1100;
                rival.Y = rival.TargetY = y;
                rival.VX = rival.VY = 0;
            }
            int start = match.Tick;
            while (match.Tick < 900 && !match.Events.Any(e => e.Kind == EventKind.Pass)) match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.True);
            if (substitution) Assert.That(match.Events.Any(e => e.Kind == EventKind.Change && e.Success), Is.True);
            return match.Tick - start;
        }

        [TestCase(0, Restart.ThrowIn)]
        [TestCase(1, Restart.ThrowIn)]
        [TestCase(0, Restart.IndirectFreeKick)]
        [TestCase(1, Restart.IndirectFreeKick)]
        [TestCase(0, Restart.GoalKick)]
        [TestCase(1, Restart.GoalKick)]
        public void QuickRestartShortensPreparationWhenTempoAndUrgencyAgree(int side, Restart type)
        {
            int normal = TimeToRelease(side, type, 50, 50);
            int quick = TimeToRelease(side, type, 65, 15);
            TestContext.Progress.WriteLine($"{type} · Seite {side} · {normal} → {quick} Schritte");
            Assert.That(quick, Is.InRange(normal / 2, normal - 1));
            Assert.That(TimeToRelease(side, type, 50, 15), Is.EqualTo(normal));
            Assert.That(TimeToRelease(side, type, 65, 50), Is.EqualTo(normal));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void QuickRestartFollowsTheLatestInstructionDuringTheStoppage(int side)
        {
            var fast = new TeamPlan { Tempo = 65, TimeWasting = 15 };
            int Normal() => TimeToRelease(side, Restart.ThrowIn, 50, 50);
            int Fast() => TimeToRelease(side, Restart.ThrowIn, 65, 15);
            Assert.That(TimeToRelease(side, Restart.ThrowIn, 65, 15, change: new TeamPlan()), Is.EqualTo(Normal()));
            Assert.That(TimeToRelease(side, Restart.ThrowIn, 50, 50, change: fast), Is.EqualTo(Fast()));
        }

        [TestCase(Restart.ThrowIn)]
        [TestCase(Restart.IndirectFreeKick)]
        [TestCase(Restart.GoalKick)]
        public void QuickRestartDoesNotOverrideDistancesOrSubstitutionDelay(Restart type)
        {
            int normal = TimeToRelease(0, type, 50, 50);
            Assert.That(TimeToRelease(0, type, 65, 15, blocked: true), Is.AtLeast(normal));
            Assert.That(TimeToRelease(0, type, 65, 15, noOption: true), Is.EqualTo(normal));
            Assert.That(TimeToRelease(0, type, 65, 15, substitution: true), Is.EqualTo(normal + 300));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void QuickRestartUsesAnAvailableReceiverInsideTheEarlyPassRange(int side)
        {
            var plan = new TeamPlan { Tempo = 65, TimeWasting = 15 };
            var m = Data.Value.Create(new MatchSetup(41) { Home = plan, Away = plan });
            m.Step();
            int off = side * 11;
            var taker = m.Players[off + 6];
            var near = m.Players[off + 7];
            var option = m.Players[off + 9];
            var marker = m.Players[(1 - side) * 11 + 2];
            m.Stop(side, Restart.ThrowIn, 52500, 0, taker.Index);
            foreach (var p in m.Players)
                p.Active = p == taker || p == near || p == option || p == marker;
            void Set(MatchPlayer p, int y)
            {
                p.X = p.TargetX = 52500;
                p.Y = p.TargetY = y;
                p.VX = p.VY = 0;
            }
            Set(taker, 0);
            Set(near, 1050);
            Set(option, 21600);
            Set(marker, 22500);
            while (m.Tick < 250 && !m.Events.Any(e => e.Kind == EventKind.Pass)) m.Step();
            var delivery = m.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(delivery.TargetId, Is.EqualTo(option.PersonId));
        }

        [Test]
        public void QuickRestartDoesNotShortenCornerPreparation()
        {
            Assert.That(TimeToRelease(0, Restart.Corner, 65, 15), Is.EqualTo(TimeToRelease(0, Restart.Corner, 50, 50)));
        }
    }
}
