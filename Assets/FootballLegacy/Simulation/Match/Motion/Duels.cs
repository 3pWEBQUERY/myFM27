using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal static class Duels
    {
        internal static int Commitment(MatchPlayer tackler, int aggression, bool booked, out bool inArea)
        {
            int force = aggression + 3 * tackler.Skill(Aggression);
            // Im eigenen Strafraum und nach einer Verwarnung setzen Spieler
            // seltener zu langen Grätschen an. Am stärksten bremsen sie im Strafraum.
            int ownDepth = tackler.Direction > 0 ? tackler.X : MatchMath.LengthMm - tackler.X;
            inArea = ownDepth <= 16500 && Math.Abs(tackler.Y - 34000) <= 20160;
            if (inArea) force = force * 3 / 4;
            else if (booked) force = force * 9 / 10;
            return force;
        }

        internal static DuelResult Challenge(MatchPlayer tackler, MatchPlayer carrier,
            int aggression, SimulationRandom rng, bool booked = false)
        {
            int dx = carrier.X - tackler.X, dy = carrier.Y - tackler.Y;
            int distance = MatchMath.Length(dx, dy);
            if (distance > 1750) return DuelResult.Miss;

            // Die Rückseite des Ballführenden deckt den Ball ab. Wer schon
            // am Gegner vorbeiläuft, hat ein schlechteres Zeitfenster.
            int range = Math.Max(1, distance);
            int behind = Math.Max(0, (dx * carrier.FacingX + dy * carrier.FacingY) / range);
            int approach = (dx * tackler.FacingX + dy * tackler.FacingY) / range;
            int closing = ((tackler.VX - carrier.VX) * dx + (tackler.VY - carrier.VY) * dy) / range;
            int tackle = tackler.Skill(tackler.Keeper ? OneOnOnes : Tackling);
            int control = carrier.Skill(carrier.Keeper ? Footwork : Dribbling);
            int timing = 7 * tackler.Skill(Anticipation) - Math.Abs(distance - 760) / 8
                - Math.Abs(closing - 90) / 4 - tackler.Fatigue;
            int force = Commitment(tackler, aggression, booked, out bool inArea);
            bool slide = distance > 1250 || (force > 105 && closing > 210);
            if (slide && force < 75) return DuelResult.Miss;

            // Grätschen aus vollem Lauf und Eingriffe von hinten riskieren
            // einen Treffer am Körper. Halten stoppt vor allem einen Durchbruch.
            int risk = Math.Clamp(18 + force / 2 + behind / 11 - 2 * tackle - timing / 5
                + Math.Max(0, closing - 170) / 10 + (slide ? 85 : 0), 8, 450);
            if (inArea) risk = risk * 2 / 5;
            else if (booked) risk = risk / 2;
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
                approach / 15 - behind / 5 + carrier.Fatigue - (slide ? 35 : 0) - (inArea || booked ? 30 : 0), 30, 740);
            if (roll < risk + win) return DuelResult.Won;
            if (roll < risk + win + (slide ? 180 : 110)) return DuelResult.Deflected;
            return DuelResult.Miss;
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
