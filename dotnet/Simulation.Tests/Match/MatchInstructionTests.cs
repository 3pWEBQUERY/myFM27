using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Teamanweisungen nach V4 in ganzen Partien: Tempo, Passlänge, Spielaufbau, Pressingintensität und Zeitspiel.
    // Mentalität, Breite, Abwehrlinie, Pressinghöhe und Zweikampfhärte sind in MatchShapeTests, MatchMindTests und MatchCoreTests geprüft.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchInstructionTests
    {
        private const int Games = 6;
        private const int M = Pitch.Metre;

        // Kennzahlen der Heimelf über sechs Partien mit einer Anweisung. Der Gegner spielt ausgewogen.
        private sealed class Figures
        {
            public double PassesPerMinute, PassRate, Length, LongShare, WideShare, CentreShare, ForwardShare, Hold, KickShare, Tackles, Sprints, Minutes, ShotsAgainst, OnBall;
            public int Releases;
        }

        private static readonly Dictionary<(Instruction, int), Lazy<Figures>> cache = new Dictionary<(Instruction, int), Lazy<Figures>>();

        private static Figures Measure(Instruction instruction, int level)
        {
            Lazy<Figures> entry;
            // Die ausgewogene Stufe ist bei allen Anweisungen dieselbe Mannschaft.
            var key = level == default(TeamInstructions)[instruction] ? (Instruction.Mentality, 2) : (instruction, level);
            lock (cache)
                if (!cache.TryGetValue(key, out entry!))
                    cache[key] = entry = new Lazy<Figures>(() => Play(default(TeamInstructions).With(key.Item1, key.Item2)));
            return entry.Value;
        }

        private static Figures Play(TeamInstructions orders)
        {
            var games = new MatchEngine[Games];
            System.Threading.Tasks.Parallel.For(0, Games, g =>
            {
                games[g] = MatchKit.Engine(700 + (ulong)g, MatchKit.Reference(1, instructions: orders));
                games[g].Run();
            });
            double tried = 0, made = 0, possession = 0, length = 0, passes = 0, far = 0, wide = 0, centre = 0, forward = 0, hold = 0, releases = 0, kicks = 0;
            double onBall = 0, spells = 0;
            var figures = new Figures();
            foreach (var game in games)
            {
                var team = game.Teams[0];
                (tried, made, possession) = (tried + team.PassesTried, made + team.PassesMade, possession + team.PossessionTicks);
                figures.Minutes += game.Tick / (double)Pitch.TicksOfMinutes(1) / Games;
                figures.ShotsAgainst += game.Teams[1].Shots / (double)Games;
                foreach (var line in team.Lines)
                {
                    figures.Tackles += line.Tackles / (double)Games;
                    figures.Sprints += line.Sprints / (double)Games;
                }
                int direction = 1, receiver = -1, received = 0;
                foreach (var e in game.Events)
                {
                    // Zeit am Ball: von der Annahme bis zum Pass oder Schuss desselben Spielers.
                    if (e.Type == MatchEventType.Reception) (receiver, received) = (e.Side == 0 ? e.Player : -1, e.Tick);
                    else if (receiver >= 0 && e.Side == 0 && e.Player == receiver && (e.Type == MatchEventType.Pass || e.Type == MatchEventType.Shot))
                    {
                        (onBall, spells) = (onBall + e.Tick - received, spells + 1);
                        receiver = -1;
                    }
                    else if (e.Type == MatchEventType.Tackle || e.Type == MatchEventType.Foul || e.Type == MatchEventType.OutOfPlay || e.Type == MatchEventType.Interception) receiver = -1;
                    // Die Heimelf wechselt mit jeder Halbzeit die Seite.
                    if (e.Type == MatchEventType.PeriodStart) direction = e.Detail % 2 == 1 ? 1 : -1;
                    if (e.Side != 0) continue;
                    if (e.Type == MatchEventType.KeeperRelease)
                    {
                        (hold, releases) = (hold + e.Value, releases + 1);
                        if (e.Detail == 1) kicks++;
                    }
                    // Nur Pässe aus dem laufenden Spiel.
                    if (e.Type != MatchEventType.Pass || e.Detail >> 5 != 0) continue;
                    (passes, length) = (passes + 1, length + e.Value);
                    if (e.Value > 300) far++;
                    if (Math.Abs(e.EndY * 1000) > MatchKit.Rules.V[(int)P.WideLane] * M) wide++;
                    if (Math.Abs(e.EndY * 1000) < MatchKit.Rules.V[(int)P.CentreLane] * M) centre++;
                    if ((e.EndX - e.X) * direction > 0) forward++;
                }
            }
            (figures.PassesPerMinute, figures.PassRate) = (tried / (possession / Pitch.TicksOfMinutes(1)), made * 100 / tried);
            (figures.Length, figures.LongShare, figures.WideShare) = (length / passes / 10, far * 100 / passes, wide * 100 / passes);
            (figures.CentreShare, figures.ForwardShare) = (centre * 100 / passes, forward * 100 / passes);
            figures.OnBall = onBall / spells / Pitch.TicksPerSecond;
            (figures.Hold, figures.Releases, figures.KickShare) = (hold / Math.Max(1, releases) / Pitch.TicksPerSecond, (int)releases, kicks * 100 / Math.Max(1, releases));
            return figures;
        }

        [Test]
        public void TempoDecidesHowLongAPlayerKeepsTheBall()
        {
            var low = Measure(Instruction.Tempo, 0);
            var mid = Measure(Instruction.Tempo, 1);
            var high = Measure(Instruction.Tempo, 2);
            TestContext.Progress.WriteLine($"Tempo niedrig / normal / hoch in {Games} Partien: Zeit am Ball von der Annahme bis zum Abspiel {low.OnBall:F2} / {mid.OnBall:F2} / {high.OnBall:F2} s, "
                + $"Pässe je Minute Ballbesitz {low.PassesPerMinute:F1} / {mid.PassesPerMinute:F1} / {high.PassesPerMinute:F1}, "
                + $"Torhüter hält den Ball {low.Hold:F1} / {mid.Hold:F1} / {high.Hold:F1} s, Passquote {low.PassRate:F1} / {mid.PassRate:F1} / {high.PassRate:F1} %");
            Assert.That(low.OnBall, Is.GreaterThan(mid.OnBall + 0.1), "Bei niedrigem Tempo hält der Spieler den Ball länger.");
            Assert.That(high.OnBall, Is.LessThan(mid.OnBall - 0.1), "Bei hohem Tempo spielt er früher ab.");
            Assert.That(high.PassesPerMinute, Is.GreaterThan(low.PassesPerMinute + 0.5));
            Assert.That(high.Hold, Is.LessThan(mid.Hold - 1.0), "Bei hohem Tempo bringt der Torhüter den Ball schnell ins Spiel.");
        }

        [Test]
        public void PassLengthDecidesTheLengthOfThePasses()
        {
            var low = Measure(Instruction.PassLength, 0);
            var mid = Measure(Instruction.PassLength, 1);
            var high = Measure(Instruction.PassLength, 2);
            TestContext.Progress.WriteLine($"Passlänge kurz / gemischt / lang in {Games} Partien: mittlere Länge {low.Length:F1} / {mid.Length:F1} / {high.Length:F1} m, "
                + $"Pässe über 30 m {low.LongShare:F1} / {mid.LongShare:F1} / {high.LongShare:F1} %, Passquote {low.PassRate:F1} / {mid.PassRate:F1} / {high.PassRate:F1} %, "
                + $"Abschläge des Torhüters {low.KickShare:F0} / {mid.KickShare:F0} / {high.KickShare:F0} %");
            Assert.That(low.Length, Is.LessThan(mid.Length - 0.8));
            Assert.That(high.Length, Is.GreaterThan(mid.Length + 1.0));
            Assert.That(low.LongShare, Is.LessThan(mid.LongShare * 0.7));
            Assert.That(high.LongShare, Is.GreaterThan(mid.LongShare * 1.25));
            Assert.That(high.PassRate, Is.LessThan(low.PassRate), "Lange Pässe kommen seltener an.");
            Assert.That(high.KickShare, Is.EqualTo(100), "Bei langen Pässen schlägt der Torhüter jeden Ball ab.");
            Assert.That(low.KickShare, Is.LessThan(50));
        }

        [Test]
        public void BuildUpDecidesWhetherTheTeamPlaysThroughTheMiddleOrTheWings()
        {
            var low = Measure(Instruction.BuildUp, 0);
            var mid = Measure(Instruction.BuildUp, 1);
            var high = Measure(Instruction.BuildUp, 2);
            TestContext.Progress.WriteLine($"Spielaufbau durch die Mitte / gemischt / über die Flügel in {Games} Partien: Pässe in die Aussenbahnen {low.WideShare:F1} / {mid.WideShare:F1} / {high.WideShare:F1} %, "
                + $"in die Mitte {low.CentreShare:F1} / {mid.CentreShare:F1} / {high.CentreShare:F1} %");
            Assert.That(low.WideShare, Is.LessThan(mid.WideShare * 0.75));
            Assert.That(high.WideShare, Is.GreaterThan(mid.WideShare * 1.4));
            Assert.That(low.CentreShare, Is.GreaterThan(mid.CentreShare + 8));
            Assert.That(high.CentreShare, Is.LessThan(mid.CentreShare - 8));
        }

        [Test]
        public void PressIntensityDecidesHowHardTheTeamGoesForTheBall()
        {
            var low = Measure(Instruction.PressIntensity, 0);
            var mid = Measure(Instruction.PressIntensity, 1);
            var high = Measure(Instruction.PressIntensity, 2);
            TestContext.Progress.WriteLine($"Pressingintensität niedrig / normal / hoch in {Games} Partien: Zweikämpfe {low.Tackles:F0} / {mid.Tackles:F0} / {high.Tackles:F0}, "
                + $"Sprints {low.Sprints:F0} / {mid.Sprints:F0} / {high.Sprints:F0}, Schüsse des Gegners {low.ShotsAgainst:F1} / {mid.ShotsAgainst:F1} / {high.ShotsAgainst:F1}");
            Assert.That(low.Tackles, Is.LessThan(mid.Tackles));
            Assert.That(high.Tackles, Is.GreaterThan(mid.Tackles * 1.15));
            Assert.That(low.Sprints, Is.LessThan(mid.Sprints));
            Assert.That(high.Sprints, Is.GreaterThan(mid.Sprints * 1.2), "Hohe Intensität läuft den Ballführenden im Sprint an.");
        }

        [Test]
        public void TimeWastingSlowsTheGameDown()
        {
            var off = Measure(Instruction.TimeWasting, 0);
            var on = Measure(Instruction.TimeWasting, 1);
            TestContext.Progress.WriteLine($"Zeitspiel aus / an in {Games} Partien: Pässe je Minute Ballbesitz {off.PassesPerMinute:F1} / {on.PassesPerMinute:F1}, "
                + $"Pässe nach vorn {off.ForwardShare:F1} / {on.ForwardShare:F1} %, Torhüter hält den Ball {off.Hold:F1} / {on.Hold:F1} s, Dauer der Partie {off.Minutes:F1} / {on.Minutes:F1} min");
            Assert.That(on.PassesPerMinute, Is.LessThan(off.PassesPerMinute - 1.5), "Die Spieler halten den Ball länger.");
            Assert.That(on.ForwardShare, Is.LessThan(off.ForwardShare - 2), "Sie spielen seltener nach vorn.");
            Assert.That(on.Hold, Is.GreaterThan(off.Hold + 1.0), "Der Torhüter lässt sich Zeit.");
            Assert.That(on.Minutes, Is.GreaterThan(off.Minutes + 1.0), "Die verzögerten Spielfortsetzungen werden nachgespielt.");
        }
    }
}
