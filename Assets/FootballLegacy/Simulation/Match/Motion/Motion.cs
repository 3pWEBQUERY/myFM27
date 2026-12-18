using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal sealed partial class MatchPlayer
    {
        // Step verändert nur die Bewegungs- und Belastungswerte der Kopie.
        // Sichtungen, Profil und Fähigkeiten bleiben beim Probelauf unverändert.
        internal MatchPlayer ProjectRun(int x, int y, int speed, int steps)
        {
            var projected = (MatchPlayer)MemberwiseClone();
            projected.TargetX = x;
            projected.TargetY = y;
            projected.Speed = speed;
            for (int i = 0; i < steps; i++) Motion.Step(projected);
            return projected;
        }
    }

    internal static class Motion
    {
        internal const int BodyRadius = 300, BodySpacing = 2 * BodyRadius;

        // Geschwindigkeiten in Millimetern pro 50 ms. Die Begrenzung des
        // Beschleunigungsvektors gilt auch quer zur bisherigen Laufrichtung.
        internal static void Step(MatchPlayer player, MatchBall receiving = null, bool shootout = false)
        {
            int dx = Math.Clamp(player.TargetX, 0, MatchMath.LengthMm) - player.X;
            int dy = Math.Clamp(player.TargetY, 0, MatchMath.WidthMm) - player.Y;
            int distance = MatchMath.Length(dx, dy);
            int current = MatchMath.Length(player.VX, player.VY);
            int agility = player.Skill(Agility);
            int desiredX = 0, desiredY = 0;
            int braking = BrakingLimit(player);
            if (distance > 0)
            {
                Turn(player, dx, dy, (200 + 15 * agility) * 300 / (300 + current));
                int speed = Math.Clamp(player.Speed, 0, SpeedLimit(player));
                if (player.FacingX * dx + player.FacingY * dy < 0) speed /= 3;

                // Der verbleibende Weg muss zum Abbremsen reichen (v² = 2as).
                int stop = 2 * braking * distance;
                if (speed * speed > stop) speed = (int)Math.Sqrt(stop);
                speed = Math.Min(speed, distance);
                desiredX = speed * dx / distance;
                desiredY = speed * dy / distance;
            }
            if (receiving != null)
                FollowFirstTouch(player, receiving, ref desiredX, ref desiredY);
            int changeX = desiredX - player.VX, changeY = desiredY - player.VY;
            int change = MatchMath.Length(changeX, changeY);
            bool slowing = changeX * player.VX + changeY * player.VY < 0;
            int maxChange = slowing ? braking : AccelerationLimit(player);
            if (change > maxChange)
            {
                changeX = changeX * maxChange / change;
                changeY = changeY * maxChange / change;
            }
            int x = Math.Clamp(player.X + player.VX + changeX, 0, MatchMath.LengthMm);
            int y = Math.Clamp(player.Y + player.VY + changeY, 0, MatchMath.WidthMm);
            player.VX = x - player.X;
            player.VY = y - player.Y;
            player.X = x;
            player.Y = y;
            // Das Elfmeterschiessen liegt ausserhalb der Spielzeit.
            if (shootout) return;
            int covered = MatchMath.Length(player.VX, player.VY);
            player.Distance += covered;
            Load(player, covered);
        }

        // Bis zum zweiten Kontakt muss der Spieler dem rollenden Ball
        // folgen können, auch wenn er den Körper schon zum Abspiel dreht.
        // Das Laufziel bleibt bestehen. Die Korrektur ändert nur den
        // gewünschten Schritt, nie den Ball oder die Beschleunigungsgrenze.
        private static void FollowFirstTouch(MatchPlayer p, MatchBall ball, ref int vx, ref int vy)
        {
            int dx = ball.X - p.X, dy = ball.Y - p.Y;
            int predictedX = dx + 3 * (ball.VX - p.VX);
            int predictedY = dy + 3 * (ball.VY - p.VY);
            int gap = MatchMath.Length(predictedX, predictedY);
            if (gap <= 850) return;

            int skill = p.Skill(p.Keeper ? Footwork : FirstTouch);
            int correction = Math.Min(100, (gap - 850) * (30 + skill) / 125);
            int steps = 11 - skill / 3;
            int followX = ball.VX + dx / steps;
            int followY = ball.VY + dy / steps;
            int length = MatchMath.Length(followX, followY);
            int pace = SpeedLimit(p);
            if (length > pace)
            {
                followX = followX * pace / length;
                followY = followY * pace / length;
            }
            vx += (followX - vx) * correction / 100;
            vy += (followY - vy) * correction / 100;
        }

        internal static int BrakingLimit(MatchPlayer player) => 14 + player.Skill(Agility) / 2;

        internal static int AccelerationLimit(MatchPlayer player)
        {
            int change = (8 + player.Skill(Acceleration)) * 75 / player.Profile.WeightKg;
            // Ausdauer beeinflusst den Antritt auch ohne Vollsprint.
            if (player.Fatigue > 18)
                change -= (change * (player.Fatigue - 18) + 160) / 320;
            return change;
        }

        internal static int SpeedLimit(MatchPlayer p) =>
            Math.Min(250 + p.Sprint / 2, (290 + 9 * p.Skill(Pace)) * (400 - p.Fatigue) / 400);

        private static void Load(MatchPlayer p, int covered)
        {
            if (covered > 255)
                p.Sprint = Math.Max(0, p.Sprint - 2 - (covered - 255) / 25);
            else if (p.Sprint < 1000 && covered < 215)
                p.Sprint = Math.Min(1000, p.Sprint + 1 + p.Skill(SprintRecovery) / 3);

            // Auch kurze Sprints gehen quadratisch in die Dauerbelastung ein.
            // Den Rest über die 20 Schritte je Sekunde hinweg exakt mitführen.
            p.Exertion += 12 + covered + covered * covered / 250;
            int capacity = 148000 + 8000 * p.Skill(Stamina) +
                5200 * p.Skill(NaturalFitness) + 3400 * p.Skill(Resilience);
            if (p.Exertion >= capacity)
            {
                p.Exertion -= capacity;
                if (p.Fatigue < 100) p.Fatigue++;
            }
        }

        internal static void Face(MatchPlayer p, int x, int y)
        {
            if (p.X != x || p.Y != y) Turn(p, x - p.X, y - p.Y, 250);
        }

        private static void Turn(MatchPlayer p, int dx, int dy, int tangent)
        {
            int x = p.FacingX, y = p.FacingY;
            int dot = x * dx + y * dy, cross = x * dy - y * dx;
            int sign = cross == 0 ? p.Direction : Math.Sign(cross);
            if (dot > 0 && 1000L * Math.Abs(cross) <= (long)tangent * dot)
            {
                int scale = Math.Abs(dx) + Math.Abs(dy) < 1000 ? 1000 : 1;
                x = dx * scale;
                y = dy * scale;
            }
            else
            {
                x -= sign * p.FacingY * tangent / 1000;
                y += sign * p.FacingX * tangent / 1000;
            }
            int norm = MatchMath.Length(x, y);
            p.FacingX = norm == 0 ? p.Direction * 1000 : 1000 * x / norm;
            p.FacingY = norm == 0 ? 0 : 1000 * y / norm;
        }

        internal static bool OpenForShot(MatchPlayer p)
        {
            int dx = (p.Direction > 0 ? MatchMath.LengthMm : 0) - p.X;
            int dy = MatchMath.WidthMm / 2 - p.Y;
            return p.FacingX * dx + p.FacingY * dy > 342 * MatchMath.Length(dx, dy);
        }

        internal static void Receive(MatchPlayer player, MatchBall ball)
        {
            int control = player.Skill(player.Keeper ? Footwork : FirstTouch);
            int pressure = MatchMath.Length(ball.VX - player.VX, ball.VY - player.VY);
            int turn = (200 + 80 * control) * (200 - player.Fatigue) / (200 + pressure / 6);
            int goalX = player.Direction > 0 ? MatchMath.LengthMm : 0;
            Turn(player, goalX - player.X, MatchMath.WidthMm / 2 - player.Y, turn);
        }

        internal static void Separate(MatchPlayer a, MatchPlayer b)
        {
            int dx = b.X - a.X, dy = b.Y - a.Y;
            int vx = a.VX - b.VX, vy = a.VY - b.VY;
            int d = MatchMath.Length(dx, dy);
            if (d >= BodySpacing) return;
            // Bei einer frontalen Kollision können sich die Mittelpunkte
            // innerhalb eines Schritts kreuzen. Die Kontaktseite bleibt erhalten.
            int before = MatchMath.Length(dx + vx, dy + vy);
            int nx = dx, ny = dy;
            if (before >= BodySpacing && dx * (dx + vx) + dy * (dy + vy) <= 0)
            {
                nx += vx;
                ny += vy;
            }
            if (nx == 0 && ny == 0) nx = a.Index < b.Index ? 1 : -1;
            // Für fast deckungsgleiche Positionen die Normale vor der
            // Längenberechnung vergrössern und die Lücke nach aussen runden.
            int length = MatchMath.Length(nx * 1000, ny * 1000);
            int offsetX = Math.Sign(nx) * ((Math.Abs(nx) * (1000 * BodySpacing) + length - 1) / length);
            int offsetY = Math.Sign(ny) * ((Math.Abs(ny) * (1000 * BodySpacing) + length - 1) / length);
            int massA = Resistance(a), massB = Resistance(b);
            int shiftX = (offsetX - dx) * massB / (massA + massB);
            int shiftY = (offsetY - dy) * massB / (massA + massB);
            a.X = Math.Clamp(a.X - shiftX, 0, MatchMath.LengthMm);
            a.Y = Math.Clamp(a.Y - shiftY, 0, MatchMath.WidthMm);
            b.X = Math.Clamp(a.X + offsetX, 0, MatchMath.LengthMm);
            b.Y = Math.Clamp(a.Y + offsetY, 0, MatchMath.WidthMm);
            a.X = Math.Clamp(b.X - offsetX, 0, MatchMath.LengthMm);
            a.Y = Math.Clamp(b.Y - offsetY, 0, MatchMath.WidthMm);

            int closing = (int)(1000L * (vx * nx + vy * ny) / length);
            if (closing <= 0) return;
            int share = closing * massB / (massA + massB);
            a.VX -= share * nx * 1000 / length;
            a.VY -= share * ny * 1000 / length;
            b.VX += (closing - share) * nx * 1000 / length;
            b.VY += (closing - share) * ny * 1000 / length;
        }

        private static int Resistance(MatchPlayer player) =>
            player.Profile.WeightKg + 3 * player.Skill(Strength) + 2 * player.Skill(Balance);
    }
}
