using System;

namespace FootballLegacy.Simulation.Match
{
    public sealed partial class MatchRules
    {
        internal int[] TopSpeed, Acceleration, Turning, SprintRefill, StaminaCost;
        internal int Braking, TurnRate, MoveSideways, MoveBackward, BodyRadius, MissingSkill;
        internal int SprintThreshold, SprintCapacity, SprintRestart, SprintCost, EnergyCapacity;
        internal int FatigueFrom, FatigueSpeed, FatigueSkill, HalfTimeRecovery;

        private void LoadMovement()
        {
            TopSpeed = Take("TopSpeed", 2, 0, 12_000);
            Acceleration = Take("Acceleration", 2, 0, 12_000);
            Braking = One("Braking", 1000, 20_000);
            Turning = Take("Turning", 2, 0, 20_000);
            TurnRate = One("TurnRate", 100, 32_768);
            MoveSideways = One("MoveSideways", 100, 1000);
            MoveBackward = One("MoveBackward", 100, MoveSideways);
            BodyRadius = One("BodyRadius", 100, 1000);
            MissingSkill = One("MissingSkill", 1, 20);
            SprintThreshold = One("SprintThreshold", 500, 990);
            SprintCapacity = One("SprintCapacity", 1000, 10_000_000);
            SprintRefill = Take("SprintRefill", 2, 0, 10_000);
            SprintRestart = One("SprintRestart", 1, 1000);
            StaminaCost = Take("StaminaCost", 2, 0, 5000);
            if (StaminaCost[0] - 20 * StaminaCost[1] <= 0) throw new FormatException("«StaminaCost» muss für jede Ausdauer positiv sein.");
            SprintCost = One("SprintCost", 0, 20);
            EnergyCapacity = One("EnergyCapacity", 1_000_000, 1_000_000_000);
            FatigueFrom = One("FatigueFrom", 0, 999);
            FatigueSpeed = One("FatigueSpeed", 0, 600);
            FatigueSkill = One("FatigueSkill", 0, 2000);
            HalfTimeRecovery = One("HalfTimeRecovery", 0, 1000);
        }
    }

    // Ein Spieler auf dem Feld. Ort in Zwanzigstel Millimetern, Tempo in mm/s, Blickrichtung des
    // Körpers in 65536 Teilen des Vollkreises.
    internal sealed partial class Actor
    {
        internal const int Walk = 220, Jog = 420, Run = 700, Sprint = 1000;
        internal readonly MatchSquadPlayer Player;
        internal readonly PlayerProfile Profile;
        internal readonly int Team;
        internal readonly int Mass;
        private readonly int[] skills = new int[(int)PlayerAttribute.SavingPenalties + 1];
        private readonly int baseSpeed, accelTick, turnTick, staminaCost, sprintRefill;

        internal int X, Y, VX, VY, Facing;
        internal int TargetX, TargetY, Effort = Jog;
        internal bool FacePoint;
        internal int FaceX, FaceY;
        // Zustand der Kondition: Sprintreserve und Ausdauerspeicher.
        internal int SprintReserve, Energy, Tired, TopSpeedNow;
        internal bool Winded;
        internal long Distance;
        internal int Sprints, SprintTicks;

        internal Actor(MatchRules rules, MatchSquadPlayer player, int team)
        {
            (Player, Profile, Team) = (player, player.Profile, team);
            for (var skill = PlayerAttribute.FirstTouch; skill <= PlayerAttribute.SavingPenalties; skill++)
                skills[(int)skill] = Profile.HasAttribute(skill) ? Profile.Attribute(skill) : rules.MissingSkill;
            Mass = Profile.WeightKg;
            baseSpeed = rules.TopSpeed[0] + rules.TopSpeed[1] * Skill(PlayerAttribute.Pace);
            accelTick = (rules.Acceleration[0] + rules.Acceleration[1] * Skill(PlayerAttribute.Acceleration)) / Pitch.TicksPerSecond;
            turnTick = (rules.Turning[0] + rules.Turning[1] * Skill(PlayerAttribute.Agility)) / Pitch.TicksPerSecond;
            staminaCost = rules.StaminaCost[0] - rules.StaminaCost[1] * Skill(PlayerAttribute.Stamina);
            sprintRefill = rules.SprintRefill[0] + rules.SprintRefill[1] * Skill(PlayerAttribute.SprintRecovery);
            SprintReserve = rules.SprintCapacity;
            int start = Math.Clamp(Profile.Condition * 10 - Profile.AccumulatedFatigue * 2, 100, 1000);
            Energy = (int)((long)rules.EnergyCapacity * start / 1000);
            Refresh(rules);
        }

        internal int Skill(PlayerAttribute attribute) => skills[(int)attribute];
        internal int Speed => FixedMath.Length(VX, VY);

        internal void Place(int x, int y, int facing)
        {
            (X, Y, VX, VY, Facing, TargetX, TargetY) = (x, y, 0, 0, facing & 0xffff, x, y);
        }

        internal void MoveTo(int x, int y, int effort)
        {
            (TargetX, TargetY, Effort) = (x, y, effort);
        }

        // Körper zu einem Punkt drehen, zum Beispiel zum Ball. Ohne Punkt folgt der Körper dem Lauf.
        internal void Watch(int x, int y) => (FacePoint, FaceX, FaceY) = (true, x, y);
        internal void WatchRun() => FacePoint = false;

        // Müdigkeit aus dem Ausdauerspeicher: 0 frisch, 1000 leer. Sie senkt das Höchsttempo.
        internal void Refresh(MatchRules rules)
        {
            int used = 1000 - (int)((long)Energy * 1000 / rules.EnergyCapacity);
            Tired = used <= rules.FatigueFrom ? 0 : (used - rules.FatigueFrom) * 1000 / (1000 - rules.FatigueFrom);
            TopSpeedNow = baseSpeed * (1000 - Tired * rules.FatigueSpeed / 1000) / 1000;
        }

        // Streuung einer Ausführung in Promille: Müdigkeit erhöht sie.
        internal int FatigueScatter(MatchRules rules) => 1000 + Tired * rules.FatigueSkill / 1000;

        internal void Rest(MatchRules rules, int permille)
        {
            Energy = (int)Math.Min(rules.EnergyCapacity, Energy + (long)rules.EnergyCapacity * permille / 1000);
            SprintReserve = rules.SprintCapacity;
            Winded = false;
            Refresh(rules);
        }

        // Ein Rechenschritt der Bewegung (ME-20): Beschleunigung nimmt mit dem Tempo ab, Bremsen und
        // Querbeschleunigung sind begrenzt. Daraus folgt ein Wendekreis, der mit dem Tempo wächst.
        internal void Move(MatchRules rules)
        {
            int dx = TargetX - X, dy = TargetY - Y;
            int distance = FixedMath.Length(dx, dy);
            int speed = Speed;
            int brakeTick = rules.Braking / Pitch.TicksPerSecond;
            if (distance <= 1500 && speed <= 2 * brakeTick)
            {
                (X, Y, VX, VY) = (TargetX, TargetY, 0, 0);
                Turn(rules, speed, distance, 0);
                Tally(rules, 0);
                return;
            }

            int effort = Winded && Effort > rules.SprintThreshold ? rules.SprintThreshold : Effort;
            int limit = TopSpeedNow * effort / 1000 * SpeedCap / 1000;
            int direction = distance > 0 ? FixedMath.Atan2(dy, dx) : Facing;
            int off = Math.Abs(FixedMath.Turn(Facing, direction));
            // Seitwärts und rückwärts ist ein Spieler langsamer als in Blickrichtung.
            int ease = off <= 8192 ? 1000
                : off <= 16384 ? 1000 - (1000 - rules.MoveSideways) * (off - 8192) / 8192
                : off <= 24576 ? rules.MoveSideways - (rules.MoveSideways - rules.MoveBackward) * (off - 16384) / 8192
                : rules.MoveBackward;
            limit = limit * ease / 1000;
            int stop = FixedMath.Sqrt(2L * rules.Braking * (distance / 20)) * 9 / 10;
            int want = Math.Min(limit, stop);
            int wantX = distance > 0 ? (int)((long)dx * want / distance) : 0;
            int wantY = distance > 0 ? (int)((long)dy * want / distance) : 0;
            // Auch der Antritt ist gegen die Blickrichtung schwächer: Wer verkehrt steht, muss erst aufdrehen.
            int gain = speed >= TopSpeedNow ? 0 : (int)((long)accelTick * (TopSpeedNow - speed) / TopSpeedNow * ease / 1000);

            if (speed < 400)
            {
                int cx = wantX - VX, cy = wantY - VY;
                int change = FixedMath.Length(cx, cy);
                int cap = Math.Max(gain, brakeTick / 2);
                if (change > cap) { cx = (int)((long)cx * cap / change); cy = (int)((long)cy * cap / change); }
                VX += cx; VY += cy;
            }
            else
            {
                long along = ((long)(wantX - VX) * VX + (long)(wantY - VY) * VY) / speed;
                long across = ((long)(wantY - VY) * VX - (long)(wantX - VX) * VY) / speed;
                along = Math.Clamp(along, -brakeTick, gain);
                across = Math.Clamp(across, -turnTick, turnTick);
                int vx = VX + (int)((along * VX - across * VY) / speed);
                VY += (int)((along * VY + across * VX) / speed);
                VX = vx;
            }
            int now = Speed;
            int ceiling = Math.Max(limit, speed - brakeTick);
            if (now > ceiling && now > 0)
            {
                VX = (int)((long)VX * ceiling / now);
                VY = (int)((long)VY * ceiling / now);
                now = ceiling;
            }
            X += VX; Y += VY;
            Turn(rules, now, distance, direction);
            Tally(rules, now);
        }

        private void Turn(MatchRules rules, int speed, int distance, int direction)
        {
            int wanted = FacePoint ? FixedMath.Atan2(FaceY - Y, FaceX - X)
                : speed > 600 ? FixedMath.Atan2(VY, VX)
                : distance > 3000 ? direction : Facing;
            int top = Math.Max(1, 2 * TopSpeedNow);
            int rate = rules.TurnRate * Math.Max(top / 4, top - speed) / top;
            Facing = (Facing + Math.Clamp(FixedMath.Turn(Facing, wanted), -rate, rate)) & 0xffff;
        }

        private void Tally(MatchRules rules, int speed)
        {
            Distance += speed;
            int threshold = baseSpeed * rules.SprintThreshold / 1000;
            long cost = (long)speed * staminaCost;
            if (speed > threshold)
            {
                SprintReserve -= speed - threshold;
                cost += (long)(speed - threshold) * staminaCost * rules.SprintCost;
                if (SprintReserve <= 0) { SprintReserve = 0; Winded = true; }
                if (++SprintTicks == Pitch.TicksPerSecond) Sprints++;
            }
            else
            {
                SprintTicks = 0;
                SprintReserve = Math.Min(rules.SprintCapacity, SprintReserve + sprintRefill);
                if (Winded && SprintReserve >= (long)rules.SprintCapacity * rules.SprintRestart / 1000) Winded = false;
            }
            Energy = (int)Math.Max(0, Energy - cost / 1000);
        }

        // Zwei Körper können nicht am selben Ort stehen. Der schwerere weicht weniger, und die
        // Annäherung endet mit gemeinsamem Tempo entlang der Verbindungslinie.
        internal static bool Separate(Actor a, Actor b, int minimum)
        {
            int dx = b.X - a.X, dy = b.Y - a.Y;
            if (dx >= minimum || dx <= -minimum || dy >= minimum || dy <= -minimum) return false;
            long square = (long)dx * dx + (long)dy * dy;
            if (square >= (long)minimum * minimum) return false;
            int distance = FixedMath.Sqrt(square);
            if (distance == 0) { dx = 1; dy = 0; distance = 1; }
            int overlap = minimum - distance, total = a.Mass + b.Mass;
            int shareA = overlap * b.Mass / total, shareB = overlap - shareA;
            a.X -= (int)((long)dx * shareA / distance); a.Y -= (int)((long)dy * shareA / distance);
            b.X += (int)((long)dx * shareB / distance); b.Y += (int)((long)dy * shareB / distance);
            long closing = ((long)(b.VX - a.VX) * dx + (long)(b.VY - a.VY) * dy) / distance;
            if (closing < 0)
            {
                long toA = closing * b.Mass / total, toB = closing - toA;
                a.VX += (int)(toA * dx / distance); a.VY += (int)(toA * dy / distance);
                b.VX -= (int)(toB * dx / distance); b.VY -= (int)(toB * dy / distance);
            }
            return true;
        }
    }
}
