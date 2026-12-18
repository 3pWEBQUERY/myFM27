using System;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Bewegung ohne Ball im Angriff (ME-15) und Verteidigen ohne Ball (ME-16).
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchShapeTests
    {
        private const int M = Pitch.Metre;
        private const int Away = FormationShape.Slots;

        private static Actor Player(MatchEngine engine, int side, int slot) => engine.Actors[side * FormationShape.Slots + slot];

        private static void Steps(MatchEngine engine, int count)
        {
            for (int i = 0; i < count; i++) engine.Step();
        }

        // Anteil der Szenen, in denen der Spieler in der gegebenen Zeit einen Lauf dieser Art beginnt.
        private static int Runs(RunKind kind, int slot, int seeds, int seconds, Action<MatchEngine> arrange)
        {
            int count = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed);
                arrange(engine);
                int from = engine.Events.Count;
                engine.SceneRun(seconds);
                for (int i = from; i < engine.Events.Count; i++)
                {
                    var e = engine.Events[i];
                    if (e.Type == MatchEventType.Run && e.Side == 0 && e.Player == slot && e.Detail == (int)kind) { count++; break; }
                }
            }
            return count;
        }

        [Test]
        public void AStrikerRunsInBehindWhenThePassIsOn()
        {
            int runs = Runs(RunKind.Depth, 10, 40, 3, engine =>
            {
                engine.ScenePlayer(0, 6, 100, 0);
                engine.ScenePlayer(0, 10, 300, 100);
                engine.ScenePlayer(1, 2, 330, -60);
                engine.ScenePlayer(1, 3, 330, 60);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
            });
            // Kein Tiefenlauf, wenn die Abwehrlinie noch weit weg ist.
            int far = Runs(RunKind.Depth, 10, 40, 3, engine =>
            {
                engine.ScenePlayer(0, 6, -100, 0);
                engine.ScenePlayer(0, 10, 50, 100);
                engine.ScenePlayer(1, 2, 330, -60);
                engine.ScenePlayer(1, 3, 330, 60);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
            });
            TestContext.Progress.WriteLine($"Tiefenlauf des Stürmers in 3 s: an der Abwehrlinie {runs} von 40, weit davor {far} von 40");
            Assert.That(runs, Is.GreaterThanOrEqualTo(32));
            Assert.That(far, Is.LessThanOrEqualTo(4));
        }

        // Zweitletzter Gegner aus Sicht der Heimelf: die Abseitslinie.
        private static int Line(MatchEngine engine)
        {
            int last = int.MinValue, second = int.MinValue;
            for (int i = Away; i < 2 * Away; i++)
            {
                var foe = engine.Actors[i];
                if (foe == null) continue;
                if (foe.X > last) (second, last) = (last, foe.X);
                else if (foe.X > second) second = foe.X;
            }
            return Math.Max(0, second);
        }

        [Test]
        public void ARunInBehindEndsAndTheStrikerComesBackOnside()
        {
            // Der Ballführende spielt den Pass nie. Der Stürmer bricht den Lauf ab, kehrt zurück und startet neu.
            int starts = 0, longest = 0;
            for (ulong seed = 1; seed <= 20; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 6, 100, 0);
                engine.ScenePlayer(0, 10, 300, 100);
                engine.ScenePlayer(1, 2, 330, -60);
                engine.ScenePlayer(1, 3, 330, 60);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
                var carrier = Player(engine, 0, 6);
                var striker = Player(engine, 0, 10);
                int from = engine.Events.Count, stretch = 0;
                for (int t = 0; t < 15 * Pitch.TicksPerSecond; t++)
                {
                    carrier.NextDecision = engine.Tick + 100;
                    engine.Step();
                    stretch = striker.X > Line(engine) && striker.X > engine.Ball.X ? stretch + 1 : 0;
                    longest = Math.Max(longest, stretch);
                }
                for (int i = from; i < engine.Events.Count; i++)
                    if (engine.Events[i].Type == MatchEventType.Run && engine.Events[i].Side == 0 && engine.Events[i].Player == 10 && engine.Events[i].Detail == (int)RunKind.Depth) starts++;
            }
            TestContext.Progress.WriteLine($"Tiefenläufe ohne Zuspiel in 20 Szenen zu 15 s: {starts} Starts, längste Zeit am Stück im Abseits {longest / (double)Pitch.TicksPerSecond:0.0} s");
            Assert.That(starts, Is.GreaterThanOrEqualTo(45), "Der Stürmer startet mehrmals neu");
            Assert.That(longest, Is.LessThan(9 * Pitch.TicksPerSecond), "Er bleibt nicht im Abseits stehen");
        }

        [Test]
        public void OffTheBallDecidesTheTimingOfTheRun()
        {
            // Der Ballführende steht still. Ist ein Gegner bei ihm, ist der Pass nicht möglich: Jeder Start ist ein Fehlstart.
            static (int Starts, int Ticks) Timing(int offTheBall, bool pressed)
            {
                int starts = 0, ticks = 0;
                for (ulong seed = 1; seed <= 60; seed++)
                {
                    var engine = MatchKit.Scene(seed, MatchKit.Reference(1, change: MatchKit.One(10, PlayerAttribute.OffTheBall, offTheBall)));
                    engine.ScenePlayer(0, 6, 100, 0);
                    engine.ScenePlayer(0, 10, 290, 100);
                    engine.ScenePlayer(1, 2, 330, -60);
                    engine.ScenePlayer(1, 3, 330, 60);
                    engine.ScenePlayer(1, 0, 515, 0);
                    if (pressed) engine.ScenePlayer(1, 6, 118, 0);
                    engine.SceneOwner(0, 6);
                    int from = engine.Events.Count, first = -1;
                    for (int t = 0; t < 8 * Pitch.TicksPerSecond && first < 0; t++)
                    {
                        Player(engine, 0, 6).NextDecision = engine.Tick + 100;
                        if (pressed) Player(engine, 1, 6).NextDecision = engine.Tick + 100;
                        engine.Step();
                        for (int i = from; i < engine.Events.Count && first < 0; i++)
                            if (engine.Events[i].Type == MatchEventType.Run && engine.Events[i].Side == 0 && engine.Events[i].Player == 10 && engine.Events[i].Detail == (int)RunKind.Depth) first = t;
                        from = engine.Events.Count;
                    }
                    if (first >= 0) { starts++; ticks += first; }
                }
                return (starts, ticks);
            }
            var weakFalse = Timing(4, true);
            var strongFalse = Timing(20, true);
            var weakOpen = Timing(4, false);
            var strongOpen = Timing(20, false);
            double weakWait = weakOpen.Ticks / (double)Math.Max(1, weakOpen.Starts) / Pitch.TicksPerSecond;
            double strongWait = strongOpen.Ticks / (double)Math.Max(1, strongOpen.Starts) / Pitch.TicksPerSecond;
            TestContext.Progress.WriteLine($"Ohne-Ball-Bewegung 4 und 20: Fehlstarts in 60 Szenen zu 8 s {weakFalse.Starts} und {strongFalse.Starts}; Zeit bis zum Start bei möglichem Pass {weakWait:0.00} s und {strongWait:0.00} s");
            Assert.That(weakFalse.Starts, Is.GreaterThan(strongFalse.Starts + 10), "Schwache Spieler starten zur falschen Zeit");
            Assert.That(strongOpen.Starts, Is.EqualTo(60));
            Assert.That(strongWait, Is.LessThan(weakWait - 0.1), "Gute Spieler starten, sobald der Pass möglich ist");
        }

        [Test]
        public void AMidfielderComesShortWhenTheCarrierIsUnderPressure()
        {
            int pressed = Runs(RunKind.ComeShort, 7, 60, 3, engine =>
            {
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(0, 7, 150, 100);
                engine.ScenePlayer(1, 6, 22, 0);
                engine.ScenePlayer(1, 2, 420, 0);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
            });
            TestContext.Progress.WriteLine($"Entgegenkommen des Nebenmanns in 3 s, Ballführender unter Druck: {pressed} von 60");
            Assert.That(pressed, Is.GreaterThanOrEqualTo(20));
        }

        [Test]
        public void TheAttackingFullBackOverlapsTheWingerOnTheBall()
        {
            static void Arrange(MatchEngine engine, bool attacking)
            {
                if (attacking) engine.Issue(MatchCommandType.SetRole, 0, 4, MatchKit.Rules.Tactics.BallRole("AttackingFullBack").Id);
                engine.ScenePlayer(0, 8, 200, 250);
                engine.ScenePlayer(0, 4, 120, 220);
                engine.ScenePlayer(1, 1, 300, 240);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 8);
            }
            int attacking = Runs(RunKind.Overlap, 4, 30, 3, engine => Arrange(engine, true));
            int defensive = Runs(RunKind.Overlap, 4, 30, 3, engine => Arrange(engine, false));
            TestContext.Progress.WriteLine($"Hinterlaufen in 3 s: offensiver Aussenverteidiger {attacking} von 30, defensiver {defensive} von 30");
            Assert.That(attacking, Is.GreaterThanOrEqualTo(27));
            Assert.That(defensive, Is.EqualTo(0));
            // Der Lauf führt aussen am Flügelspieler vorbei.
            var engine = MatchKit.Scene(1);
            Arrange(engine, true);
            Steps(engine, 50);
            Assert.That(Player(engine, 0, 4).Y, Is.GreaterThan(Player(engine, 0, 8).Y), "Aussen vorbei");
        }

        [Test]
        public void TheOverlapStartsAtEveryWidthAndOnlyOnTheSideOfTheBall()
        {
            // Der Entscheid hängt nur von der Seite ab, nicht vom genauen Ort: auf jeder Breite derselbe Lauf.
            int roleId = MatchKit.Rules.Tactics.BallRole("AttackingFullBack").Id;
            int same = 0, other = 0, places = 0;
            for (int y = 150; y <= 320; y += 2)
            {
                var engine = MatchKit.Scene(3);
                engine.Issue(MatchCommandType.SetRole, 0, 4, roleId);
                engine.Issue(MatchCommandType.SetRole, 0, 1, roleId);
                engine.ScenePlayer(0, 8, 200, y);
                engine.ScenePlayer(0, 4, 130, y - 20);
                // Der linke Aussenverteidiger steht knapp jenseits der Mitte und damit auf der anderen Seite.
                engine.ScenePlayer(0, 1, 130, -10);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 8);
                engine.Step();
                places++;
                if (Player(engine, 0, 4).Intent == Intent.Overlap) same++;
                if (Player(engine, 0, 1).Intent == Intent.Overlap) other++;
            }
            TestContext.Progress.WriteLine($"Hinterlaufen beim ersten Entscheid auf {places} Breiten: ballnaher Aussenverteidiger {same}, ballferner {other}");
            Assert.That(same, Is.EqualTo(places));
            Assert.That(other, Is.EqualTo(0));
        }

        [Test]
        public void StrikersOccupyTheBoxWhenTheBallIsWideInTheFinalThird()
        {
            static void Arrange(MatchEngine engine)
            {
                engine.ScenePlayer(0, 8, 430, 280);
                engine.ScenePlayer(0, 9, 350, -60);
                engine.ScenePlayer(0, 10, 350, 60);
                engine.ScenePlayer(1, 1, 470, 240);
                engine.ScenePlayer(1, 0, 518, 0);
                engine.SceneOwner(0, 8);
            }
            int near = Runs(RunKind.Box, 10, 30, 2, Arrange), far = Runs(RunKind.Box, 9, 30, 2, Arrange);
            TestContext.Progress.WriteLine($"Lauf in den Strafraum bei Ball am Flügel in 2 s: Stürmer ballnah {near} von 30, ballfern {far} von 30");
            Assert.That(near, Is.GreaterThanOrEqualTo(27));
            Assert.That(far, Is.GreaterThanOrEqualTo(27));
            var engine = MatchKit.Scene(2);
            Arrange(engine);
            Steps(engine, 12);
            var first = Player(engine, 0, 9);
            var second = Player(engine, 0, 10);
            Assert.That(first.Intent, Is.EqualTo(Intent.BoxRun));
            Assert.That(Pitch.InArea(first.TargetX, first.TargetY, 1) && Pitch.InArea(second.TargetX, second.TargetY, 1), Is.True, "Die Ziele liegen im Strafraum");
            Assert.That(Math.Sign(first.TargetY), Is.Not.EqualTo(Math.Sign(second.TargetY)), "Naher und ferner Pfosten werden besetzt");
        }

        [Test]
        public void ASupportingPlayerMovesOutOfTheCoverToOfferAPass()
        {
            // Lage ohne Gegner am Sollplatz: Der Mitspieler hält seine Position.
            static MatchEngine Arrange(int foeX, int foeY)
            {
                var engine = MatchKit.Scene(4);
                engine.ScenePlayer(0, 6, 0, -60);
                engine.ScenePlayer(0, 7, 60, 90);
                engine.ScenePlayer(1, 2, 420, 0);
                engine.ScenePlayer(1, 3, 420, 80);
                engine.ScenePlayer(1, 0, 515, 0);
                if (foeX != int.MinValue) engine.ScenePlayer(1, 6, foeX, foeY);
                engine.SceneOwner(0, 6);
                return engine;
            }
            var open = Arrange(int.MinValue, 0);
            Steps(open, 10);
            var team = open.Teams[0];
            var free = Player(open, 0, 7);
            Assert.That(free.Intent, Is.EqualTo(Intent.Shape));
            int anchorX = team.AnchorX[7], anchorY = team.AnchorY[7];

            // Ein Gegner stellt sich genau auf diesen Platz: Der Mitspieler weicht aus.
            var covered = Arrange(anchorX / (M / 10), anchorY / (M / 10));
            Steps(covered, 10);
            var mover = Player(covered, 0, 7);
            var foe = Player(covered, 1, 6);
            Assert.That(mover.Intent, Is.EqualTo(Intent.GetFree));
            int away = FixedMath.Length(mover.TargetX - foe.X, mover.TargetY - foe.Y);
            TestContext.Progress.WriteLine($"Freilaufen: Ziel {away / (double)M:0.0} m neben dem Gegner auf dem Sollplatz");
            Assert.That(away, Is.GreaterThan(3 * M));
        }

        [Test]
        public void TheInvertedWingerTucksInsideInTheOpponentsHalf()
        {
            static int AnchorY(string role, int ballX)
            {
                var engine = MatchKit.Engine(1);
                engine.Issue(MatchCommandType.SetRole, 0, 8, MatchKit.Rules.Tactics.BallRole(role).Id);
                engine.SceneClear(20, true);
                engine.ScenePlayer(0, 6, ballX, 0);
                engine.SceneOwner(0, 6);
                Steps(engine, 4);
                return engine.Teams[0].AnchorY[8];
            }
            int classic = AnchorY("ClassicWinger", 200), inverted = AnchorY("InvertedWinger", 200);
            TestContext.Progress.WriteLine($"Sollplatz des rechten Flügels bei Ball in der gegnerischen Hälfte: klassisch {classic / (double)M:0.0} m, invers {inverted / (double)M:0.0} m von der Mitte");
            Assert.That(inverted, Is.LessThan(classic * 3 / 4));
            Assert.That(inverted, Is.GreaterThan(0));
            Assert.That(AnchorY("InvertedWinger", -200), Is.EqualTo(AnchorY("ClassicWinger", -200)), "In der eigenen Hälfte bleibt er aussen");
        }

        // Sollplätze der Heimelf, wenn ein Mittelfeldspieler den Ball an diesem Ort führt.
        private static TeamState Shape(int ballSide, int x, int y, TeamInstructions orders = default)
        {
            var engine = MatchKit.Engine(1, MatchKit.Reference(1, "4-4-2", orders));
            engine.SceneClear(20, true);
            engine.ScenePlayer(ballSide, 6, x, y);
            engine.SceneOwner(ballSide, 6);
            Steps(engine, 4);
            return engine.Teams[0];
        }

        private static int Mean(int[] values) => (int)values.Skip(1).Average();
        private static int Spread(int[] values) => values.Skip(1).Max() - values.Skip(1).Min();

        [Test]
        public void TheBlockShiftsToTheBallAndIsNarrowerWithoutTheBall()
        {
            var right = Shape(1, 0, 250);
            var left = Shape(1, 0, -250);
            var centre = Shape(1, 0, 0);
            var attacking = Shape(0, 0, 0);
            TestContext.Progress.WriteLine($"Verschieben: Mitte der Sollplätze bei Ball rechts {Mean(right.AnchorY) / (double)M:0.0} m, links {Mean(left.AnchorY) / (double)M:0.0} m; "
                + $"Breite gegen den Ball {Spread(centre.AnchorY) / (double)M:0.0} m, mit Ball {Spread(attacking.AnchorY) / (double)M:0.0} m; "
                + $"Länge gegen den Ball {Spread(centre.AnchorX) / (double)M:0.0} m, mit Ball {Spread(attacking.AnchorX) / (double)M:0.0} m");
            Assert.That(Mean(right.AnchorY), Is.GreaterThan(5 * M));
            Assert.That(Mean(left.AnchorY), Is.EqualTo(-Mean(right.AnchorY)).Within(M / 10));
            Assert.That(Mean(centre.AnchorY), Is.EqualTo(0).Within(M / 10));
            Assert.That(Spread(centre.AnchorY), Is.LessThan(Spread(attacking.AnchorY) * 3 / 4), "Eng gegen den Ball, breit mit Ball");
            Assert.That(Spread(centre.AnchorX), Is.LessThan(Spread(attacking.AnchorX)), "Kompakt gegen den Ball");
        }

        [Test]
        public void TheBlockFollowsTheBallUpAndDownThePitch()
        {
            var deep = Shape(1, -300, 0);
            var high = Shape(1, 200, 0);
            Assert.That(Mean(high.AnchorX), Is.GreaterThan(Mean(deep.AnchorX) + 15 * M));
            Assert.That(high.Back, Is.GreaterThan(deep.Back));
            var withBallDeep = Shape(0, -300, 0);
            var withBallHigh = Shape(0, 300, 0);
            Assert.That(Mean(withBallHigh.AnchorX), Is.GreaterThan(Mean(withBallDeep.AnchorX) + 15 * M), "Mit Ball rückt der Block nach");
        }

        [Test]
        public void WidthLineAndMentalityInstructionsMoveTheShape()
        {
            var balanced = Shape(0, 0, 0);
            var narrow = Shape(0, 0, 0, TeamInstructions.Balanced.With(Instruction.Width, 0));
            var wide = Shape(0, 0, 0, TeamInstructions.Balanced.With(Instruction.Width, 2));
            Assert.That(Spread(narrow.AnchorY), Is.LessThan(Spread(balanced.AnchorY)));
            Assert.That(Spread(wide.AnchorY), Is.GreaterThan(Spread(balanced.AnchorY)));
            var low = Shape(1, 0, 0, TeamInstructions.Balanced.With(Instruction.DefensiveLine, 0));
            var middle = Shape(1, 0, 0);
            var highLine = Shape(1, 0, 0, TeamInstructions.Balanced.With(Instruction.DefensiveLine, 2));
            TestContext.Progress.WriteLine($"Abwehrlinie bei Ball des Gegners an der Mittellinie: tief {-low.Back / (double)M:0.0} m, normal {-middle.Back / (double)M:0.0} m, hoch {-highLine.Back / (double)M:0.0} m hinter der Mittellinie");
            Assert.That(low.Back, Is.LessThan(middle.Back));
            Assert.That(middle.Back, Is.LessThan(highLine.Back));
            var cautious = Shape(0, 100, 0, TeamInstructions.Balanced.With(Instruction.Mentality, 0));
            var bold = Shape(0, 100, 0, TeamInstructions.Balanced.With(Instruction.Mentality, 4));
            Assert.That(Mean(bold.AnchorX), Is.GreaterThan(Mean(cautious.AnchorX) + 2 * M), "Offensive Mannschaften rücken mit Ball weiter auf");
        }

        [Test]
        public void TheNearestDefenderStepsOutAndTheSecondCovers()
        {
            var engine = MatchKit.Scene(5);
            engine.ScenePlayer(1, 6, -100, 0);
            engine.ScenePlayer(0, 6, -170, 10);
            engine.ScenePlayer(0, 7, -230, 70);
            engine.ScenePlayer(0, 0, -515, 0);
            engine.SceneOwner(1, 6);
            var presser = Player(engine, 0, 6);
            var cover = Player(engine, 0, 7);
            var carrier = Player(engine, 1, 6);
            int startGap = MatchEngine.Distance(presser, carrier);
            Steps(engine, 16);
            Assert.That(engine.Teams[0].Presser, Is.EqualTo(presser.Index));
            Assert.That(engine.Teams[0].Second, Is.EqualTo(cover.Index));
            Assert.That(presser.Intent, Is.EqualTo(Intent.Press), "Der Nächste rückt heraus");
            Assert.That(cover.Intent, Is.EqualTo(Intent.Cover), "Der Zweite sichert ab");
            Steps(engine, 24);
            int gap = MatchEngine.Distance(presser, carrier);
            TestContext.Progress.WriteLine($"Herausrücken: Abstand zum Ballführenden von {startGap / (double)M:0.0} m auf {gap / (double)M:0.0} m in 2 s");
            Assert.That(gap, Is.LessThan(startGap - 2 * M));
            // Der Absichernde steht hinter dem Anlaufenden, näher am eigenen Tor als der Ballführende.
            Assert.That(cover.TargetX, Is.LessThan(carrier.X));
            int lane = MatchEngine.LaneDistance(carrier.X, carrier.Y, -Pitch.HalfLength, 0, cover.TargetX, cover.TargetY);
            Assert.That(lane, Is.LessThan(2 * M), "Auf der Linie zwischen Ball und Tor");
        }

        [Test]
        public void PressHeightDecidesWhereTheBlockEngages()
        {
            // Ballführender 30 m tief in seiner Hälfte, der nächste Stürmer 15 m entfernt.
            static Intent StrikerIntent(int height)
            {
                var orders = TeamInstructions.Balanced.With(Instruction.PressHeight, height);
                var engine = MatchKit.Scene(5, MatchKit.Reference(1, "4-4-2", orders));
                engine.ScenePlayer(1, 2, 300, 0);
                engine.ScenePlayer(0, 10, 150, 0);
                engine.ScenePlayer(0, 0, -515, 0);
                engine.SceneOwner(1, 2);
                Steps(engine, 12);
                return Player(engine, 0, 10).Intent;
            }
            Assert.That(StrikerIntent(2), Is.EqualTo(Intent.Press), "Hohes Pressing läuft den Innenverteidiger an");
            Assert.That(StrikerIntent(0), Is.Not.EqualTo(Intent.Press), "Tiefes Pressing wartet ab");
        }

        [Test]
        public void ADefenderTracksTheRunnerTowardsHisGoal()
        {
            int tracked = 0, runs = 0;
            long gapSum = 0;
            for (ulong seed = 1; seed <= 60; seed++)
            {
                var engine = MatchKit.Scene(seed);
                // Die Gäste greifen nach links an: Ballführender im Mittelfeld, Stürmer an der Abwehrlinie.
                engine.ScenePlayer(1, 6, -80, 0);
                engine.ScenePlayer(1, 9, -285, 20);
                engine.ScenePlayer(0, 2, -300, 10);
                engine.ScenePlayer(0, 3, -300, 150);
                // Zwei Mittelfeldspieler stellen den Ballführenden. Der Innenverteidiger bleibt bei seinem Mann.
                engine.ScenePlayer(0, 6, -130, 5);
                engine.ScenePlayer(0, 7, -170, 60);
                engine.ScenePlayer(0, 0, -515, 0);
                engine.SceneOwner(1, 6);
                var defender = Player(engine, 0, 2);
                var runner = Player(engine, 1, 9);
                int startX = runner.X;
                bool ran = false;
                // Gemessen wird, sobald der Stürmer im Sprint acht Meter Richtung Tor gewonnen hat.
                for (int t = 0; t < 5 * Pitch.TicksPerSecond && engine.Phase == MatchPhase.Play && !ran; t++)
                {
                    engine.Step();
                    ran = runner.X < startX - 8 * M && runner.Speed > 4000;
                }
                if (!ran) continue;
                runs++;
                int gap = MatchEngine.Distance(defender, runner);
                gapSum += gap;
                if (gap < 4 * M) tracked++;
            }
            TestContext.Progress.WriteLine($"Verfolgen: {tracked} von {runs} Tiefenläufen begleitet, Abstand nach acht Metern Lauf im Mittel {gapSum / (double)Math.Max(1, runs) / M:0.0} m");
            Assert.That(runs, Is.GreaterThan(30));
            Assert.That(tracked, Is.GreaterThanOrEqualTo(runs * 3 / 4));
        }

        [Test]
        public void TheBackLineHoldsACommonHeight()
        {
            var engine = MatchKit.Scene(8);
            engine.ScenePlayer(1, 6, 0, 0);
            engine.ScenePlayer(0, 1, -300, -250);
            engine.ScenePlayer(0, 2, -400, -60);
            engine.ScenePlayer(0, 3, -300, 60);
            engine.ScenePlayer(0, 4, -280, 250);
            engine.ScenePlayer(0, 0, -515, 0);
            engine.SceneOwner(1, 6);
            int deepStart = Player(engine, 0, 2).X;
            for (int t = 0; t < 3 * Pitch.TicksPerSecond; t++)
            {
                engine.Step();
                if (t < 8) continue;
                for (int slot = 1; slot <= 4; slot++)
                    Assert.That(Player(engine, 0, slot).TargetX, Is.GreaterThanOrEqualTo(engine.Teams[0].Back), "Kein Verteidiger fällt hinter die gemeinsame Linie");
            }
            Assert.That(Player(engine, 0, 2).X, Is.GreaterThan(deepStart + 3 * M), "Der zu tief stehende Verteidiger rückt auf");
        }

        [Test]
        public void AForwardBlocksThePassingLaneToTheOpponentBehindHim()
        {
            // Zuerst die Sollplätze bestimmen, dann den Gegner hinter den Stürmer stellen. Der Ballführende steht still.
            static MatchEngine Arrange(int foeX, int foeY, int steps)
            {
                var engine = MatchKit.Scene(6);
                engine.ScenePlayer(1, 2, 300, -100);
                engine.ScenePlayer(0, 10, 200, -100);
                engine.ScenePlayer(0, 9, 140, -78);
                engine.ScenePlayer(0, 0, -515, 0);
                if (foeX != int.MinValue) engine.ScenePlayer(1, 6, foeX, foeY);
                engine.SceneOwner(1, 2);
                for (int t = 0; t < steps; t++)
                {
                    Player(engine, 1, 2).NextDecision = engine.Tick + 100;
                    if (foeX != int.MinValue) Player(engine, 1, 6).NextDecision = engine.Tick + 100;
                    engine.Step();
                }
                return engine;
            }
            var plain = Arrange(int.MinValue, 0, 8);
            int anchorX = plain.Teams[0].AnchorX[9], anchorY = plain.Teams[0].AnchorY[9];
            Assert.That(FixedMath.Length(anchorX - 140 * (M / 10), anchorY + 78 * (M / 10)), Is.LessThan(2 * M), "Der Stürmer steht zu Beginn auf seinem Sollplatz");
            // Der Gegner steht knapp acht Meter schräg hinter dem Sollplatz, die Passlinie also deutlich daneben.
            var engine = Arrange(anchorX / (M / 10) - 60, anchorY / (M / 10) + 50, 60);
            var forward = Player(engine, 0, 9);
            var foe = Player(engine, 1, 6);
            Assert.That(engine.Owner, Is.EqualTo(Away + 2));
            Assert.That(forward.Intent, Is.EqualTo(Intent.Mark));
            Assert.That(forward.Mark, Is.EqualTo(foe.Index));
            int lane = MatchEngine.LaneDistance(engine.Ball.X, engine.Ball.Y, foe.X, foe.Y, forward.X, forward.Y);
            int toBall = FixedMath.Length(forward.X - engine.Ball.X, forward.Y - engine.Ball.Y);
            int foeToBall = FixedMath.Length(foe.X - engine.Ball.X, foe.Y - engine.Ball.Y);
            TestContext.Progress.WriteLine($"Deckungsschatten: Stürmer {lane / (double)M:0.0} m neben der Passlinie, {toBall / (double)M:0.0} m vom Ball, Gegner {foeToBall / (double)M:0.0} m vom Ball");
            Assert.That(lane, Is.LessThan(2 * M));
            Assert.That(toBall, Is.LessThan(foeToBall), "Er steht zwischen Ball und Gegner");
        }

        [Test]
        public void MarkingAndPositioningDecideHowCloseADefenderStands()
        {
            // Mittlerer Abstand des Innenverteidigers zum Stürmer in seiner Zone.
            static double Gap(PlayerAttribute attribute, int value)
            {
                long sum = 0;
                int count = 0;
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    var engine = MatchKit.Scene(seed, MatchKit.Reference(1, change: MatchKit.One(2, attribute, value)));
                    engine.ScenePlayer(1, 6, 0, 150);
                    engine.ScenePlayer(1, 9, -330, -60);
                    engine.ScenePlayer(0, 2, -360, -50);
                    engine.ScenePlayer(0, 3, -360, 60);
                    engine.ScenePlayer(0, 0, -515, 0);
                    engine.SceneOwner(1, 6);
                    var defender = Player(engine, 0, 2);
                    var striker = Player(engine, 1, 9);
                    for (int t = 0; t < 60 && engine.Phase == MatchPhase.Play && engine.Owner == Away + 6; t++)
                    {
                        engine.Step();
                        if (t < 20 || defender.Mark != striker.Index) continue;
                        sum += FixedMath.Length(defender.TargetX - striker.X, defender.TargetY - striker.Y);
                        count++;
                    }
                }
                return sum / (double)Math.Max(1, count) / M;
            }
            double loose = Gap(PlayerAttribute.Marking, 4), tight = Gap(PlayerAttribute.Marking, 20);
            double erratic = Gap(PlayerAttribute.Positioning, 4), exact = Gap(PlayerAttribute.Positioning, 20);
            TestContext.Progress.WriteLine($"Abstand des Laufziels zum Gegenspieler: Decken 4 {loose:0.00} m, 20 {tight:0.00} m; Stellungsspiel 4 {erratic:0.00} m, 20 {exact:0.00} m");
            Assert.That(tight, Is.LessThan(loose - 0.3));
            Assert.That(exact, Is.LessThan(erratic));
        }
    }
}
