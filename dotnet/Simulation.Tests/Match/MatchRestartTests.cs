using System;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Spielfortsetzungen (ME-50): Anstoss, Abstoss, Einwurf, Ecke, direkter und indirekter Freistoss, Strafstoss
    // und Schiedsrichterball werden aufgestellt und mit dem Ball ausgespielt.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchRestartTests
    {
        private const int M = Pitch.Metre;
        private const int Slots = FormationShape.Slots;
        private const int Half = M / 2;

        // Lage im Rechenschritt vor der Ausführung.
        private sealed class Setup
        {
            public readonly int[] X = new int[Actor.Players], Y = new int[Actor.Players];
            public readonly bool[] On = new bool[Actor.Players];
            public int BallX, BallY, Taker, Side, Ticks, FirstEvent;
            public RestartKind Kind;

            public int Gap(int i) => FixedMath.Length(X[i] - BallX, Y[i] - BallY);
        }

        // Rechnet bis zur Ausführung der laufenden Spielfortsetzung.
        private static Setup Wait(MatchEngine engine, int seconds = 45)
        {
            var setup = new Setup { Kind = engine.RestartNow, Side = engine.RestartSide };
            Assert.That(setup.Kind, Is.Not.EqualTo(RestartKind.None), "Es läuft keine Spielfortsetzung.");
            int end = engine.Tick + seconds * Pitch.TicksPerSecond;
            while (engine.Tick < end && engine.RestartNow != RestartKind.None)
            {
                setup.Taker = engine.RestartTaker;
                setup.FirstEvent = engine.Events.Count;
                (setup.BallX, setup.BallY) = (engine.Ball.X, engine.Ball.Y);
                for (int i = 0; i < Actor.Players; i++)
                {
                    setup.On[i] = engine.Actors[i] != null;
                    if (setup.On[i]) (setup.X[i], setup.Y[i]) = (engine.Actors[i].X, engine.Actors[i].Y);
                }
                setup.Ticks++;
                engine.Step();
            }
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.None), $"{setup.Kind} wurde nicht ausgeführt.");
            return setup;
        }

        private static MatchEvent First(MatchEngine engine, Setup setup, MatchEventType type)
        {
            for (int i = setup.FirstEvent; i < engine.Events.Count; i++)
                if (engine.Events[i].Type == type) return engine.Events[i];
            Assert.Fail($"Kein Ereignis {type} bei der Ausführung von {setup.Kind}.");
            return default;
        }

        private static bool Has(MatchEngine engine, Setup setup, MatchEventType type)
        {
            for (int i = setup.FirstEvent; i < engine.Events.Count; i++)
                if (engine.Events[i].Type == type) return true;
            return false;
        }

        private static RestartKind Origin(MatchEvent kick) => (RestartKind)(kick.Detail >> 5);

        [Test]
        public void AtTheKickOffBothTeamsStandInTheirHalvesAndTheBallGoesBackwards()
        {
            for (ulong seed = 1; seed <= 12; seed++)
            {
                var engine = MatchKit.Engine(seed);
                Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.KickOff));
                var setup = Wait(engine);
                int dir = engine.Teams[setup.Side].Dir;
                Assert.That((setup.BallX, setup.BallY), Is.EqualTo((0, 0)), "Der Ball liegt auf dem Anstosspunkt.");
                for (int i = 0; i < Actor.Players; i++)
                {
                    int side = i / Slots;
                    Assert.That(setup.X[i] * engine.Teams[side].Dir, Is.LessThanOrEqualTo(Half), $"Spieler {i} steht in der eigenen Hälfte.");
                    if (side != setup.Side)
                        Assert.That(FixedMath.Length(setup.X[i], setup.Y[i]), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Gegner {i} steht ausserhalb des Mittelkreises.");
                }
                Assert.That(First(engine, setup, MatchEventType.KickOff).Side, Is.EqualTo(setup.Side));
                var pass = First(engine, setup, MatchEventType.Pass);
                Assert.That(Origin(pass), Is.EqualTo(RestartKind.KickOff));
                Assert.That(pass.EndX * dir, Is.LessThan(0), "Der Anstoss geht nach hinten.");
            }
        }

        [Test]
        public void TheKickOffChangesAtHalfTimeAndBelongsToTheConcedingTeamAfterAGoal()
        {
            int goals = 0;
            foreach (var game in MatchKit.Sample)
            {
                int firstHalf = -1, expected = -1;
                foreach (var e in game.Events)
                {
                    if (e.Type == MatchEventType.PeriodStart && e.Detail <= 2)
                    {
                        if (e.Detail == 1) firstHalf = e.Side;
                        else Assert.That(e.Side, Is.EqualTo(1 - firstHalf), "Zur zweiten Halbzeit stösst die andere Mannschaft an.");
                        expected = e.Side;
                    }
                    else if (e.Type == MatchEventType.Goal) { expected = 1 - e.Side; goals++; }
                    else if (e.Type == MatchEventType.KickOff)
                    {
                        Assert.That(e.Side, Is.EqualTo(expected), "Den Anstoss führt die Mannschaft aus, die das Tor kassiert hat.");
                        expected = -1;
                    }
                }
            }
            Assert.That(goals, Is.GreaterThan(8));
        }

        [Test]
        public void ABallOverTheGoalLineOffAnAttackerGivesAGoalKickFromTheSmallArea()
        {
            const int Scenes = 12;
            var length = new int[3];
            var shortKicks = new int[3];
            for (int level = 0; level < 3; level++)
                for (ulong seed = 1; seed <= Scenes; seed++)
                {
                    var away = MatchKit.Reference(2, instructions: default(TeamInstructions).With(Instruction.PassLength, level));
                    var engine = MatchKit.Full(seed, away: away);
                    int wing = seed % 2 == 0 ? 1 : -1;
                    engine.SceneBall(510, wing * 120, 0, 12000, 0, 0, 0);
                    for (int t = 0; t < 10 && engine.RestartNow == RestartKind.None; t++) engine.Step();
                    Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.GoalKick));
                    Assert.That(engine.RestartSide, Is.EqualTo(1), "Abstoss für die verteidigende Mannschaft.");
                    Assert.That(engine.RestartX, Is.EqualTo(Pitch.HalfLength - Pitch.SmallAreaDepth), "Der Ball liegt auf der Linie des Torraums.");
                    Assert.That(Math.Sign(engine.RestartY), Is.EqualTo(wing), "Der Ball liegt auf der Seite, auf der er ins Aus ging.");
                    Assert.That(Math.Abs(engine.RestartY), Is.LessThanOrEqualTo(Pitch.SmallAreaHalfWidth));
                    var setup = Wait(engine);
                    Assert.That(setup.Taker, Is.EqualTo(Slots), "Der Torhüter führt den Abstoss aus.");
                    for (int i = 0; i < Slots; i++)
                        Assert.That(Pitch.InArea(setup.X[i], setup.Y[i], 1), Is.False, $"Gegner {i} steht ausserhalb des Strafraums.");
                    Assert.That(First(engine, setup, MatchEventType.GoalKick).Side, Is.EqualTo(1));
                    var pass = First(engine, setup, MatchEventType.Pass);
                    Assert.That(Origin(pass), Is.EqualTo(RestartKind.GoalKick));
                    length[level] += pass.Value;
                    if (pass.Value < 300) shortKicks[level]++;
                }
            TestContext.Progress.WriteLine($"Abstoss in {Scenes} Szenen, mittlere Länge und Abstösse unter 30 m: Passlänge kurz {length[0] / (Scenes * 10.0):F1} m / {shortKicks[0]}, "
                + $"gemischt {length[1] / (Scenes * 10.0):F1} m / {shortKicks[1]}, lang {length[2] / (Scenes * 10.0):F1} m / {shortKicks[2]}");
            Assert.That(length[1], Is.GreaterThan(length[0] + Scenes * 50), "Mit der Anweisung «kurz» ist der Abstoss im Mittel kürzer.");
            Assert.That(length[2], Is.GreaterThan(length[1] + Scenes * 50), "Die Anweisung «lang» führt zum weiten Abstoss.");
            Assert.That(shortKicks[0], Is.GreaterThanOrEqualTo(Scenes / 4), "Mit der Anweisung «kurz» wird ein Teil der Abstösse kurz gespielt.");
            Assert.That(shortKicks[2], Is.EqualTo(0), "Mit der Anweisung «lang» geht jeder Abstoss weit.");
        }

        [Test]
        public void ABallOverTheGoalLineOffADefenderGivesACornerIntoTheBox()
        {
            int crosses = 0, inBox = 0;
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var engine = MatchKit.Full(seed);
                int wing = seed % 2 == 0 ? 1 : -1;
                engine.SceneBall(510, wing * 120, 0, 12000, 0, 0, 1);
                for (int t = 0; t < 10 && engine.RestartNow == RestartKind.None; t++) engine.Step();
                Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.Corner));
                Assert.That(engine.RestartSide, Is.EqualTo(0), "Ecke für die angreifende Mannschaft.");
                Assert.That(engine.Teams[0].Corners, Is.EqualTo(1));
                Assert.That(engine.RestartX, Is.GreaterThan(Pitch.HalfLength - M), "Der Ball liegt im Viertelkreis.");
                Assert.That(engine.RestartY * wing, Is.GreaterThan(Pitch.HalfWidth - M), "Die Ecke liegt auf der Seite, auf der der Ball ins Aus ging.");
                var setup = Wait(engine);
                int attackers = 0;
                for (int i = 0; i < Actor.Players; i++)
                {
                    if (i >= Slots) Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Gegner {i} hält 9,15 m Abstand.");
                    else if (i != setup.Taker && Pitch.InArea(setup.X[i], setup.Y[i], 1)) attackers++;
                }
                Assert.That(attackers, Is.GreaterThanOrEqualTo(5), "Die Zielspieler stehen im Strafraum.");
                Assert.That(Pitch.InArea(setup.X[Slots], setup.Y[Slots], 1), Is.True, "Der Torhüter bleibt im Strafraum.");
                var corner = First(engine, setup, MatchEventType.Corner);
                Assert.That(corner.Side, Is.EqualTo(0));
                var pass = First(engine, setup, MatchEventType.Pass);
                Assert.That(Origin(pass), Is.EqualTo(RestartKind.Corner));
                if ((PassKind)(pass.Detail & 15) == PassKind.Cross) crosses++;
                if (Pitch.InArea(pass.EndX * 1000, pass.EndY * 1000, 1)) inBox++;
            }
            TestContext.Progress.WriteLine($"16 Ecken: {crosses} als Flanke, Ziel im Strafraum {inBox}");
            Assert.That(crosses, Is.EqualTo(16));
            Assert.That(inBox, Is.EqualTo(16));
        }

        [Test]
        public void TheBestCornerTakerTakesTheCorner()
        {
            foreach (int slot in new[] { 3, 6, 8 })
            {
                var engine = MatchKit.Full(5, MatchKit.Reference(1, change: MatchKit.One(slot, PlayerAttribute.Corners, 20)));
                engine.SceneRestart(RestartKind.Corner, 0, 520, 335, 20);
                Assert.That(Wait(engine).Taker, Is.EqualTo(slot));
            }
        }

        [Test]
        public void ABallOverTheTouchLineGivesAThrowInToTheOtherTeam()
        {
            int maxWeak = 0, maxStrong = 0, sumWeak = 0, sumStrong = 0;
            const int Scenes = 40;
            for (ulong seed = 1; seed <= Scenes * 2; seed++)
            {
                bool strong = seed > Scenes;
                var away = MatchKit.Reference(2, change: MatchKit.All(PlayerAttribute.LongThrows, strong ? 20 : 4));
                var engine = MatchKit.Full(seed, away: away);
                int wing = seed % 2 == 0 ? 1 : -1, x = (int)(seed % 7) * 60 - 180;
                engine.SceneBall(x, wing * 330, 0, 0, wing * 9000, 0, 0);
                for (int t = 0; t < 10 && engine.RestartNow == RestartKind.None; t++) engine.Step();
                Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.ThrowIn));
                Assert.That(engine.RestartSide, Is.EqualTo(1), "Einwurf für die Mannschaft, die den Ball nicht zuletzt berührt hat.");
                Assert.That(engine.RestartY, Is.EqualTo(wing * Pitch.HalfWidth), "Der Einwurf erfolgt an der Seitenlinie.");
                Assert.That(Math.Abs(engine.RestartX - x * (M / 10)), Is.LessThan(2 * M), "Der Einwurf erfolgt dort, wo der Ball ins Aus ging.");
                var setup = Wait(engine);
                for (int i = 0; i < Slots; i++)
                    Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(2 * M - Half), $"Gegner {i} hält 2 m Abstand.");
                Assert.That(Math.Abs(setup.Y[setup.Taker] - engine.RestartY), Is.LessThan(M), "Der Werfer steht an der Linie.");
                var thrown = First(engine, setup, MatchEventType.ThrowIn);
                Assert.That(Origin(thrown), Is.EqualTo(RestartKind.ThrowIn));
                Assert.That((PassKind)(thrown.Detail & 15), Is.EqualTo(PassKind.Throw));
                Assert.That(engine.Ball.Z, Is.GreaterThan(M), "Der Ball wird aus den Händen geworfen.");
                Assert.That(Has(engine, setup, MatchEventType.Offside), Is.False);
                if (strong) { maxStrong = Math.Max(maxStrong, thrown.Value); sumStrong += thrown.Value; }
                else { maxWeak = Math.Max(maxWeak, thrown.Value); sumWeak += thrown.Value; }
            }
            TestContext.Progress.WriteLine($"Einwurf in {Scenes} Szenen: weite Einwürfe 4 im Mittel {sumWeak / (Scenes * 10.0):F1} m, höchstens {maxWeak / 10.0:F1} m; "
                + $"20 im Mittel {sumStrong / (Scenes * 10.0):F1} m, höchstens {maxStrong / 10.0:F1} m");
            Assert.That(maxWeak, Is.LessThanOrEqualTo(190), "Mit schwachem Wurf bleibt der Einwurf unter 19 m.");
            Assert.That(maxStrong, Is.GreaterThan(maxWeak + 30), "Ein starker Werfer erreicht weiter entfernte Mitspieler.");
        }

        // Zählt die Gegner, die als Mauer 9,15 m vor dem Ball auf der Linie zum Tor stehen.
        private static int Wall(Setup setup)
        {
            int gx = Pitch.HalfLength - setup.BallX, gy = -setup.BallY, length = FixedMath.Length(gx, gy), count = 0;
            for (int i = Slots + 1; i < Actor.Players; i++)
            {
                if (!setup.On[i]) continue;
                long dx = setup.X[i] - setup.BallX, dy = setup.Y[i] - setup.BallY;
                long along = (dx * gx + dy * gy) / length, across = (dx * gy - dy * gx) / length;
                if (along > Pitch.CircleRadius - M && along < Pitch.CircleRadius + M && Math.Abs(across) < 2 * M) count++;
            }
            return count;
        }

        [Test]
        public void ADirectFreeKickNearTheGoalIsShotOverAWall()
        {
            int wallSize = MatchKit.Rules.V[(int)P.WallSize];
            var counts = new int[2, 4];
            const int Scenes = 150;
            for (int strong = 0; strong < 2; strong++)
                for (ulong seed = 1; seed <= Scenes; seed++)
                {
                    var home = MatchKit.Reference(1, change: (slot, profile) =>
                        !profile.HasAttribute(PlayerAttribute.FreeKicks) ? profile : profile.With(PlayerAttribute.FreeKicks, slot != 6 ? 3 : strong == 1 ? 19 : 5));
                    var engine = MatchKit.Full(seed, home);
                    int y = (int)(seed % 5) * 40 - 80;
                    engine.SceneRestart(RestartKind.DirectFreeKick, 0, 300, y, 20);
                    var setup = Wait(engine);
                    Assert.That(setup.Taker, Is.EqualTo(6), "Der beste Freistossschütze tritt an.");
                    Assert.That(Wall(setup), Is.EqualTo(wallSize), "Die Mauer steht 9,15 m vor dem Ball auf der Linie zum Tor.");
                    for (int i = Slots; i < Actor.Players; i++)
                        Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Gegner {i} hält 9,15 m Abstand.");
                    Assert.That(First(engine, setup, MatchEventType.FreeKick).Detail, Is.EqualTo(2));
                    Assert.That(Origin(First(engine, setup, MatchEventType.Shot)), Is.EqualTo(RestartKind.DirectFreeKick));
                    int shot = engine.Events.Count - 1;
                    while (engine.Events[shot].Type != MatchEventType.Shot) shot--;
                    engine.SceneRun(4);
                    var outcome = engine.Events[shot].Outcome;
                    counts[strong, 0] += outcome == EventOutcome.Scored ? 1 : 0;
                    counts[strong, 1] += outcome == EventOutcome.Scored || outcome == EventOutcome.Held || outcome == EventOutcome.Parried || outcome == EventOutcome.OnTarget ? 1 : 0;
                    counts[strong, 2] += outcome == EventOutcome.Blocked ? 1 : 0;
                    counts[strong, 3] += outcome == EventOutcome.OffTarget || outcome == EventOutcome.Woodwork ? 1 : 0;
                }
            TestContext.Progress.WriteLine($"Direkter Freistoss aus 22 m in {Scenes} Szenen. Freistösse 5: {counts[0, 0]} Tore, {counts[0, 1]} aufs Tor, {counts[0, 2]} geblockt, {counts[0, 3]} daneben. "
                + $"Freistösse 19: {counts[1, 0]} Tore, {counts[1, 1]} aufs Tor, {counts[1, 2]} geblockt, {counts[1, 3]} daneben");
            Assert.That(counts[1, 1], Is.GreaterThan(counts[0, 1] + Scenes / 8), "Der bessere Schütze bringt mehr Freistösse aufs Tor.");
            Assert.That(counts[1, 0], Is.GreaterThan(counts[0, 0] + Scenes / 30), "Der bessere Schütze trifft häufiger.");
            Assert.That(counts[1, 0] * 100 / Scenes, Is.LessThan(25), "Auch der beste Schütze verwandelt nur einen kleinen Teil.");
            for (int strong = 0; strong < 2; strong++)
                Assert.That(counts[strong, 2] * 100 / Scenes, Is.InRange(10, 45), "Die Mauer blockt einen Teil der Schüsse, aber nicht die meisten.");
        }

        [Test]
        public void AFreeKickFromWideOrFromDeepIsCrossedOrPassed()
        {
            for (ulong seed = 1; seed <= 10; seed++)
            {
                // Halbrechts, 41 m vor dem Tor: Hereingabe in den Strafraum.
                var engine = MatchKit.Full(seed);
                engine.SceneRestart(RestartKind.DirectFreeKick, 0, 200, 250, 20);
                var setup = Wait(engine);
                Assert.That(Wall(setup), Is.LessThan(MatchKit.Rules.V[(int)P.WallSize]), "Ohne Schussgelegenheit steht keine Mauer.");
                Assert.That(First(engine, setup, MatchEventType.FreeKick).Detail, Is.EqualTo(3));
                var cross = First(engine, setup, MatchEventType.Pass);
                Assert.That((PassKind)(cross.Detail & 15), Is.EqualTo(PassKind.Cross));
                Assert.That(Has(engine, setup, MatchEventType.Shot), Is.False);
                for (int i = Slots; i < Actor.Players; i++)
                    Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Gegner {i} hält 9,15 m Abstand.");

                // Eigene Hälfte: gewöhnlicher Pass.
                engine = MatchKit.Full(seed);
                engine.SceneRestart(RestartKind.DirectFreeKick, 0, -200, 100, 20);
                setup = Wait(engine);
                Assert.That(First(engine, setup, MatchEventType.FreeKick).Detail, Is.EqualTo(0));
                Assert.That(Has(engine, setup, MatchEventType.Pass), Is.True);
                Assert.That(Has(engine, setup, MatchEventType.Shot), Is.False);
                for (int i = Slots; i < Actor.Players; i++)
                    Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Gegner {i} hält 9,15 m Abstand.");
            }
        }

        [Test]
        public void AnIndirectFreeKickIsNeverShotAtGoal()
        {
            for (ulong seed = 1; seed <= 20; seed++)
            {
                var engine = MatchKit.Full(seed);
                engine.SceneRestart(RestartKind.IndirectFreeKick, 0, 300, (int)(seed % 5) * 40 - 80, 20);
                var setup = Wait(engine);
                Assert.That(First(engine, setup, MatchEventType.FreeKick).Detail, Is.EqualTo(1));
                Assert.That(Has(engine, setup, MatchEventType.Shot), Is.False, "Aus dem indirekten Freistoss wird nicht direkt geschossen.");
                Assert.That(Has(engine, setup, MatchEventType.Pass), Is.True);
                Assert.That(Wall(setup), Is.LessThan(MatchKit.Rules.V[(int)P.WallSize]));
            }
        }

        // Führt die Spielfortsetzung aus und lässt den Ball danach unberührt ins Tor der Gäste rollen.
        private static MatchEngine StraightIn(RestartKind kind, int y, int goalSide = 1)
        {
            var engine = MatchKit.Scene(3);
            engine.ScenePlayer(0, 6, 300, y);
            engine.ScenePlayer(0, 9, 350, y > 100 ? y - 80 : 80);
            engine.SceneRestart(kind, 0, 300, y, 2);
            Wait(engine);
            engine.Ball.Place(goalSide * (Pitch.HalfLength - 3 * M), 0);
            engine.Ball.Kick(goalSide * 20000, 0, 0);
            for (int t = 0; t < 12 && engine.Phase == MatchPhase.Play; t++) engine.Step();
            return engine;
        }

        [Test]
        public void AGoalStraightFromAnIndirectFreeKickOrAThrowInDoesNotCount()
        {
            var direct = StraightIn(RestartKind.DirectFreeKick, 0);
            Assert.That(direct.HomeGoals, Is.EqualTo(1), "Aus dem direkten Freistoss zählt das Tor.");

            foreach (var kind in new[] { RestartKind.IndirectFreeKick, RestartKind.ThrowIn })
            {
                var engine = StraightIn(kind, kind == RestartKind.ThrowIn ? 340 : 0);
                Assert.That(engine.HomeGoals, Is.EqualTo(0), $"{kind}: Das Tor zählt nicht.");
                Assert.That(engine.Count(MatchEventType.Goal), Is.EqualTo(0));
                Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.GoalKick), $"{kind}: Es gibt Abstoss.");
                Assert.That(engine.RestartSide, Is.EqualTo(1));

                // Ins eigene Tor: Eckball für den Gegner.
                engine = StraightIn(kind, kind == RestartKind.ThrowIn ? 340 : 0, -1);
                Assert.That(engine.AwayGoals, Is.EqualTo(0), $"{kind}: Kein Eigentor direkt aus der Spielfortsetzung.");
                Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.Corner));
                Assert.That(engine.RestartSide, Is.EqualTo(1));
            }
        }

        [Test]
        public void AtThePenaltyEveryoneButTheTakerAndTheKeeperStandsOutsideTheArea()
        {
            for (ulong seed = 1; seed <= 12; seed++)
            {
                var engine = MatchKit.Full(seed);
                int spot = Pitch.HalfLength - Pitch.SpotDistance;
                engine.SceneRestart(RestartKind.Penalty, 0, spot / (M / 10), 0, 20);
                var setup = Wait(engine);
                Assert.That((setup.BallX, setup.BallY), Is.EqualTo((spot, 0)), "Der Ball liegt auf dem Elfmeterpunkt.");
                Assert.That(Pitch.HalfLength - setup.X[Slots], Is.LessThan(M), "Der Torhüter steht auf der Linie.");
                Assert.That(Math.Abs(setup.Y[Slots]), Is.LessThan(M));
                for (int i = 0; i < Actor.Players; i++)
                {
                    if (i == setup.Taker || i == Slots) continue;
                    Assert.That(Pitch.InArea(setup.X[i], setup.Y[i], 1), Is.False, $"Spieler {i} steht ausserhalb des Strafraums.");
                    Assert.That(setup.Gap(i), Is.GreaterThanOrEqualTo(Pitch.CircleRadius - Half), $"Spieler {i} hält 9,15 m Abstand.");
                    Assert.That(setup.X[i], Is.LessThan(spot), $"Spieler {i} steht hinter dem Ball.");
                }
                Assert.That(First(engine, setup, MatchEventType.Penalty).Side, Is.EqualTo(0));
                Assert.That(Origin(First(engine, setup, MatchEventType.Shot)), Is.EqualTo(RestartKind.Penalty));
            }
        }

        private static (int Scored, int Saved, int Missed, int Live) Penalties(int count, Func<int, PlayerProfile, PlayerProfile>? taker,
            Func<int, PlayerProfile, PlayerProfile>? keeper)
        {
            int scored = 0, saved = 0, missed = 0, live = 0;
            for (ulong seed = 1; seed <= (ulong)count; seed++)
            {
                var engine = MatchKit.Full(seed, MatchKit.Reference(1, change: taker), MatchKit.Reference(2, change: keeper));
                engine.SceneRestart(RestartKind.Penalty, 0, (Pitch.HalfLength - Pitch.SpotDistance) / (M / 10), 0, 14);
                var setup = Wait(engine);
                int shot = engine.Events.Count - 1;
                while (engine.Events[shot].Type != MatchEventType.Shot) shot--;
                engine.SceneRun(3);
                var outcome = engine.Events[shot].Outcome;
                if (outcome == EventOutcome.Scored)
                {
                    scored++;
                    Assert.That(engine.Teams[0].PenaltiesScored, Is.EqualTo(1));
                }
                else if (outcome == EventOutcome.Held || outcome == EventOutcome.Parried)
                {
                    saved++;
                    if (outcome == EventOutcome.Parried && engine.RestartNow == RestartKind.None) live++;
                }
                else missed++;
            }
            return (scored, saved, missed, live);
        }

        [Test]
        public void PenaltiesAreDecidedByTheTakerAndTheKeeper()
        {
            const int Count = 300;
            var reference = Penalties(Count, null, null);
            var weak = Penalties(Count, MatchKit.All(PlayerAttribute.Penalties, 5), null);
            var strong = Penalties(Count, MatchKit.All(PlayerAttribute.Penalties, 19), null);
            var poorKeeper = Penalties(Count, null, MatchKit.All(PlayerAttribute.SavingPenalties, 4));
            var goodKeeper = Penalties(Count, null, MatchKit.All(PlayerAttribute.SavingPenalties, 20));
            string Text((int Scored, int Saved, int Missed, int Live) r) => $"{r.Scored} Tore ({r.Scored * 100.0 / Count:F0} %), {r.Saved} gehalten, {r.Missed} verschossen";
            TestContext.Progress.WriteLine($"{Count} Strafstösse. Referenz: {Text(reference)}, nach Abwehr im Spiel {reference.Live}. Elfmeter 5: {Text(weak)}. Elfmeter 19: {Text(strong)}. "
                + $"Elfmeter halten 4: {Text(poorKeeper)}. Elfmeter halten 20: {Text(goodKeeper)}");
            Assert.That(reference.Scored * 100 / Count, Is.InRange(70, 84), "Etwa drei von vier Strafstössen führen zum Tor (Kapitel 11.9: 74 bis 80 %).");
            Assert.That(reference.Missed * 100 / Count, Is.LessThan(10), "Nur wenige Strafstösse gehen am Tor vorbei.");
            Assert.That(strong.Scored, Is.GreaterThan(weak.Scored + Count / 20), "Der bessere Schütze trifft häufiger.");
            Assert.That(weak.Missed, Is.GreaterThan(strong.Missed), "Der schwächere Schütze verschiesst häufiger.");
            Assert.That(goodKeeper.Saved, Is.GreaterThan(poorKeeper.Saved + Count / 30), "Der bessere Torhüter hält mehr Strafstösse.");
            Assert.That(reference.Saved, Is.GreaterThan(0));
            Assert.That(reference.Missed, Is.GreaterThan(0));
        }

        [Test]
        public void ABallNobodyPlaysIsRestartedWithADropBall()
        {
            var engine = MatchKit.Scene(7);
            MatchKit.Statue(engine, 0, 6, -100, 0);
            MatchKit.Statue(engine, 1, 6, 100, 0);
            engine.SceneBall(0, 0, 0, 0, 0, 0);
            int limit = MatchKit.Rules.V[(int)P.WatchdogTicks] + 5, waited = 0;
            while (waited < limit && engine.RestartNow == RestartKind.None) { engine.Step(); waited++; }
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.DropBall), "Der Schiedsrichter unterbricht, wenn niemand den Ball spielt.");
            Assert.That(waited, Is.GreaterThan(limit - 10));
            var setup = Wait(engine);
            Assert.That(First(engine, setup, MatchEventType.DropBall).Side, Is.EqualTo(setup.Side));
            Assert.That(setup.Gap(setup.Side == 0 ? Slots + 6 : 6), Is.GreaterThanOrEqualTo(4 * M - Half), "Der Gegner hält 4 m Abstand.");
            Assert.That(engine.Phase, Is.EqualTo(MatchPhase.Play));
        }

        [Test]
        public void EveryKindOfRestartOccursInFullMatches()
        {
            var counts = new int[9];
            foreach (var game in MatchKit.Sample)
                foreach (var e in game.Events)
                {
                    if (e.Type == MatchEventType.KickOff) counts[(int)RestartKind.KickOff]++;
                    else if (e.Type == MatchEventType.GoalKick) counts[(int)RestartKind.GoalKick]++;
                    else if (e.Type == MatchEventType.ThrowIn) counts[(int)RestartKind.ThrowIn]++;
                    else if (e.Type == MatchEventType.Corner) counts[(int)RestartKind.Corner]++;
                    else if (e.Type == MatchEventType.FreeKick) counts[e.Detail == 1 ? (int)RestartKind.IndirectFreeKick : (int)RestartKind.DirectFreeKick]++;
                    else if (e.Type == MatchEventType.Penalty) counts[(int)RestartKind.Penalty]++;
                    else if (e.Type == MatchEventType.DropBall) counts[(int)RestartKind.DropBall]++;
                }
            TestContext.Progress.WriteLine($"Acht Partien: Anstösse {counts[1]}, Abstösse {counts[2]}, Einwürfe {counts[3]}, Ecken {counts[4]}, "
                + $"direkte Freistösse {counts[5]}, indirekte Freistösse {counts[6]}, Strafstösse {counts[7]}, Schiedsrichterbälle {counts[8]}");
            foreach (var kind in new[] { RestartKind.KickOff, RestartKind.GoalKick, RestartKind.ThrowIn, RestartKind.Corner, RestartKind.DirectFreeKick, RestartKind.IndirectFreeKick })
                Assert.That(counts[(int)kind], Is.GreaterThan(8), kind.ToString());
        }
    }
}
