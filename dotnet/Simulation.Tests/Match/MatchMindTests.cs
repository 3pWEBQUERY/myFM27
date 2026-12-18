using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Wahrnehmung, Reaktionszeit und Entscheidungen am Ball (ME-03, ME-10 bis ME-13).
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchMindTests
    {
        private const int M = Pitch.Metre;
        private const int Away = FormationShape.Slots;

        private static Actor Player(MatchEngine engine, int side, int slot) => engine.Actors[side * FormationShape.Slots + slot];

        private static void Steps(MatchEngine engine, int count)
        {
            for (int i = 0; i < count; i++) engine.Step();
        }

        [Test]
        public void APlayerSeesBehindHimOnlyWhenHeLooksAround()
        {
            var engine = MatchKit.Scene(3);
            engine.ScenePlayer(0, 6, 0, 0);
            engine.ScenePlayer(1, 9, -250, 0);
            engine.ScenePlayer(1, 2, 250, 0);
            engine.SceneBall(150, 0, 0, 0, 0, 0);
            var watcher = Player(engine, 0, 6);
            int rear = Away + 9, front = Away + 2, first = engine.Tick;
            engine.Step();
            Assert.That(watcher.SeenTick[rear], Is.EqualTo(first), "Der erste Blick in die Runde erfasst auch den Gegner im Rücken");
            Assert.That(watcher.SeenTick[front], Is.EqualTo(first));
            Assert.That(watcher.NextScan, Is.GreaterThan(first + 10), "Bis zum nächsten Umblicken vergeht Zeit");
            bool frontRefreshed = false;
            while (engine.Tick < watcher.NextScan)
            {
                engine.Step();
                Assert.That(watcher.SeenTick[rear], Is.EqualTo(first), "Ohne Umblicken bleibt das Bild vom Gegner im Rücken alt");
                frontRefreshed |= watcher.SeenTick[front] > first;
            }
            Assert.That(frontRefreshed, Is.True, "Was vor dem Körper liegt, sieht der Spieler bei jeder Entscheidung");
            Steps(engine, 12);
            Assert.That(watcher.SeenTick[rear], Is.GreaterThan(first), "Beim nächsten Umblicken wird das Bild erneuert");
        }

        private static int Looks(int vision, int anticipation)
        {
            var home = MatchKit.Reference(1, change: (slot, profile) => slot == 0 ? profile
                : profile.With(PlayerAttribute.Vision, vision).With(PlayerAttribute.Anticipation, anticipation));
            var engine = MatchKit.Engine(11, home);
            Steps(engine, 2 * Pitch.TicksOfMinutes(1));
            int looks = 0;
            for (int slot = 1; slot < FormationShape.Slots; slot++) looks += Player(engine, 0, slot).Scans;
            return looks;
        }

        [Test]
        public void VisionAndAnticipationShortenTheTimeBetweenLooks()
        {
            int poor = Looks(5, 12), good = Looks(19, 12), slow = Looks(12, 5), quick = Looks(12, 19);
            TestContext.Progress.WriteLine($"Umblicken in zwei Minuten, zehn Feldspieler: Übersicht 5 {poor}, 19 {good}; Antizipation 5 {slow}, 19 {quick}");
            Assert.That(good, Is.GreaterThan(poor * 3 / 2));
            Assert.That(quick, Is.GreaterThan(slow * 11 / 10));
        }

        [Test]
        public void AnticipationExtendsTheGuessAboutAPlayerOutOfSight()
        {
            var errors = new List<int>();
            foreach (int anticipation in new[] { 5, 12, 19 })
            {
                var engine = MatchKit.Scene(1, MatchKit.Reference(1, change: MatchKit.One(6, PlayerAttribute.Anticipation, anticipation)));
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(1, 9, -250, 0);
                var watcher = Player(engine, 0, 6);
                var runner = Player(engine, 1, 9);
                int j = runner.Index;
                // Vor 30 Schritten gesehen: Der Gegner lief mit 5 m/s quer. Seither ist er 7,5 m weiter.
                (watcher.SeenX[j], watcher.SeenY[j], watcher.SeenVX[j], watcher.SeenVY[j], watcher.SeenTick[j]) = (runner.X, runner.Y, 0, 5000, engine.Tick - 30);
                engine.Believed(watcher, j, out int x, out int y);
                Assert.That(x, Is.EqualTo(runner.X));
                errors.Add(runner.Y + 30 * 5000 - y);
            }
            TestContext.Progress.WriteLine($"Schätzfehler nach 1,5 s ohne Sicht: Antizipation 5 {errors[0] / (double)M:0.00} m, 12 {errors[1] / (double)M:0.00} m, 19 {errors[2] / (double)M:0.00} m");
            Assert.That(errors[0], Is.GreaterThan(errors[1]));
            Assert.That(errors[1], Is.GreaterThan(errors[2]));
            Assert.That(errors[2], Is.GreaterThan(0), "Auch der beste Spieler denkt die Bewegung nur begrenzt weiter");
        }

        private static double Reaction(int concentration, int anticipation, int tired, int surprise, int minute)
        {
            var home = MatchKit.Reference(1, change: (slot, profile) => slot != 6 ? profile
                : profile.With(PlayerAttribute.Concentration, concentration).With(PlayerAttribute.Anticipation, anticipation));
            var engine = MatchKit.Scene(1, home, minute: minute);
            engine.ScenePlayer(0, 6, 0, 0);
            var actor = Player(engine, 0, 6);
            actor.Tired = tired;
            long sum = 0;
            for (int i = 0; i < 2000; i++) sum += engine.Reaction(actor, surprise);
            return sum / 2000.0 / Pitch.TicksPerSecond;
        }

        [Test]
        public void ReactionTimeFollowsConcentrationAnticipationFatigueAndSurprise()
        {
            double normal = Reaction(12, 12, 0, 0, 20);
            double dull = Reaction(5, 12, 0, 0, 20), sharp = Reaction(19, 12, 0, 0, 20);
            double blind = Reaction(12, 5, 0, 0, 20), reading = Reaction(12, 19, 0, 0, 20);
            double tired = Reaction(12, 12, 1000, 0, 20), surprised = Reaction(12, 12, 0, 2, 20);
            double surprisedReader = Reaction(12, 19, 0, 2, 20);
            double early = Reaction(5, 12, 0, 0, 1), late = Reaction(5, 12, 0, 0, 44);
            TestContext.Progress.WriteLine($"Reaktionszeit: Referenz {normal:0.000} s, Konzentration 5 {dull:0.000} s, 19 {sharp:0.000} s, Antizipation 5 {blind:0.000} s, 19 {reading:0.000} s, "
                + $"müde {tired:0.000} s, überrascht {surprised:0.000} s, überrascht mit Antizipation 19 {surprisedReader:0.000} s, Konzentration 5 in Minute 1 {early:0.000} s, in Minute 44 {late:0.000} s");
            Assert.That(normal, Is.InRange(0.25, 0.45));
            Assert.That(dull, Is.GreaterThan(normal + 0.02));
            Assert.That(sharp, Is.LessThan(normal - 0.02));
            Assert.That(blind, Is.GreaterThan(normal + 0.02));
            Assert.That(reading, Is.LessThan(normal - 0.02));
            Assert.That(tired, Is.GreaterThan(normal + 0.05));
            Assert.That(surprised, Is.GreaterThan(normal + 0.08));
            Assert.That(surprisedReader, Is.LessThan(surprised - 0.03), "Antizipation dämpft die Überraschung");
            Assert.That(late, Is.GreaterThan(early + 0.01), "Schwache Konzentration lässt im Lauf der Partie nach");
        }

        [Test]
        public void EveryPlayerDecidesAgainWhenHisReactionTimeIsOver()
        {
            var engine = MatchKit.Engine(21);
            int ticks = 3 * Pitch.TicksOfMinutes(1);
            Steps(engine, ticks);
            foreach (var actor in engine.Actors)
            {
                Assert.That(actor.Decisions, Is.InRange(ticks / 12, ticks / 2), "Entscheidungen in drei Minuten");
                double mean = actor.ReactionSum / (double)actor.Decisions / Pitch.TicksPerSecond;
                Assert.That(mean, Is.InRange(0.25, 0.50), "Mittlere Reaktionszeit in Sekunden");
                Assert.That(actor.NextDecision, Is.LessThanOrEqualTo(engine.Tick + 3 * Pitch.TicksPerSecond));
            }
        }

        // Stürmer der Heimelf mit Ball frei vor dem Tor, nur der Torhüter steht noch dazwischen.
        [Test]
        public void AFreeStrikerInFrontOfGoalShoots()
        {
            int shots = 0, goals = 0, runs = 60;
            for (ulong seed = 1; seed <= (ulong)runs; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 10, 420, 20);
                engine.ScenePlayer(1, 0, 518, 0);
                engine.SceneOwner(0, 10);
                int from = engine.Events.Count;
                engine.SceneRun(5);
                if (engine.Count(MatchEventType.Shot, 0, from) > 0) shots++;
                if (engine.Count(MatchEventType.Goal, 0, from) > 0) goals++;
            }
            TestContext.Progress.WriteLine($"Frei vor dem Tor aus 10 m: Abschluss in {shots} von {runs} Szenen, Tor in {goals}");
            Assert.That(shots, Is.GreaterThanOrEqualTo(runs * 9 / 10));
            Assert.That(goals, Is.InRange(runs / 5, runs * 9 / 10), "Weder sicher noch aussichtslos");
        }

        // Verteidiger mit Ball, zwei Gegner unmittelbar vor ihm, keine Anspielstation.
        private static (int Clearances, int Lost) Pressed(int x, int runs)
        {
            int clearances = 0, lost = 0;
            for (ulong seed = 1; seed <= (ulong)runs; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 2, x, 30);
                engine.ScenePlayer(1, 9, x + 12, 30);
                engine.ScenePlayer(1, 10, x + 8, 42);
                engine.SceneOwner(0, 2);
                int from = engine.Events.Count;
                engine.SceneRun(3);
                if (engine.Count(MatchEventType.Clearance, 0, from) > 0) clearances++;
                else if (engine.Count(MatchEventType.Recovery, 1, from) > 0) lost++;
            }
            return (clearances, lost);
        }

        [Test]
        public void ADefenderUnderPressureInHisOwnThirdClearsTheBall()
        {
            const int Runs = 80;
            var deep = Pressed(-400, Runs);
            var midfield = Pressed(0, Runs);
            TestContext.Progress.WriteLine($"Verteidiger ohne Anspielstation, zwei Gegner auf 1,2 m: 12 m vor dem eigenen Tor klären {deep.Clearances} von {Runs} ({deep.Lost} verlieren den Ball), "
                + $"an der Mittellinie klären {midfield.Clearances} ({midfield.Lost} verlieren den Ball)");
            Assert.That(deep.Clearances, Is.GreaterThan(Runs / 2));
            Assert.That(midfield.Clearances, Is.EqualTo(0), "Geklärt wird nur im eigenen Drittel");
        }

        [Test]
        public void TheCarrierPrefersTheFreeMateOverTheMarkedOne()
        {
            int free = 0, marked = 0, runs = 120;
            for (ulong seed = 1; seed <= (ulong)runs; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(0, 9, 180, -160);
                engine.ScenePlayer(0, 10, 180, 160);
                // Der Gegner steht in der Passlinie zum rechten Mitspieler, die Abwehr weit hinten.
                engine.ScenePlayer(1, 3, 150, 138);
                engine.ScenePlayer(1, 2, 420, 0);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
                int from = engine.Events.Count;
                engine.SceneRun(4);
                for (int i = from; i < engine.Events.Count; i++)
                {
                    var e = engine.Events[i];
                    if (e.Type != MatchEventType.Pass || e.Side != 0 || e.Player != 6) continue;
                    // Der gemeinte Empfänger steht im Zielpunkt des Passes.
                    if (e.EndY < 0) free++; else marked++;
                    break;
                }
            }
            TestContext.Progress.WriteLine($"Erster Pass in {runs} Szenen: {free} zum freien, {marked} zum gedeckten Mitspieler");
            Assert.That(free + marked, Is.GreaterThan(runs / 3), "Der Ballführende spielt ab");
            Assert.That(free, Is.GreaterThan(marked * 2));
        }

        [Test]
        public void ACarrierWithSpaceRunsWithTheBall()
        {
            int carried = 0, runs = 40;
            long gain = 0;
            for (ulong seed = 1; seed <= (ulong)runs; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
                int from = engine.Events.Count, startX = engine.Ball.X;
                Steps(engine, 4 * Pitch.TicksPerSecond);
                gain += engine.Ball.X - startX;
                var carrier = Player(engine, 0, 6);
                bool close = FixedMath.Length(engine.Ball.X - carrier.X, engine.Ball.Y - carrier.Y) < 4 * M;
                if (engine.Count(MatchEventType.Pass, 0, from) == 0 && engine.Ball.X - startX > 12 * M && close) carried++;
            }
            TestContext.Progress.WriteLine($"Freier Raum vor dem Ballführenden: {carried} von {runs} führen den Ball, im Mittel {gain / (double)runs / M:0.0} m in 4 s");
            Assert.That(carried, Is.GreaterThanOrEqualTo(runs * 9 / 10));
        }

        private sealed class OptionLog : IMatchProbe
        {
            internal readonly HashSet<string> Seen = new HashSet<string>(), Taken = new HashSet<string>();
            private string last = "";

            public void Option(MatchEngine engine, Actor actor, PlanKind kind, PassKind pass, int receiver, int x, int y, int utility)
            {
                last = kind == PlanKind.Pass ? "Pass " + pass : kind.ToString();
                Seen.Add(last);
            }

            public void Chosen(MatchEngine engine, Actor actor, PlanKind kind, int x, int y, int utility) =>
                Taken.Add(kind == PlanKind.Pass ? "Pass " + actor.PlanPass : kind.ToString());
        }

        [Test]
        public void AllOptionsOnTheBallAreWeighedAndEachOneIsChosenSometimes()
        {
            var log = new OptionLog();
            var engine = MatchKit.Engine(31, MatchKit.Side(MatchKit.TopLeagueTeams()[0]), MatchKit.Side(MatchKit.TopLeagueTeams()[1]));
            engine.Debug = log;
            engine.Run();
            string[] options =
            {
                "Hold", "Shot", "Dribble", "Clear", "Pass Flat", "Pass High", "Pass Through", "Pass Cross", "Pass Back", "Pass Direct"
            };
            TestContext.Progress.WriteLine("Bewertete Optionen: " + string.Join(", ", log.Seen.OrderBy(s => s)) + " · gewählt: " + string.Join(", ", log.Taken.OrderBy(s => s)));
            foreach (string option in options)
            {
                Assert.That(log.Seen, Does.Contain(option), "Option wird bewertet");
                Assert.That(log.Taken, Does.Contain(option), "Option wird gewählt");
            }
        }

        // Gewicht des möglichen Ballverlusts für den zentralen Mittelfeldspieler der Heimelf.
        private static int Risk(int mentality = 2, string? role = null, PlayerAttribute? attribute = null, int value = 12,
            int pressure = 10, int minute = 20, int homeGoals = 0, int awayGoals = 0)
        {
            var orders = TeamInstructions.Balanced.With(Instruction.Mentality, mentality);
            var home = MatchKit.Reference(1, "4-4-2", orders, attribute == null ? null : MatchKit.One(6, attribute.Value, value));
            var engine = MatchKit.Engine(1, home);
            if (role != null) engine.Issue(MatchCommandType.SetRole, 0, 6, MatchKit.Rules.Tactics.BallRole(role).Id);
            if (minute < 45) engine.SceneClear(minute, true);
            else (engine.Period, engine.PeriodStart) = (2, engine.Tick - Pitch.TicksOfMinutes(minute - 45));
            Assert.That(engine.Minute, Is.EqualTo(minute));
            (engine.Teams[0].Goals, engine.Teams[1].Goals) = (homeGoals, awayGoals);
            return engine.RiskWeight(Player(engine, 0, 6), engine.Teams[0], pressure * M);
        }

        [Test]
        public void TheWeightOfRiskFollowsMentalityRolePersonalityScoreAndMinute()
        {
            int normal = Risk();
            Assert.That(Risk(mentality: 0), Is.GreaterThan(Risk(mentality: 1)));
            Assert.That(Risk(mentality: 1), Is.GreaterThan(normal));
            Assert.That(normal, Is.GreaterThan(Risk(mentality: 3)));
            Assert.That(Risk(mentality: 3), Is.GreaterThan(Risk(mentality: 4)), "Offensive Mentalität nimmt mehr Risiko");
            Assert.That(Risk(role: "Playmaker"), Is.LessThan(normal), "Der Spielmacher sucht den riskanten Pass");
            Assert.That(Risk(attribute: PlayerAttribute.Flair, value: 19), Is.LessThan(normal));
            Assert.That(Risk(attribute: PlayerAttribute.Flair, value: 5), Is.GreaterThan(normal));
            // Mut zählt, wenn ein Gegner nahe ist.
            Assert.That(Risk(attribute: PlayerAttribute.Bravery, value: 19), Is.EqualTo(normal));
            Assert.That(Risk(attribute: PlayerAttribute.Bravery, value: 19, pressure: 2), Is.LessThan(Risk(pressure: 2)));
            Assert.That(Risk(attribute: PlayerAttribute.Bravery, value: 5, pressure: 2), Is.GreaterThan(Risk(pressure: 2)));
            // Spielstand und Minute: Rückstand ab der 60. Minute erhöht das Risiko, Führung ab der 70. senkt es.
            Assert.That(Risk(minute: 40, awayGoals: 1), Is.EqualTo(normal));
            int trailing = Risk(minute: 80, awayGoals: 1), level = Risk(minute: 80), leading = Risk(minute: 85, homeGoals: 1);
            Assert.That(trailing, Is.LessThan(level));
            Assert.That(Risk(minute: 90, awayGoals: 1), Is.LessThan(Risk(minute: 65, awayGoals: 1)), "Je später, desto mehr");
            Assert.That(leading, Is.GreaterThan(level));
            Assert.That(Risk(attribute: PlayerAttribute.Determination, value: 19, minute: 80, awayGoals: 1), Is.LessThan(trailing), "Entschlossenheit bei Rückstand");
            Assert.That(Risk(attribute: PlayerAttribute.Determination, value: 19, minute: 80), Is.EqualTo(level));
            TestContext.Progress.WriteLine($"Risikogewicht: ausgewogen {normal}, sehr defensiv {Risk(mentality: 0)}, sehr offensiv {Risk(mentality: 4)}, Spielmacher {Risk(role: "Playmaker")}, "
                + $"Rückstand in Minute 80 {trailing}, Führung in Minute 85 {leading}");
        }

        [Test]
        public void TeamworkFavoursTheBetterPlacedMateAndRoleAndMentalityMoveTheShot()
        {
            // Anteil der Szenen, in denen der Mittelfeldspieler aus 24 m selbst abschliesst, statt den Stürmer anzuspielen.
            static int Shots(int mentality, int teamwork)
            {
                int shots = 0;
                var orders = TeamInstructions.Balanced.With(Instruction.Mentality, mentality);
                for (ulong seed = 1; seed <= 150; seed++)
                {
                    var engine = MatchKit.Scene(seed, MatchKit.Reference(1, "4-4-2", orders, MatchKit.One(6, PlayerAttribute.Teamwork, teamwork)));
                    engine.ScenePlayer(0, 6, 290, 0);
                    engine.ScenePlayer(0, 10, 400, 90);
                    engine.ScenePlayer(1, 2, 440, -40);
                    engine.ScenePlayer(1, 3, 460, 60);
                    engine.ScenePlayer(1, 0, 518, 0);
                    engine.SceneOwner(0, 6);
                    int from = engine.Events.Count;
                    engine.SceneRun(4);
                    for (int i = from; i < engine.Events.Count; i++)
                    {
                        var e = engine.Events[i];
                        if (e.Side != 0 || e.Type != MatchEventType.Shot && e.Type != MatchEventType.Pass) continue;
                        if (e.Type == MatchEventType.Shot && e.Player == 6) shots++;
                        break;
                    }
                }
                return shots;
            }
            int defensive = Shots(0, 12), offensive = Shots(4, 12), selfish = Shots(2, 3), teamPlayer = Shots(2, 20);
            TestContext.Progress.WriteLine($"Eigener Abschluss aus 24 m in 150 Szenen: sehr defensiv {defensive}, sehr offensiv {offensive}, Teamwork 3 {selfish}, Teamwork 20 {teamPlayer}");
            Assert.That(offensive, Is.GreaterThan(defensive));
            Assert.That(selfish, Is.GreaterThan(teamPlayer));
        }
    }
}
