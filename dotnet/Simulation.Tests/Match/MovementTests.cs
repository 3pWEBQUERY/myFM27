using System;
using System.IO;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Bewegung und Kondition: ME-03, ME-20, ME-27 und die zugehörigen Attribute aus V11.
    public sealed class MovementTests
    {
        private const int M = Pitch.Metre;
        private static readonly MatchRules Rules = MatchRules.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
        private static string F(double value, string format = "F2") => value.ToString(format, System.Globalization.CultureInfo.InvariantCulture);

        private static Actor Player(params (PlayerAttribute Attribute, int Value)[] changes)
        {
            var profile = PlayerProfile.Reference(Position.CentralMidfield, Rules.Players);
            foreach (var change in changes) profile = profile.With(change.Attribute, change.Value);
            var actor = new Actor(Rules, new MatchSquadPlayer(1, profile), 0);
            actor.Place(0, 0, 0);
            return actor;
        }

        // Zeit in Sekunden, bis der Spieler aus dem Stand die Strecke in +x zurückgelegt hat.
        private static double TimeFor(Actor actor, int metres)
        {
            actor.MoveTo(200 * M, 0, Actor.Sprint);
            for (int tick = 1; tick < 2000; tick++)
            {
                int before = actor.X;
                actor.Move(Rules);
                if (actor.X >= metres * M)
                    return (tick - 1 + (metres * M - before) / (double)(actor.X - before)) / Pitch.TicksPerSecond;
            }
            throw new InvalidOperationException("Strecke nicht erreicht.");
        }

        [Test]
        public void PaceSetsTheTopSpeedAndItIsNeverExceeded()
        {
            int Top(Actor actor)
            {
                actor.MoveTo(200 * M, 0, Actor.Sprint);
                int top = 0;
                for (int tick = 0; tick < 100; tick++) { actor.Move(Rules); top = Math.Max(top, actor.Speed); }
                Assert.That(top, Is.LessThanOrEqualTo(actor.TopSpeedNow));
                return top;
            }
            int reference = Top(Player()), slow = Top(Player((PlayerAttribute.Pace, 10))), fast = Top(Player((PlayerAttribute.Pace, 15)));
            double t10 = TimeFor(Player((PlayerAttribute.Pace, 10)), 40), t15 = TimeFor(Player((PlayerAttribute.Pace, 15)), 40);
            TestContext.Progress.WriteLine($"Höchsttempo: Schnelligkeit 10 {F(slow / 1000.0)} m/s, 12 {F(reference / 1000.0)} m/s, 15 {F(fast / 1000.0)} m/s. 40 m aus dem Stand: {F(t10)} s gegen {F(t15)} s.");
            Assert.That(reference, Is.InRange(8850, 8920));
            Assert.That(fast - slow, Is.InRange(500, 560));
            Assert.That(t15, Is.LessThan(t10 - 0.15));
        }

        [Test]
        public void AccelerationShortensTheFirstTenMetres()
        {
            double reference = TimeFor(Player(), 10);
            double slow = TimeFor(Player((PlayerAttribute.Acceleration, 10)), 10), fast = TimeFor(Player((PlayerAttribute.Acceleration, 15)), 10);
            TestContext.Progress.WriteLine($"Erste 10 m aus dem Stand: Antritt 10 {F(slow)} s, 12 {F(reference)} s, 15 {F(fast)} s.");
            Assert.That(reference, Is.InRange(1.7, 1.95));
            // Fünf Punkte Antritt bringen auf zehn Metern rund vier Hundertstel. Mehr machte gute Mannschaften übermächtig.
            Assert.That(fast, Is.LessThan(slow - 0.035));
            // Der Antritt verändert das Höchsttempo nicht.
            Assert.That(Player((PlayerAttribute.Acceleration, 15)).TopSpeedNow, Is.EqualTo(Player().TopSpeedNow));
        }

        [Test]
        public void PlayerBrakesWithLimitedDecelerationAndStopsAtTheTarget()
        {
            var actor = Player();
            actor.MoveTo(40 * M, 0, Actor.Sprint);
            int brake = Rules.Braking / Pitch.TicksPerSecond, last = 0, furthest = 0, ticks = 0;
            while (!(actor.X == 40 * M && actor.Speed == 0))
            {
                actor.Move(Rules);
                Assert.That(actor.Speed, Is.GreaterThanOrEqualTo(last - 2 * brake - 1), "Der Spieler bleibt nicht schlagartig stehen.");
                last = actor.Speed;
                furthest = Math.Max(furthest, actor.X);
                Assert.That(++ticks, Is.LessThan(400));
            }
            TestContext.Progress.WriteLine($"Bremsen: 40 m Sprint mit Halt in {F(ticks / 20.0)} s, {F((furthest - 40 * M) / (double)M)} m über das Ziel hinaus.");
            Assert.That(furthest - 40 * M, Is.LessThan(M / 2));
            Assert.That(actor.Y, Is.Zero);
        }

        // Läuft in +x an und wendet dann nach +y. Gibt den Weg in x nach dem Wendepunkt und die Zeit
        // zurück, bis die Laufrichtung höchstens 10 Grad von +y abweicht.
        private static (double Overrun, double Seconds) Turn(Actor actor, int effort)
        {
            actor.MoveTo(300 * M, 0, effort);
            for (int tick = 0; tick < 100; tick++) actor.Move(Rules);
            int startX = actor.X, furthest = actor.X;
            actor.MoveTo(actor.X, 300 * M, effort);
            double seconds = -1;
            for (int tick = 1; tick <= 200; tick++)
            {
                actor.Move(Rules);
                furthest = Math.Max(furthest, actor.X);
                int off = Math.Abs(FixedMath.Turn(FixedMath.Atan2(actor.VY, actor.VX), 16384));
                if (seconds < 0 && off <= 1820) seconds = tick / 20.0;
            }
            return ((furthest - startX) / (double)M, seconds);
        }

        [Test]
        public void TurningCircleGrowsWithSpeedAndShrinksWithAgility()
        {
            var jog = Turn(Player(), Actor.Jog);
            var sprint = Turn(Player(), Actor.Sprint);
            var stiff = Turn(Player((PlayerAttribute.Agility, 10)), 560);
            var agile = Turn(Player((PlayerAttribute.Agility, 15)), 560);
            TestContext.Progress.WriteLine($"Wende um 90 Grad: im Trab {F(jog.Overrun)} m Auslauf in {F(jog.Seconds)} s, im Sprint {F(sprint.Overrun)} m in {F(sprint.Seconds)} s. Bei 5 m/s: Beweglichkeit 10 {F(stiff.Seconds)} s, 15 {F(agile.Seconds)} s.");
            Assert.That(sprint.Overrun, Is.GreaterThan(jog.Overrun * 2));
            Assert.That(sprint.Seconds, Is.GreaterThan(jog.Seconds));
            Assert.That(agile.Seconds, Is.LessThan(stiff.Seconds));
            Assert.That(agile.Overrun, Is.LessThan(stiff.Overrun));
        }

        [Test]
        public void MovementNeverGlidesOrJumps()
        {
            var random = new SimulationRandom(20);
            var actor = Player();
            int brake = Rules.Braking / 20, accel = (Rules.Acceleration[0] + 12 * Rules.Acceleration[1]) / 20, turn = (Rules.Turning[0] + 12 * Rules.Turning[1]) / 20;
            int cap = Math.Max(brake, Math.Max(accel, turn)) * 3 / 2 + 2;
            for (int tick = 0; tick < 6000; tick++)
            {
                if (tick % 37 == 0)
                    actor.MoveTo(random.NextInt(-50, 51) * M, random.NextInt(-30, 31) * M,
                        new[] { Actor.Walk, Actor.Jog, Actor.Run, Actor.Sprint }[random.NextInt(0, 4)]);
                var before = (actor.X, actor.Y, actor.VX, actor.VY);
                actor.Move(Rules);
                int step = FixedMath.Length(actor.X - before.X, actor.Y - before.Y);
                Assert.That(step, Is.LessThanOrEqualTo(actor.TopSpeedNow + 1), $"Schritt {tick}: Sprung");
                Assert.That(FixedMath.Length(actor.VX - before.VX, actor.VY - before.VY), Is.LessThanOrEqualTo(cap), $"Schritt {tick}: Tempoänderung");
                if (actor.Speed > 0)
                    Assert.That((actor.X - before.X, actor.Y - before.Y), Is.EqualTo((actor.VX, actor.VY)), "Ort und Tempo gehören zusammen.");
            }
        }

        [Test]
        public void BackwardsAndSidewaysAreSlowerAndTheBodyTurnsAtALimitedRate()
        {
            int Top(int targetX, int targetY)
            {
                var actor = Player();
                actor.Watch(100 * M, 0);
                actor.MoveTo(targetX, targetY, Actor.Sprint);
                int top = 0;
                for (int tick = 0; tick < 100; tick++) { actor.Move(Rules); top = Math.Max(top, actor.Speed); }
                return top;
            }
            int forward = Top(90 * M, 0), sideways = Top(0, 90 * M), backward = Top(-90 * M, 0);
            TestContext.Progress.WriteLine($"Mit Blick nach vorn: vorwärts {F(forward / 1000.0)} m/s, seitwärts {F(sideways / 1000.0)} m/s, rückwärts {F(backward / 1000.0)} m/s.");
            Assert.That(sideways, Is.InRange(forward * 66 / 100, forward * 80 / 100));
            Assert.That(backward, Is.InRange(forward * 52 / 100, forward * 58 / 100));

            // Kehrtwende aus dem Stand: Der Körper dreht mit begrenzter Rate und läuft erst dann frei.
            var turning = Player();
            turning.MoveTo(-60 * M, 0, Actor.Sprint);
            int ticks = 0;
            while (Math.Abs(FixedMath.Turn(turning.Facing, 32768)) > 100)
            {
                int before = turning.Facing;
                turning.Move(Rules);
                Assert.That(Math.Abs(FixedMath.Turn(before, turning.Facing)), Is.LessThanOrEqualTo(Rules.TurnRate));
                Assert.That(++ticks, Is.LessThan(60));
            }
            Assert.That(ticks, Is.GreaterThanOrEqualTo(32768 / Rules.TurnRate));
            Assert.That(TimeFor(Player(), 10), Is.LessThan(TimeTurned()));
            static double TimeTurned()
            {
                var actor = Player();
                actor.Place(0, 0, 32768);
                return TimeFor(actor, 10);
            }
        }

        [Test]
        public void SprintReserveEmptiesAndRefillsWithSprintRecovery()
        {
            double Empty(Actor actor)
            {
                actor.MoveTo(2000 * M, 0, Actor.Sprint);
                int tick = 0;
                while (!actor.Winded) { actor.Move(Rules); tick++; }
                return tick / 20.0;
            }
            double Refill(Actor actor)
            {
                actor.MoveTo(actor.X, actor.Y, Actor.Walk);
                int tick = 0;
                while (actor.SprintReserve < Rules.SprintCapacity) { actor.Move(Rules); tick++; }
                return tick / 20.0;
            }
            var reference = Player();
            double empty = Empty(reference);
            for (int tick = 0; tick < 40; tick++) reference.Move(Rules);
            int winded = reference.Speed;
            Assert.That(winded, Is.LessThanOrEqualTo(reference.TopSpeedNow * Rules.SprintThreshold / 1000));
            Assert.That(reference.Winded, Is.True);
            double refill = Refill(reference);
            Assert.That(reference.Winded, Is.False);
            var slowPlayer = Player((PlayerAttribute.SprintRecovery, 10));
            var fastPlayer = Player((PlayerAttribute.SprintRecovery, 15));
            Empty(slowPlayer); Empty(fastPlayer);
            double slow = Refill(slowPlayer), fast = Refill(fastPlayer);
            TestContext.Progress.WriteLine($"Sprintreserve: leer nach {F(empty)} s Vollsprint, danach {F(winded / 1000.0)} m/s. Voll nach {F(refill)} s bei Sprint-Erholung 12, {F(slow)} s bei 10, {F(fast)} s bei 15.");
            Assert.That(empty, Is.InRange(5.5, 8.0));
            Assert.That(fast, Is.LessThan(slow - 3));
            Assert.That(reference.Sprints, Is.EqualTo(1));
        }

        // Gleiche Belastung für alle: 90 Minuten Pendeln mit Sprint, Lauf, Trab, Gehen und Stehen im Wechsel.
        private static Actor Load(Actor actor, int minutes = 90)
        {
            int direction = 1;
            for (int tick = 0; tick < minutes * 1200; tick++)
            {
                int phase = tick % 600;
                int effort = phase < 20 ? Actor.Sprint : phase < 60 ? Actor.Run : phase < 180 ? Actor.Jog : Actor.Walk;
                if (Math.Abs(actor.X - direction * 45 * M) < M) direction = -direction;
                // Die letzten neun Sekunden jeder halben Minute steht der Spieler.
                if (phase < 420) actor.MoveTo(direction * 45 * M, 0, effort);
                else actor.MoveTo(actor.X, actor.Y, Actor.Walk);
                actor.Move(Rules);
                if (tick % 20 == 0) actor.Refresh(Rules);
            }
            actor.Refresh(Rules);
            return actor;
        }

        [Test]
        public void EnduranceDropsWithTheDistanceAndStaminaSlowsTheLoss()
        {
            var reference = Load(Player());
            var weak = Load(Player((PlayerAttribute.Stamina, 10)));
            var strong = Load(Player((PlayerAttribute.Stamina, 15)));
            int fresh = Player().TopSpeedNow;
            string Line(Actor a) => $"{F(a.Distance / 20_000_000.0)} km, Speicher {F(a.Energy * 100.0 / Rules.EnergyCapacity, "F0")} %, Höchsttempo {F(a.TopSpeedNow / 1000.0)} m/s";
            TestContext.Progress.WriteLine($"Ausdauer nach 90 Minuten gleicher Belastung: Ausdauer 10: {Line(weak)}. Ausdauer 12: {Line(reference)}. Ausdauer 15: {Line(strong)}. Frisch {F(fresh / 1000.0)} m/s.");
            Assert.That(reference.Distance / 20_000_000.0, Is.InRange(9.5, 12.5));
            Assert.That(reference.Energy * 100L / Rules.EnergyCapacity, Is.InRange(25, 55));
            Assert.That(weak.Energy, Is.LessThan(reference.Energy));
            Assert.That(strong.Energy, Is.GreaterThan(reference.Energy));
            Assert.That(weak.TopSpeedNow, Is.LessThan(fresh));
            Assert.That(weak.TopSpeedNow, Is.LessThan(strong.TopSpeedNow));
            Assert.That(weak.FatigueScatter(Rules), Is.GreaterThan(strong.FatigueScatter(Rules)));
            Assert.That(Player().FatigueScatter(Rules), Is.EqualTo(1000));
            Assert.That(weak.Tired, Is.InRange(1, 1000));

            // Die Pause füllt einen festen Anteil nach und die Sprintreserve ganz.
            int before = weak.Energy;
            weak.Rest(Rules, Rules.HalfTimeRecovery);
            Assert.That(weak.Energy - before, Is.EqualTo((long)Rules.EnergyCapacity * Rules.HalfTimeRecovery / 1000));
            Assert.That(weak.SprintReserve, Is.EqualTo(Rules.SprintCapacity));

            // Sprints kosten mehr als derselbe Weg im Trab.
            Actor Shuttle(int effort)
            {
                var runner = Player();
                for (int lap = 1; runner.Distance < 3L * 20_000_000; lap = -lap)
                {
                    runner.MoveTo(lap * 45 * M, 0, effort);
                    while (runner.Distance < 3L * 20_000_000 && Math.Abs(runner.X - lap * 45 * M) > M) runner.Move(Rules);
                }
                return runner;
            }
            var jogger = Shuttle(Actor.Jog);
            var sprinter = Shuttle(Actor.Sprint);
            long capacity = Rules.EnergyCapacity;
            TestContext.Progress.WriteLine($"3 km Pendellauf: im Trab {F((capacity - jogger.Energy) * 100.0 / capacity, "F1")} % des Speichers verbraucht, im Sprint {F((capacity - sprinter.Energy) * 100.0 / capacity, "F1")} %.");
            Assert.That(capacity - sprinter.Energy, Is.GreaterThan((capacity - jogger.Energy) * 11 / 10));
        }

        [Test]
        public void StartConditionAndMissingSkillsComeFromTheProfile()
        {
            var random = new SimulationRandom(3);
            for (int i = 0; i < 50; i++)
            {
                var profile = PlayerProfile.Generate(random, i % 2 == 0 ? Position.Goalkeeper : Position.Striker, 120, 25, Rules.Players);
                var actor = new Actor(Rules, new MatchSquadPlayer(i + 1, profile), 1);
                int permille = Math.Clamp(profile.Condition * 10 - profile.AccumulatedFatigue * 2, 100, 1000);
                Assert.That(actor.Energy, Is.EqualTo((long)Rules.EnergyCapacity * permille / 1000));
                Assert.That(actor.Mass, Is.EqualTo(profile.WeightKg));
                bool keeper = profile.PrimaryPosition == Position.Goalkeeper;
                Assert.That(actor.Skill(PlayerAttribute.Finishing), Is.EqualTo(keeper ? Rules.MissingSkill : profile.Attribute(PlayerAttribute.Finishing)));
                Assert.That(actor.Skill(PlayerAttribute.Handling), Is.EqualTo(keeper ? profile.Attribute(PlayerAttribute.Handling) : Rules.MissingSkill));
                Assert.That(actor.Skill(PlayerAttribute.Pace), Is.EqualTo(profile.Attribute(PlayerAttribute.Pace)));
            }
        }

        [Test]
        public void BodiesNeverOverlapAndTheHeavierPlayerYieldsLess()
        {
            Actor Body(int weightOffset, int id)
            {
                var random = new SimulationRandom((ulong)(100 + weightOffset));
                PlayerProfile profile;
                do profile = PlayerProfile.Generate(random, Position.CentreBack, 120, 25, Rules.Players);
                while (profile.WeightKg != 80 + weightOffset);
                return new Actor(Rules, new MatchSquadPlayer(id, profile), id);
            }
            var light = Body(-12, 0);
            var heavy = Body(12, 1);
            int minimum = 2 * Pitch.FromCentimetres(Rules.BodyRadius / 10);
            light.Place(-5 * M, 0, 0);
            heavy.Place(5 * M, 0, 32768);
            light.MoveTo(20 * M, 0, Actor.Sprint);
            heavy.MoveTo(-20 * M, 0, Actor.Sprint);
            bool met = false;
            int lightAtContact = 0, heavyAtContact = 0;
            for (int tick = 0; tick < 100; tick++)
            {
                light.Move(Rules);
                heavy.Move(Rules);
                int lightBefore = light.X, heavyBefore = heavy.X;
                long momentum = (long)light.VX * light.Mass + (long)heavy.VX * heavy.Mass;
                if (Actor.Separate(light, heavy, minimum))
                {
                    if (!met) (lightAtContact, heavyAtContact) = (Math.Abs(light.X - lightBefore), Math.Abs(heavy.X - heavyBefore));
                    met = true;
                    Assert.That((long)light.VX * light.Mass + (long)heavy.VX * heavy.Mass, Is.EqualTo(momentum).Within(200L), "Impuls bleibt erhalten.");
                    Assert.That(heavy.VX - light.VX, Is.GreaterThanOrEqualTo(-2), "Die Annäherung endet.");
                }
                Assert.That(heavy.X - light.X, Is.GreaterThanOrEqualTo(minimum - 2), "Kein Spieler läuft durch den anderen.");
            }
            Assert.That(met, Is.True);
            Assert.That(heavyAtContact, Is.LessThan(lightAtContact));
            // Der leichtere Spieler wird zurückgedrängt.
            Assert.That(light.X + heavy.X, Is.LessThan(0));
            Assert.That(Actor.Separate(light, Body(0, 2), minimum), Is.False);
        }
    }
}
