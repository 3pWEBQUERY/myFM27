using System;

namespace FootballLegacy.Simulation
{
    internal enum BallExit : byte { None, LeftGoal, RightGoal, LeftEnd, RightEnd, Touchline }

    internal static class BallPhysics
    {
        private const int Length = 105000, Width = 68000;
        internal const int Radius = 110;
        // Pfosten und Latte haben 120 mm Durchmesser. Angegeben sind die Achsen.
        private const int NearPost = 30280, FarPost = 37720, Bar = 2500, FrameRadius = Radius + 60;
        private const int GravityBefore = 12, GravityAfter = 13;
        internal const int Tick = 65536, MaxSegments = 5;

        // Endpunkt und Geschwindigkeit vor dem nächsten Aufprall.
        internal readonly struct Segment
        {
            private readonly int x, y, z, vx, vy, vz;
            internal readonly int Duration, Remaining;

            internal Segment(MatchBall ball, int duration, int remaining)
            {
                x = ball.X; y = ball.Y; z = ball.Z;
                vx = ball.VX; vy = ball.VY; vz = ball.VZ;
                Duration = duration; Remaining = remaining;
            }

            internal void Apply(MatchBall ball)
            {
                ball.X = x; ball.Y = y; ball.Z = z;
                ball.VX = vx; ball.VY = vy; ball.VZ = vz;
            }
        }

        // Die Projektion zählt vom Ende des Abschnitts rückwärts. Auf derselben
        // Flugbahn lassen sich die Zeitpunkte vor jeder Rundung vergleichen.
        internal static (int DX, int DY, int Height, long Projection, int Divisor) ClosestPoint(
            MatchBall ball, MatchPlayer player, int duration)
        {
            int dx = ball.X - player.X, dy = ball.Y - player.Y;
            int speed2 = ball.VX * ball.VX + ball.VY * ball.VY;
            long travelled = (long)speed2 * duration / Tick;
            long projection = Math.Clamp((long)dx * ball.VX + (long)dy * ball.VY, 0, travelled);
            // Beim Linienübertritt endet der Abschnitt am ersten Millimeter
            // vollständig im Aus. Für Hände und Kopf zählt spätestens der
            // letzte Punkt davor. Querweg, Höhe und Zeit gemeinsam kürzen.
            if (duration > 0)
            {
                if ((ball.X < -Radius || ball.X > Length + Radius) && ball.VX != 0)
                    projection = Math.Max(projection, 1L + (speed2 - 1) / Math.Abs(ball.VX));
                if ((ball.Y < -Radius || ball.Y > Width + Radius) && ball.VY != 0)
                    projection = Math.Max(projection, 1L + (speed2 - 1) / Math.Abs(ball.VY));
            }
            int divisor = Math.Max(1, speed2);
            // Ein Reststück von nur einem Millimeter kann nach dem
            // Aufrunden länger wirken als die abgerundete Projektion des
            // ganzen Abschnitts. Dann gilt dessen Anfang. Die Koordinaten
            // direkt aus der Dauer bestimmen, damit der Millimeter bleibt.
            if (projection > travelled)
                return (dx - Travel(ball.VX, duration), dy - Travel(ball.VY, duration),
                    Math.Max(Radius, ball.Z - Travel(ball.VZ, duration)), travelled, divisor);
            dx -= (int)(ball.VX * projection / divisor);
            dy -= (int)(ball.VY * projection / divisor);
            int height = Math.Max(110, ball.Z - (int)(ball.VZ * projection / divisor));
            return (dx, dy, height, projection, divisor);
        }

        // Ein Schritt dauert 50 ms. Bei einem Aufprall bleibt der Rest des Schritts erhalten.
        internal static BallExit Step(MatchBall ball, PitchSurface surface) =>
            Step(ball, surface, default, out _);

        internal static BallExit Step(MatchBall ball, PitchSurface surface, Span<Segment> path, out int count)
        {
            count = 0;
            int remaining = Tick;
            if (ball.X < -Radius) return BallExit.LeftEnd;
            if (ball.X > Length + Radius) return BallExit.RightEnd;
            if (ball.Y < -Radius || ball.Y > Width + Radius) return BallExit.Touchline;

            ball.Z = Math.Max(ball.Z, Radius);
            if (ball.Z == Radius && ball.VZ < 0) Bounce(ball, surface);
            // 9,81 m/s² entsprechen rund 25 mm pro Schritt im Quadrat.
            if (ball.Z > Radius || ball.VZ > 0) ball.VZ -= GravityBefore;
            for (int contact = 0; contact < MaxSegments && remaining > 0; contact++)
            {
                var hit = new Hit { Time = remaining };
                int x = ball.X + Travel(ball.VX, remaining);
                int y = ball.Y + Travel(ball.VY, remaining);
                int z = ball.Z + Travel(ball.VZ, remaining);
                if (x < -Radius) hit.Line(-Radius - 1 - ball.X, ball.VX, BallExit.LeftEnd);
                if (x > Length + Radius) hit.Line(Length + Radius + 1 - ball.X, ball.VX, BallExit.RightEnd);
                if (y < -Radius) hit.Line(-Radius - 1 - ball.Y, ball.VY, BallExit.Touchline);
                if (y > Width + Radius) hit.Line(Width + Radius + 1 - ball.Y, ball.VY, BallExit.Touchline);
                if (z <= Radius && ball.VZ < 0) hit.Floor(ball);
                if (Math.Min(x, ball.X) <= FrameRadius) hit.Frame(ball, 0);
                if (Math.Max(x, ball.X) >= Length - FrameRadius) hit.Frame(ball, Length);

                ball.X += Travel(ball.VX, hit.Time);
                ball.Y += Travel(ball.VY, hit.Time);
                ball.Z += Travel(ball.VZ, hit.Time);
                remaining -= hit.Time;
                // Die Parade liegt auf der soeben durchlaufenen Flugbahn.
                // Aufprall, Luftwiderstand und Effet ändern erst den folgenden Weg.
                if (!path.IsEmpty)
                    path[count++] = new Segment(ball, hit.Time, remaining);
                if (hit.Exit != BallExit.None)
                {
                    if (hit.Exit == BallExit.Touchline || Math.Abs(ball.Y - Width / 2) >= 3660 || ball.Z >= 2440)
                        return hit.Exit;
                    return hit.Exit == BallExit.LeftEnd ? BallExit.LeftGoal : BallExit.RightGoal;
                }
                if (hit.Ground) Bounce(ball, surface);
                else if (hit.FrameContact) Reflect(ball, hit.X, hit.Y, hit.Z, 73);
            }

            ApplyResistanceAndSpin(ball, surface);
            if (ball.Z > Radius || ball.VZ > 0) ball.VZ -= GravityAfter;
            return BallExit.None;
        }

        // Der Kontaktschritt wurde bereits vollständig berechnet. Nur für die
        // Statistik lassen wir den Ball ab diesem Endzustand ohne Spieler laufen.
        internal static bool WouldEnterGoal(Segment end, int spin, BallExit exit, PitchSurface surface, BallExit goal)
        {
            if (exit != BallExit.None) return exit == goal;
            var flight = new MatchBall { Spin = spin };
            end.Apply(flight);
            while (flight.VX != 0 || flight.VY != 0 || flight.VZ != 0 || flight.Z > Radius)
            {
                exit = Step(flight, surface);
                if (exit != BallExit.None) return exit == goal;
            }
            return false;
        }

        private static void Bounce(MatchBall ball, PitchSurface surface)
        {
            ball.Z = Radius;
            int rebound = surface == PitchSurface.Dry ? 56 : surface == PitchSurface.Wet ? 44 : 34;
            int slide = surface == PitchSurface.Dry ? 85 : surface == PitchSurface.Wet ? 93 : 75;
            ball.VZ = -ball.VZ * rebound / 100;
            if (ball.VZ < 32) ball.VZ = 0;
            ball.VX = ball.VX * slide / 100;
            ball.VY = ball.VY * slide / 100;
        }

        private static int AirDrag(int speed, int vertical) =>
            Math.Min(900, (vertical == 0 ? speed : MatchMath.Length(speed, vertical)) / 70);

        // Der Vollspann soll vor der Ausführungsstreuung die anvisierte
        // Höhe erreichen. Flug ohne Kontakte mit derselben Schwerkraft und
        // demselben Widerstand wie beim tatsächlichen Ball vorrechnen.
        internal static int InstepLift(int distance, int speed, int rise, int lift)
        {
            if (distance <= 0) throw new ArgumentOutOfRangeException(nameof(distance));
            if (speed <= 0) throw new ArgumentOutOfRangeException(nameof(speed));
            for (int pass = 0; pass < 2; pass++)
            {
                int x = distance, vx = speed, z = 0, vz = lift;
                while (x > vx)
                {
                    vz -= GravityBefore;
                    z += vz;
                    x -= vx;
                    int drag = AirDrag(vx, vz);
                    vx -= vx * drag / 1000;
                    vz -= vz * drag / 1000 + GravityAfter;
                }
                z += (vz - GravityBefore) * x / vx;
                // Der Widerstand bremst beide Achsen. Die nötige
                // Steigungsänderung ist näherungsweise der Höhenfehler
                // geteilt durch die Entfernung. Einmal nachführen.
                lift += (int)((long)(rise - z) * speed / distance);
            }
            return lift;
        }

        // Die Eckflanke fliegt diagonal. Beide gerundeten Komponenten und
        // den Widerstand des freien Flugs bis zur Zielebene vorrechnen.
        // Unterhalb des Bodens weiterrechnen, damit ein zu kurzer Versuch
        // den Höhenfehler liefert und kein Abpraller die Messung verfälscht.
        internal static int CornerLift(int dx, int dy, int speed, int rise, int lift)
        {
            int distance = MatchMath.Length(dx, dy);
            if (distance == 0 || speed <= 0) throw new ArgumentOutOfRangeException();
            int vx = dx * 1000 / distance * speed / 1000;
            int vy = dy * 1000 / distance * speed / 1000;
            var flight = new MatchBall();
            // Bei den längsten Eckwegen (41,5 m) braucht die Näherung
            // mehr Iterationen als beim schnelleren Vollspann.
            for (int pass = 0; pass < 5; pass++)
            {
                var (_, z) = FreeFlight(flight, vx, vy, lift, 0, dx, dy);
                int correction = (int)((long)(rise - z) * speed / distance);
                if (correction == 0) break;
                lift += correction;
            }
            return lift;
        }

        // Kein Kontakt, Boden oder Torrahmen während der Zielberechnung.
        // Der Querfehler ist die Abweichung vom Ziel in Promille der Strecke.
        internal static (int Across, int Height) FreeFlight(MatchBall flight,
            int vx, int vy, int lift, int spin, int dx, int dy)
        {
            // Für den Luftwiderstand muss der Probe-Ball in der Luft sein.
            flight.Z = Radius + 1;
            flight.VX = vx; flight.VY = vy; flight.VZ = lift; flight.Spin = spin;
            long squared = (long)dx * dx + (long)dy * dy;
            long remaining = squared, across = 0;
            int z = 0;
            while (true)
            {
                long progress = (long)flight.VX * dx + (long)flight.VY * dy;
                if (progress <= 0) throw new InvalidOperationException("Ziel ausser Reichweite.");
                long turn = (long)flight.VY * dx - (long)flight.VX * dy;
                flight.VZ -= GravityBefore;
                if (remaining <= progress)
                {
                    z += (int)(flight.VZ * remaining / progress);
                    across += turn * remaining / progress;
                    return ((int)(across * 1000 / squared), z);
                }
                remaining -= progress;
                across += turn;
                z += flight.VZ;
                ApplyResistanceAndSpin(flight, PitchSurface.Dry);
                flight.VZ -= GravityAfter;
            }
        }

        private static void ApplyResistanceAndSpin(MatchBall ball, PitchSurface surface)
        {
            int speed = MatchMath.Length(ball.VX, ball.VY);
            // Luftwiderstand proportional zum Quadrat der Geschwindigkeit.
            int drag = AirDrag(speed, ball.VZ);
            ball.VZ -= drag * ball.VZ / 1000;
            int spin = ball.Spin;
            ball.Spin -= Math.Sign(spin);
            if (speed == 0) return;
            int friction = 0;
            if (ball.Z == Radius && ball.VZ == 0)
                friction = surface == PitchSurface.Wet ? 3 : surface == PitchSurface.Dry ? 5 : 8;
            int next = Math.Max(0, speed - speed * drag / 1000 - friction);
            int vx = ball.VX * next / speed;
            int vy = ball.VY * next / speed;
            ball.VX = vx - vy * spin / 1000;
            ball.VY = vy + vx * spin / 1000;
        }

        // Die Normale zeigt vom Körper zum Ball. Der tangentiale Anteil bleibt erhalten.
        internal static void Deflect(MatchBall ball, int normalX, int normalY, int restitutionPercent)
        {
            if (restitutionPercent < 0 || restitutionPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(restitutionPercent));
            Reflect(ball, normalX, normalY, 0, restitutionPercent);
        }

        private static void Reflect(MatchBall ball, long x, long y, long z, int restitution)
        {
            long approach = -(ball.VX * x + ball.VY * y + ball.VZ * z);
            if (approach <= 0) return;
            long numerator = approach * (100 + restitution);
            long denominator = 100 * (x * x + y * y + z * z);
            ball.VX += (int)(x * numerator / denominator);
            ball.VY += (int)(y * numerator / denominator);
            ball.VZ += (int)(z * numerator / denominator);
        }

        private static int Travel(int speed, int time) => (int)((long)speed * time / Tick);

        private struct Hit
        {
            internal int Time, X, Y, Z;
            internal bool Ground, FrameContact;
            internal BallExit Exit;

            internal void Line(int distance, int velocity, BallExit exit)
            {
                // Aufrunden, damit auch das letzte Millimeterstück die Linie verlassen hat.
                int speed = Math.Abs(velocity);
                int time = (int)(((long)Math.Abs(distance) * Tick + speed - 1) / speed);
                if (time <= Time) this = new Hit { Time = time, Exit = exit };
            }

            internal void Floor(MatchBall ball)
            {
                int time = (int)((long)(ball.Z - Radius) * Tick / -ball.VZ);
                // Ist der Ball im selben Moment vollständig draussen, endet
                // das Spiel vor dem Rücksprung. Auf der Linie springt er weiter.
                if (time < Time || time == Time && Exit == BallExit.None)
                    this = new Hit { Time = time, Ground = true };
            }

            internal void Frame(MatchBall ball, int end)
            {
                // Zwei endliche Zylinder und die Latte, mit runden Verbindungen an den Ecken.
                int x = ball.X - end;
                int z = ball.Z - Bar;
                int vx = ball.VX, vy = ball.VY, vz = ball.VZ;
                if (Math.Min(z, z + vz) <= 0)
                {
                    Cylinder(ball, x, ball.Y - NearPost, 0, vx, vy, 0, post: true);
                    Cylinder(ball, x, ball.Y - FarPost, 0, vx, vy, 0, post: true);
                }
                if (Math.Min(z, z + vz) <= FrameRadius && Math.Max(z, z + vz) >= -FrameRadius)
                {
                    Cylinder(ball, x, 0, z, vx, 0, vz, bar: true);
                    Cylinder(ball, x, ball.Y - NearPost, z, vx, vy, vz);
                    Cylinder(ball, x, ball.Y - FarPost, z, vx, vy, vz);
                }
            }

            private void Cylinder(MatchBall ball, long x, long y, long z, long vx, long vy, long vz,
                bool post = false, bool bar = false)
            {
                // Zylinder als Kreis in der Ebene quer zur Achse. An den Endpunkten
                // gilt dieselbe Gleichung für die Kugel in allen drei Dimensionen.
                long dot = x * vx + y * vy + z * vz;
                if (dot >= 0) return;
                long speed2 = vx * vx + vy * vy + vz * vz;
                long a = x * vy - y * vx, b = x * vz - z * vx, c = y * vz - z * vy;
                long discriminant = FrameRadius * FrameRadius * speed2 - a * a - b * b - c * c;
                if (discriminant <= 0) return;
                long time = Math.Max(0, (-dot - MatchMath.IntegerRoot(discriminant)) * Tick / speed2);
                if (time > Time) return;
                if (post && ball.Z + Travel(ball.VZ, (int)time) > Bar) return;
                if (bar && Math.Abs(ball.Y + Travel(ball.VY, (int)time) - Width / 2) > FarPost - Width / 2)
                    return;

                this = new Hit
                {
                    Time = (int)time,
                    FrameContact = true,
                    X = (int)(x + vx * time / Tick),
                    Y = (int)(y + vy * time / Tick),
                    Z = (int)(z + vz * time / Tick)
                };
            }
        }
    }
}
