using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private int reboundAt;
        internal const int GroundBlockRadius = 270;

        // Schnelle Bälle können einen Oberkörper in weniger als 50 ms passieren.
        // Die Kugel trifft den ersten Körper auf der Strecke vor der Auslinie.
        private bool Block(int x, int y, int z)
        {
            int dx = Ball.X - x, dy = Ball.Y - y;
            int length2 = dx * dx + dy * dy;
            if (length2 < 10000 || Math.Min(z, Ball.Z) > 2150) return false;
            int length = MatchMath.Length(dx, dy);
            int first = length + 1;
            MatchPlayer blocker = null;
            foreach (var q in Players)
            {
                if (!q.Active || q.Index == Ball.LastTouch && Ball.Age < 5) continue;
                int rx = q.X - x, ry = q.Y - y;
                if (Math.Abs(rx) > length + 410 || Math.Abs(ry) > length + 410) continue;
                int along = (rx * dx + ry * dy) / length;
                if (along <= 0 || along > length + 410) continue;
                int height = z + (Ball.Z - z) * Math.Min(length, along) / length;
                if (height > q.Profile.HeightCm * 10 + 110) continue;
                int radius = height < 490 ? GroundBlockRadius : height < 1450 ? 390 : 250;
                int across = (rx * dy - ry * dx) / length;
                if (Math.Abs(across) >= radius) continue;
                int contact = Math.Max(0, along - (int)Math.Sqrt(radius * radius - across * across));
                if (contact >= first) continue;
                first = contact;
                blocker = q;
            }
            if (blocker == null) return false;
            int nx = x + dx * first / length - blocker.X, ny = y + dy * first / length - blocker.Y;
            if ((long)nx * Ball.VX + (long)ny * Ball.VY >= 0) return false;
            Ball.X = blocker.X + nx; Ball.Y = blocker.Y + ny;
            Ball.Z = z + (Ball.Z - z) * first / length;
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
