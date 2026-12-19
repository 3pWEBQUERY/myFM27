using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal sealed partial class DecisionEngine
    {
        private static bool Nearby(MatchPlayer p, int x, int y)
        {
            int dx = x - p.X, dy = y - p.Y;
            return Math.Abs(dx) <= 15000 && Math.Abs(dy) <= 15000 && dx * dx + dy * dy <= 225000000;
        }

        // Nur neu beobachtete, anspielbare Feldspieler bilden die Überzahl.
        // Ein kurz verdeckter Gegner bleibt als Risiko erhalten, reicht aber
        // allein weder für einen Tempowechsel noch für eine Verlagerung.
        private static (int Own, int Rivals, int Seen) LocalNumbers(MatchPlayer p, int tick, int line)
        {
            if (p.Keeper) return default;
            int own = 1, rivals = 0, seen = 0;
            int first = p.Side * 11;
            for (int i = 1; i <= 10; i++)
            {
                ref var mate = ref p.Vision.Contacts[first + i];
                if (mate.Known && mate.SeenAt == tick && Depth(p, mate.X) <= line && Nearby(p, mate.X, mate.Y))
                    own++;
            }
            first = 11 - first;
            for (int i = first; i < first + 11; i++)
            {
                ref var q = ref p.Vision.Contacts[i];
                if (!q.Known || !Nearby(p, q.X, q.Y)) continue;
                rivals++;
                if (q.SeenAt == tick) seen++;
            }
            return (own, rivals, seen);
        }

        private static bool OpenOutlet(MatchPlayer p, int x, int y, int risk) =>
            risk <= 8 && (x - p.X) * p.Direction >= 2300 && Math.Abs(y - p.Y) >= 3500 &&
            PitchVision.Visible(p, x, y);

        // Der freie Flügel muss auch nach dem beobachteten Lauf noch frei
        // sein. Gegen eine Verdichtung entfällt ein Teil des Kurzpassvorteils.
        // Entfernung, Technik, Druck und die Anweisung bleiben wirksam.
        private static int SwitchBenefit(MatchPlayer p, int x, int y, int risk, int support)
        {
            if (risk > 12 || (x - p.X) * p.Direction < -6000 ||
                Math.Abs(p.Y - Centre) < 11500 || Math.Abs(y - Centre) < 11500 ||
                (p.Y - Centre) * (y - Centre) >= 0 || !PitchVision.Visible(p, x, y)) return 0;
            return Math.Clamp(-support, 0, 30) + (p.Skill(Vision) + p.Skill(Passing)) / 3;
        }

        // Die Vorbereitung dauert bis zum nächsten sicheren Kontakt. Kein
        // früheres Abspiel, wenn der Empfänger inzwischen aus dem Blick ist.
        internal static int TempoAdjustment(MatchPlayer p, int tick, TeamPlan plan)
        {
            if (p.Receiver < 0 || p.Action is not (MatchAction.Foot or MatchAction.Lead or MatchAction.Through))
                return 0;
            int seen = p.Vision.Ball.SeenAt;
            ref var mate = ref p.Vision.Contacts[p.Receiver];
            if (p.Vision.Owner != p.Index || tick - seen > p.Reaction || tick < seen ||
                !mate.Known || mate.SeenAt != seen || p.Receiver == p.Side * 11) return 0;
            int line = ObservedLine(p);
            if (Depth(p, mate.X) > line || !Nearby(p, mate.X, mate.Y)) return 0;
            var group = LocalNumbers(p, seen, line);
            if (group.Seen == 0) return 0;
            int forward = (p.AimX - p.X) * p.Direction;
            if (group.Seen > group.Own && forward < 1800 && plan.Tempo <= 50 &&
                Depth(p, p.X) >= 30000 && Pressure(p, seen).Now == 0) return 10;
            if (group.Own <= group.Rivals || plan.TimeWasting > plan.Tempo ||
                (mate.X - p.X) * p.Direction < 2300) return 0;
            int distance = MatchMath.Length(p.AimX - p.X, p.AimY - p.Y);
            int steps = Math.Clamp(distance / (400 + distance / 52), 3, 27);
            int risk = LaneRisk(p, p.AimX, p.AimY, steps);
            return OpenOutlet(p, p.AimX, p.AimY, risk) ? -15 : 0;
        }
    }
}
