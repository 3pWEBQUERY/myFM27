using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private int reboundAt;
        internal const int GroundBlockRadius = 270;

        // Die Teilstrecken enden an Boden, Torrahmen oder Linie. Ohne
        // Kontakt bleiben Reibung, Effet und Schwerkraft des Schritts erhalten.
        private bool BlockOnPath(int x, int y, int z, ReadOnlySpan<BallPhysics.Segment> path)
        {
            var end = new BallPhysics.Segment(Ball, 0, 0);
            foreach (var segment in path)
            {
                segment.Apply(Ball);
                if (Block(x, y, z, precise: true)) return true;
                x = Ball.X; y = Ball.Y; z = Ball.Z;
            }
            end.Apply(Ball);
            return false;
        }

        // Vor den Handschuhen kann noch ein Feldspieler im Flugweg
        // stehen. Den Weg genau am möglichen Kontakt des Keepers kappen.
        // Ohne früheren Block bleibt auch der Zufallszustand unverändert.
        private bool BlockBeforeSave(int x, int y, int z, MatchPlayer keeper, bool penalty,
            ReadOnlySpan<BallPhysics.Segment> path)
        {
            var end = new BallPhysics.Segment(Ball, 0, 0);
            for (int i = 0; i < path.Length; i++)
            {
                var segment = path[i];
                segment.Apply(Ball);
                if (!Keeping.CanReach(keeper, Ball, penalty, segment.Duration, segment.Remaining, out var gloves))
                    continue;

                for (int j = 0; j <= i; j++)
                {
                    path[j].Apply(Ball);
                    if (j == i)
                    {
                        Ball.X = keeper.X + gloves.X;
                        Ball.Y = keeper.Y + gloves.Y;
                        Ball.Z = gloves.Height;
                    }
                    if (Block(x, y, z, precise: true, exclude: keeper.Index)) return true;
                    x = Ball.X; y = Ball.Y; z = Ball.Z;
                }
                break;
            }
            end.Apply(Ball);
            return false;
        }

        // Schnelle Bälle können einen Oberkörper in weniger als 50 ms passieren.
        // Die Kugel trifft den ersten Körper auf der Strecke im aktuellen Schritt.
        private bool Block(int x, int y, int z, bool precise = false, int exclude = -1)
        {
            int dx = Ball.X - x, dy = Ball.Y - y;
            int length2 = dx * dx + dy * dy;
            if (length2 < (precise ? 1 : 10000) || Math.Min(z, Ball.Z) > 2150) return false;
            int length = MatchMath.Length(dx, dy);
            int scale = precise ? length2 : length;
            int first = precise ? scale : scale + 1;
            MatchPlayer blocker = null;
            foreach (var q in Players)
            {
                if (!q.Active || q.Index == exclude || q.Index == Ball.LastTouch && Ball.Age < 5) continue;
                int rx = q.X - x, ry = q.Y - y;
                if (Math.Abs(rx) > length + 410 || Math.Abs(ry) > length + 410) continue;
                int dot = rx * dx + ry * dy;
                int along = precise ? dot : dot / length;
                if (along <= 0 || !precise && along > length + 410) continue;
                int height = z + (int)((long)(Ball.Z - z) * Math.Min(scale, along) / scale);
                if (height > q.Profile.HeightCm * 10 + 110) continue;
                int radius = height < 490 ? GroundBlockRadius : height < 1450 ? 390 : 250;
                int cross = rx * dy - ry * dx;
                int contact;
                if (precise)
                {
                    // Auch bei wenigen Millimetern Restweg den Kreisschnitt
                    // ohne gerundete Streckenlänge prüfen. Die Zeit ist ein
                    // Bruch mit Nenner Länge². Nur vor dem Endpunkt ablenken.
                    long delta = (long)radius * radius * length2 - (long)cross * cross;
                    if (delta <= 0) continue;
                    int root = (int)MatchMath.IntegerRoot(delta);
                    if ((long)root * root < delta) root++;
                    contact = Math.Max(0, along - root);
                }
                else
                {
                    int across = cross / length;
                    if (Math.Abs(across) >= radius) continue;
                    contact = Math.Max(0, along - (int)Math.Sqrt(radius * radius - across * across));
                }
                if (contact >= first) continue;
                first = contact;
                blocker = q;
            }
            if (blocker == null) return false;
            int nx = x + (int)((long)dx * first / scale) - blocker.X;
            int ny = y + (int)((long)dy * first / scale) - blocker.Y;
            if ((long)nx * Ball.VX + (long)ny * Ball.VY >= 0) return false;
            Ball.X = blocker.X + nx; Ball.Y = blocker.Y + ny;
            Ball.Z = z + (int)((long)(Ball.Z - z) * first / scale);
            ResolveFlight(-1, false);
            BallPhysics.Deflect(Ball, nx, ny, 48);
            reboundAt = Tick;
            Ball.LastTouch = blocker.Index; Ball.Age = 0; Ball.Action = MatchAction.Clear;
            lastRestart = Restart.None;
            Log(blocker, EventKind.Touch, false);
            return true;
        }
    }
}
