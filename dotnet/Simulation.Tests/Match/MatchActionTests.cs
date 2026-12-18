using System;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Ausführung am Ball und Zweikämpfe: Streuung (ME-14), Körperstellung und Ballannahme (ME-21), Ballführung (ME-22),
    // Körperkontakt (ME-24), Luftduelle (ME-25), Zweikämpfe (ME-26), Schussarten (ME-32) und Passarten (ME-33).
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchActionTests
    {
        private const int M = Pitch.Metre;
        private const int Away = FormationShape.Slots;
        private const double Degree = 65536 / 360.0;

        private static Actor Player(MatchEngine engine, int side, int slot) => engine.Actors[side * FormationShape.Slots + slot];

        private static MatchSide Team(int id, Func<int, PlayerProfile, PlayerProfile>? change = null, TeamInstructions orders = default) =>
            MatchKit.Reference(id, "4-4-2", orders, change);

        // Ein zentraler Mittelfeldspieler mit Ball am Fuss, Blick zum gegnerischen Tor. x und y in Dezimetern.
        private static MatchEngine Solo(ulong seed, Func<int, PlayerProfile, PlayerProfile>? change = null, int x = 0, int y = 0,
            PitchState pitch = PitchState.Dry, int side = 0)
        {
            var engine = MatchKit.Scene(seed, side == 0 ? Team(1, change) : null, side == 1 ? Team(2, change) : null, pitch: pitch);
            engine.ScenePlayer(side, 6, side == 0 ? x : -x, y);
            engine.SceneOwner(side, 6);
            return engine;
        }

        // Gibt dem Spieler eine Aktion vor. Er entscheidet in dieser Szene nicht neu.
        private static void Force(MatchEngine engine, Actor actor, PlanKind plan, int x, int y, PassKind pass = PassKind.Flat)
        {
            (actor.Plan, actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass, actor.PlanTick) = (plan, x, y, -1, pass, engine.Tick);
            actor.NextDecision = engine.Tick + 400;
            actor.Watch(x, y);
        }

        // Ein Gegner, der nur dasteht: Er entscheidet nicht und greift nicht an.
        private static Actor Statue(MatchEngine engine, int side, int slot, int x, int y)
        {
            engine.ScenePlayer(side, slot, x, y);
            var actor = Player(engine, side, slot);
            (actor.NextDecision, actor.NextTackle) = (engine.Tick + 400, engine.Tick + 400);
            return actor;
        }

        // Spielt weiter, bis das erste Ereignis dieser Art erscheint. Liefert seinen Platz im Protokoll oder -1.
        private static int Until(MatchEngine engine, MatchEventType type, int limit = 40, int side = -1)
        {
            int from = engine.Events.Count;
            for (int t = 0; t < limit && engine.Phase == MatchPhase.Play; t++)
            {
                engine.Step();
                for (int i = from; i < engine.Events.Count; i++)
                    if (engine.Events[i].Type == type && (side < 0 || engine.Events[i].Side == side)) return i;
            }
            return -1;
        }

        [Test]
        public void ScatterGrowsWithBodyTurnSpeedWeakFootFirstTouchPitchFatigueAndAForeignPosition()
        {
            var engine = Solo(1);
            var actor = Player(engine, 0, 6);
            int calm = engine.Scatter(actor, 0, false, false, false);
            Assert.That(calm, Is.EqualTo(1000), "Frei, zum Ziel gedreht, im Stand, mittig am Fuss, trockener Platz: kein Zuschlag");

            int sideways = engine.Scatter(actor, 16384, false, false, false), backwards = engine.Scatter(actor, 32768, false, false, false);
            Assert.That(sideways, Is.GreaterThan(calm), "Körperstellung: quer zum Ziel");
            Assert.That(backwards, Is.GreaterThan(sideways), "Körperstellung: mit dem Rücken zum Ziel");

            actor.VX = 6000;
            int running = engine.Scatter(actor, 0, false, false, false);
            actor.VX = 0;
            Assert.That(running, Is.GreaterThan(calm), "Lauftempo");

            int first = engine.Scatter(actor, 0, true, false, false), volley = engine.Scatter(actor, 0, true, true, false);
            Assert.That(first, Is.GreaterThan(calm), "Direktspiel");
            Assert.That(volley, Is.GreaterThan(first), "Ball aus der Luft");
            Assert.That(engine.Scatter(actor, 0, true, true, true), Is.EqualTo(calm), "Beim Kopfball zählen Fuss und Direktabnahme nicht");

            // Schwacher Fuss: Der Ball liegt neben dem Körper auf der schwachen Seite.
            int weakSide = actor.Profile.StrongFoot == Foot.Right ? -1 : 1;
            engine.Ball.Place(actor.X + M / 2, actor.Y + weakSide * (M / 4));
            int weak = engine.Scatter(actor, 0, false, false, false);
            engine.Ball.Place(actor.X + M / 2, actor.Y - weakSide * (M / 4));
            int strong = engine.Scatter(actor, 0, false, false, false);
            Assert.That(strong, Is.EqualTo(calm));
            Assert.That(weak, Is.GreaterThan(strong), "Schwacher Fuss");
            var skilled = Solo(1, MatchKit.One(6, PlayerAttribute.Technique, 20));
            var artist = Player(skilled, 0, 6);
            skilled.Ball.Place(artist.X + M / 2, artist.Y + weakSide * (M / 4));
            Assert.That(skilled.Scatter(artist, 0, false, false, false), Is.LessThan(weak), "Technik verkleinert den Nachteil des schwachen Fusses");

            // Platz: nass und schlecht bespielbar. Die Gäste kennen den Rasen weniger gut (ME-63).
            int wet = Scattered(PitchState.Wet, 0), poor = Scattered(PitchState.Poor, 0);
            Assert.That(wet, Is.GreaterThan(calm));
            Assert.That(poor, Is.GreaterThan(wet));
            Assert.That(Scattered(PitchState.Dry, 1), Is.EqualTo(calm));
            Assert.That(Scattered(PitchState.Wet, 1), Is.GreaterThan(wet), "Gäste auf nassem Platz");

            // Müdigkeit.
            actor.Energy = MatchKit.Rules.EnergyCapacity / 10;
            actor.Refresh(MatchKit.Rules);
            engine.Ball.Place(actor.X + M / 2, actor.Y);
            int tired = engine.Scatter(actor, 0, false, false, false);
            Assert.That(tired, Is.GreaterThan(calm), "Müdigkeit");

            // Ein Innenverteidiger im zentralen Mittelfeld: gleiche Attribute, aber fremde Position.
            var foreign = Solo(1, (slot, profile) => slot == 6 ? MatchKit.Profile(Position.CentreBack) : profile);
            int misplaced = foreign.Scatter(Player(foreign, 0, 6), 0, false, false, false);
            Assert.That(misplaced, Is.GreaterThan(calm), "Eignung für die Position");
            TestContext.Progress.WriteLine($"Streuung in Promille: ruhig {calm}, quer {sideways}, rückwärts {backwards}, im Lauf mit 6 m/s {running}, direkt {first}, Volley {volley}, "
                + $"schwacher Fuss {weak}, nass {wet}, schlechter Platz {poor}, müde {tired}, fremde Position {misplaced}");
        }

        private static int Scattered(PitchState pitch, int side)
        {
            var engine = Solo(1, pitch: pitch, side: side);
            return engine.Scatter(Player(engine, side, 6), side == 0 ? 0 : 32768, false, false, false);
        }

        [Test]
        public void PressureRaisesTheScatterAndComposureDampensIt()
        {
            static int Pressed(int gap, int composure)
            {
                var engine = Solo(1, MatchKit.One(6, PlayerAttribute.Composure, composure));
                if (gap > 0) Statue(engine, 1, 6, 5, gap);
                return engine.Scatter(Player(engine, 0, 6), 0, false, false, false);
            }
            int free = Pressed(0, 12), far = Pressed(40, 12), near = Pressed(20, 12), tight = Pressed(8, 12);
            int nervous = Pressed(8, 4), cool = Pressed(8, 20);
            TestContext.Progress.WriteLine($"Streuung unter Druck: frei {free}, Gegner 4 m {far}, 2 m {near}, 0,8 m {tight}; bei 0,8 m mit Nervenstärke 4 {nervous}, 20 {cool}");
            Assert.That(far, Is.EqualTo(free), "Ausserhalb von drei Metern stört der Gegner nicht");
            Assert.That(near, Is.GreaterThan(free));
            Assert.That(tight, Is.GreaterThan(near));
            Assert.That(nervous, Is.GreaterThan(tight));
            Assert.That(cool, Is.LessThan(tight));
            Assert.That(cool, Is.GreaterThan(free));
        }

        // Mittlere Abweichung der Ballrichtung vom Ziel in Grad bei einem vorgegebenen Pass über 25 Meter.
        private static double PassError(PlayerAttribute attribute, int value, PassKind kind, int seeds = 200)
        {
            double sum = 0;
            int count = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = Solo(seed, MatchKit.One(6, attribute, value));
                var actor = Player(engine, 0, 6);
                Force(engine, actor, PlanKind.Pass, engine.Ball.X + 25 * M, engine.Ball.Y, kind);
                if (Until(engine, MatchEventType.Pass) < 0) continue;
                sum += Math.Abs(FixedMath.Turn(0, FixedMath.Atan2(engine.Ball.VY, engine.Ball.VX))) / Degree;
                count++;
            }
            Assert.That(count, Is.EqualTo(seeds), "Jeder vorgegebene Pass wird gespielt");
            return sum / count;
        }

        [Test]
        public void PassingAndCrossingDecideTheAccuracyOfThePass()
        {
            double poor = PassError(PlayerAttribute.Passing, 5, PassKind.Flat), fine = PassError(PlayerAttribute.Passing, 19, PassKind.Flat);
            double poorCross = PassError(PlayerAttribute.Crossing, 5, PassKind.Cross), fineCross = PassError(PlayerAttribute.Crossing, 19, PassKind.Cross);
            double other = PassError(PlayerAttribute.Crossing, 5, PassKind.Flat), reference = PassError(PlayerAttribute.Passing, 12, PassKind.Flat);
            TestContext.Progress.WriteLine($"Richtungsfehler eines Passes über 25 m: Passen 5 {poor:0.00}°, 19 {fine:0.00}°; Flanke mit Flanken 5 {poorCross:0.00}°, 19 {fineCross:0.00}°");
            Assert.That(fine, Is.LessThan(poor * 0.6));
            Assert.That(fineCross, Is.LessThan(poorCross * 0.6));
            Assert.That(poorCross, Is.GreaterThan(poor), "Hohe Bälle streuen stärker als flache");
            Assert.That(other, Is.EqualTo(reference), "Flanken spielt beim flachen Pass keine Rolle");
        }

        [Test]
        public void LoftedPassesAndCrossesLeaveTheGroundAndThroughBallsArriveSlower()
        {
            static (int Height, int Pace) Flight(PassKind kind)
            {
                var engine = Solo(3);
                Force(engine, Player(engine, 0, 6), PlanKind.Pass, engine.Ball.X + 25 * M, engine.Ball.Y, kind);
                Assert.That(Until(engine, MatchEventType.Pass), Is.GreaterThanOrEqualTo(0));
                int pace = engine.Ball.GroundSpeed, top = 0;
                for (int t = 0; t < 40; t++)
                {
                    engine.Step();
                    top = Math.Max(top, engine.Ball.Z);
                }
                return (top, pace);
            }
            var flat = Flight(PassKind.Flat);
            var through = Flight(PassKind.Through);
            var high = Flight(PassKind.High);
            var cross = Flight(PassKind.Cross);
            TestContext.Progress.WriteLine($"Pass über 25 m: flach {flat.Pace / 1000.0:0.0} m/s, Steilpass {through.Pace / 1000.0:0.0} m/s, "
                + $"hoher Ball Scheitel {high.Height / (double)M:0.0} m, Flanke Scheitel {cross.Height / (double)M:0.0} m");
            Assert.That(flat.Height, Is.EqualTo(0));
            Assert.That(through.Height, Is.EqualTo(0));
            Assert.That(high.Height, Is.GreaterThan(2 * M));
            Assert.That(cross.Height, Is.GreaterThan(2 * M));
            Assert.That(through.Pace, Is.LessThan(flat.Pace), "Der Steilpass wird in den Lauf gelegt und kommt langsamer an");
        }

        [Test]
        public void AllKindsOfPassesAndShotsOccurInMatches()
        {
            var passes = new int[7];
            var shots = new int[4];
            int throwIns = 0;
            foreach (var match in MatchKit.Sample)
                foreach (var e in match.Events)
                {
                    if (e.Type == MatchEventType.Pass) passes[e.Detail & 15]++;
                    if (e.Type == MatchEventType.ThrowIn) throwIns++;
                    if (e.Type == MatchEventType.Shot) shots[e.Detail & 7]++;
                }
            TestContext.Progress.WriteLine($"Acht Partien: Pässe flach {passes[0]}, hoch {passes[1]}, steil {passes[2]}, Flanke {passes[3]}, zurück {passes[4]}, direkt {passes[5]}, Abwurf {passes[6]}, Einwürfe {throwIns}; "
                + $"Schüsse Vollspann {shots[0]}, Innenseite {shots[1]}, Kopfball {shots[2]}, Volley {shots[3]}");
            for (int kind = 0; kind < passes.Length; kind++) Assert.That(passes[kind], Is.GreaterThan(0), ((PassKind)kind).ToString());
            for (int kind = 0; kind < shots.Length; kind++) Assert.That(shots[kind], Is.GreaterThan(0), ((ShotKind)kind).ToString());
            Assert.That(throwIns, Is.GreaterThan(0));
            Assert.That(passes[0], Is.GreaterThan(passes[1]), "Flache Pässe überwiegen");
        }

        [Test]
        public void TheKindOfShotFollowsDistanceAndTheHeightOfTheBall()
        {
            static ShotKind Kind(int x, int height)
            {
                var engine = MatchKit.Scene(4);
                engine.ScenePlayer(0, 10, x, 0);
                var actor = Player(engine, 0, 10);
                if (height == 0) engine.SceneOwner(0, 10);
                else engine.SceneBall(x + 3, 0, height, 0, 0, 0, 0);
                Force(engine, actor, PlanKind.Shot, Pitch.HalfLength, 0);
                int shot = Until(engine, MatchEventType.Shot);
                Assert.That(shot, Is.GreaterThanOrEqualTo(0));
                return (ShotKind)(engine.Events[shot].Detail & 7);
            }
            Assert.That(Kind(445, 0), Is.EqualTo(ShotKind.SideFoot), "Aus acht Metern mit der Innenseite");
            Assert.That(Kind(275, 0), Is.EqualTo(ShotKind.Instep), "Aus 25 Metern mit dem Vollspann");
            Assert.That(Kind(445, 9), Is.EqualTo(ShotKind.Volley), "Ball auf Hüfthöhe: Volley");
            Assert.That(Kind(445, 30), Is.EqualTo(ShotKind.Header), "Ball von oben: Kopfball");
            // In den Partien: Innenseite nur aus der Nähe, Vollspann nur aus der Distanz.
            int near = MatchKit.Rules.V[(int)P.SideFootRange];
            foreach (var match in MatchKit.Sample)
                foreach (var e in match.Events.Where(e => e.Type == MatchEventType.Shot && e.Detail >> 5 == (int)RestartKind.None))
                {
                    double distance = Math.Sqrt(Math.Pow(e.EndX - e.X, 2) + Math.Pow(e.Y, 2)) * 0.05;
                    var kind = (ShotKind)(e.Detail & 7);
                    if (kind == ShotKind.SideFoot) Assert.That(distance, Is.LessThan(near + 5.5));
                    if (kind == ShotKind.Instep) Assert.That(distance, Is.GreaterThan(near - 5.5));
                }
        }

        // Anteil der vorgegebenen Schüsse, die aufs Tor gehen. Ohne Torhüter zählt jeder Treffer.
        private static int OnTarget(PlayerAttribute attribute, int value, int x, bool pressed, int seeds = 200)
        {
            int count = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed, Team(1, MatchKit.One(10, attribute, value)));
                engine.ScenePlayer(0, 10, x, 60);
                engine.SceneOwner(0, 10);
                if (pressed) Statue(engine, 1, 2, x + 6, 68);
                Force(engine, Player(engine, 0, 10), PlanKind.Shot, Pitch.HalfLength, 0);
                int shot = Until(engine, MatchEventType.Shot);
                Assert.That(shot, Is.GreaterThanOrEqualTo(0));
                engine.SceneRun(3);
                var outcome = engine.Events[shot].Outcome;
                if (outcome == EventOutcome.Scored || outcome == EventOutcome.OnTarget || outcome == EventOutcome.Woodwork && engine.HomeGoals > 0) count++;
            }
            return count;
        }

        [Test]
        public void FinishingLongShotsAndPressureDecideWhetherTheShotIsOnTarget()
        {
            int poor = OnTarget(PlayerAttribute.Finishing, 5, 390, false), fine = OnTarget(PlayerAttribute.Finishing, 19, 390, false);
            int poorLong = OnTarget(PlayerAttribute.LongShots, 5, 270, false), fineLong = OnTarget(PlayerAttribute.LongShots, 19, 270, false);
            int pressed = OnTarget(PlayerAttribute.Finishing, 12, 390, true), free = OnTarget(PlayerAttribute.Finishing, 12, 390, false);
            TestContext.Progress.WriteLine($"Schüsse aufs leere Tor von 200: aus 14 m mit Abschluss 5 {poor}, 19 {fine}; aus 26 m mit Weitschuss 5 {poorLong}, 19 {fineLong}; aus 14 m frei {free}, bedrängt {pressed}");
            Assert.That(fine, Is.GreaterThan(poor + 15));
            Assert.That(fineLong, Is.GreaterThan(poorLong + 15));
            Assert.That(pressed, Is.LessThan(free));
            Assert.That(OnTarget(PlayerAttribute.LongShots, 5, 390, false), Is.EqualTo(free), "Im Strafraum zählt Abschluss, nicht Weitschuss");
        }

        [Test]
        public void APlayerTurnsBeforeHePlaysAgainstHisBodyPosition()
        {
            // Rechenschritte bis zum Abspiel und Drehung des Körpers bis dahin, wenn das Ziel vorn, seitlich oder im Rücken liegt.
            static (int Ticks, double Turned) Wait(int dx, int dy)
            {
                var engine = Solo(2);
                var actor = Player(engine, 0, 6);
                int start = engine.Tick, facing = actor.Facing;
                Force(engine, actor, PlanKind.Pass, engine.Ball.X + dx * M, engine.Ball.Y + dy * M);
                int pass = Until(engine, MatchEventType.Pass);
                Assert.That(pass, Is.GreaterThanOrEqualTo(0));
                return (engine.Events[pass].Tick - start, Math.Abs(FixedMath.Turn(facing, actor.Facing)) / Degree);
            }
            var ahead = Wait(20, 0);
            var side = Wait(4, 20);
            var behind = Wait(-20, 2);
            TestContext.Progress.WriteLine($"Rechenschritte bis zum Abspiel und Drehung: Ziel vorn {ahead.Ticks} / {ahead.Turned:0}°, seitlich {side.Ticks} / {side.Turned:0}°, im Rücken {behind.Ticks} / {behind.Turned:0}°");
            Assert.That(ahead.Ticks, Is.LessThanOrEqualTo(2));
            Assert.That(side.Ticks, Is.LessThanOrEqualTo(2), "Bis zu einer Vierteldrehung spielt er sofort");
            Assert.That(behind.Ticks, Is.GreaterThan(ahead.Ticks + 3), "Erst aufdrehen, dann spielen");
            Assert.That(behind.Turned, Is.GreaterThan(60));
            Assert.That(behind.Ticks, Is.LessThanOrEqualTo(MatchKit.Rules.V[(int)P.StrikeWait] + 2), "Nach kurzer Zeit spielt er auch aus schlechter Stellung");
        }

        // Erste Ballannahme eines flachen Zuspiels: mittlerer Fehler, saubere und offene Annahmen.
        private static (double Error, int Clean, int Open, int Count) Touches(int firstTouch, int pace, bool pressed, int seeds = 150)
        {
            long error = 0;
            int clean = 0, open = 0, count = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed, Team(1, MatchKit.One(6, PlayerAttribute.FirstTouch, firstTouch)));
                engine.ScenePlayer(0, 6, 0, 0);
                // Der Empfänger wartet am Ort auf den Ball, damit der Abstand zum Gegner feststeht.
                Player(engine, 0, 6).NextDecision = engine.Tick + 400;
                if (pressed) Statue(engine, 1, 6, 12, 8);
                engine.SceneBall(-100, 0, 0, pace, 0, 0, 0);
                int reception = Until(engine, MatchEventType.Reception, 60, 0);
                if (reception < 0) continue;
                var e = engine.Events[reception];
                error += e.Value;
                count++;
                if (e.Outcome == EventOutcome.Clean) clean++;
                if (e.Detail == 1) open++;
            }
            return (error / (double)Math.Max(1, count), clean, open, count);
        }

        [Test]
        public void FirstTouchPaceAndPressureDecideHowFarTheBallBouncesOff()
        {
            var poor = Touches(5, 9000, false);
            var fine = Touches(19, 9000, false);
            var hard = Touches(12, 16000, false);
            var soft = Touches(12, 7000, false);
            var pressed = Touches(12, 9000, true);
            var free = Touches(12, 9000, false);
            TestContext.Progress.WriteLine($"Ballannahme, Abprall in mm/s und saubere Annahmen von 150: Ballannahme 5 {poor.Error:0} / {poor.Clean}, 19 {fine.Error:0} / {fine.Clean}; "
                + $"scharfes Zuspiel {hard.Error:0}, weiches {soft.Error:0}; bedrängt {pressed.Error:0}, frei {free.Error:0}; "
                + $"offene Annahmen: Ballannahme 5 {poor.Open}, 19 {fine.Open}, bedrängt {pressed.Open}");
            Assert.That(poor.Count, Is.GreaterThan(140));
            Assert.That(fine.Error, Is.LessThan(poor.Error * 0.7));
            Assert.That(fine.Clean, Is.GreaterThan(poor.Clean));
            Assert.That(hard.Error, Is.GreaterThan(soft.Error));
            Assert.That(pressed.Error, Is.GreaterThan(free.Error));
            // Offene Stellung (ME-21): Nur mit Raum, und mit guter Ballannahme häufiger.
            Assert.That(fine.Open, Is.GreaterThan(poor.Open + 20));
            Assert.That(pressed.Open, Is.EqualTo(0));
        }

        // Lauf mit Ball in den freien Raum: Raumgewinn, Zahl der Berührungen und grösster Abstand des Balls.
        private static (double Gain, double Touches, double Gap) Carry(int dribbling, int seeds = 40)
        {
            long gain = 0, gap = 0;
            int touches = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = Solo(seed, MatchKit.One(6, PlayerAttribute.Dribbling, dribbling));
                engine.ScenePlayer(1, 0, 515, 0);
                var actor = Player(engine, 0, 6);
                int startX = actor.X, last = 0, widest = 0;
                for (int t = 0; t < 4 * Pitch.TicksPerSecond && engine.Owner == actor.Index; t++)
                {
                    engine.Step();
                    int pace = engine.Ball.GroundSpeed;
                    // Eine Berührung beschleunigt den Ball neu.
                    if (pace > last + 200) touches++;
                    last = pace;
                    widest = Math.Max(widest, FixedMath.Length(engine.Ball.X - actor.X, engine.Ball.Y - actor.Y));
                }
                gain += actor.X - startX;
                gap += widest;
            }
            return (gain / (double)seeds / M, touches / (double)seeds, gap / (double)seeds / M);
        }

        [Test]
        public void EveryTouchReleasesTheBallAndDribblingKeepsItCloseAtHigherPace()
        {
            var poor = Carry(5);
            var fine = Carry(19);
            TestContext.Progress.WriteLine($"Lauf mit Ball über 4 s: Dribbling 5 {poor.Gain:0.0} m, {poor.Touches:0.0} Berührungen, Ball bis {poor.Gap:0.00} m weg; "
                + $"Dribbling 19 {fine.Gain:0.0} m, {fine.Touches:0.0} Berührungen, Ball bis {fine.Gap:0.00} m weg");
            Assert.That(poor.Touches, Is.GreaterThan(4), "Der Ball wird in Berührungen geführt");
            Assert.That(poor.Gap, Is.GreaterThan(0.8), "Zwischen den Berührungen rollt der Ball frei");
            Assert.That(fine.Gap, Is.LessThan(poor.Gap), "Gutes Dribbling hält den Ball enger");
            Assert.That(fine.Gain, Is.GreaterThan(poor.Gain + 1), "Gutes Dribbling ist mit Ball schneller");
        }

        // Rempler eines Gegners gegen den Ballführenden: gewonnene und alle Körperduelle.
        private static (int Won, int Duels) Shoulder(Func<int, PlayerProfile, PlayerProfile>? owner, Func<int, PlayerProfile, PlayerProfile>? foe, int seeds = 300)
        {
            int won = 0, duels = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed, Team(1, owner), Team(2, foe));
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(1, 6, 2, 4);
                engine.SceneOwner(0, 6);
                Player(engine, 0, 6).NextDecision = engine.Tick + 400;
                Player(engine, 1, 6).NextDecision = engine.Tick + 400;
                int from = engine.Events.Count;
                for (int t = 0; t < 6 && engine.Phase == MatchPhase.Play; t++) engine.Step();
                for (int i = from; i < engine.Events.Count; i++)
                {
                    var e = engine.Events[i];
                    if (e.Type != MatchEventType.ShoulderDuel || e.Detail != 1) continue;
                    duels++;
                    if (e.Outcome == EventOutcome.Won) won++;
                    break;
                }
            }
            return (won, duels);
        }

        [Test]
        public void StrengthAndBalanceDecideTheShoulderDuel()
        {
            var even = Shoulder(null, null);
            var strongFoe = Shoulder(MatchKit.One(6, PlayerAttribute.Strength, 5), MatchKit.One(6, PlayerAttribute.Strength, 19));
            var strongOwner = Shoulder(MatchKit.One(6, PlayerAttribute.Strength, 19), MatchKit.One(6, PlayerAttribute.Strength, 5));
            var steady = Shoulder(MatchKit.One(6, PlayerAttribute.Balance, 20), null);
            var shaky = Shoulder(MatchKit.One(6, PlayerAttribute.Balance, 3), null);
            TestContext.Progress.WriteLine($"Rempler gegen den Ballführenden, gewonnen von allen: gleich stark {even.Won}/{even.Duels}, Gegner kräftiger {strongFoe.Won}/{strongFoe.Duels}, "
                + $"Ballführender kräftiger {strongOwner.Won}/{strongOwner.Duels}, Balance 20 {steady.Won}/{steady.Duels}, Balance 3 {shaky.Won}/{shaky.Duels}");
            Assert.That(even.Duels, Is.GreaterThan(200), "Körperkontakt führt zum Duell");
            Assert.That(strongFoe.Won * 100 / strongFoe.Duels, Is.GreaterThan(even.Won * 100 / even.Duels + 15));
            Assert.That(strongOwner.Won * 100 / strongOwner.Duels, Is.LessThan(even.Won * 100 / even.Duels));
            Assert.That(steady.Won * 100 / steady.Duels, Is.LessThan(shaky.Won * 100 / shaky.Duels - 10));
        }

        // Hoher Ball zwischen zwei stehende Spieler. Liefert, wie oft der Spieler der Heimelf zuerst am Ball ist.
        private static (int Home, int Total) Aerial(Func<int, PlayerProfile, PlayerProfile>? home, Func<int, PlayerProfile, PlayerProfile>? away,
            int homeGap = 4, int awayGap = 4, int seeds = 200)
        {
            int first = 0, total = 0;
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed, Team(1, home), Team(2, away));
                engine.ScenePlayer(0, 6, -homeGap, 0);
                engine.ScenePlayer(1, 6, awayGap, 0);
                Player(engine, 0, 6).NextDecision = engine.Tick + 400;
                Player(engine, 1, 6).NextDecision = engine.Tick + 400;
                // Die Fallhöhe wechselt, damit der Ball die Kopfhöhe nicht immer im selben Rechenschritt erreicht.
                engine.SceneBall(0, 0, 50 + (int)(seed % 20), 0, 0, 0);
                for (int t = 0; t < 40 && engine.LastTouch < 0 && engine.Phase == MatchPhase.Play; t++) engine.Step();
                if (engine.LastTouch < 0) continue;
                total++;
                if (engine.LastTouch < Away) first++;
            }
            return (first, total);
        }

        [Test]
        public void JumpingTimingPositionBraveryAndStrengthDecideTheAerialDuel()
        {
            var even = Aerial(null, null);
            var leaper = Aerial(MatchKit.One(6, PlayerAttribute.Jumping, 19), null);
            var grounded = Aerial(MatchKit.One(6, PlayerAttribute.Jumping, 5), null);
            var closer = Aerial(null, null, 2, 8);
            var brave = Aerial(MatchKit.One(6, PlayerAttribute.Bravery, 20), MatchKit.One(6, PlayerAttribute.Bravery, 3));
            var timed = Aerial(MatchKit.One(6, PlayerAttribute.Anticipation, 20), MatchKit.One(6, PlayerAttribute.Anticipation, 3));
            var strong = Aerial(MatchKit.One(6, PlayerAttribute.Strength, 20), MatchKit.One(6, PlayerAttribute.Strength, 3));
            TestContext.Progress.WriteLine($"Hoher Ball zwischen zwei Spieler, Heimspieler zuerst am Ball: gleichwertig {even.Home}/{even.Total}, Sprungkraft 19 {leaper.Home}/{leaper.Total}, "
                + $"Sprungkraft 5 {grounded.Home}/{grounded.Total}, näher am Ball {closer.Home}/{closer.Total}, mutiger {brave.Home}/{brave.Total}, "
                + $"besseres Timing {timed.Home}/{timed.Total}, kräftiger {strong.Home}/{strong.Total}");
            Assert.That(even.Total, Is.GreaterThan(150));
            Assert.That(even.Home * 100 / even.Total, Is.InRange(35, 65));
            Assert.That(leaper.Home * 100 / leaper.Total, Is.GreaterThan(75));
            Assert.That(grounded.Home * 100 / grounded.Total, Is.LessThan(25));
            Assert.That(closer.Home * 100 / closer.Total, Is.GreaterThan(60));
            Assert.That(brave.Home * 100 / brave.Total, Is.GreaterThan(even.Home * 100 / even.Total + 5));
            Assert.That(timed.Home * 100 / timed.Total, Is.GreaterThan(60));
            Assert.That(strong.Home * 100 / strong.Total, Is.GreaterThan(60));
        }

        [Test]
        public void AnAerialDuelIsLoggedWhenBothPlayersReachTheBall()
        {
            int duels = 0;
            foreach (var match in MatchKit.Sample) duels += match.Count(MatchEventType.AerialDuel);
            TestContext.Progress.WriteLine($"Luftduelle in acht Partien: {duels}");
            Assert.That(duels, Is.GreaterThan(40));
        }

        // Ausgang des ersten Zweikampfs, wenn ein Ballführender auf einen Verteidiger zuläuft.
        private static int[] Tackles(Func<int, PlayerProfile, PlayerProfile>? carrier, Func<int, PlayerProfile, PlayerProfile>? defender,
            int hardness = 1, int seeds = 400)
        {
            // Sauber, abgefälscht, Foul, verfehlt, davon Grätschen.
            var result = new int[5];
            var orders = TeamInstructions.Balanced.With(Instruction.TackleHardness, hardness);
            for (ulong seed = 1; seed <= (ulong)seeds; seed++)
            {
                var engine = MatchKit.Scene(seed, Team(1, carrier), Team(2, defender, orders));
                engine.ScenePlayer(0, 6, 0, 0);
                engine.ScenePlayer(1, 6, 60, 0);
                engine.ScenePlayer(1, 0, 515, 0);
                engine.SceneOwner(0, 6);
                int tackle = Until(engine, MatchEventType.Tackle, 8 * Pitch.TicksPerSecond, 1);
                if (tackle < 0) continue;
                var e = engine.Events[tackle];
                result[e.Outcome == EventOutcome.Clean ? 0 : e.Outcome == EventOutcome.Deflected ? 1 : e.Outcome == EventOutcome.Failed ? 2 : 3]++;
                if (e.Detail == 1) result[4]++;
            }
            return result;
        }

        private static string Show(int[] t) => $"sauber {t[0]}, abgefälscht {t[1]}, Foul {t[2]}, verfehlt {t[3]}, Grätschen {t[4]}";

        [Test]
        public void TacklingDribblingAndHardnessDecideTheTackle()
        {
            var reference = Tackles(null, null);
            var poor = Tackles(null, MatchKit.One(6, PlayerAttribute.Tackling, 4));
            var fine = Tackles(null, MatchKit.One(6, PlayerAttribute.Tackling, 20));
            var tricky = Tackles((slot, p) => slot == 6 ? p.With(PlayerAttribute.Dribbling, 20).With(PlayerAttribute.Agility, 20) : p, null);
            var hard = Tackles(null, null, 2);
            var soft = Tackles(null, null, 0);
            TestContext.Progress.WriteLine($"Erster Zweikampf in 400 Szenen. Referenz: {Show(reference)}. Zweikampf 4: {Show(poor)}. Zweikampf 20: {Show(fine)}. "
                + $"Dribbelstarker Gegner: {Show(tricky)}. Hart: {Show(hard)}. Zurückhaltend: {Show(soft)}");
            int Total(int[] t) => t[0] + t[1] + t[2] + t[3];
            Assert.That(Total(reference), Is.GreaterThan(150), "Der Verteidiger stellt den Ballführenden");
            Assert.That(fine[0] * 100 / Total(fine), Is.GreaterThan(poor[0] * 100 / Total(poor) + 3), "Zweikampf erhöht den Anteil sauberer Balleroberungen");
            Assert.That(fine[2] * 100 / Total(fine), Is.LessThan(poor[2] * 100 / Total(poor) - 3), "Zweikampf senkt den Anteil der Fouls");
            Assert.That(tricky[0] * 100 / Total(tricky), Is.LessThan(reference[0] * 100 / Total(reference)), "Dribbling und Beweglichkeit erschweren den Zweikampf");
            Assert.That(hard[4], Is.GreaterThan(soft[4]), "Harte Zweikämpfe: mehr Grätschen");
            Assert.That(hard[2] * 100 / Total(hard), Is.GreaterThan(soft[2] * 100 / Math.Max(1, Total(soft))), "Harte Zweikämpfe: mehr Fouls");
            Assert.That(soft[4], Is.EqualTo(0), "Zurückhaltend wird nicht gegrätscht");
        }

        [Test]
        public void AllTackleOutcomesAndSlidesOccurInMatches()
        {
            var outcomes = new int[4];
            int slides = 0, tactical = 0;
            foreach (var match in MatchKit.Sample)
                foreach (var e in match.Events)
                {
                    if (e.Type == MatchEventType.Foul && (e.Detail & 1) != 0) tactical++;
                    if (e.Type != MatchEventType.Tackle) continue;
                    outcomes[e.Outcome == EventOutcome.Clean ? 0 : e.Outcome == EventOutcome.Deflected ? 1 : e.Outcome == EventOutcome.Failed ? 2 : 3]++;
                    if (e.Detail == 1) slides++;
                }
            TestContext.Progress.WriteLine($"Zweikämpfe in acht Partien: sauber {outcomes[0]}, abgefälscht {outcomes[1]}, Foul {outcomes[2]}, verfehlt {outcomes[3]}, Grätschen {slides}, taktische Fouls {tactical}");
            foreach (int count in outcomes) Assert.That(count, Is.GreaterThan(0));
            Assert.That(slides, Is.GreaterThan(0));
            Assert.That(outcomes[0], Is.GreaterThan(outcomes[2]), "Mehr saubere Balleroberungen als Fouls");
        }
    }
}
