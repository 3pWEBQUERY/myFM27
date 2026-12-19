using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerTakerDropsDownHisWingWhileHisOwnCrossIsInFlight(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            int inside = edge == 0 ? 1 : -1;
            int x = p.X, y = p.Y;
            for (int step = 1; step <= 20; step++)
            {
                int vx = p.VX, vy = p.VY;
                game.Step();
                Assert.That(game.Ball.LastTouch, Is.EqualTo(p.Index));
                Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Cross));
                Assert.That((kick.X - p.TargetX) * p.Direction, Is.EqualTo(11000));
                Assert.That((p.TargetY - edge) * inside, Is.EqualTo(5500));
                Assert.That(MatchMath.Length(p.VX - vx, p.VY - vy),
                    Is.LessThanOrEqualTo(Motion.AccelerationLimit(p)));
                Assert.That(MatchMath.Length(p.VX, p.VY), Is.LessThanOrEqualTo(Motion.SpeedLimit(p)));
            }
            Assert.That((x - p.X) * p.Direction, Is.GreaterThan((p.Y - y) * inside));
            Assert.That((p.Y - y) * inside, Is.Positive);
        }

        [TestCase(59, 8, 9)]
        [TestCase(85, 7, 9)]
        [TestCase(1105, 3, 8)]
        public void CornerTakerGetsBackOnsideBeforeTheRecordedHeadedReturn(int seed, int home, int away)
        {
            // Erste Ecken aus 4AO. Unabhängig von den Pässen vor dem Aus
            // starten wir mit Uhr und Zufallszustand bei der Unterbrechung.
            // Die Ermüdung aller 22 Spieler gilt unmittelbar vor dem Eckstoss.
            var (start, state, taker, edge, fatigue, impulse, header) = seed switch
            {
                59 => (19465, 3838156783283995755UL, 9, 0,
                    new[] { 13, 29, 14, 31, 15, 17, 24, 27, 27, 17, 14, 24, 12, 35, 19, 33, 36, 20, 24, 26, 29, 20 },
                    (-211, 1011, 625), (19996, 98636, 31907, 2588, 98373)),
                85 => (4838, 16888401604414101556UL, 21, 0,
                    new[] { 18, 13, 11, 17, 17, 7, 23, 24, 9, 23, 3, 20, 6, 28, 12, 27, 29, 14, 18, 18, 19, 11 },
                    (209, 1039, 633), (5370, 6333, 33221, 2353, 4064)),
                1105 => (7571, 5729145635981513174UL, 20, 68000,
                    new[] { 17, 22, 23, 23, 19, 20, 24, 25, 22, 26, 27, 12, 27, 11, 27, 12, 14, 21, 23, 24, 12, 10 },
                    (188, -1026, 632), (8103, 5722, 35008, 2380, 5556)),
                _ => throw new ArgumentOutOfRangeException(nameof(seed))
            };
            var game = Data.Value.Create(state, home, away);
            // Beide Uhren in der ersten Halbzeit synchron setzen. Die Engine
            // führt Aufstellung und Anlauf bis zur Ausführung selbst aus.
            typeof(MatchEngine).GetProperty(nameof(MatchEngine.Tick))!.SetValue(game, start);
            typeof(MatchEngine).GetField("periodTicks", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)!.SetValue(game, start);
            var kicker = game.Players[taker];
            game.Stop(kicker.Side, Restart.Corner, kicker.Side == 0 ? 105000 : 0, edge, taker);
            for (int i = 0; i < 490; i++) game.Step();
            foreach (var player in game.Players) player.Fatigue = fatigue[player.Index];
            game.Step();
            var kick = game.Events.Single(e => e.Kind == EventKind.Pass && e.Restart == Restart.Corner);
            Assert.That((kick.Tick, kick.PlayerId), Is.EqualTo((start + 491, kicker.PersonId)));
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            // Ursprünglicher Abflug aus 4AU. Der Test isoliert den Rücklauf
            // des Schützen von Änderungen an der Ausführung der Ecke.
            (game.Ball.VX, game.Ball.VY, game.Ball.VZ) = impulse;
            // Die übrigen Spieler dürfen die Flanke vor dem aufgezeichneten
            // Kontakt nicht abfangen. Der Schütze läuft mit eigener Sicht und
            // seinen tatsächlichen Bewegungsgrenzen. Zeitpunkt, Ballposition
            // und Position des zweitletzten Gegners stammen aus derselben Szene.
            foreach (var other in game.Players)
                if (other != p) other.Active = false;
            var (tick, x, y, height, second) = header;
            while (game.Tick < tick) game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(p.Index));
            Assert.That((game.Tick, game.Ball.X, game.Ball.Y, game.Ball.Z), Is.EqualTo((tick, x, y, height)));
            int line = Math.Max(second * p.Direction, x * p.Direction);
            Assert.That(p.X * p.Direction - line, Is.LessThanOrEqualTo(0),
                $"Startwert {seed}, Schritt {game.Tick}, Vorsprung in mm");
        }

        // Erste Kopfballrückgabe je Seite und Mannschaft in der Eckenreihe.
        // Hier bleiben alle 22 Spieler und die gesamte Flugbahn aktiv.
        [TestCase(43, 2, 11, 1, 0, 8, 526, 547, 4098, 27498)]
        [TestCase(48, 2, 12, 1, 68000, 7, 530, 602, 9418, 37258)]
        [TestCase(60, 4, 12, 0, 0, 9, 532, 178, 95506, 33311)]
        [TestCase(61, 3, 5, 0, 68000, 8, 527, 123, 98873, 39390)]
        public void CornerTakerGetsBackOnsideBeforeTheFirstHeadedReturn(int seed, int home, int away,
            int side, int edge, int slot, int tick, int teammate, int x, int y)
        {
            var game = Data.Value.Create((ulong)seed, home, away);
            var kicker = game.Players[side * 11 + slot];
            kicker.X = side == 0 ? 105000 : 0;
            kicker.Y = edge;
            game.Stop(side, Restart.Corner, kicker.X, edge, kicker.Index);
            var kick = DeliverCorner(game);
            Assert.That((kick.PlayerId, kick.Tick), Is.EqualTo((kicker.PersonId, 491)));
            while (game.Tick < kick.Tick + 60 && game.Ball.LastTouch == kicker.Index)
                game.Step();
            var returned = game.Events.Single(e => e.Tick == game.Tick && e.Kind == EventKind.Pass);
            Assert.That((returned.Tick, returned.PlayerId, returned.X, returned.Y), Is.EqualTo((tick, teammate, x, y)));
            Assert.That(returned.Side, Is.EqualTo(side));
            Assert.That(returned.PlayerId, Is.Not.EqualTo(kicker.PersonId));
            Assert.That(returned.Action, Is.EqualTo(MatchAction.Clear));
            int second = game.Players.Where(q => q.Side != side && q.Active)
                .Select(q => q.X * kicker.Direction).OrderByDescending(px => px).Skip(1).First();
            int line = Math.Max(second, returned.X * kicker.Direction);
            Assert.That(kicker.X * kicker.Direction, Is.LessThanOrEqualTo(line));
        }

        [TestCase(60, true)]
        [TestCase(61, false)]
        public void CornerRunExpiresEvenWhenTheLastCrossIsStillVisible(int elapsed, bool supporting)
        {
            var game = PrepareCorner(1, 68000);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            game.Step();
            int now = kick.Tick + elapsed;
            p.FacingX = 0; p.FacingY = -1000;
            p.Vision.NextScan = now + 1;
            var ball = game.Ball;
            ball.X = 8900; ball.Y = 27000; ball.Age = elapsed - 1;
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, ball, -1, 1,
                new TeamPlan(), now, 0, new SimulationRandom(33));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(now));
            Assert.That((p.TargetX, p.TargetY) == (11000, 62500), Is.EqualTo(supporting));
        }

        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        public void CornerTakerCannotCollectHisOwnDelivery(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var kick = DeliverCorner(game);
            game.Step();
            game.Take(game.Players.Single(q => q.PersonId == kick.PlayerId));
            var restart = game.Events.Last();
            Assert.That(restart.Restart, Is.EqualTo(Restart.IndirectFreeKick));
            Assert.That(restart.Side, Is.EqualTo(1 - side));
        }

        [TestCase("neue Flanke", false)]
        [TestCase("neue Flanke", true)]
        [TestCase("Klärung", false)]
        [TestCase("Klärung", true)]
        [TestCase("Kontrolle", false)]
        [TestCase("Kontrolle", true)]
        [TestCase("Ballverlust", false)]
        [TestCase("Ballverlust", true)]
        public void CornerSupportReactsOnlyToAnObservedChange(string change, bool visible)
        {
            var game = PrepareCorner(0, 0);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            game.Step();
            int now = p.NextThink;
            p.FacingX = 0; p.FacingY = visible ? 1000 : -1000;
            p.Vision.NextScan = now + 20;
            var ball = game.Ball;
            ball.X = p.X; ball.Y = 8000; ball.Age = now - kick.Tick - 1;
            int owner = -1, team = 0;
            switch (change)
            {
                case "neue Flanke": ball.Age = 0; break;
                case "Klärung": ball.Action = MatchAction.Clear; break;
                case "Kontrolle":
                    owner = 8;
                    game.Players[owner].X = ball.X; game.Players[owner].Y = ball.Y;
                    break;
                case "Ballverlust": team = 1; break;
            }
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, ball, owner, team,
                new TeamPlan(), now, 0, new SimulationRandom(66));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(visible ? now : kick.Tick + 1));
            Assert.That((p.TargetX, p.TargetY) == (94000, 5500), Is.EqualTo(!visible));
        }
    }
}
