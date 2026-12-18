using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Kennzahlen nach DAT-02 in der Abgrenzung von V8, Zählwerte nach V17 und erwartete Tore nach V18.
    public sealed class MatchStatisticsTests
    {
        private const int M = Pitch.Metre;

        private static MatchEvent Event(MatchEventType type, EventOutcome outcome, int side, int detail = 0, int xMetres = 0, int value = 0, int tick = 0) =>
            new MatchEvent(tick, type, outcome, side, 5, 255, detail, xMetres * M, 0, 0, 0, value);

        private static MatchEvent Period(int period) => Event(MatchEventType.PeriodStart, EventOutcome.None, 0, period);

        [Test]
        public void TheFiguresFromTheEventsEqualTheCountersOfTheEngine()
        {
            int corners = 0, awarded = 0, penalties = 0, given = 0;
            foreach (var engine in MatchKit.Sample)
            {
                var statistics = MatchStatistics.Of(engine);
                for (int side = 0; side < 2; side++)
                {
                    var team = engine.Teams[side];
                    var figures = statistics[side];
                    Assert.That(figures[TeamStat.Goals], Is.EqualTo(team.Goals));
                    Assert.That(figures[TeamStat.Shots], Is.EqualTo(team.Shots), "Schüsse");
                    Assert.That(figures[TeamStat.ShotsOnTarget], Is.EqualTo(team.OnTarget), "Schüsse aufs Tor");
                    Assert.That(figures[TeamStat.ShotsInBox], Is.EqualTo(team.ShotsInBox), "Schüsse aus dem Strafraum");
                    Assert.That(figures[TeamStat.ExpectedGoalsMillis], Is.EqualTo(team.XgMillis), "erwartete Tore");
                    Assert.That(figures[TeamStat.Passes], Is.EqualTo(team.PassesTried), "gespielte Pässe");
                    Assert.That(figures[TeamStat.PassesCompleted], Is.EqualTo(team.PassesMade), "angekommene Pässe");
                    Assert.That(figures[TeamStat.Fouls], Is.EqualTo(team.Fouls), "Fouls");
                    Assert.That(figures[TeamStat.YellowCards], Is.EqualTo(team.Yellows), "Gelbe Karten");
                    Assert.That(figures[TeamStat.RedCards], Is.EqualTo(team.Reds), "Rote Karten");
                    Assert.That(figures[TeamStat.Offsides], Is.EqualTo(team.Offsides), "Abseits");
                    Assert.That(figures[TeamStat.HeadedGoals], Is.EqualTo(team.HeadedGoals), "Kopfballtore");
                    Assert.That(figures[TeamStat.SetPieceGoals], Is.EqualTo(team.SetPieceGoals), "Tore nach Standards");
                    Assert.That(figures[TeamStat.PenaltyGoals], Is.EqualTo(team.PenaltiesScored), "verwandelte Strafstösse");
                    Assert.That(figures[TeamStat.PossessionTicks], Is.EqualTo(team.PossessionTicks));
                    Assert.That(figures[TeamStat.DistanceMetres], Is.EqualTo((int)(engine.RegularDistance[side] / M)));
                    // Eine Ecke oder ein Strafstoss kurz vor dem Pausenpfiff wird zugesprochen, aber nicht mehr ausgeführt.
                    Assert.That(figures[TeamStat.Corners], Is.InRange(team.Corners - 2, team.Corners), "ausgeführte Ecken");
                    Assert.That(figures[TeamStat.Penalties], Is.InRange(team.Penalties - 1, team.Penalties), "ausgeführte Strafstösse");
                    (corners, awarded, penalties, given) = (corners + figures[TeamStat.Corners], awarded + team.Corners,
                        penalties + figures[TeamStat.Penalties], given + team.Penalties);
                }
            }
            TestContext.Progress.WriteLine($"Acht Partien, ausgeführt von zugesprochen: Ecken {corners} von {awarded}, Strafstösse {penalties} von {given}");
        }

        [Test]
        public void PassesAreSplitIntoShortMediumAndLongAtFifteenAndThirtyMetres()
        {
            var events = new List<MatchEvent> { Period(1) };
            foreach (int decimetres in new[] { 1, 150, 151, 300, 301, 600 })
            {
                events.Add(Event(MatchEventType.Pass, EventOutcome.Completed, 0, value: decimetres));
                events.Add(Event(MatchEventType.Pass, EventOutcome.Failed, 0, value: decimetres));
            }
            events.Add(Event(MatchEventType.Pass, EventOutcome.Completed, 0, (int)PassKind.Cross, value: 250));
            events.Add(Event(MatchEventType.ThrowIn, EventOutcome.None, 0, (int)PassKind.Throw, value: 80));
            var team = MatchStatistics.FromEvents(events).Home;
            Assert.That((team[TeamStat.ShortPasses], team[TeamStat.ShortPassesCompleted]), Is.EqualTo((4, 2)));
            Assert.That((team[TeamStat.MediumPasses], team[TeamStat.MediumPassesCompleted]), Is.EqualTo((5, 3)));
            Assert.That((team[TeamStat.LongPasses], team[TeamStat.LongPassesCompleted]), Is.EqualTo((4, 2)));
            Assert.That((team[TeamStat.Crosses], team[TeamStat.CrossesCompleted]), Is.EqualTo((1, 1)));
            Assert.That(team[TeamStat.ThrowIns], Is.EqualTo(1), "Einwürfe zählen getrennt und nicht zur Passquote.");
            Assert.That((team[TeamStat.Passes], team[TeamStat.PassesCompleted], team.PassAccuracyPermille), Is.EqualTo((13, 7, 538)));

            int shortShare = 0, mediumShare = 0, longShare = 0, all = 0;
            foreach (var engine in MatchKit.Sample)
                for (int side = 0; side < 2; side++)
                {
                    var figures = MatchStatistics.Of(engine)[side];
                    Assert.That(figures[TeamStat.ShortPasses] + figures[TeamStat.MediumPasses] + figures[TeamStat.LongPasses], Is.EqualTo(figures[TeamStat.Passes]));
                    Assert.That(figures[TeamStat.ShortPassesCompleted] + figures[TeamStat.MediumPassesCompleted] + figures[TeamStat.LongPassesCompleted],
                        Is.EqualTo(figures[TeamStat.PassesCompleted]));
                    (shortShare, mediumShare, longShare, all) = (shortShare + figures[TeamStat.ShortPasses], mediumShare + figures[TeamStat.MediumPasses],
                        longShare + figures[TeamStat.LongPasses], all + figures[TeamStat.Passes]);
                }
            TestContext.Progress.WriteLine($"Pässe nach Länge in acht Partien: kurz {shortShare * 100.0 / all:0.0} %, mittel {mediumShare * 100.0 / all:0.0} %, lang {longShare * 100.0 / all:0.0} %");
            Assert.That(shortShare, Is.GreaterThan(mediumShare));
            Assert.That(mediumShare, Is.GreaterThan(longShare));
        }

        [Test]
        public void BallWinsAreCountedByThirdInTheDirectionOfPlay()
        {
            // Die Heimelf spielt zuerst in Richtung der positiven x-Achse, nach der Pause umgekehrt.
            var events = new List<MatchEvent>
            {
                Period(1),
                Event(MatchEventType.Recovery, EventOutcome.Won, 0, xMetres: -30), Event(MatchEventType.Recovery, EventOutcome.Won, 0, xMetres: 0),
                Event(MatchEventType.Recovery, EventOutcome.Won, 0, xMetres: 30), Event(MatchEventType.Recovery, EventOutcome.Won, 1, xMetres: 30),
                Period(2),
                Event(MatchEventType.Recovery, EventOutcome.Won, 0, xMetres: 30), Event(MatchEventType.Recovery, EventOutcome.Won, 1, xMetres: 30),
                Event(MatchEventType.Recovery, EventOutcome.Won, 1, xMetres: 17), Event(MatchEventType.Recovery, EventOutcome.Won, 1, xMetres: 18)
            };
            var statistics = MatchStatistics.FromEvents(events);
            Assert.That((statistics.Home[TeamStat.BallWinsOwnThird], statistics.Home[TeamStat.BallWinsMiddleThird], statistics.Home[TeamStat.BallWinsFinalThird]),
                Is.EqualTo((2, 1, 1)));
            Assert.That((statistics.Away[TeamStat.BallWinsOwnThird], statistics.Away[TeamStat.BallWinsMiddleThird], statistics.Away[TeamStat.BallWinsFinalThird]),
                Is.EqualTo((1, 1, 2)));
            foreach (var engine in MatchKit.Sample)
                for (int side = 0; side < 2; side++)
                {
                    var figures = MatchStatistics.Of(engine)[side];
                    Assert.That(figures[TeamStat.BallWinsOwnThird] + figures[TeamStat.BallWinsMiddleThird] + figures[TeamStat.BallWinsFinalThird],
                        Is.EqualTo(figures[TeamStat.BallWins]));
                }
        }

        [Test]
        public void PressingIntensityIsTheOpponentsPassesPerDefensiveAction()
        {
            var events = new List<MatchEvent> { Period(1) };
            for (int i = 0; i < 30; i++) events.Add(Event(MatchEventType.Pass, EventOutcome.Completed, 1, value: 100));
            events.Add(Event(MatchEventType.Tackle, EventOutcome.Missed, 0));
            events.Add(Event(MatchEventType.Tackle, EventOutcome.Clean, 0));
            events.Add(Event(MatchEventType.Interception, EventOutcome.Won, 0));
            events.Add(Event(MatchEventType.Foul, EventOutcome.None, 0));
            var statistics = MatchStatistics.FromEvents(events);
            Assert.That(statistics.Home.DefensiveActions, Is.EqualTo(4));
            Assert.That(statistics.PressingHundredths(0), Is.EqualTo(750), "30 Pässe des Gegners auf vier Defensivaktionen");
            Assert.That(statistics.PressingHundredths(1), Is.Zero, "Ohne Defensivaktion gibt es keinen Wert.");

            // Dieselben zwölf Partien mit niedriger und hoher Pressingintensität der Heimelf.
            const int games = 12;
            var low = new double[games];
            var high = new double[games];
            System.Threading.Tasks.Parallel.For(0, 2 * games, n =>
            {
                var orders = TeamInstructions.Balanced.With(Instruction.PressIntensity, n < games ? 0 : 2);
                var engine = MatchKit.Play(700 + (ulong)(n % games), MatchKit.Reference(1, instructions: orders), MatchKit.Reference(2));
                (n < games ? low : high)[n % games] = MatchStatistics.Of(engine).PressingHundredths(0) / 100.0;
            });
            TestContext.Progress.WriteLine($"Pässe des Gegners je Defensivaktion in {games} Partien: Pressingintensität niedrig {low.Average():0.00}, hoch {high.Average():0.00}");
            Assert.That(high.Average(), Is.LessThan(low.Average() * 0.95), "Wer intensiver presst, lässt weniger Pässe je Defensivaktion zu.");
        }

        [Test]
        public void ExpectedGoalsComeFromTheFixedTableOfV18()
        {
            var engine = MatchKit.Engine(1);
            int At(double depth, double wide, bool header = false, bool penalty = false, bool freeKick = false) =>
                engine.ExpectedGoals(Pitch.HalfLength - (int)(depth * M), (int)(wide * M), header, penalty, freeKick);
            Assert.That(At(5, 0), Is.EqualTo(400), "Torraum");
            Assert.That(At(5, -9), Is.EqualTo(400));
            Assert.That(At(10, 9), Is.EqualTo(220), "bis 11 m tief");
            Assert.That(At(16, -9), Is.EqualTo(110), "bis 16,5 m tief");
            Assert.That(At(5, 15), Is.EqualTo(50), "übriger Strafraum");
            Assert.That(At(24, 0), Is.EqualTo(40), "bis 25 m in Strafraumbreite");
            Assert.That(At(26, 0), Is.EqualTo(15), "alles Übrige");
            Assert.That(At(10, 25), Is.EqualTo(15));
            Assert.That(At(10, 0, header: true), Is.EqualTo(132), "Kopfball: Zonenwert mal 0,6");
            Assert.That(At(22, 5, freeKick: true), Is.EqualTo(60), "direkter Freistoss bis 30 m");
            Assert.That(At(35, 0, freeKick: true), Is.EqualTo(15));
            Assert.That(At(11, 0, penalty: true), Is.EqualTo(770), "Strafstoss");

            int shots = 0, millis = 0;
            foreach (var game in MatchKit.Sample)
                for (int side = 0; side < 2; side++)
                {
                    var figures = MatchStatistics.Of(game)[side];
                    Assert.That(figures[TeamStat.ExpectedGoalsMillis], Is.EqualTo(game.Events.Where(e => e.Type == MatchEventType.Shot && e.Side == side).Sum(e => e.Value)));
                    Assert.That(figures.ShotQualityMillis, Is.EqualTo(figures[TeamStat.Shots] == 0 ? 0 : figures[TeamStat.ExpectedGoalsMillis] / figures[TeamStat.Shots]));
                    (shots, millis) = (shots + figures[TeamStat.Shots], millis + figures[TeamStat.ExpectedGoalsMillis]);
                }
            TestContext.Progress.WriteLine($"Schussqualität in acht Partien: {millis / 1000.0:0.0} erwartete Tore aus {shots} Schüssen, {millis / (double)shots / 1000:0.000} je Schuss");
            Assert.That(millis / (double)shots, Is.InRange(50, 250));
        }

        [Test]
        public void GoalsAreCountedByHalfAndKindAsInV17()
        {
            var events = new List<MatchEvent>
            {
                Period(1), Event(MatchEventType.Goal, EventOutcome.Scored, 0, 1 << 4 | 1),
                Period(2), Event(MatchEventType.Goal, EventOutcome.Scored, 0, 2 << 4 | 2), Event(MatchEventType.Goal, EventOutcome.Scored, 0, 2 << 4 | 2 | 4),
                Event(MatchEventType.Goal, EventOutcome.Scored, 1, 2 << 4 | 8),
                Period(3), Event(MatchEventType.Goal, EventOutcome.Scored, 1, 3 << 4),
                Period(5), Event(MatchEventType.ShootoutKick, EventOutcome.Scored, 0)
            };
            var statistics = MatchStatistics.FromEvents(events);
            var home = statistics.Home;
            Assert.That((home[TeamStat.Goals], home[TeamStat.RegularGoals], home[TeamStat.SecondHalfGoals]), Is.EqualTo((3, 3, 2)));
            Assert.That((home[TeamStat.HeadedGoals], home[TeamStat.SetPieceGoals], home[TeamStat.PenaltyGoals], home[TeamStat.OwnGoalsFor]), Is.EqualTo((1, 2, 1, 0)));
            Assert.That((statistics.Away[TeamStat.Goals], statistics.Away[TeamStat.RegularGoals], statistics.Away[TeamStat.OwnGoalsFor]), Is.EqualTo((2, 1, 1)),
                "Ein Tor in der Verlängerung zählt nicht zur regulären Spielzeit, das Elfmeterschiessen gar nicht.");
            Assert.That(statistics.Goalless, Is.False);
            var late = MatchStatistics.FromEvents(new List<MatchEvent> { Period(1), Period(2), Period(3), Event(MatchEventType.Goal, EventOutcome.Scored, 0, 3 << 4) });
            Assert.That(late.Goalless, Is.True, "Torlos ist eine Partie, die nach 90 Minuten 0:0 steht.");
        }

        [Test]
        public void ShotsAndCardsAreCountedByOutcomeAndKind()
        {
            var events = new List<MatchEvent> { Period(1) };
            foreach (var outcome in new[] { EventOutcome.Scored, EventOutcome.Held, EventOutcome.Parried, EventOutcome.OnTarget, EventOutcome.OffTarget,
                         EventOutcome.Blocked, EventOutcome.Woodwork })
                events.Add(Event(MatchEventType.Shot, outcome, 0, outcome == EventOutcome.Held ? (int)ShotKind.Header | 8 : 0, value: 100));
            events.Add(Event(MatchEventType.ShootoutKick, EventOutcome.Scored, 0));
            events.Add(Event(MatchEventType.Card, EventOutcome.None, 1, (int)CardKind.Yellow));
            events.Add(Event(MatchEventType.Card, EventOutcome.None, 1, (int)CardKind.SecondYellow));
            events.Add(Event(MatchEventType.Card, EventOutcome.None, 1, (int)CardKind.Red));
            var statistics = MatchStatistics.FromEvents(events);
            var home = statistics.Home;
            Assert.That((home[TeamStat.Shots], home[TeamStat.ShotsOnTarget], home[TeamStat.ShotsBlocked], home[TeamStat.ShotsWoodwork]), Is.EqualTo((7, 4, 1, 1)),
                "Geblockte Schüsse zählen als Schuss, Pfosten und Latte nicht als Schuss aufs Tor, das Elfmeterschiessen gar nicht.");
            Assert.That((home[TeamStat.ShotsInBox], home[TeamStat.HeadedShots], home[TeamStat.ExpectedGoalsMillis], home.ShotQualityMillis), Is.EqualTo((1, 1, 700, 100)));
            Assert.That((statistics.Away[TeamStat.YellowCards], statistics.Away[TeamStat.RedCards]), Is.EqualTo((2, 2)),
                "Die zweite Verwarnung ist eine Gelbe Karte und ein Platzverweis.");
        }

        [Test]
        public void PossessionAndDistanceComeFromTheEngine()
        {
            foreach (var engine in MatchKit.Sample)
            {
                var statistics = MatchStatistics.Of(engine);
                Assert.That(statistics.PossessionPermille(0) + statistics.PossessionPermille(1), Is.InRange(999, 1000));
                Assert.That(statistics.PossessionPermille(0), Is.InRange(250, 750));
                for (int side = 0; side < 2; side++)
                    Assert.That(statistics[side][TeamStat.DistanceMetres], Is.InRange(90_000, 160_000), "Laufleistung einer Mannschaft in der regulären Spielzeit");
            }
            Assert.That(MatchStatistics.FromEvents(new List<MatchEvent>()).PossessionPermille(0), Is.EqualTo(500));
        }
    }
}
