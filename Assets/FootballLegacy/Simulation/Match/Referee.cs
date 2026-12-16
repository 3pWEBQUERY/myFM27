using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private int advantageSide, advantageUntil, advantageX, advantageY;
        private readonly HashSet<int> booked = new HashSet<int>();
        private readonly Dictionary<int, int> infringements = new Dictionary<int, int>();
        private readonly List<int> suspended = new List<int>();
        public IReadOnlyList<int> Suspended => suspended.AsReadOnly();

        private static bool WithinTackleReach(MatchPlayer p, int dx, int dy, int reach, out int distance)
        {
            distance = MatchMath.Length(dx, dy);
            return distance <= reach && dx * p.FacingX + dy * p.FacingY >= -150 * distance;
        }

        private const int StandingReach = 1120, SlideReach = Duels.SlideReach;

        private bool NeedsSlide(MatchPlayer defender, MatchPlayer carrier, int gap, int aggression)
        {
            // Bei normalem Einsatz keine lange Grätsche ohne Sicht,
            // Anlauf und Bereitschaft, das Risiko einzugehen.
            if (gap <= 1250 || defender.Keeper || !PitchVision.Visible(defender, Ball.X, Ball.Y) ||
                !PitchVision.Visible(defender, carrier.X, carrier.Y)) return false;
            int dx = carrier.X - defender.X, dy = carrier.Y - defender.Y;
            int vx = defender.VX - carrier.VX, vy = defender.VY - carrier.VY;
            if ((vx * dx + vy * dy) / gap <= 210 ||
                Duels.Commitment(defender, aggression, booked.Contains(defender.PersonId), out _) < 75)
                return false;

            // Reicht es, einen Schritt mitzulaufen? Ball und Gegner
            // können sich nach einer Vorlage unterschiedlich bewegen.
            if (MatchMath.Length(dx - vx, dy - vy) >= StandingReach) return true;
            return !WithinTackleReach(defender, Ball.X + Ball.VX - defender.X - defender.VX,
                Ball.Y + Ball.VY - defender.Y - defender.VY, StandingReach, out _);
        }

        private bool Challenge(MatchPlayer carrier)
        {
            if (caught) return false;
            MatchPlayer tackler = null;
            int aggression = plans[1 - carrier.Side].Tackling;
            int nearest = SlideReach;
            for (int i = (1 - carrier.Side) * 11; i < (2 - carrier.Side) * 11; i++)
            {
                var opponent = Players[i];
                if (!opponent.Active || Tick < nextTouch[i] || Tick < opponent.NextChallenge ||
                    Math.Abs(opponent.X - carrier.X) > nearest) continue;
                int gap = MatchMath.Distance(carrier.X, carrier.Y, opponent);
                ref var seen = ref opponent.Vision.Ball;
                if (gap >= nearest || !seen.Known) continue;
                if (Tick - seen.SeenAt > 16 && MatchMath.Distance(seen.X, seen.Y, opponent) > 1800) continue;
                int dx = Ball.X - opponent.X, dy = Ball.Y - opponent.Y;
                int reach = aggression > 68 ? SlideReach : StandingReach;
                if (gap >= reach)
                {
                    if (!NeedsSlide(opponent, carrier, gap, aggression)) continue;
                    reach = SlideReach;
                }
                if (!WithinTackleReach(opponent, dx, dy, reach, out int range)) continue;
                if (!PitchVision.Visible(opponent, Ball.X, Ball.Y))
                {
                    // Während eines Schulterblicks kann der Spieler nur die
                    // aus der letzten Sichtung erwartete Position angreifen.
                    int steps = Tick - seen.SeenAt;
                    if (steps > 3 + opponent.Skill(PlayerAttribute.Anticipation)) continue;
                    var (x, y) = seen.RelativeTo(opponent, steps);
                    if (!WithinTackleReach(opponent, x, y, reach, out _)) continue;
                    // Der Fuss ist am erwarteten Ort. Zwei getrennt
                    // erreichbare Punkte sind nicht derselbe Kontakt.
                    int ex = dx - x, ey = dy - y;
                    if (ex * ex + ey * ey > CloseContact * CloseContact) continue;
                }
                // Kein blinder Zugriff durch den Körper des Ballführenden.
                if (Shielded(opponent) || range > gap + 300 && aggression < 75) continue;
                if (range > 1250 && (opponent.VX - carrier.VX) * dx + (opponent.VY - carrier.VY) * dy < 120 * range)
                    continue;
                nearest = gap; tackler = opponent;
            }
            if (tackler == null) return false;
            // Nur die beiden Beteiligten müssen sich neu ausrichten.
            // Ein dritter Spieler kann den zweiten Ball angreifen.
            tackler.NextChallenge = Tick + Math.Max(16, tackler.Reaction + 8);
            carrier.NextChallenge = Tick + Math.Max(16, carrier.Reaction + 8);
            var action = Duels.Challenge(tackler, carrier, aggression, random, booked.Contains(tackler.PersonId));
            Log(tackler, EventKind.Duel, action == DuelResult.Won, target: carrier.PersonId);
            switch (action)
            {
                case DuelResult.Won:
                    Take(tackler);
                    return true;
                case DuelResult.Deflected:
                    Ball.VX = carrier.VX - tackler.VX;
                    Ball.VY = carrier.VY - tackler.VY;
                    BallPhysics.Deflect(Ball, carrier.X - tackler.X, carrier.Y - tackler.Y, 65);
                    Ball.VZ = 60; Ball.LastTouch = tackler.Index; Ball.Age = 0;
                    owner = -1;
                    return true;
                case DuelResult.Miss: return false;
                default:
                    Foul(tackler, carrier, action, false);
                    return Finished || pending != Restart.None;
            }
        }

        internal void Card(MatchPlayer p, bool straightRed)
        {
            if (!straightRed)
            {
                infringements.Remove(p.PersonId);
                totals[p.Side].Yellow++;
                Log(p, EventKind.Yellow, false);
                if (booked.Add(p.PersonId)) return;
            }
            EndRun(p.Index);
            p.Active = false;
            totals[p.Side].Red++;
            suspended.Add(p.PersonId);
            Log(p, EventKind.Red, false);
            if (totals[p.Side].Red >= 5) Finish();
        }

        internal void Foul(MatchPlayer offender, MatchPlayer victim, DuelResult kind, bool hands)
        {
            int side = 1 - offender.Side;
            // Beim Halten liegt der Kontakt am festgehaltenen Gegner,
            // beim Handspiel am Ball. Die Strafraumlinie zählt zum Strafraum.
            var contact = kind == DuelResult.TacticalFoul ? victim : offender;
            int x = hands ? Ball.X : contact.X, y = hands ? Ball.Y : contact.Y;
            bool penalty = InBox(side, x, y);
            if (hands && offender.Keeper && penalty) return;
            bool denied = !hands && Depth(side, x) > 78500 && Math.Abs(y - 34000) < 11000 &&
                victim.VX * Direction(side) > 100 && Math.Abs(victim.VY) < Math.Abs(victim.VX) &&
                MatchMath.Distance(Ball.X, Ball.Y, victim) < 1100;
            if (denied)
            {
                foreach (var q in Players)
                    if (q.Active && q.Side == offender.Side && q != offender && !q.Keeper &&
                        Depth(side, q.X) > Depth(side, x) - 800 && Math.Abs(q.Y - y) < 9500) denied = false;
            }
            totals[offender.Side].Fouls++;
            Log(offender, EventKind.Foul, false, target: victim.PersonId);
            int scrutiny = offender.Side == 1 ? pressureFromCrowd : 0;
            infringements.TryGetValue(offender.PersonId, out int prior);
            infringements[offender.PersonId] = prior + 1;
            // Erst die Wiederholung macht ein gewöhnliches Foul verwarnungswürdig.
            // Der Publikumsdruck beeinflusst beim zweiten Vergehen die Auslegung.
            bool persistent = prior >= 2 || prior == 1 && random.NextInt(0, 100) < 5 + scrutiny;
            // Halten oder Ziehen ist kein Versuch, den Ball zu spielen. Dafür
            // entfällt auch im Strafraum die Milderung bei einer Notbremse.
            bool sendOff = denied && (!penalty || kind == DuelResult.TacticalFoul);
            if (kind == DuelResult.Reckless)
            {
                int dx = victim.X - offender.X, dy = victim.Y - offender.Y;
                int approach = (offender.VX - victim.VX) * dx + (offender.VY - victim.VY) * dy;
                // Ausschlaggebend ist das Tempo auf den Gegner zu, nicht der
                // Betrag der Laufgeschwindigkeit zweier paralleler Läufe.
                if (approach > 540 * MatchMath.Length(dx, dy)) sendOff = true;
            }
            if (sendOff) Card(offender, true);
            else if (kind != DuelResult.Foul || denied || persistent) Card(offender, false);
            if (Finished) return;
            if (!penalty && !hands && offender.Active && owner == victim.Index && victim.VX * Direction(side) > 80)
            {
                advantageUntil = Tick + 50; advantageSide = side; advantageX = x; advantageY = y;
                return;
            }
            if (penalty) Stop(side, Restart.Penalty, Depth(side, 94000), 34000);
            else Stop(side, Restart.DirectFreeKick, x, y);
        }

        private void RecallAdvantage() => Stop(advantageSide, Restart.DirectFreeKick, advantageX, advantageY);
        // Der Ball kann die Grenze für den Raumgewinn im selben
        // Schritt wie die Auslinie überschreiten.
        private bool AdvantagePending => Tick < advantageUntil && shotIndex < 0 &&
            (Ball.X - advantageX) * Direction(advantageSide) <= 5000;

        private bool PlayAdvantage()
        {
            if (!AdvantagePending) advantageUntil = 0;
            else if (team != advantageSide) { RecallAdvantage(); return false; }
            return true;
        }
    }
}
