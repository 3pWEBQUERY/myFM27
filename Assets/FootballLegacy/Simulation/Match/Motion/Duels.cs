using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal static class Duels
    {
        // Schon in Reichweite einer Grätsche vor der Strafraumlinie kann
        // ein Kontakt im Strafraum liegen. Die Vorsicht steigt über diesen
        // Weg an. Für den Schiedsrichter zählt weiterhin der Kontaktort.
        internal const int SlideReach = 1520;
        internal const int StandingContact = 760;
        internal const int ChallengeReach = 1750;
        internal const int FirstHeaderRange = 980;

        internal static int Commitment(MatchPlayer tackler, int aggression, bool booked, out int caution)
        {
            int ownDepth = tackler.Direction > 0 ? tackler.X : MatchMath.LengthMm - tackler.X;
            int dx = Math.Max(0, ownDepth - 16500);
            int dy = Math.Max(0, Math.Abs(tackler.Y - 34000) - 20160);
            int gap = dx >= SlideReach || dy >= SlideReach ? SlideReach : MatchMath.Length(dx, dy);
            caution = Math.Max(0, SlideReach - gap);
            int force = aggression + 3 * tackler.Skill(Aggression);
            force = force * (4 * SlideReach - caution) / (4 * SlideReach);
            return booked ? force * 9 / 10 : force;
        }

        internal static DuelResult Challenge(MatchPlayer tackler, MatchPlayer carrier,
            int aggression, SimulationRandom rng, bool booked = false)
        {
            int dx = carrier.X - tackler.X, dy = carrier.Y - tackler.Y;
            int distance = MatchMath.Length(dx, dy);
            if (distance > ChallengeReach) return DuelResult.Miss;

            // Die Rückseite des Ballführenden deckt den Ball ab. Wer schon
            // am Gegner vorbeiläuft, hat ein schlechteres Zeitfenster.
            int range = Math.Max(1, distance);
            int behind = Math.Max(0, (dx * carrier.FacingX + dy * carrier.FacingY) / range);
            int approach = (dx * tackler.FacingX + dy * tackler.FacingY) / range;
            int closing = ((tackler.VX - carrier.VX) * dx + (tackler.VY - carrier.VY) * dy) / range;
            int tackle = tackler.Skill(tackler.Keeper ? OneOnOnes : Tackling);
            int control = carrier.Skill(carrier.Keeper ? Footwork : Dribbling);
            int timing = 7 * tackler.Skill(Anticipation) - Math.Abs(distance - StandingContact) / 8
                - Math.Abs(closing - 90) / 4 - tackler.Fatigue;
            int force = Commitment(tackler, aggression, booked, out int caution);
            bool slide = distance > 1250 || (force > 105 && closing > 210);
            if (slide && force < 75) return DuelResult.Miss;

            // Grätschen aus vollem Lauf und Eingriffe von hinten riskieren
            // einen Treffer am Körper. Halten stoppt vor allem einen Durchbruch.
            int risk = Math.Clamp(18 + force / 2 + behind / 11 - 2 * tackle - timing / 5
                + Math.Max(0, closing - 170) / 10 + (slide ? 85 : 0), 8, 450);
            risk = risk * (2 * SlideReach - caution) / (2 * SlideReach);
            if (booked) risk /= 2;
            // Bleiben weniger als vier Schritte bis zum Zusammenprall,
            // verhindert die Absicht, vorsichtig zu spielen, den Kontakt
            // nicht mehr sicher. Nur die Bewegung aufeinander zu zählt.
            risk += CollisionRisk(dx, dy, tackler.VX - carrier.VX, tackler.VY - carrier.VY);
            int roll = rng.NextInt(0, 1000);
            if (roll < risk)
            {
                // Eine langsame Grätsche nach einem knapp verpassten
                // Ball gefährdet den Gegner weniger als ein Zusammenprall.
                int divisor = !slide ? 8 : closing < 120 ? 6 : 4;
                if ((slide || force > 92 || closing > 250) && roll < risk / divisor) return DuelResult.Reckless;
                if (behind > 450 && force > 80 && (closing > 20 || aggression > 70) && roll < risk / 2) return DuelResult.TacticalFoul;
                return DuelResult.Foul;
            }
            int shoulder = 4 * (tackler.Skill(Strength) - carrier.Skill(Strength)) +
                3 * (tackler.Skill(Balance) - carrier.Skill(Balance));
            int win = Math.Clamp(360 + timing + 15 * (tackle - control) + shoulder +
                approach / 15 - behind / 5 + carrier.Fatigue - (slide ? 35 : 0) - (booked ? 30 : 30 * caution / SlideReach), 30, 740);
            if (roll < risk + win) return DuelResult.Won;
            if (roll < risk + win + (slide ? 180 : 110)) return DuelResult.Deflected;
            return DuelResult.Miss;
        }

        private static int CollisionRisk(int dx, int dy, int vx, int vy)
        {
            // Die Mittelpunkte berühren sich nie. Auf der relativen Laufbahn
            // zählt der erste Kontakt der beiden Körper in den nächsten 200 ms.
            long approach = (long)dx * vx + (long)dy * vy;
            if (approach <= 0) return 0;
            long speed2 = (long)vx * vx + (long)vy * vy;
            long cross = (long)dx * vy - (long)dy * vx;
            long discriminant = speed2 * Motion.BodySpacing * Motion.BodySpacing - cross * cross;
            if (discriminant <= 0) return 0;
            // Kontaktzeit in Schritten = first / speed2. Wie bisher zählt
            // je 100 mm Bewegung nach dem Kontakt ein Risikopunkt.
            long first = Math.Max(0, approach - MatchMath.IntegerRoot(discriminant));
            long remaining = 4 * speed2 - first;
            return remaining <= 0 ? 0 : (int)(remaining / (100 * MatchMath.Length(vx, vy)));
        }

        internal static MatchPlayer Air(MatchPlayer a, MatchPlayer b, MatchBall ball, SimulationRandom rng)
        {
            int first = AerialScore(a, ball), second = AerialScore(b, ball);
            if (first < 0) return second < 0 ? null : b;
            if (second < 0) return a;
            // Gleiches Zufallsquantil bei Vergleichsläufen mit anderen Attributen.
            return rng.NextInt(0, 10000) * (first + second) < first * 10000 ? a : b;
        }

        internal static bool CanReachHeader(MatchPlayer player, MatchBall ball) =>
            AerialScore(player, ball) >= 0;

        internal static int HeaderReach(MatchPlayer player, int age, out int delay)
        {
            delay = Math.Max(0, 12 - player.Skill(Anticipation) / 3 - age);
            return player.Profile.JumpReachCm * 10 + 110 + 9 * (player.Skill(Jumping) - 10) - delay * 55;
        }

        private static int AerialScore(MatchPlayer player, MatchBall ball)
        {
            int range = MatchMath.Distance(ball.X, ball.Y, player);
            int reach = HeaderReach(player, ball.Age, out int delay);
            if (range > 1000 || ball.Z > reach) return -1;
            // Absprung auf den Kontaktpunkt abstimmen. Bei schnellem Sinkflug
            // wiegt verspätetes Abspringen besonders schwer.
            int late = delay * Math.Max(0, -ball.VZ) / 8;
            return Math.Max(1, 100 + 12 * player.Skill(Bravery) + (reach - ball.Z) / 4
                - range / 4 - late - player.Fatigue);
        }
    }
}
