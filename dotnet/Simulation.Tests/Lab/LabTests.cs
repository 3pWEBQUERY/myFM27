using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FootballLegacy.MatchLab;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Das Labor nach ME-80 bis ME-83: Spielplan, Startwerte, Auswertung, Szenen, Debugger, Prüfsummen und Build-Vergleich.
    public sealed class LabTests
    {
        private static readonly Lazy<MatchLab.Lab> shared = new Lazy<MatchLab.Lab>(() => new MatchLab.Lab());
        private static MatchLab.Lab Lab => shared.Value;
        private static readonly Lazy<SceneSides> sides = new Lazy<SceneSides>(() => new SceneSides(Lab));

        [TestCase(20), TestCase(18), TestCase(5)]
        public void TheScheduleLetsEveryTeamHostEveryOtherOnce(int teams)
        {
            var fixtures = LabLeague.Schedule(teams);
            Assert.That(fixtures.Length, Is.EqualTo(teams * (teams - 1)));
            Assert.That(fixtures.Select(f => (f.Home, f.Away)).Distinct().Count(), Is.EqualTo(fixtures.Length));
            Assert.That(fixtures.All(f => f.Home != f.Away && f.Home >= 0 && f.Home < teams && f.Away >= 0 && f.Away < teams));
            foreach (var round in fixtures.GroupBy(f => f.Round))
                Assert.That(round.SelectMany(f => new[] { f.Home, f.Away }).Distinct().Count(), Is.EqualTo(2 * round.Count()), $"Runde {round.Key}");
            Assert.That(fixtures.Max(f => f.Round), Is.EqualTo(2 * (teams + (teams & 1) - 1)));
        }

        [Test]
        public void TheSeedOfAMatchFollowsFromBaseSeedSeasonRoundAndBothTeams()
        {
            ulong seed = MatchLab.Lab.Seed(1, 1, 1, 215, 177);
            Assert.That(MatchLab.Lab.Seed(1, 1, 1, 215, 177), Is.EqualTo(seed));
            var others = new[]
            {
                MatchLab.Lab.Seed(2, 1, 1, 215, 177), MatchLab.Lab.Seed(1, 2, 1, 215, 177), MatchLab.Lab.Seed(1, 1, 2, 215, 177),
                MatchLab.Lab.Seed(1, 1, 1, 177, 215), MatchLab.Lab.Seed(1, 1, 1, 215, 179)
            };
            Assert.That(others.Append(seed).Distinct().Count(), Is.EqualTo(6));
        }

        [Test]
        public void TheAcceptanceLeagueHasTwentyTeamsAnd380Fixtures()
        {
            var league = Lab.League(MatchLab.Lab.AcceptanceLeague);
            Assert.That(league.TeamIds.Length, Is.EqualTo(20));
            Assert.That(league.Fixtures.Length, Is.EqualTo(380));
            Assert.That(Lab.LeagueCodes().Count(), Is.EqualTo(16));
            Assert.Throws<ArgumentException>(() => Lab.League("XX9"));
        }

        [Test]
        public void TheLabBuildsTheSameWorldAsTheGame()
        {
            // Fehler vom 19. Dezember: Das Labor lief im Invariant-Modus von .NET. Die Sperrliste der Namen zerlegte Umlaute und
            // Akzente dort nicht, und es entstand eine andere Welt als in Spiel und Tests.
            string config = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "FootballLegacy.MatchLab.runtimeconfig.json"));
            Assert.That(config, Does.Not.Contain("\"System.Globalization.Invariant\": true"));
            Assert.That(MatchLab.Lab.NormalizesUnicode, Is.True);
            Assert.That(Lab.World.Fingerprint(), Is.EqualTo(MatchKit.World.Fingerprint()));
            Assert.That(File.ReadAllLines(Commands.ReferencePath), Does.Contain("Welt=" + MatchKit.World.Fingerprint()));
        }

        [Test]
        public void EstimatesCarryTheirConfidenceInterval()
        {
            var mean = Estimate.Ratio(new double[] { 1, 2, 3, 4 }, new double[] { 1, 1, 1, 1 });
            Assert.That(mean.Value, Is.EqualTo(2.5).Within(1e-9));
            Assert.That(mean.HalfWidth, Is.EqualTo(1.96 * 1.2909944 / 2).Within(1e-4));
            var ratio = Estimate.Ratio(new double[] { 1, 0, 2 }, new double[] { 2, 2, 2 }, 100);
            Assert.That(ratio.Value, Is.EqualTo(50).Within(1e-9));
            var half = Estimate.Share(50, 100);
            Assert.That(half.Value, Is.EqualTo(50).Within(1e-9));
            Assert.That(half.HalfWidth, Is.EqualTo(9.6).Within(0.3));
            var none = Estimate.Share(0, 300);
            Assert.That(none.Value, Is.EqualTo(0));
            Assert.That(none.HalfWidth, Is.GreaterThan(0.5).And.LessThan(2));
            Assert.That(double.IsNaN(Estimate.Share(0, 0).Value));
        }

        [Test]
        public void EveryTargetHasAMeasuringRuleAndEveryRuleATarget()
        {
            var targets = Targets.Load();
            Assert.That(targets.Count, Is.EqualTo(21));
            Assert.That(targets.Select(t => t.Key), Is.EquivalentTo(Metric.All.Select(m => m.Key)));
            var goals = targets.First(t => t.Key == "Tore");
            Assert.That((goals.Low, goals.High), Is.EqualTo((2.6, 3.0)));
        }

        [TestCase("Tore|Tore je Spiel||2.6|3.0|2")]
        [TestCase("Tore|Tore je Spiel||3.0|2.6|2|PRD 27")]
        [TestCase("Tore|Tore je Spiel||2.6|3.0|2|PRD 27\nTore|Tore je Spiel||2.6|3.0|2|PRD 27")]
        public void BrokenTargetDataIsRejected(string text) => Assert.Throws<FormatException>(() => Targets.Parse(text));

        [Test]
        public void AReportRowJudgesMeanAndBorderlineCases()
        {
            var target = new Target("Tore", "Tore je Spiel", "", 2.6, 3.0, 2, "PRD 27");
            var inside = new ReportRow(target, new Estimate(2.8, 0.05, 380));
            var edge = new ReportRow(target, new Estimate(2.62, 0.05, 380));
            var outside = new ReportRow(target, new Estimate(3.2, 0.05, 380));
            Assert.That((inside.Passed, inside.Borderline), Is.EqualTo((true, false)));
            Assert.That((edge.Passed, edge.Borderline), Is.EqualTo((true, true)));
            Assert.That((outside.Passed, outside.Borderline), Is.EqualTo((false, false)));
            Assert.That(target.Deviation(3.2), Is.EqualTo(0.2).Within(1e-9));
            Assert.That(new ReportRow(target, new Estimate(double.NaN, double.NaN, 0)).Passed, Is.False);
        }

        private static MatchSample[] TwoMatches() => MassRun.Play(Lab, Lab.League("EN1"), 1, 1, 1, null, 2);

        [Test]
        public void TheReferenceChecksumsAreReproduced()
        {
            // Die ersten beiden Partien der mitgelieferten Liste für den Gerätevergleich (QS-02, V33).
            var reference = File.ReadAllLines(Commands.ReferencePath);
            var samples = TwoMatches();
            var lines = Commands.ChecksumLines(Lab, "EN1", 1, samples);
            var data = reference.Where(line => line.Length > 0 && line[0] != '#').ToList();
            Assert.That(data.Count(line => !line.Contains('=')), Is.EqualTo(200));
            var expected = data.Where(line => line.Contains('=')).Concat(data.Where(line => !line.Contains('=')).Take(2)).ToList();
            var differences = new List<string>();
            Assert.That(Commands.CompareChecksums(expected, lines, differences), Is.EqualTo(2), string.Join("\n", differences));
            Assert.That(differences, Is.Empty);
            Assert.That(samples[0].Seed, Is.EqualTo(MatchLab.Lab.Seed(1, 1, samples[0].Round, samples[0].HomeTeam, samples[0].AwayTeam)));
        }

        [Test]
        public void AChangedChecksumOrHeaderIsReported()
        {
            var a = new List<string> { "# Kopf", "Regeldaten=AA", "1|1|1|2|5|100|1|0|ABC", "1|1|3|4|6|100|2|2|DEF" };
            var b = new List<string>(a) { [3] = "1|1|3|4|6|100|2|1|XYZ" };
            var differences = new List<string>();
            Assert.That(Commands.CompareChecksums(a, a, differences), Is.EqualTo(2));
            Assert.That(differences, Is.Empty);
            Assert.That(Commands.CompareChecksums(a, b, differences), Is.EqualTo(1));
            Assert.That(differences.Single(), Does.StartWith("Partie 2"));
            differences.Clear();
            Commands.CompareChecksums(a, new List<string>(a) { [1] = "Regeldaten=BB" }, differences);
            Assert.That(differences.Single(), Does.StartWith("Kopf"));
            differences.Clear();
            Assert.That(Commands.CompareChecksums(a, a.Take(3).ToList(), differences), Is.EqualTo(1));
            Assert.That(differences, Has.Count.EqualTo(1));
        }

        [Test]
        public void SamplesAndRunsSurviveSavingAndLoading()
        {
            var samples = TwoMatches();
            var copy = MatchSample.FromLine(samples[0].ToLine());
            Assert.That(copy.ToLine(), Is.EqualTo(samples[0].ToLine()));
            Assert.That(copy.Checksum, Is.EqualTo(samples[0].Checksum));
            var run = LabRun.Start(Lab, "Probe");
            run.Header["Liga"] = "EN1";
            run.Samples.AddRange(samples);
            run.Scenes.Add(new SceneCount(1, "Tor", 7, 9));
            string path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "lauf-" + Guid.NewGuid().ToString("N") + ".lab");
            try
            {
                run.Save(path);
                var loaded = LabRun.Load(path);
                Assert.That(loaded["Name"], Is.EqualTo("Probe"));
                Assert.That(loaded["Regeldaten"], Is.EqualTo(Lab.RulesId));
                Assert.That(loaded.Samples.Select(s => s.ToLine()), Is.EqualTo(samples.Select(s => s.ToLine())));
                Assert.That(loaded.Scenes.Single(), Is.EqualTo(new SceneCount(1, "Tor", 7, 9)));
                File.WriteAllText(path, "etwas anderes");
                Assert.Throws<FormatException>(() => LabRun.Load(path));
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void TheSceneDataNameThirtyScenesWithTheirCorridors()
        {
            var scenes = SceneSet.Load();
            Assert.That(scenes.Count, Is.EqualTo(Catalogue.Count));
            Assert.That(Catalogue.Scenes.Length, Is.EqualTo(Catalogue.Count));
            Assert.That(scenes.Sum(s => s.Outcomes.Count), Is.EqualTo(95));
            var penalty = scenes[0].Outcomes[0];
            Assert.That((penalty.Key, penalty.Low, penalty.High), Is.EqualTo(("Tor", 74.0, 80.0)));
            var corner = scenes[22].Outcomes.First(o => o.Key == "Tor");
            Assert.That((corner.Low, corner.High, corner.Range), Is.EqualTo((2.5, 4.5, "2.5–4.5")));
            var hand = scenes[28].Outcomes.First(o => o.Key == "Hand");
            Assert.That((hand.Holds(0), hand.Holds(0.05), hand.Range), Is.EqualTo((true, false, "0")));
            Assert.That(penalty.Holds(74) && penalty.Holds(80) && !penalty.Holds(80.1) && !penalty.Holds(double.NaN));
        }

        [TestCase("Szene|2|Titel\nAusgang|2|Tor|Tor|1|2")]
        [TestCase("Szene|1|Titel")]
        [TestCase("Szene|1|Titel\nAusgang|1|Tor|Tor|5|4")]
        [TestCase("Szene|1|Titel\nAusgang|1|Tor|Tor|1|2\nAusgang|1|Tor|Tor|1|2")]
        [TestCase("Szene|1|Titel\nAusgang|2|Tor|Tor|1|2")]
        [TestCase("Szene|1|Titel\nIrgendwas|1")]
        public void BrokenSceneDataIsRejected(string text) => Assert.Throws<FormatException>(() => SceneSet.Parse(text));

        [Test]
        public void EverySceneRunsAndCountsOnlyItsDeclaredOutcomes()
        {
            var scenes = SceneSet.Load();
            foreach (var spec in scenes)
            {
                // Ein unbekannter Ausgang bricht den Lauf mit einem Formatfehler ab.
                var counts = SceneSet.Run(Lab, sides.Value, spec, 6, 5);
                Assert.That(counts.Select(c => c.Outcome), Is.EqualTo(spec.Outcomes.Select(o => o.Key)), $"Szene {spec.Number}");
                foreach (var count in counts)
                {
                    Assert.That(count.Hits, Is.InRange(0, count.Trials), $"Szene {spec.Number} {count.Outcome}");
                    // Bedingte Ausgänge zählen nur Läufe, in denen die Bedingung eintrat, zum Beispiel ein Luftduell.
                    if (spec.Number != 21 && spec.Number != 28) Assert.That(count.Trials, Is.EqualTo(6), $"Szene {spec.Number} {count.Outcome}");
                }
            }
        }

        [Test]
        public void SceneRunsDependOnlyOnSeedAndNotOnTheNumberOfThreads()
        {
            var spec = SceneSet.Load()[1];
            var single = new MatchLab.Lab { Threads = 1 };
            var a = SceneSet.Run(Lab, sides.Value, spec, 40, 9);
            var b = SceneSet.Run(single, new SceneSides(single), spec, 40, 9);
            var other = SceneSet.Run(Lab, sides.Value, spec, 40, 10);
            Assert.That(b, Is.EqualTo(a));
            Assert.That(other, Is.Not.EqualTo(a));
            var rows = SceneSet.Rows(SceneSet.Load(), a);
            Assert.That(rows.Count, Is.EqualTo(4));
            Assert.That(SceneSet.Render(rows), Does.Contain("Eins-gegen-eins").And.Contain("Vom Verteidiger gestellt"));
            Assert.That(SceneSet.Passed(rows, 1), Is.False, "Eine Szene ohne Zählung ist nicht bestanden");
        }

        [Test]
        public void TheStagePlacesKeeperAndHighBallAsTheEngineWould()
        {
            var counts = new Dictionary<string, (long, long)>();
            var stage = new Stage(Lab, 3, sides.Value.Home, sides.Value.Away, false, counts);
            var keeper = stage.KeeperInPosition(415, 0);
            Assert.That(keeper.Keeper && keeper.Y == 0);
            Assert.That(keeper.X, Is.InRange(Pitch.HalfLength - 3 * Pitch.Metre, Pitch.HalfLength - Pitch.Metre / 2));
            var wide = stage.KeeperInPosition(465, 100);
            Assert.That(wide.Y, Is.GreaterThan(0), "Der Torhüter steht auf der Linie zwischen Ball und Tormitte");
            stage.Lob(490, 300, 445, 0, 22, 30, 0);
            for (int tick = 0; tick < 30; tick++) stage.Step();
            Assert.That(stage.BallX, Is.InRange(440, 450));
            Assert.That(stage.BallY, Is.InRange(-6, 6));
            Assert.That(stage.E.Ball.Z, Is.InRange(19 * Pitch.Metre / 10, 25 * Pitch.Metre / 10));
            stage.Count("A", true);
            stage.Count("A", false);
            stage.Count("B", 3, 7);
            Assert.That(counts["A"], Is.EqualTo((1L, 2L)));
            Assert.That(counts["B"], Is.EqualTo((3L, 7L)));
        }

        private static MatchEvent Event(MatchEventType type, int side, int player, EventOutcome outcome = EventOutcome.None, int detail = 0) =>
            new MatchEvent(0, type, outcome, side, player, 255, detail, 0, 0, 0, 0, 0);

        [Test]
        public void TheBackPassCheckerFollowsTheLawOfTheGame()
        {
            var pass = Event(MatchEventType.Pass, 0, 2, EventOutcome.Completed, (int)PassKind.Back);
            var keeperTouch = Event(MatchEventType.Reception, 0, 0);
            var keeperKick = Event(MatchEventType.Pass, 0, 0);
            Assert.That(Catalogue.BackPassLocked(new[] { pass }, 0), Is.True, "Absichtlicher Pass des Mitspielers");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, keeperTouch, keeperKick }, 0), Is.True, "Eigene Berührungen des Torhüters geben den Ball nicht frei");
            Assert.That(Catalogue.BackPassLocked(new[] { Event(MatchEventType.ThrowIn, 0, 4) }, 0), Is.True, "Einwurf des Mitspielers");
            Assert.That(Catalogue.BackPassLocked(new[] { Event(MatchEventType.Pass, 0, 2, EventOutcome.Completed, 16) }, 0), Is.False, "Kopfball des Mitspielers");
            Assert.That(Catalogue.BackPassLocked(new[] { Event(MatchEventType.Pass, 1, 9) }, 0), Is.False, "Pass des Gegners");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, Event(MatchEventType.Shot, 1, 9) }, 0), Is.False, "Schuss des Gegners");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, keeperKick, Event(MatchEventType.Touch, 0, 3, EventOutcome.Deflected) }, 0), Is.False,
                "Abpraller vom Mitspieler");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, Event(MatchEventType.Tackle, 1, 9, EventOutcome.Missed) }, 0), Is.True, "Verfehltes Tackling");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, Event(MatchEventType.Tackle, 1, 9, EventOutcome.Won) }, 0), Is.False, "Gewonnenes Tackling");
            Assert.That(Catalogue.BackPassLocked(new[] { pass, Event(MatchEventType.KeeperRelease, 0, 0) }, 0), Is.False, "Abspiel aus der Hand");
            Assert.That(Catalogue.BackPassLocked(new[] { pass }, 1), Is.False, "Die Sperre gilt nur für den Torhüter der passenden Mannschaft");
        }

        // Fehlerfälle aus dem Szenenlauf: Der Stürmer erobert den Rückpass und schiesst, der Torhüter wehrt im selben
        // Rechenschritt ab (Lauf 805), oder der Ball prallt von einem Mitspieler zum Torhüter zurück (Lauf 1430).
        // Die Szene zählte beides als Handspiel nach Rückpass.
        [TestCase(805)]
        [TestCase(1430)]
        public void TheBackPassSceneDoesNotCountALegalClaimAsHandling(int number)
        {
            var counts = new Dictionary<string, (long Hits, long Trials)>();
            var run = new SceneRun(Lab, sides.Value, SceneSet.Seed(1, 29, number), counts);
            Catalogue.Scenes[28](run);
            Assert.That(counts["Hand"], Is.EqualTo((0L, 1L)));
        }

        private static MatchEvent Kick(int side, int player, bool scored) =>
            new MatchEvent(0, MatchEventType.ShootoutKick, scored ? EventOutcome.Scored : EventOutcome.Missed, side, player, 255, 0, 0, 0, 0, 0, 0);

        [Test]
        public void TheShootoutCheckerKnowsOrderAndEnd()
        {
            Assert.That(Catalogue.ShootoutDecided(new[] { 3, 0 }, new[] { 3, 3 }), Is.True);
            Assert.That(Catalogue.ShootoutDecided(new[] { 3, 1 }, new[] { 3, 3 }), Is.False);
            Assert.That(Catalogue.ShootoutDecided(new[] { 5, 5 }, new[] { 5, 5 }), Is.False);
            Assert.That(Catalogue.ShootoutDecided(new[] { 6, 5 }, new[] { 6, 5 }), Is.False, "Im Entscheidungsschiessen kommt die zweite Mannschaft noch");
            Assert.That(Catalogue.ShootoutDecided(new[] { 6, 5 }, new[] { 6, 6 }), Is.True);
            var clear = new List<MatchEvent>();
            for (int i = 0; i < 3; i++) { clear.Add(Kick(0, i, true)); clear.Add(Kick(1, i, false)); }
            Assert.That(Catalogue.ShootoutByTheRules(clear), Is.True);
            Assert.That(Catalogue.ShootoutByTheRules(clear.Append(Kick(0, 3, true)).ToList()), Is.False, "Ein Schuss nach der Entscheidung");
            Assert.That(Catalogue.ShootoutByTheRules(clear.Take(5).ToList()), Is.False, "Vor der Entscheidung abgebrochen");
            var twice = new List<MatchEvent>(clear) { [2] = Kick(0, 0, true) };
            Assert.That(Catalogue.ShootoutByTheRules(twice), Is.False, "Derselbe Schütze zweimal");
            var order = new List<MatchEvent>(clear) { [1] = Kick(0, 5, false) };
            Assert.That(Catalogue.ShootoutByTheRules(order), Is.False, "Dieselbe Mannschaft zweimal hintereinander");
        }

        [Test]
        public void TheDebuggerExportsAllLayersFromTheStateOfTheEngine()
        {
            var recording = new Recording { Title = "Probe \"Szene\"" };
            Catalogue.Scenes[1](new SceneRun(Lab, sides.Value, SceneSet.Seed(1, 2, 0), new Dictionary<string, (long, long)>()) { Recording = recording });
            Assert.That(recording.Frames, Is.GreaterThan(20));
            using var json = JsonDocument.Parse(recording.ToJson(Lab.Rules));
            var root = json.RootElement;
            Assert.That(root.GetProperty("titel").GetString(), Is.EqualTo("Probe \"Szene\""));
            var frames = root.GetProperty("schritte");
            Assert.That(frames.GetArrayLength(), Is.EqualTo(recording.Frames));
            int options = 0, chosen = 0, events = 0, last = -1;
            foreach (var frame in frames.EnumerateArray())
            {
                Assert.That(frame.GetArrayLength(), Is.EqualTo(13));
                Assert.That(frame[0].GetInt32(), Is.GreaterThan(last));
                last = frame[0].GetInt32();
                Assert.That(frame[9].GetArrayLength(), Is.EqualTo(Actor.Players * 8), "Ort, Blick, Absicht, Laufziel, Deckung und Zustand je Spieler");
                Assert.That(frame[10].GetArrayLength() % 7, Is.EqualTo(0));
                Assert.That(frame[11].GetArrayLength() % 5, Is.EqualTo(0));
                options += frame[10].GetArrayLength() / 7;
                chosen += frame[11].GetArrayLength() / 5;
                events += frame[12].GetArrayLength();
            }
            Assert.That(options, Is.GreaterThan(chosen), "Bewertete Optionen des Stürmers");
            Assert.That(chosen, Is.GreaterThan(0));
            Assert.That(root.GetProperty("ereignisse").GetArrayLength(), Is.EqualTo(events));
            // Der Stürmer auf Platz 9 steht im ersten Schritt nahe seinem Startort 22 m vor der Mittellinie und hat den Ball.
            var first = frames[0];
            Assert.That(first[9][9 * 8].GetInt32(), Is.InRange(2150, 2300));
            Assert.That(first[4].GetInt32(), Is.EqualTo(9));
            Assert.That(first[9][0 * 8 + 7].GetInt32(), Is.EqualTo(8), "Ein Spieler ausserhalb des Felds ist als abwesend markiert");
            string html = recording.ToHtml(Lab.Rules);
            foreach (string layer in new[] { "Sichtfelder", "Bewertete Optionen", "Laufziele", "Deckungszuordnungen", "Abseitslinien" })
                Assert.That(html, Does.Contain(layer));
            Assert.That(html, Does.Contain("\"schritte\":[").And.Not.Contain("/*DATEN*/null"));
            Assert.That(html, Does.Not.Contain("http://").And.Not.Contain("https://"), "Die Datei läuft ohne Netz");
        }

        // Lauf, der nur den Strafstoss mit allen drei Ausgängen im Korridor enthält.
        private static LabRun SceneRunOnly(string name, int goals)
        {
            var run = LabRun.Start(Lab, name);
            run.Header["Liga"] = "EN1";
            run.Header["Basisstartwert"] = "1";
            run.Scenes.Add(new SceneCount(1, "Tor", goals, 100));
            run.Scenes.Add(new SceneCount(1, "Torhueter", 16, 100));
            run.Scenes.Add(new SceneCount(1, "Daneben", 100 - goals - 16, 100));
            return run;
        }

        [Test]
        public void TheBuildComparisonCountsEqualChecksumsAndRegressions()
        {
            var samples = TwoMatches();
            LabRun Run(string name)
            {
                var run = LabRun.Start(Lab, name);
                run.Header["Liga"] = "EN1";
                run.Header["Basisstartwert"] = "1";
                run.Samples.AddRange(samples.Select(s => MatchSample.FromLine(s.ToLine())));
                run.Scenes.Add(new SceneCount(1, "Tor", 77, 100));
                return run;
            }
            var targets = Targets.Load();
            var scenes = SceneSet.Load();
            var same = new BuildComparison(Run("A"), Run("B"), targets, scenes);
            Assert.That((same.SameInputs, same.SameChecksums, same.Compared, same.Regressions, same.Improvements), Is.EqualTo((true, 2, 2, 0, 0)));
            Assert.That(same.Render(), Does.Contain("Partien mit gleicher Prüfsumme: 2 von 2").And.Contain("Alle Szenenzählungen sind gleich"));
            var changed = Run("B");
            changed.Samples[1].Checksum = "ANDERS";
            changed.Scenes[0] = new SceneCount(1, "Tor", 50, 100);
            var worse = new BuildComparison(Run("A"), changed, targets, scenes);
            Assert.That((worse.SameChecksums, worse.Regressions, worse.Accepted), Is.EqualTo((1, 1, false)));
            Assert.That(worse.Render(), Does.Contain("Strafstoss").And.Contain("wird die Änderung so nicht übernommen").And.Not.Contain("verschlechtert sich nichts"));
            var better = new BuildComparison(changed, Run("A"), targets, scenes);
            Assert.That((better.Regressions, better.Improvements), Is.EqualTo((0, 1)));
            // Zwei Partien verfehlen fast alle Zielwerte: Auch ohne Verschlechterung gilt der Kandidat nach ME-83 nicht als übernommen.
            Assert.That(better.Accepted, Is.EqualTo(better.FailedInCandidate == 0));
            Assert.That(better.FailedInCandidate, Is.GreaterThan(0));
            Assert.That(better.Render(), Does.Contain("Gegenüber A verschlechtert sich nichts"));
            var scenesOnly = new BuildComparison(SceneRunOnly("A", 77), SceneRunOnly("B", 78), targets, scenes);
            Assert.That((scenesOnly.Accepted, scenesOnly.FailedInCandidate), Is.EqualTo((true, 0)), "Wer alles Verglichene besteht, wird übernommen");
            Assert.That(scenesOnly.Render(), Does.Contain("darf nach ME-83 übernommen werden"));
            var otherSeed = Run("B");
            otherSeed.Header["Basisstartwert"] = "2";
            var unequal = new BuildComparison(Run("A"), otherSeed, targets, scenes);
            Assert.That(unequal.SameInputs, Is.False);
            Assert.That(unequal.Render(), Does.Contain("nicht vergleichbar"));
        }

        private static StrengthCurve Curve(params int[] wins)
        {
            var curve = new StrengthCurve();
            for (int i = 0; i < wins.Length; i++)
                curve.Steps.Add(new CurveStep(StrengthCurve.Gaps[i], 100, wins[i], i == 0 ? 100 - 2 * wins[i] : 0, i == 0 ? wins[i] : 100 - wins[i], 150, 100));
            return curve;
        }

        [Test]
        public void TheStrengthCurveIsJudgedByTheFourRulesOfV19()
        {
            Assert.That(StrengthCurve.Gaps, Is.EqualTo(new[] { 0, 10, 20, 30, 40, 60, 80, 100, 120 }));
            Assert.That(Curve(36, 45, 55, 64, 72, 82, 88, 91, 94).Passed, Is.True);
            Assert.That(Curve(36, 45, 55, 64, 61, 82, 88, 91, 94).Rules().Select(r => r.Passed), Is.EqualTo(new[] { false, false, true, true }), "Rückgang und Sprung");
            Assert.That(Curve(36, 45, 55, 64, 72, 80, 84, 87, 89).Rules().Select(r => r.Passed), Is.EqualTo(new[] { true, true, false, true }), "Obergrenze");
            var unfair = Curve(36, 45, 55, 64, 72, 82, 88, 91, 94);
            unfair.Steps[0] = new CurveStep(0, 100, 40, 24, 36, 150, 100);
            Assert.That(unfair.Rules()[3].Passed, Is.False);
            Assert.That(unfair.Render(), Does.Contain("Fairness bei Gleichstand").And.Contain("verfehlt"));
        }

        [Test]
        public void TheStrengthCurvePlaysEveryStepWithSwappedHomeAdvantage()
        {
            var lab = new MatchLab.Lab();
            var curve = StrengthCurve.Play(lab, 2, 4);
            Assert.That(curve.Steps.Select(s => s.Gap), Is.EqualTo(StrengthCurve.Gaps));
            Assert.That(curve.Steps.All(s => s.Games == 2 && s.Wins + s.Draws + s.Losses == 2));
            var again = StrengthCurve.Play(lab, 2, 4);
            Assert.That(again.Steps, Is.EqualTo(curve.Steps));
            Assert.That(lab.Generated(1, 170, 7).StartingStrengthTenths, Is.GreaterThan(lab.Generated(2, 50, 7).StartingStrengthTenths + 800));
        }

        [Test]
        public void OptionsReadNamedValuesSwitchesAndFreeArguments()
        {
            var options = new Options(new[] { "masse", "--liga", "EN1", "--mannschaften", "--saisons", "3", "lauf.lab" });
            Assert.That(options.Text("liga"), Is.EqualTo("EN1"));
            Assert.That(options.Flag("mannschaften") && !options.Flag("fehlt"));
            Assert.That(options.Int("saisons", 1, 1, 10), Is.EqualTo(3));
            Assert.That(options.Int("partien", 7), Is.EqualTo(7));
            Assert.That(options.Free, Is.EqualTo(new[] { "lauf.lab" }));
            Assert.DoesNotThrow(() => options.RejectUnused());
            Assert.Throws<ArgumentException>(() => new Options(new[] { "masse", "--saisons", "99" }).Int("saisons", 1, 1, 10));
            Assert.Throws<ArgumentException>(() => new Options(new[] { "masse", "--tippfehler", "1" }).RejectUnused());
            Assert.Throws<ArgumentException>(() => new Options(new[] { "masse", "--liga", "A", "--liga", "B" }));
            Assert.Throws<ArgumentException>(() => Commands.Run("gibtesnicht", options, new Output(null)));
        }
    }
}
