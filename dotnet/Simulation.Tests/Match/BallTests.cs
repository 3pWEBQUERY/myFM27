using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Ballphysik und Tor: ME-01, ME-30 (ohne Wind) und ME-31 für das Torgestänge.
    public sealed class BallTests
    {
        private const int M = Pitch.Metre;
        private static string DirectoryPath => Path.Combine(AppContext.BaseDirectory, "Data");
        private static string Read(string file) => File.ReadAllText(Path.Combine(DirectoryPath, file));
        private static readonly MatchRules Rules = MatchRules.LoadDirectory(DirectoryPath);
        private static string F(double value) => value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        private static Ball Kicked(int x, int y, int z, int vx, int vy, int vz, int spinSide = 0, int spinTop = 0)
        {
            var ball = new Ball { X = x, Y = y, Z = z };
            ball.Kick(vx, vy, vz, spinSide, spinTop);
            return ball;
        }

        // Fliegt bis zum ersten Aufsprung und gibt die Weite in Metern zurück.
        private static double Carry(Ball ball, PitchState pitch = PitchState.Dry)
        {
            for (int tick = 0; tick < 400; tick++)
                if ((ball.Step(Rules, pitch, null) & BallContact.Bounce) != 0 || ball.OnGround)
                    return FixedMath.Length(ball.X, ball.Y) / (double)M;
            throw new InvalidOperationException("Der Ball ist nicht gelandet.");
        }

        [Test]
        public void DragShortensTheFlightComparedWithAVacuum()
        {
            // 25 m/s bei 30 Grad. Ohne Luft wären es v² · sin(60°) / g = 55.2 m.
            double carry = Carry(Kicked(0, 0, 0, 21_651, 0, 12_500));
            double slow = Carry(Kicked(0, 0, 0, 8_660, 0, 5_000));
            TestContext.Progress.WriteLine($"Flugweite: {F(carry)} m bei 25 m/s und 30 Grad (ohne Luft 55.22 m), {F(slow)} m bei 10 m/s (ohne Luft 8.84 m).");
            // Der Widerstandsbeiwert 0.25 eines Fussballs ergibt rund zwei Drittel der Weite ohne Luft.
            Assert.That(carry, Is.InRange(33.0, 44.0));
            Assert.That(slow, Is.InRange(7.4, 8.84));
            Assert.That(carry / 55.22, Is.LessThan(slow / 8.84));
        }

        [TestCase(PitchState.Dry)]
        [TestCase(PitchState.Wet)]
        [TestCase(PitchState.Poor)]
        public void BallLosesEnergyUntilItRests(PitchState pitch)
        {
            var ball = Kicked(-40 * M, 0, 0, 18_794, 3_000, 6_840);
            long Energy() => (long)ball.VX * ball.VX + (long)ball.VY * ball.VY + (long)ball.VZ * ball.VZ +
                             2L * Rules.Gravity * Pitch.TicksPerSecond * (ball.Z / 20);
            long before = Energy();
            int ticks = 0;
            while (ball.Speed > 0 || ball.Z > 0)
            {
                ball.Step(Rules, pitch, null);
                long now = Energy();
                // Ein Schritt mit fester Länge darf höchstens den Fehler eines halben Schritts Schwerkraft hinzufügen.
                Assert.That(now, Is.LessThanOrEqualTo(before + (long)Rules.Gravity * Rules.Gravity), $"Schritt {ticks}");
                before = now;
                Assert.That(++ticks, Is.LessThan(1200));
                Assert.That(ball.Z, Is.GreaterThanOrEqualTo(0));
            }
            var rest = (ball.X, ball.Y);
            for (int i = 0; i < 40; i++) Assert.That(ball.Step(Rules, pitch, null), Is.EqualTo(BallContact.None));
            Assert.That((ball.X, ball.Y, ball.Z), Is.EqualTo((rest.X, rest.Y, 0)));
        }

        [Test]
        public void RollingDistanceDependsOnThePitch()
        {
            // Ball mit 3.74 m/s wie nach der Rampe der Rollprüfung für Rasenplätze.
            double Roll(PitchState pitch)
            {
                var ball = Kicked(0, 0, 0, 3_740, 0, 0);
                while (ball.Speed > 0) ball.Step(Rules, pitch, null);
                return ball.X / (double)M;
            }
            double dry = Roll(PitchState.Dry), wet = Roll(PitchState.Wet), poor = Roll(PitchState.Poor);
            TestContext.Progress.WriteLine($"Rollweite bei 3.74 m/s: trocken {F(dry)} m, nass {F(wet)} m, schlechter Platz {F(poor)} m.");
            Assert.That(dry, Is.InRange(4.5, 6.5));
            Assert.That(wet, Is.InRange(6.0, 9.0));
            Assert.That(poor, Is.InRange(3.0, 4.8));
        }

        [Test]
        public void BounceHeightDependsOnThePitch()
        {
            double Rebound(PitchState pitch)
            {
                var ball = Kicked(0, 0, 2 * M, 0, 0, 0);
                while ((ball.Step(Rules, pitch, null) & BallContact.Bounce) == 0) { }
                int top = 0;
                while (ball.VZ > 0) { ball.Step(Rules, pitch, null); top = Math.Max(top, ball.Z); }
                return top / (double)M;
            }
            double dry = Rebound(PitchState.Dry), wet = Rebound(PitchState.Wet), poor = Rebound(PitchState.Poor);
            TestContext.Progress.WriteLine($"Rücksprung aus 2 m: trocken {F(dry)} m, nass {F(wet)} m, schlechter Platz {F(poor)} m.");
            Assert.That(dry, Is.InRange(0.55, 0.80));
            Assert.That(wet, Is.LessThan(dry));
            Assert.That(poor, Is.LessThan(wet));
            Assert.That(poor, Is.GreaterThan(0.3));

            // Ein flacher Aufsetzer verliert auf nassem Rasen weniger Tempo als auf trockenem.
            int Keep(PitchState pitch)
            {
                var ball = Kicked(0, 0, M / 2, 15_000, 0, -2_000);
                while ((ball.Step(Rules, pitch, null) & BallContact.Bounce) == 0) { }
                return ball.VX;
            }
            Assert.That(Keep(PitchState.Wet), Is.GreaterThan(Keep(PitchState.Dry)));
            Assert.That(Keep(PitchState.Dry), Is.GreaterThan(Keep(PitchState.Poor)));
        }

        [Test]
        public void SpinCurvesTheFlightAndChangesItsLength()
        {
            (double X, double Y) Land(int side, int top)
            {
                var ball = Kicked(0, 0, 0, 24_000, 0, 7_000, side, top);
                Carry(ball);
                return (ball.X / (double)M, ball.Y / (double)M);
            }
            var straight = Land(0, 0);
            var right = Land(1000, 0);
            var left = Land(-1000, 0);
            var half = Land(500, 0);
            var dip = Land(0, -1000);
            var lift = Land(0, 1000);
            TestContext.Progress.WriteLine($"Effet bei 25 m/s: ohne {F(straight.X)} m gerade, voller Seitendrall {F(right.Y)} m Abweichung, halber {F(half.Y)} m, Vorwärtsdrall {F(dip.X)} m, Rückwärtsdrall {F(lift.X)} m.");
            Assert.That(straight.Y, Is.Zero);
            Assert.That(right.Y, Is.InRange(1.0, 8.0));
            Assert.That(left.Y, Is.EqualTo(-right.Y));
            Assert.That(left.X, Is.EqualTo(right.X));
            Assert.That(half.Y, Is.InRange(right.Y * 0.35, right.Y * 0.65));
            Assert.That(dip.X, Is.LessThan(straight.X - 1));
            Assert.That(lift.X, Is.GreaterThan(straight.X + 1));

            // Gespiegelte Flugrichtung, gespiegelte Kurve: immer nach rechts in Flugrichtung.
            var back = Kicked(0, 0, 0, -24_000, 0, 7_000, 1000);
            Carry(back);
            Assert.That(back.Y, Is.EqualTo(-(int)Math.Round(right.Y * M)));
        }

        private static (BallContact Contact, Ball Ball) Shoot(int targetY, int targetZ, int speed, int side = 1)
        {
            // Gerader Schuss aus 16 m auf einen Punkt der Torebene, die Schwerkraft ist vorgehalten.
            int fromX = side * (Pitch.HalfLength - 16 * M);
            int ticks = 16 * M / speed;
            var ball = Kicked(fromX, 0, 0, side * speed, (int)((long)targetY * speed / (16 * M)),
                (int)((long)targetZ * speed / (16 * M)) + Rules.Gravity * ticks / 2);
            var seen = BallContact.None;
            for (int tick = 0; tick < 200; tick++)
            {
                var contact = ball.Step(Rules, PitchState.Dry, null);
                seen |= contact;
                if ((contact & (BallContact.Goal | BallContact.OverGoalLine | BallContact.OverTouchLine)) != 0) break;
                int dx = Math.Abs(ball.X) - Pitch.HalfLength, dy = Math.Abs(ball.Y) - Pitch.GoalHalfWidth - Pitch.PostRadius;
                if (ball.Z + Pitch.BallRadius <= Pitch.GoalHeight + Pitch.PostRadius && Math.Abs(dx) < 2 * M)
                    Assert.That(FixedMath.Length(dx, dy), Is.GreaterThanOrEqualTo(Pitch.BallRadius + Pitch.PostRadius - 40),
                        "Der Ball steckt im Pfosten.");
            }
            return (seen, ball);
        }

        [TestCase(18_000)]
        [TestCase(34_000)]
        public void PostDecidesBetweenGoalReboundAndGoalKick(int speed)
        {
            int goals = 0, wide = 0, rebounds = 0, inOffPost = 0, offPostWide = 0;
            for (int cm = 250; cm <= 480; cm++)
                foreach (int sign in new[] { -1, 1 })
                {
                    var (contact, ball) = Shoot(sign * Pitch.FromCentimetres(cm), M / 2, speed);
                    bool post = (contact & BallContact.Post) != 0, goal = (contact & BallContact.Goal) != 0;
                    bool over = (contact & BallContact.OverGoalLine) != 0;
                    if (cm <= 340) Assert.That(goal && !post, Is.True, $"{cm} cm muss ein Tor ohne Pfosten sein.");
                    if (cm >= 400) Assert.That(over && !post, Is.True, $"{cm} cm muss neben das Tor gehen.");
                    if (goal && !post) goals++;
                    else if (over && !post) wide++;
                    else if (post && goal) inOffPost++;
                    else if (post && over) offPostWide++;
                    else if (post) { rebounds++; Assert.That(ball.X, Is.LessThan(Pitch.HalfLength + Pitch.BallRadius)); }
                    if (goal) Assert.That(ball.Side, Is.EqualTo(1));
                }
            TestContext.Progress.WriteLine($"Pfosten bei {speed / 1000} m/s: {goals} Tore, {inOffPost} via Pfosten ins Tor, {rebounds} zurück ins Feld, {offPostWide} via Pfosten ins Aus, {wide} daneben.");
            Assert.That(inOffPost, Is.Positive);
            Assert.That(rebounds, Is.Positive);
            Assert.That(offPostWide, Is.Positive);
        }

        [Test]
        public void CrossbarDecidesBetweenGoalReboundAndOver()
        {
            int goals = 0, over = 0, down = 0, back = 0, up = 0;
            for (int cm = 150; cm <= 420; cm++)
            {
                var (contact, ball) = Shoot(0, Pitch.FromCentimetres(cm), 28_000, -1);
                bool bar = (contact & BallContact.Bar) != 0, goal = (contact & BallContact.Goal) != 0;
                bool out_ = (contact & BallContact.OverGoalLine) != 0;
                // Der Zielpunkt gilt ohne Luftwiderstand. Der Ball kommt deshalb tiefer an.
                if (cm <= 205) Assert.That(goal && !bar, Is.True, $"{cm} cm muss ein Tor ohne Latte sein.");
                if (cm >= 360) Assert.That(out_ && !bar, Is.True, $"{cm} cm muss über das Tor gehen.");
                if (goal && !bar) goals++;
                else if (out_ && !bar) over++;
                else if (bar && goal) down++;
                else if (bar && out_) up++;
                else if (bar) back++;
                if (goal) Assert.That(ball.Side, Is.EqualTo(-1));
            }
            TestContext.Progress.WriteLine($"Latte bei 28 m/s: {goals} Tore, {down} via Latte ins Tor, {back} zurück ins Feld, {up} via Latte über das Tor, {over} darüber.");
            Assert.That(down + back, Is.Positive);
            Assert.That(up, Is.Positive);
        }

        [Test]
        public void GoalNeedsTheWholeBallBehindTheLineBetweenThePosts()
        {
            int line = Pitch.HalfLength + Pitch.BallRadius;
            BallContact Roll(int x, int y, int vx, int vy = 0)
            {
                var ball = Kicked(x, y, 0, vx, vy, 0);
                var contact = ball.Step(Rules, PitchState.Dry, null);
                if (contact == BallContact.Goal || contact == BallContact.OverGoalLine)
                    Assert.That(ball.Side, Is.EqualTo(Math.Sign(x)));
                return contact;
            }
            Assert.That(Roll(line - 10, 0, 0), Is.EqualTo(BallContact.None));
            Assert.That(Roll(line - 400, 0, 300), Is.EqualTo(BallContact.None), "Der Ball liegt noch auf der Linie.");
            Assert.That(Roll(line - 100, 0, 300), Is.EqualTo(BallContact.Goal));
            Assert.That(Roll(-line + 100, 30_000, -300), Is.EqualTo(BallContact.Goal));
            Assert.That(Roll(line - 100, Pitch.GoalHalfWidth + 3 * Pitch.BallRadius, 300), Is.EqualTo(BallContact.OverGoalLine));
            Assert.That(Roll(-line + 100, -Pitch.AreaHalfWidth, -300), Is.EqualTo(BallContact.OverGoalLine));
            Assert.That(Roll(0, Pitch.HalfWidth + Pitch.BallRadius - 100, 0, 300), Is.EqualTo(BallContact.OverTouchLine));
            Assert.That(Roll(0, Pitch.HalfWidth + Pitch.BallRadius - 400, 0, 300), Is.EqualTo(BallContact.None));
            Assert.That(Roll(0, -Pitch.HalfWidth - Pitch.BallRadius + 100, 0, -300), Is.EqualTo(BallContact.OverTouchLine));

            // Hoch über die Latte ist kein Tor.
            var high = Kicked(line - 100, 0, Pitch.GoalHeight + M, 300, 0, 0);
            Assert.That(high.Step(Rules, PitchState.Dry, null), Is.EqualTo(BallContact.OverGoalLine));
        }

        [Test]
        public void PoorPitchScattersReproduciblyAndOtherPitchesUseNoRandomness()
        {
            List<(int, int, int)> Path(PitchState pitch, ulong? seed)
            {
                var ball = Kicked(-30 * M, -5 * M, 0, 14_000, 2_000, 5_000);
                var rng = seed.HasValue ? new SimulationRandom(seed.Value) : null;
                var path = new List<(int, int, int)>();
                for (int tick = 0; tick < 160; tick++)
                {
                    ball.Step(Rules, pitch, rng);
                    path.Add((ball.X, ball.Y, ball.Z));
                }
                if (pitch != PitchState.Poor && rng != null) Assert.That(rng.State, Is.EqualTo(seed!.Value));
                return path;
            }
            Assert.That(Path(PitchState.Dry, 5), Is.EqualTo(Path(PitchState.Dry, null)));
            Assert.That(Path(PitchState.Wet, 5), Is.EqualTo(Path(PitchState.Wet, 99)));
            Assert.That(Path(PitchState.Poor, 5), Is.EqualTo(Path(PitchState.Poor, 5)));
            Assert.That(Path(PitchState.Poor, 5), Is.Not.EqualTo(Path(PitchState.Poor, 6)));
            Assert.That(Path(PitchState.Poor, 5), Is.Not.EqualTo(Path(PitchState.Poor, null)));

            // Auf schlechtem Platz landen 200 gleiche Bälle an verschiedenen Orten.
            var ends = Enumerable.Range(0, 200).Select(i => Path(PitchState.Poor, (ulong)i).Last()).ToList();
            double spread = (ends.Max(e => e.Item2) - ends.Min(e => e.Item2)) / (double)M;
            TestContext.Progress.WriteLine($"Schlechter Platz: 200 gleiche Bälle streuen seitlich über {F(spread)} m.");
            Assert.That(spread, Is.InRange(0.5, 12.0));
        }

        [Test]
        public void BodyDeflectsTheBallAlongTheContactNormal()
        {
            var ball = Kicked(0, 0, M / 2, 20_000, 0, 0, 300, -200);
            ball.Deflect(-1000, 0, Rules.BodyRestitution);
            Assert.That(ball.VX, Is.EqualTo(-20_000 * Rules.BodyRestitution / 1000));
            Assert.That((ball.VY, ball.SpinSide, ball.SpinTop), Is.EqualTo((0, 0, 0)));
            var glancing = Kicked(0, 0, M / 2, 20_000, 0, 0);
            glancing.Deflect(-700, 700, Rules.BodyRestitution);
            Assert.That(glancing.VX, Is.InRange(1, 19_999));
            Assert.That(glancing.VY, Is.Positive);
            Assert.That(glancing.Speed, Is.LessThan(20_000));
            var away = Kicked(0, 0, M / 2, 20_000, 0, 0);
            away.Deflect(1000, 0, Rules.BodyRestitution);
            Assert.That(away.VX, Is.EqualTo(20_000), "Ein Ball, der sich entfernt, prallt nicht ab.");
        }

        [TestCase("Gravity|490", "Gravity|49", "Gravity")]
        [TestCase("Gravity|490\n", "", "Es fehlt der Wert «Gravity»")]
        [TestCase("Gravity|490", "Gravity|490\nWind|3", "Unbekannter Wert «Wind»")]
        [TestCase("Gravity|490", "Gravity|490\nGravity|491", "Doppelter Wert")]
        [TestCase("RollFriction|65|48|90", "RollFriction|65|48", "benötigt 3 Werte")]
        [TestCase("BounceRestitution|600", "BounceRestitution|1000", "BounceRestitution")]
        [TestCase("Gravity|490", "Gravity|4x0", "Ungültige Zahl")]
        [TestCase("Gravity|490", "Gravity", "mindestens einen Wert")]
        public void InvalidEngineDataIsRejected(string from, string to, string message)
        {
            string text = Read("Match.txt");
            Assert.That(text, Does.Contain(from));
            var error = Assert.Throws<FormatException>(() => new MatchRules(text.Replace(from, to),
                new TacticRules(Read("Tactics.txt")), new PlayerRules(Read("Positions.txt"))));
            Assert.That(error!.Message, Does.Contain(message));
        }
    }
}
