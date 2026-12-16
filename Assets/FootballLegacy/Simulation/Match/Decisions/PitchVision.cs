using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal sealed partial class MatchPlayer
    {
        // Gehört zur Person und ihrer Partie. Das Regelwerk kann zwischen Partien geteilt werden.
        internal readonly PitchVision Vision = new();
    }

    // Gespeichert werden nur tatsächlich beobachtete Positionen und Geschwindigkeiten.
    // Ohne neuen Sichtkontakt wird die letzte Bewegung kurz fortgeschrieben und dann vergessen.
    internal sealed class PitchVision
    {
        internal struct Contact
        {
            internal int X, Y, VX, VY, SeenAt;
            internal bool Known;
            private int originX, originY;

            internal (int X, int Y) RelativeTo(MatchPlayer p, int steps) =>
                (originX + steps * VX - p.X, originY + steps * VY - p.Y);

            internal void See(int x, int y, int vx, int vy, int tick)
            {
                X = originX = x;
                Y = originY = y;
                VX = vx;
                VY = vy;
                SeenAt = tick;
                Known = true;
            }

            internal void Predict(int tick, int memory, int foresight)
            {
                if (!Known) return;
                int age = tick - SeenAt;
                if (age > memory || age < 0)
                {
                    Known = false;
                    return;
                }
                int steps = Math.Min(age, foresight);
                X = Math.Clamp(originX + steps * VX, 0, MatchMath.LengthMm);
                Y = Math.Clamp(originY + steps * VY, 0, MatchMath.WidthMm);
            }
        }

        internal readonly Contact[] Contacts = new Contact[22];
        internal Contact Ball;
        internal int CrowdNoise;
        internal MatchAction BallAction;
        internal int BallAge;
        internal int NextScan, Owner = -1, AttackingSide = -1, Height, VerticalSpeed;
        private bool started, missedBall, searchBehind;
        private int direction;

        // Der Skalarprodukttest vermeidet Winkel, Wurzel und Gleitkomma.
        internal static bool Visible(MatchPlayer p, int x, int y)
        {
            int dx = x - p.X, dy = y - p.Y;
            long dot = (long)dx * p.LookX + (long)dy * p.LookY;
            if (dot >= 0) return true;
            long distanceSquared = (long)dx * dx + (long)dy * dy;
            return dot * dot <= (long)p.ViewCos * p.ViewCos * distanceSquared;
        }

        // Bei einer Spielfortsetzung beginnt eine neue Beobachtungsphase.
        // Ein während der Unterbrechung fälliger Schulterblick darf den
        // ersten Blick auf den ruhenden Ball nicht verdrängen.
        internal void Reset()
        {
            Array.Clear(Contacts, 0, Contacts.Length);
            Ball = default;
            Owner = AttackingSide = -1;
            Height = VerticalSpeed = NextScan = BallAge = 0;
            BallAction = default;
            started = missedBall = searchBehind = false;
        }

        internal void Observe(MatchPlayer p, MatchPlayer[] players, MatchBall ball, int owner,
            int attackingSide, int tick)
        {
            if (started && direction != p.Direction) Reset();
            direction = p.Direction;
            int vision = p.Skill(PlayerAttribute.Vision), anticipation = p.Skill(Anticipation);
            int memory = 20 + 2 * vision + anticipation;
            int foresight = 3 + anticipation;
            bool glance = started && (tick >= NextScan || missedBall);
            if (glance && !missedBall && Owner < 0 && Ball.Known && tick - Ball.SeenAt <= 16)
            {
                // Bei einem erwarteten Zuspiel bleibt der Blick bis zur
                // Annahme beim Ball. Nur die letzte Beobachtung heranziehen.
                int steps = tick - Ball.SeenAt;
                var (x, y) = Ball.RelativeTo(p, steps);
                if ((long)x * Ball.VX + (long)y * Ball.VY < 0 &&
                    (long)x * x + (long)y * y < 8000L * 8000)
                    glance = false;
            }
            if (!started || glance)
                NextScan = tick + 70 - vision * 2 - anticipation;
            // Mit dem Ball weiss der Spieler, wo sich das Spielgerät
            // befindet. Er kann sich früher nach einer freien Anspielstation
            // umsehen, auch wenn der letzte Rundblick vor der Annahme lag.
            if (owner == p.Index && (!started || Owner != p.Index || glance))
                NextScan = Math.Min(NextScan, tick + 26 - (vision + 2) / 4);
            // Beim Lauf zur Flanke kann sich der Körper seit dem letzten
            // Blick gedreht haben. Nur dann über die Schulter suchen,
            // wenn der zuletzt beobachtete Flug noch hinter uns verläuft.
            bool behind = glance;
            if (glance && missedBall && !searchBehind && !p.Keeper && Owner < 0 && Ball.Known &&
                BallAction == MatchAction.Cross && tick - Ball.SeenAt <= memory)
            {
                var (x, y) = Ball.RelativeTo(p, Math.Min(tick - Ball.SeenAt, foresight));
                behind = (long)x * p.FacingX + (long)y * p.FacingY < 0;
            }
            p.ViewCos = -260 - 9 * vision;
            p.LookX = behind ? -p.FacingX : p.FacingX;
            p.LookY = behind ? -p.FacingY : p.FacingY;
            if (p.LookX == 0 && p.LookY == 0) p.LookX = 1000 * p.Direction;

            for (int i = 0; i < players.Length; i++)
            {
                var other = players[i];
                ref var seen = ref Contacts[i];
                if (other == null || !other.Active || other == p)
                    seen.Known = false;
                else if (Visible(p, other.X, other.Y))
                    seen.See(other.X, other.Y, other.VX, other.VY, tick);
                else
                    seen.Predict(tick, memory, foresight);
            }

            int delay = 0;
            if (owner == p.Index || Visible(p, ball.X, ball.Y))
            {
                int observedOwner = owner == p.Index || owner >= 0 && Contacts[owner].Known &&
                    Contacts[owner].SeenAt == tick ? owner : -1;
                bool surprised = started && (!Ball.Known || Owner != observedOwner ||
                    Math.Abs(Ball.VX - ball.VX) + Math.Abs(Ball.VY - ball.VY) > 450);
                delay = surprised ? 4 : 0;
                if (surprised && owner == p.Index && Ball.Known && Owner < 0 && tick - Ball.SeenAt <= 16)
                {
                    // Die Annahme eines beobachteten Zuspiels ist erwartbar.
                    // Ein abgefälschter Ball kann die Reaktion trotzdem verzögern.
                    int steps = tick - Ball.SeenAt;
                    var (x, y) = Ball.RelativeTo(p, 0);
                    if ((long)x * Ball.VX + (long)y * Ball.VY < 0 &&
                        MatchMath.Length(x + steps * Ball.VX, y + steps * Ball.VY) < 600)
                        delay = 2;
                }
                // Beim unerwarteten Ballverlust können die Warnrufe
                // der Mitspieler im Publikumslärm untergehen.
                if (surprised && observedOwner >= 0 && AttackingSide == p.Side && attackingSide != p.Side)
                    delay += CrowdNoise * (20 - p.Skill(Concentration)) / 60;
                Ball.See(ball.X, ball.Y, ball.VX, ball.VY, tick);
                Height = ball.Z;
                VerticalSpeed = ball.VZ;
                BallAction = ball.Action;
                BallAge = ball.Age;
                Owner = observedOwner;
                AttackingSide = attackingSide;
                missedBall = searchBehind = false;
            }
            else
            {
                // Bleibt auch die vermutete Bahn vor dem Spieler leer,
                // beim nächsten Blick die andere Seite absuchen.
                searchBehind = glance && !behind;
                missedBall = !glance || searchBehind;
                Ball.Predict(tick, memory, foresight);
                if (!Ball.Known) Owner = AttackingSide = -1;
                else if (Owner == p.Index || Owner >= 0 && !Contacts[Owner].Known) Owner = -1;
            }
            started = true;
            p.Reaction = Math.Clamp(14 - (p.Skill(Concentration) + anticipation) / 4 +
                p.Fatigue / 18 + delay, 4, 20);
            p.NextThink = tick + p.Reaction;
        }
    }
}
