using System;

namespace FootballLegacy.Simulation
{
    internal sealed partial class MatchPlayer
    {
        // Nur eigene ausgeführte Aktionen. Der Ausgang des Zuspiels oder
        // Abschlusses ist beim Kontakt noch unbekannt.
        internal AttackMemory Attack;
    }

    internal struct AttackMemory
    {
        private struct Release
        {
            internal int Tick, X, Y, TargetY, Direction;
            internal bool Prepared;

            internal bool Comparable(MatchPlayer p, int now, int lifetime)
            {
                if (Direction != p.Direction || now <= Tick || now - Tick > lifetime) return false;
                int dx = p.X - X, dy = p.Y - Y;
                return (long)dx * dx + (long)dy * dy <= 12000L * 12000;
            }
        }

        private Release pass, shot;

        internal void Record(MatchPlayer p, int tick, int controlSince, Restart restart, ShotKind finish)
        {
            if (restart != Restart.None || p.Keeper) return;
            var contact = new Release
            {
                Tick = tick, X = p.X, Y = p.Y, TargetY = p.AimY, Direction = p.Direction,
                Prepared = tick - controlSince >= MatchMath.Hertz
            };
            if (p.Action == MatchAction.Shoot && finish != ShotKind.Header)
                shot = contact;
            else if (p.Action is MatchAction.Foot or MatchAction.Lead or MatchAction.Through or
                MatchAction.Switch or MatchAction.Cross && ForwardTarget(p, p.AimX))
                pass = contact;
        }

        // Ein entgegenkommender Spieler kann das Zuspiel auf Höhe des
        // Passgebers annehmen. Wie bei der Abgabe zählt der Zielpunkt.
        private static bool ForwardTarget(MatchPlayer p, int x) => (x - p.X) * p.Direction >= 1800;

        // Ein Mitspieler kann im Nachbarraum auftauchen, ohne den ganzen
        // Flügel zu wechseln. Die Erinnerung gilt für einen kurzen Spielabschnitt.
        internal bool NewLane(MatchPlayer p, int tick, int x, int y) =>
            ForwardTarget(p, x) && pass.Comparable(p, tick, 5 * 60 * MatchMath.Hertz) &&
            Math.Abs(pass.TargetY - y) >= 6500;

        internal bool PreparedPass(MatchPlayer p, int tick) =>
            pass.Prepared && pass.Comparable(p, tick, 5 * 60 * MatchMath.Hertz);

        internal bool SameCorner(MatchPlayer p, int tick, int y) =>
            shot.Comparable(p, tick, 15 * 60 * MatchMath.Hertz) &&
            Math.Sign(shot.TargetY - MatchMath.WidthMm / 2) == Math.Sign(y - MatchMath.WidthMm / 2);
    }
}
