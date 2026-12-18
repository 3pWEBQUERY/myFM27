using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Torhüter (ME-40 bis ME-42): Stellungsspiel, Paraden, Fangen, Fausten, Herauslaufen und Eins-gegen-eins.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchKeeperTests
    {
        private const int M = Pitch.Metre;

        // Hohe Flanke von rechts vor das Tor der Heimelf. Ein Stürmer der Gäste geht mit in den Ball.
        private static MatchEngine Cross(ulong seed, MatchSide? home = null)
        {
            var engine = MatchKit.Scene(seed, home, minute: 30);
            engine.ScenePlayer(0, 0, -515, 0);
            engine.ScenePlayer(1, 9, -500, 20);
            engine.SceneBall(-470, 250, 0, -3000, -17500, 9500, 1);
            return engine;
        }

        [Test]
        public void AShotOnTargetThatTheKeeperDropsIntoTheGoalBelongsToTheShooter()
        {
            int dropped = 0, droppedIn = 0;
            for (ulong seed = 1; seed <= 60; seed++)
            {
                var engine = Cross(seed);
                int from = engine.Events.Count;
                engine.SceneRun(4);
                var events = engine.Events.Skip(from).ToArray();
                for (int i = 0; i < events.Length; i++)
                {
                    if (events[i].Type != MatchEventType.KeeperClaim || events[i].Outcome != EventOutcome.Failed) continue;
                    // Der letzte Schuss vor dem Fangfehler, höchstens eine Sekunde davor.
                    int shot = Array.FindLastIndex(events, i, e => e.Type == MatchEventType.Shot);
                    if (shot < 0 || events[i].Tick - events[shot].Tick > Pitch.TicksPerSecond) continue;
                    Assert.That(events[shot].Outcome, Is.Not.EqualTo(EventOutcome.Held), "Ein fallen gelassener Ball ist nicht gehalten");
                    bool onTarget = events[shot].Outcome == EventOutcome.Parried || events[shot].Outcome == EventOutcome.Scored;
                    if (!onTarget) continue;
                    dropped++;
                    var next = events.Skip(i + 1).FirstOrDefault(e => e.Type != MatchEventType.Touch && e.Type != MatchEventType.Run);
                    if (next.Type != MatchEventType.Goal || next.Tick - events[i].Tick > 2 * Pitch.TicksPerSecond) continue;
                    droppedIn++;
                    Assert.That(next.Detail & 8, Is.EqualTo(0), "Kein Eigentor des Torhüters");
                    Assert.That(next.Side, Is.EqualTo(1));
                    Assert.That(next.Player, Is.EqualTo(events[shot].Player), "Torschütze ist der Schütze");
                    Assert.That(events[shot].Outcome, Is.EqualTo(EventOutcome.Scored));
                }
            }
            Assert.That(dropped, Is.GreaterThan(3), "Die Szene liefert Fangfehler nach Schüssen aufs Tor");
            Assert.That(droppedIn, Is.GreaterThan(0), "Mindestens ein fallen gelassener Ball landet im Tor");
        }

        private const int Away = FormationShape.Slots;

        private static Actor Player(MatchEngine engine, int side, int slot) => engine.Actors[side * FormationShape.Slots + slot];

        private static MatchSide Keeper(PlayerAttribute attribute, int value) => MatchKit.Reference(1, change: MatchKit.One(0, attribute, value));

        // Ein Spieler, der nur dasteht.
        private static Actor Statue(MatchEngine engine, int side, int slot, int x, int y)
        {
            engine.ScenePlayer(side, slot, x, y);
            var actor = Player(engine, side, slot);
            (actor.NextDecision, actor.NextTackle) = (engine.Tick + 400, engine.Tick + 400);
            return actor;
        }

        // Ein Gast steht mit dem Ball an einem Ort, zwei Verteidiger der Heimelf stehen seitlich vor dem Tor.
        // Liefert den Torhüter nach drei Sekunden.
        private static (Actor Keeper, MatchEngine Engine) Facing(ulong seed, int ballX, int ballY, MatchSide? home = null)
        {
            var engine = MatchKit.Scene(seed, home);
            engine.ScenePlayer(0, 0, -515, 0);
            Statue(engine, 0, 2, -470, -110);
            Statue(engine, 0, 3, -470, 110);
            var carrier = Statue(engine, 1, 9, ballX, ballY);
            engine.SceneOwner(1, 9);
            for (int t = 0; t < 3 * Pitch.TicksPerSecond; t++) engine.Step();
            Assert.That(engine.Owner, Is.EqualTo(carrier.Index), "Der Angreifer hält den Ball");
            return (Player(engine, 0, 0), engine);
        }

        [Test]
        public void TheKeeperStandsBetweenBallAndGoalAndFurtherOutWhenTheBallIsFarAway()
        {
            static (double Lane, double Depth) Stand(int x, int y)
            {
                var (keeper, engine) = Facing(1, x, y, Keeper(PlayerAttribute.GoalPositioning, 20));
                int lane = MatchEngine.LaneDistance(engine.Ball.X, engine.Ball.Y, -Pitch.HalfLength, 0, keeper.X, keeper.Y);
                return (lane / (double)M, FixedMath.Length(keeper.X + Pitch.HalfLength, keeper.Y) / (double)M);
            }
            var central = Stand(-300, 0);
            var right = Stand(-330, 200);
            var left = Stand(-330, -200);
            var far = Stand(100, 150);
            TestContext.Progress.WriteLine($"Torhüter, Abstand zur Linie Ball–Tormitte und zur Tormitte: Ball zentral 22 m {central.Lane:0.00} / {central.Depth:0.0} m, "
                + $"halbrechts {right.Lane:0.00} / {right.Depth:0.0} m, halblinks {left.Lane:0.00} / {left.Depth:0.0} m, Ball in der gegnerischen Hälfte {far.Lane:0.00} / {far.Depth:0.0} m");
            foreach (var stand in new[] { central, right, left, far }) Assert.That(stand.Lane, Is.LessThan(0.5));
            Assert.That(far.Depth, Is.GreaterThan(central.Depth + 4), "Bei fernem Ball steht der Torhüter weiter vor dem Tor");
            Assert.That(left.Depth, Is.EqualTo(right.Depth).Within(0.3));
        }

        [Test]
        public void GoalPositioningDecidesHowFarTheKeeperStandsOffTheIdealLine()
        {
            static double Error(int value)
            {
                double sum = 0;
                for (ulong seed = 1; seed <= 40; seed++)
                {
                    var (keeper, engine) = Facing(seed, -330, 120, Keeper(PlayerAttribute.GoalPositioning, value));
                    sum += MatchEngine.LaneDistance(engine.Ball.X, engine.Ball.Y, -Pitch.HalfLength, 0, keeper.X, keeper.Y) / (double)M;
                }
                return sum / 40;
            }
            double poor = Error(4), fine = Error(20);
            TestContext.Progress.WriteLine($"Seitliche Fehlstellung des Torhüters: Stellungsspiel 4 {poor:0.00} m, 20 {fine:0.00} m");
            Assert.That(fine, Is.LessThan(0.15));
            Assert.That(poor, Is.GreaterThan(fine + 0.2));
        }

        // Schüsse eines Gasts aus 16 Metern auf das Tor der Heimelf: Tore, gefangen, abgewehrt, Schüsse aufs Tor.
        private static (int Goals, int Held, int Parried, int OnTarget, int InPlay) Shots(MatchSide home, int seeds = 300)
        {
            int goals = 0, held = 0, parried = 0, onTarget = 0, inPlay = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var (_, engine) = Facing(seed, -365, 40, home);
                var shooter = Player(engine, 1, 9);
                (shooter.Plan, shooter.PlanX, shooter.PlanY, shooter.PlanReceiver, shooter.PlanTick) = (PlanKind.Shot, -Pitch.HalfLength, 0, -1, engine.Tick);
                int from = engine.Events.Count, shot = -1;
                for (int t = 0; t < 10 && shot < 0; t++)
                {
                    engine.Step();
                    for (int i = from; i < engine.Events.Count; i++) if (engine.Events[i].Type == MatchEventType.Shot) shot = i;
                }
                Assert.That(shot, Is.GreaterThanOrEqualTo(0));
                int goalsBefore = engine.AwayGoals;
                bool live = true;
                for (int t = 0; t < 3 * Pitch.TicksPerSecond && engine.Phase == MatchPhase.Play; t++)
                {
                    engine.Step();
                    if (live && engine.Events[shot].Outcome == EventOutcome.Parried)
                    {
                        live = false;
                        // Ein abgewehrter Ball bleibt zunächst im Spiel.
                        if (engine.Phase == MatchPhase.Play) inPlay++;
                    }
                }
                var outcome = engine.Events[shot].Outcome;
                if (outcome == EventOutcome.OffTarget || outcome == EventOutcome.Blocked || outcome == EventOutcome.None) continue;
                if (outcome == EventOutcome.Woodwork && engine.AwayGoals == goalsBefore) continue;
                onTarget++;
                if (outcome == EventOutcome.Scored || engine.AwayGoals > goalsBefore) goals++;
                else if (outcome == EventOutcome.Held) held++;
                else if (outcome == EventOutcome.Parried) parried++;
            }
            return (goals, held, parried, onTarget, inPlay);
        }

        private static string Show((int Goals, int Held, int Parried, int OnTarget, int InPlay) s) =>
            $"{s.OnTarget} aufs Tor, {s.Goals} Tore, {s.Held} gefangen, {s.Parried} abgewehrt";

        [Test]
        public void ReflexesAgilityAndHandlingDecideTheSave()
        {
            var reference = Shots(MatchKit.Reference(1));
            var slow = Shots(Keeper(PlayerAttribute.Reflexes, 4));
            var quick = Shots(Keeper(PlayerAttribute.Reflexes, 20));
            var stiff = Shots(Keeper(PlayerAttribute.Agility, 4));
            var nimble = Shots(Keeper(PlayerAttribute.Agility, 20));
            var butter = Shots(Keeper(PlayerAttribute.Handling, 4));
            var glue = Shots(Keeper(PlayerAttribute.Handling, 20));
            TestContext.Progress.WriteLine($"300 Schüsse aus 16 m. Referenz: {Show(reference)}. Reflexe 4: {Show(slow)}. Reflexe 20: {Show(quick)}. "
                + $"Beweglichkeit 4: {Show(stiff)}. Beweglichkeit 20: {Show(nimble)}. Fangsicherheit 4: {Show(butter)}. Fangsicherheit 20: {Show(glue)}. "
                + $"Abgewehrte Bälle zunächst im Spiel: {reference.InPlay} von {reference.Parried}");
            Assert.That(reference.OnTarget, Is.GreaterThan(100));
            Assert.That(reference.Goals, Is.InRange(reference.OnTarget / 10, reference.OnTarget * 9 / 10), "Der Torhüter hält einen Teil der Schüsse");
            Assert.That(quick.Goals, Is.LessThan(slow.Goals - 5), "Reflexe");
            Assert.That(nimble.Goals, Is.LessThan(stiff.Goals - 5), "Beweglichkeit");
            Assert.That(glue.Held, Is.GreaterThan(butter.Held + 10), "Fangsicherheit: mehr gefangene Bälle");
            Assert.That(glue.Parried, Is.LessThan(butter.Parried), "Fangsicherheit: weniger Abpraller");
            Assert.That(reference.Parried, Is.GreaterThan(0));
            Assert.That(reference.InPlay, Is.GreaterThanOrEqualTo(reference.Parried * 9 / 10));
        }

        [Test]
        public void CommandOfAreaDecidesWhetherTheKeeperComesForTheHighBall()
        {
            // Hoher Ball an den Elfmeterpunkt. Der Stürmer startet aus dieser Entfernung zur Grundlinie.
            // Liefert, wie oft der Torhüter sein Tor verlässt und wie oft er zuerst am Ball ist.
            static (int Came, int First) HighBall(int command, int strikerX)
            {
                int came = 0, first = 0;
                for (ulong seed = 1; seed <= 100; seed++)
                {
                    var engine = MatchKit.Scene(seed, Keeper(PlayerAttribute.CommandOfArea, command), minute: 30);
                    engine.ScenePlayer(0, 0, -515, 0);
                    engine.ScenePlayer(1, 9, strikerX, 30);
                    engine.SceneBall(-300, 250, 0, -7500, -13300, 11000, 1);
                    var keeper = Player(engine, 0, 0);
                    int far = 0;
                    for (int t = 0; t < 80 && engine.Phase == MatchPhase.Play && engine.LastTouch < 0 && engine.Holder < 0; t++)
                    {
                        engine.Step();
                        far = Math.Max(far, FixedMath.Length(keeper.X + Pitch.HalfLength, keeper.Y));
                    }
                    if (far > 5 * M) came++;
                    if (engine.Holder == 0 || engine.LastTouch == 0) first++;
                }
                return (came, first);
            }
            var timid = HighBall(4, -305);
            var normal = HighBall(12, -305);
            var boss = HighBall(20, -305);
            var hopeless = HighBall(4, -340);
            var wise = HighBall(20, -340);
            TestContext.Progress.WriteLine($"Hoher Ball an den Elfmeterpunkt, 100 Szenen. Erreichbar: Strafraumbeherrschung 4 kommt {timid.Came}, 12 {normal.Came}, 20 {boss.Came}; "
                + $"zuerst am Ball {timid.First}, {normal.First}, {boss.First}. Nicht erreichbar: Strafraumbeherrschung 4 kommt {hopeless.Came}, 20 {wise.Came}");
            Assert.That(boss.Came, Is.GreaterThan(normal.Came));
            Assert.That(normal.Came, Is.GreaterThan(timid.Came + 10));
            Assert.That(boss.First, Is.GreaterThan(timid.First + 20), "Der starke Torhüter holt den erreichbaren Ball");
            Assert.That(wise.Came, Is.EqualTo(0), "Der starke Torhüter bleibt, wenn der Stürmer früher am Ball ist");
            Assert.That(hopeless.Came, Is.GreaterThan(0), "Der schwache verschätzt sich gelegentlich");
        }

        [Test]
        public void ClaimingAndPunchingDecideWhatTheKeeperDoesWithTheCross()
        {
            // Herauskommen, gefangen, gefaustet, fallen gelassen und mittleres Tempo der Faustabwehr.
            static (int Out, int Held, int Punched, int Dropped, double Pace) Crosses(MatchSide? home)
            {
                int came = 0, held = 0, punched = 0, dropped = 0;
                long pace = 0;
                for (ulong seed = 1; seed <= 200; seed++)
                {
                    var engine = Cross(seed, home);
                    int from = engine.Events.Count;
                    engine.SceneRun(4);
                    for (int i = from; i < engine.Events.Count; i++)
                    {
                        var e = engine.Events[i];
                        if (e.Side != 0 || e.Type != MatchEventType.KeeperClaim && e.Type != MatchEventType.KeeperPunch) continue;
                        came++;
                        if (e.Type == MatchEventType.KeeperPunch) { punched++; pace += e.Value; }
                        else if (e.Outcome == EventOutcome.Held) held++;
                        else dropped++;
                        break;
                    }
                }
                return (came, held, punched, dropped, pace / (double)Math.Max(1, punched) / 1000);
            }
            var reference = Crosses(null);
            var unsure = Crosses(Keeper(PlayerAttribute.ClaimingCrosses, 4));
            var safe = Crosses(Keeper(PlayerAttribute.ClaimingCrosses, 20));
            var weakFist = Crosses(Keeper(PlayerAttribute.Punching, 4));
            var strongFist = Crosses(Keeper(PlayerAttribute.Punching, 20));
            static string Text((int Out, int Held, int Punched, int Dropped, double Pace) c) => $"am Ball {c.Out}, gefangen {c.Held}, gefaustet {c.Punched}, fallen gelassen {c.Dropped}";
            TestContext.Progress.WriteLine($"200 Flanken vor das Tor. Referenz: {Text(reference)}. "
                + $"Flanken abfangen 4: {Text(unsure)}. 20: {Text(safe)}. Faustabwehr 4: {weakFist.Pace:0.0} m/s, 20: {strongFist.Pace:0.0} m/s");
            Assert.That(safe.Held * 100 / Math.Max(1, safe.Out), Is.GreaterThan(unsure.Held * 100 / Math.Max(1, unsure.Out) + 10), "Flanken abfangen: mehr gefangene Bälle");
            Assert.That(reference.Punched, Is.GreaterThan(0), "Im Gedränge wird gefaustet");
            Assert.That(reference.Held, Is.GreaterThan(reference.Dropped * 2), "Ein durchschnittlicher Torhüter fängt die meisten Flanken, die er erreicht");
            Assert.That(unsure.Dropped, Is.GreaterThan(safe.Dropped), "Flanken abfangen: weniger Fangfehler");
            Assert.That(strongFist.Pace, Is.GreaterThan(weakFist.Pace + 3), "Faustabwehr: Der Ball fliegt weiter");
        }

        [Test]
        public void RushingOutDecidesWhetherTheKeeperSweepsUpTheThroughBall()
        {
            // Steilpass in den Strafraum, ein Stürmer läuft hinterher. Wer ist zuerst am Ball?
            static (int Keeper, int Striker) Race(int rushingOut)
            {
                int keeper = 0, striker = 0;
                for (ulong seed = 1; seed <= 150; seed++)
                {
                    var engine = MatchKit.Scene(seed, Keeper(PlayerAttribute.RushingOut, rushingOut));
                    engine.ScenePlayer(0, 0, -505, 0);
                    engine.ScenePlayer(1, 9, -255, 30);
                    engine.SceneBall(-270, 0, 0, -8200, 0, 0, 1);
                    for (int t = 0; t < 6 * Pitch.TicksPerSecond && engine.Phase == MatchPhase.Play && engine.LastTouch < 0 && engine.Holder < 0; t++) engine.Step();
                    if (engine.Holder == 0 || engine.LastTouch == 0) keeper++;
                    else if (engine.LastTouch >= Away) striker++;
                }
                return (keeper, striker);
            }
            var hesitant = Race(4);
            var sweeper = Race(20);
            TestContext.Progress.WriteLine($"Steilpass in den Strafraum, 150 Szenen: Herauslaufen 4 Torhüter zuerst {hesitant.Keeper}, Stürmer zuerst {hesitant.Striker}; Herauslaufen 20 Torhüter {sweeper.Keeper}, Stürmer {sweeper.Striker}");
            Assert.That(sweeper.Keeper, Is.GreaterThan(hesitant.Keeper + 15));
        }

        [Test]
        public void OneOnOnesDecideTheDuelWithTheStrikerRunningThrough()
        {
            // Ein Stürmer läuft allein auf das Tor zu. Tore und Abstand des Torhüters vom Tor beim Abschluss.
            static (int Goals, int Claims, double Depth) Duel(int oneOnOnes)
            {
                int goals = 0, claims = 0, shots = 0;
                long depth = 0;
                for (ulong seed = 1; seed <= 200; seed++)
                {
                    var engine = MatchKit.Scene(seed, Keeper(PlayerAttribute.OneOnOnes, oneOnOnes));
                    engine.ScenePlayer(0, 0, -515, 0);
                    engine.ScenePlayer(1, 9, -280, 20);
                    engine.SceneOwner(1, 9);
                    var keeper = Player(engine, 0, 0);
                    int from = engine.Events.Count;
                    bool shot = false;
                    for (int t = 0; t < 8 * Pitch.TicksPerSecond && engine.Phase == MatchPhase.Play; t++)
                    {
                        engine.Step();
                        if (shot) continue;
                        for (int i = from; i < engine.Events.Count && !shot; i++)
                            if (engine.Events[i].Type == MatchEventType.Shot && engine.Events[i].Side == 1) shot = true;
                        if (shot) { depth += FixedMath.Length(keeper.X + Pitch.HalfLength, keeper.Y); shots++; }
                    }
                    goals += engine.AwayGoals;
                    for (int i = from; i < engine.Events.Count; i++)
                        if (engine.Events[i].Type == MatchEventType.KeeperClaim && engine.Events[i].Detail == 2) { claims++; break; }
                }
                return (goals, claims, depth / (double)Math.Max(1, shots) / M);
            }
            var poor = Duel(4);
            var fine = Duel(20);
            TestContext.Progress.WriteLine($"Eins-gegen-eins in 200 Szenen: Eins-gegen-eins 4 {poor.Goals} Tore, {poor.Claims} Bälle vom Fuss genommen, beim Schuss {poor.Depth:0.0} m vor dem Tor; "
                + $"20 {fine.Goals} Tore, {fine.Claims} vom Fuss genommen, {fine.Depth:0.0} m vor dem Tor");
            Assert.That(fine.Goals, Is.LessThan(poor.Goals - 5));
            Assert.That(fine.Depth, Is.GreaterThan(3), "Der Torhüter verkürzt den Winkel");
        }
    }
}
