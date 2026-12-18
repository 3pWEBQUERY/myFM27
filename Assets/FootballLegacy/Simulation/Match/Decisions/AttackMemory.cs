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
        internal struct Release
        {
            internal int Tick, X, Y, TargetY, Direction;
            internal bool Prepared;

            internal bool Comparable(MatchPlayer p, int now, int lifetime)
            {
                if (Direction != p.Direction || now <= Tick || now - Tick > lifetime) return false;
                return Near(p);
            }

            internal bool Near(MatchPlayer p)
            {
                int dx = p.X - X, dy = p.Y - Y;
                return (long)dx * dx + (long)dy * dy <= 12000L * 12000;
            }
        }

        internal readonly struct Previous
        {
            internal readonly Release Pass, Shot;
            internal readonly int CornerTarget;
            internal Previous(Release pass, Release shot, int cornerTarget) =>
                (Pass, Shot, CornerTarget) = (pass, shot, cornerTarget);
            internal byte Flags => (byte)((Pass.Direction == 0 ? 0 : Pass.Prepared ? 3 : 1) |
                                          (Shot.Direction == 0 ? 0 : 4) | (CornerTarget == 0 ? 0 : 8));
        }

        private readonly Previous prior;
        private Release pass, shot;
        private int cornerTarget;

        internal int PreviousCornerTarget => prior.CornerTarget;
        internal void RecordCorner(int intendedRunner) => cornerTarget = intendedRunner;

        internal AttackMemory(Previous previous) : this() => prior = previous;

        // Frische Kontakte werden genau einmal weitergereicht. Eingelesene
        // Kontakte bleiben bei der Ausgabe grundsätzlich unberücksichtigt.
        internal Previous Current() => new Previous(Normalize(pass), Normalize(shot), cornerTarget);

        private static Release Normalize(Release r)
        {
            if (r.Direction == 0) return default;
            r.Tick = 0;
            r.X = Math.Clamp(r.X, 0, MatchMath.LengthMm);
            r.Y = Math.Clamp(r.Y, 0, MatchMath.WidthMm);
            r.TargetY = Math.Clamp(r.TargetY, 0, MatchMath.WidthMm);
            if (r.Direction < 0)
            {
                r.X = MatchMath.LengthMm - r.X;
                r.Y = MatchMath.WidthMm - r.Y;
                r.TargetY = MatchMath.WidthMm - r.TargetY;
                r.Direction = 1;
            }
            return r;
        }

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

        // Die aktuelle Partie hat Vorrang. Der ortsnahe Kontakt aus dem
        // letzten Spiel liegt in Angriffsrichtung vor, unabhängig vom Platzende.
        private static bool Recall(MatchPlayer p, int tick, int minutes, Release current,
            Release lastGame, out Release found)
        {
            found = current;
            if (current.Comparable(p, tick, minutes * 60 * MatchMath.Hertz)) return true;
            if (lastGame.Direction == 0) return false;
            found = lastGame;
            if (p.Direction < 0)
            {
                found.X = MatchMath.LengthMm - found.X;
                found.Y = MatchMath.WidthMm - found.Y;
                found.TargetY = MatchMath.WidthMm - found.TargetY;
            }
            return found.Near(p);
        }

        internal bool NewLane(MatchPlayer p, int tick, int x, int y) =>
            ForwardTarget(p, x) && Recall(p, tick, 5, pass, prior.Pass, out var previous) &&
            Math.Abs(previous.TargetY - y) >= 6500;

        internal bool PreparedPass(MatchPlayer p, int tick) =>
            Recall(p, tick, 5, pass, prior.Pass, out var previous) && previous.Prepared;

        internal bool SameCorner(MatchPlayer p, int tick, int y) =>
            Recall(p, tick, 15, shot, prior.Shot, out var previous) &&
            Math.Sign(previous.TargetY - MatchMath.WidthMm / 2) == Math.Sign(y - MatchMath.WidthMm / 2);
    }
}
