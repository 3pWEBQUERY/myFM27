using System;

namespace FootballLegacy.Simulation.Match
{
    [Flags]
    internal enum BallContact
    {
        None = 0, Bounce = 1, Post = 2, Bar = 4, Goal = 8, OverGoalLine = 16, OverTouchLine = 32
    }

    public sealed partial class MatchRules
    {
        internal int Gravity, BallDrag, SpinDecay, RollThreshold, FrameRestitution, BodyRestitution;
        internal int PoorScatter, PoorBobble, PoorBobbleLift;
        internal int[] RollFriction, BounceRestitution, BounceKeep;

        private void LoadBall()
        {
            Gravity = One("Gravity", 100, 2000);
            BallDrag = One("BallDrag", 100_000, 100_000_000);
            SpinDecay = One("SpinDecay", 0, 1000);
            RollFriction = Take("RollFriction", 3, 1, 1000);
            BounceRestitution = Take("BounceRestitution", 3, 0, 950);
            BounceKeep = Take("BounceKeep", 3, 0, 1000);
            RollThreshold = One("RollThreshold", 1, 5000);
            FrameRestitution = One("FrameRestitution", 0, 1000);
            BodyRestitution = One("BodyRestitution", 0, 1000);
            PoorScatter = One("PoorScatter", 0, 8000);
            PoorBobble = One("PoorBobble", 0, 1000);
            PoorBobbleLift = One("PoorBobbleLift", 0, 5000);
        }
    }

    // Der Ball als freier Körper (ME-30). X und Y sind der Mittelpunkt, Z ist die Höhe der Unterseite
    // über dem Rasen. Ein Tor fällt nur, wenn der ganze Ball die Linie zwischen den Pfosten und unter
    // der Latte überquert (ME-01).
    internal sealed class Ball
    {
        private const int SubStep = 800;
        private const int FrameZone = 3 * Pitch.Metre;
        internal int X, Y, Z, VX, VY, VZ;
        // Effet in Promille des grössten Auftriebs: SpinSide lenkt in Flugrichtung gesehen nach rechts (positiv) oder links,
        // SpinTop hebt (positiv, Rückwärtsdrall) oder senkt (negativ, Vorwärtsdrall) die Bahn.
        internal int SpinSide, SpinTop;
        // Seite des Tors nach einem Kontakt mit Goal oder OverGoalLine: +1 bei x > 0, sonst -1.
        internal int Side;

        internal bool OnGround => Z == 0 && VZ == 0;
        internal int Speed => FixedMath.Sqrt((long)VX * VX + (long)VY * VY + (long)VZ * VZ);
        internal int GroundSpeed => FixedMath.Length(VX, VY);

        internal void CopyFrom(Ball other)
        {
            (X, Y, Z, VX, VY, VZ) = (other.X, other.Y, other.Z, other.VX, other.VY, other.VZ);
            (SpinSide, SpinTop, Side) = (other.SpinSide, other.SpinTop, other.Side);
        }

        internal void Place(int x, int y)
        {
            (X, Y, Z, VX, VY, VZ, SpinSide, SpinTop) = (x, y, 0, 0, 0, 0, 0, 0);
        }

        internal void Kick(int vx, int vy, int vz, int spinSide = 0, int spinTop = 0)
        {
            (VX, VY, VZ) = (vx, vy, vz);
            (SpinSide, SpinTop) = (Math.Clamp(spinSide, -1000, 1000), Math.Clamp(spinTop, -1000, 1000));
        }

        // Ein Rechenschritt von 50 ms. Ohne Zufallsgenerator entfällt die Streuung des schlechten
        // Platzes. So sagen Spieler die Bahn voraus, ohne den Zufall der Partie zu verbrauchen.
        internal BallContact Step(MatchRules rules, PitchState pitch, SimulationRandom rng)
        {
            var contact = BallContact.None;
            if (OnGround)
            {
                int speed = GroundSpeed;
                int friction = rules.RollFriction[(int)pitch];
                if (speed <= friction) (VX, VY) = (0, 0);
                else
                {
                    long drag = (long)speed * speed / rules.BallDrag + friction;
                    if (drag >= speed) (VX, VY) = (0, 0);
                    else
                    {
                        VX = (int)(VX * (speed - drag) / speed);
                        VY = (int)(VY * (speed - drag) / speed);
                    }
                    if (rng != null && pitch == PitchState.Poor && speed > 2000 && rng.NextInt(0, 1000) < rules.PoorBobble)
                    {
                        VZ = rng.NextInt(rules.PoorBobbleLift / 3, rules.PoorBobbleLift + 1);
                        Turn(rng.NextInt(-rules.PoorScatter / 2, rules.PoorScatter / 2 + 1));
                    }
                }
                SpinSide = SpinTop = 0;
            }
            else
            {
                int speed = Speed, ground = GroundSpeed;
                long vx = VX, vy = VY, vz = VZ;
                VX -= (int)(vx * speed / rules.BallDrag);
                VY -= (int)(vy * speed / rules.BallDrag);
                VZ -= (int)(vz * speed / rules.BallDrag) + rules.Gravity;
                if (SpinSide != 0 || SpinTop != 0)
                {
                    // Magnus-Kraft quer zur Flugrichtung, in der Grösse des Luftwiderstands mal Effet.
                    VX -= (int)(vy * speed / rules.BallDrag * SpinSide / 1000);
                    VY += (int)(vx * speed / rules.BallDrag * SpinSide / 1000);
                    VZ += (int)((long)ground * speed / rules.BallDrag * SpinTop / 1000);
                    SpinSide = SpinSide * rules.SpinDecay / 1000;
                    SpinTop = SpinTop * rules.SpinDecay / 1000;
                }
            }

            contact |= Move(rules);
            if ((contact & (BallContact.Goal | BallContact.OverGoalLine | BallContact.OverTouchLine)) != 0) return contact;

            if (Z < 0 || (Z == 0 && VZ < 0))
            {
                Z = 0;
                int rebound = -VZ * rules.BounceRestitution[(int)pitch] / 1000;
                if (rng != null && pitch == PitchState.Poor)
                {
                    rebound = rebound * rng.NextInt(850, 1151) / 1000;
                    Turn(rng.NextInt(-rules.PoorScatter, rules.PoorScatter + 1));
                }
                if (rebound < rules.RollThreshold) VZ = 0;
                else
                {
                    VZ = rebound;
                    VX = VX * rules.BounceKeep[(int)pitch] / 1000;
                    VY = VY * rules.BounceKeep[(int)pitch] / 1000;
                    contact |= BallContact.Bounce;
                }
            }
            return contact;
        }

        private void Turn(int angle)
        {
            int cos = FixedMath.Cos(angle), sin = FixedMath.Sin(angle);
            int vx = (int)(((long)VX * cos - (long)VY * sin) >> 16);
            VY = (int)(((long)VX * sin + (long)VY * cos) >> 16);
            VX = vx;
        }

        // Verschiebt den Ball um seine Geschwindigkeit. Nahe am Torgestänge in kleinen Teilschritten,
        // damit der Ball weder durch Pfosten noch durch die Latte geht.
        private BallContact Move(MatchRules rules)
        {
            int ax = Math.Abs(X);
            bool nearFrame = ax > Pitch.HalfLength - FrameZone - Math.Abs(VX) && Math.Abs(Y) < Pitch.GoalHalfWidth + FrameZone + Math.Abs(VY)
                && Z < Pitch.GoalHeight + FrameZone;
            if (!nearFrame)
            {
                X += VX; Y += VY; Z += VZ;
                return Boundary();
            }
            int steps = Math.Max(1, (Speed + SubStep - 1) / SubStep);
            var contact = BallContact.None;
            for (int i = 0; i < steps; i++)
            {
                int beforeX = X;
                X += VX * (i + 1) / steps - VX * i / steps;
                Y += VY * (i + 1) / steps - VY * i / steps;
                Z += VZ * (i + 1) / steps - VZ * i / steps;
                if (Math.Abs(beforeX) <= Pitch.HalfLength + Pitch.BallRadius)
                    contact |= Frame(rules);
                contact |= Boundary();
                if ((contact & (BallContact.Goal | BallContact.OverGoalLine | BallContact.OverTouchLine)) != 0) break;
                if ((contact & (BallContact.Post | BallContact.Bar)) != 0 && i + 1 < steps)
                {
                    // Nach dem Abprall gilt für den Rest des Schritts die neue Richtung.
                    int rest = steps - i - 1;
                    X += VX * rest / steps; Y += VY * rest / steps; Z += VZ * rest / steps;
                    contact |= Boundary();
                    break;
                }
            }
            return contact;
        }

        private BallContact Boundary()
        {
            if (Math.Abs(X) > Pitch.HalfLength + Pitch.BallRadius)
            {
                Side = X > 0 ? 1 : -1;
                bool inside = Math.Abs(Y) < Pitch.GoalHalfWidth && Z + 2 * Pitch.BallRadius <= Pitch.GoalHeight + Pitch.BallRadius;
                return inside ? BallContact.Goal : BallContact.OverGoalLine;
            }
            return Math.Abs(Y) > Pitch.HalfWidth + Pitch.BallRadius ? BallContact.OverTouchLine : BallContact.None;
        }

        private BallContact Frame(MatchRules rules)
        {
            int side = X > 0 ? 1 : -1;
            int lineX = side * Pitch.HalfLength, centreZ = Z + Pitch.BallRadius, limit = Pitch.BallRadius + Pitch.PostRadius;
            int postY = (Y > 0 ? 1 : -1) * (Pitch.GoalHalfWidth + Pitch.PostRadius);
            int barZ = Pitch.GoalHeight + Pitch.PostRadius;
            if (centreZ <= barZ)
            {
                int dx = X - lineX, dy = Y - postY;
                long distance = (long)dx * dx + (long)dy * dy;
                if (distance < (long)limit * limit)
                {
                    Reflect(ref X, ref Y, ref VX, ref VY, dx, dy, lineX, postY, limit, rules.FrameRestitution);
                    return BallContact.Post;
                }
            }
            if (Math.Abs(Y) <= Pitch.GoalHalfWidth + Pitch.PostRadius)
            {
                int dx = X - lineX, dz = centreZ - barZ;
                long distance = (long)dx * dx + (long)dz * dz;
                if (distance < (long)limit * limit)
                {
                    Reflect(ref X, ref centreZ, ref VX, ref VZ, dx, dz, lineX, barZ, limit, rules.FrameRestitution);
                    Z = centreZ - Pitch.BallRadius;
                    return BallContact.Bar;
                }
            }
            return BallContact.None;
        }

        // Spiegelt die Geschwindigkeit an der Normalen durch die Achse und setzt den Ball auf die Oberfläche.
        private static void Reflect(ref int a, ref int b, ref int va, ref int vb, int da, int db, int axisA, int axisB,
            int limit, int restitution)
        {
            int length = FixedMath.Length(da, db);
            if (length == 0) { da = va > 0 ? -1 : 1; db = 0; length = 1; }
            long along = ((long)va * da + (long)vb * db) / length;
            if (along < 0)
            {
                long change = along * (1000 + restitution) / 1000;
                va -= (int)(change * da / length);
                vb -= (int)(change * db / length);
            }
            a = axisA + (int)((long)da * limit / length);
            b = axisB + (int)((long)db * limit / length);
        }

        // Abprall von einem Körper mit der Normalen (nx, ny) vom Körper zum Ball.
        internal void Deflect(int nx, int ny, int restitution)
        {
            int length = FixedMath.Length(nx, ny);
            if (length == 0) return;
            long along = ((long)VX * nx + (long)VY * ny) / length;
            if (along >= 0) return;
            long change = along * (1000 + restitution) / 1000;
            VX -= (int)(change * nx / length);
            VY -= (int)(change * ny / length);
            SpinSide = SpinTop = 0;
        }
    }
}
