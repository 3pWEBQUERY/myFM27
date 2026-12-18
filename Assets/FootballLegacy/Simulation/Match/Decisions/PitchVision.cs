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
        internal (int Tick, int X, int Y)? OwnThrow;
        private (int Tick, int X, int Y)? passCheck;

        internal void CheckLaneAtNextLook(MatchPlayer p)
        {
            passCheck = (p.NextThink, p.AimX, p.AimY);
            NextScan = Math.Min(NextScan, p.NextThink);
        }

        internal (int Tick, int Y, MatchAction Action)? OwnCorner;
        internal int CrowdNoise;
        internal MatchAction BallAction;
        internal int BallAge;
        internal int UnseenShotSteps;
        internal int NextScan, Owner = -1, AttackingSide = -1, Height, VerticalSpeed;
        private bool started, missedBall, searchBehind, keeperShoulder;
        private int direction;

        // Nach dem ruhenden Ball folgt die erste Beobachtung unmittelbar
        // vor dem ersten Flugschritt. Nur eine gesehene Änderung zählt.
        internal bool OwnFlight(int side, int release, MatchAction action) =>
            Owner < 0 && AttackingSide == side && BallAction == action &&
            BallAge == Ball.SeenAt - release - 1;

        // Der Skalarprodukttest vermeidet Winkel, Wurzel und Gleitkomma.
        internal static bool Visible(MatchPlayer p, int x, int y) =>
            InView(x - p.X, y - p.Y, p.LookX, p.LookY, p.ViewCos);

        private static bool InView(int dx, int dy, int lx, int ly, int cos)
        {
            long dot = (long)dx * lx + (long)dy * ly;
            if (dot >= 0) return true;
            long distanceSquared = (long)dx * dx + (long)dy * dy;
            return dot * dot <= (long)cos * cos * distanceSquared;
        }

        // Nach einem erfolgreichen Schulterblick im Stand den Ball nicht
        // allein durch die Rückkehr zur Körperachse aus den Augen verlieren.
        // Vor der neuen Sicht zählt nur die zuletzt beobachtete Flugbahn.
        private bool KeepShoulderLook(MatchPlayer p, int tick, int memory, int foresight)
        {
            int age = tick - Ball.SeenAt;
            if (p.VX != 0 || p.VY != 0 || !Ball.Known || AttackingSide != 1 - p.Side ||
                age < 0 || age > memory) return false;
            var (dx, dy) = Ball.RelativeTo(p, Math.Min(age, foresight));
            return dx * p.Direction > 0 && InView(dx, dy, p.LookX, p.LookY, p.ViewCos) &&
                !InView(dx, dy, p.FacingX, p.FacingY, p.ViewCos);
        }

        // Dieselbe Gefahrenzone gilt für die Blickrichtung und für den
        // anschliessenden Entscheid, ob der Schussweg noch erreichbar ist.
        internal static bool CentralBreak(MatchPlayer p, int x, int y, int vx)
        {
            int depth = p.Direction > 0 ? x : MatchMath.LengthMm - x;
            return -p.Direction * vx >= 110 && depth <= 32000 && Math.Abs(y - 34000) <= 13500 &&
                (x - p.X) * p.Direction >= 1800 && MatchMath.Distance(x, y, p) <= 14500;
        }

        // Beim Zurücklaufen oder Schulterblick den erwarteten Dribbler
        // am Rand des Sichtfelds halten. Die neue Lage ist noch unbekannt.
        private void WatchBreak(MatchPlayer p, int tick, int foresight)
        {
            if (p.Mark >= 0 && p.Mark != Owner) return;
            ref var runner = ref Contacts[Owner];
            int age = tick - runner.SeenAt;
            if (!runner.Known || age < 0 || age > foresight || runner.SeenAt != Ball.SeenAt) return;
            // Beim Rückwärtslaufen sichert der Torhüter den erwarteten Ball,
            // der Feldspieler behält den Lauf des Gegners im Blick.
            var threat = p.Keeper ? Ball : runner;
            var (dx, dy) = threat.RelativeTo(p, age);
            if (!CentralBreak(p, p.X + dx, p.Y + dy, threat.VX) ||
                Visible(p, p.X + dx, p.Y + dy)) return;

            // Von den beiden Blickrichtungen quer zum Laufweg diejenige
            // wählen, die dem geplanten Blick am nächsten liegt.
            int turn = (long)dx * p.LookY < (long)dy * p.LookX ? -1 : 1;
            int length = MatchMath.Length(dx, dy);
            p.LookX = -turn * 1000 * dy / length;
            p.LookY = turn * 1000 * dx / length;
        }

        // Beim Lauf zur Hereingabe Ball und Gegenspieler mit einem
        // einzigen Blick verfolgen. Nur die bisherigen Sichtungen bestimmen
        // die Blickrichtung. Erst danach werden neue Positionen sichtbar.
        private void WatchCross(MatchPlayer p, int tick, int foresight)
        {
            int depth = p.Direction > 0 ? p.X : MatchMath.LengthMm - p.X;
            int age = tick - Ball.SeenAt;
            if (depth > 16500 || Math.Abs(p.Y - 34000) > 20160 ||
                age < 0 || age > foresight) return;
            var (bx, by) = Ball.RelativeTo(p, age);
            int distance = MatchMath.Length(bx, by);
            if (distance <= 1450) return;

            // Beim Abfanglauf kann die vorige Zuteilung bereits aufgelöst
            // sein. Dann nur einen Gegner in unmittelbarer Deckungsnähe prüfen.
            bool assigned = p.Mark >= 0;
            if (!assigned && p.VX == 0 && p.VY == 0) return;
            int first = 11 * (1 - p.Side);
            int nearest = int.MaxValue;
            int rx = 0, ry = 0;
            for (int i = first; i < first + 11; i++)
            {
                if (assigned && i != p.Mark) continue;
                ref var contact = ref Contacts[i];
                int elapsed = tick - contact.SeenAt;
                if (!contact.Known || elapsed < 0 || elapsed > foresight) continue;
                var (x, y) = contact.RelativeTo(p, elapsed);
                int range = MatchMath.Length(x, y);
                if (range == 0 || range >= nearest) continue;
                // Beim Antritt kann der Läufer den Nahbereich gerade
                // verlassen. War seine letzte Sichtung noch in Reichweite,
                // den Ball und den erwarteten Lauf zusammen im Blick halten.
                if (!assigned && range >= 2500)
                {
                    var (lastX, lastY) = contact.RelativeTo(p, 0);
                    if (MatchMath.Length(lastX, lastY) >= 2500) continue;
                }
                nearest = range;
                rx = x; ry = y;
            }
            if (rx == 0 && ry == 0) return;
            if (Visible(p, p.X + bx, p.Y + by) && Visible(p, p.X + rx, p.Y + ry)) return;

            // Die Winkelhalbierende gibt beiden Zielen gleich viel Platz.
            // Bei stumpfen Winkeln ist die gedrehte Differenz der beiden
            // Einheitsvektoren numerisch stabiler als ihre kurze Summe.
            int ux = 1000 * bx / distance, uy = 1000 * by / distance;
            int vx = 1000 * rx / nearest, vy = 1000 * ry / nearest;
            int lx = ux + vx, ly = uy + vy;
            if (ux * vx + uy * vy < 0)
            {
                long cross = (long)bx * ry - (long)by * rx;
                if (cross == 0) cross = (long)bx * p.FacingY - (long)by * p.FacingX;
                int turn = cross < 0 ? -1 : 1;
                lx = turn * (vy - uy);
                ly = turn * (ux - vx);
            }
            int length = MatchMath.Length(lx, ly);
            p.LookX = 1000 * lx / length;
            p.LookY = 1000 * ly / length;
        }

        // Beim Anlauf unter eine hohe Flanke kann die Laufrichtung quer zur
        // Blickrichtung stehen. Den Blick nur nach dem zuletzt gesehenen Flug
        // ausrichten. Eine unbemerkte Ablenkung verändert die Schätzung nicht.
        private void TrackHighCross(MatchPlayer keeper, int tick, int foresight)
        {
            int age = tick - Ball.SeenAt;
            if (keeper.VX == 0 && keeper.VY == 0) return;
            if (age < 0 || age > foresight || Height <= 2050 ||
                (keeper.Direction > 0 ? keeper.X : MatchMath.LengthMm - keeper.X) > 16500) return;
            var (x, y) = Ball.RelativeTo(keeper, age);
            if ((long)x * Ball.VX + (long)y * Ball.VY >= 0) return;
            int distance = MatchMath.Length(x, y);
            keeper.LookX = 1000 * x / distance;
            keeper.LookY = 1000 * y / distance;
        }

        // Nach der Annahme mit dem Rücken zum Tor über die nähere
        // Schulter schauen. Der Blick quer zur Körperachse hält auch
        // den Rückpass im Sichtfeld. Es zählt nur die bisherige Sicht.
        private void CheckInside(MatchPlayer p, int tick, int vision, int foresight)
        {
            int goal = p.Direction > 0 ? MatchMath.LengthMm : 0;
            int dx = goal - p.X, dy = MatchMath.WidthMm / 2 - p.Y;
            if (Math.Abs(dx) > MatchMath.LengthMm / 3 || Visible(p, goal, MatchMath.WidthMm / 2))
                return;

            // Ist die kurze Anspielstation vor dem Ball noch aus der
            // letzten Beobachtung bekannt, genügt die normale Umschau.
            // So bleibt beim Doppelpass der Blick auf der Annahmeseite.
            int first = 11 * p.Side;
            for (int i = first; i < first + 11; i++)
            {
                ref var mate = ref Contacts[i];
                int age = tick - mate.SeenAt;
                if (!mate.Known || age < 0 || age > foresight) continue;
                var (x, y) = mate.RelativeTo(p, age);
                if (x * p.Direction >= 1800 && MatchMath.Length(x, y) <= 18000)
                    return;
            }

            int turn = Math.Sign(p.FacingX * dy - p.FacingY * dx);
            if (turn == 0)
                turn = p.Profile.StrongFoot == Foot.Left ? -1 : 1;
            p.LookX = -turn * p.FacingY;
            p.LookY = turn * p.FacingX;
            NextScan = tick + 26 - (vision + 2) / 4;
        }

        // Bei einer Spielfortsetzung beginnt eine neue Beobachtungsphase.
        // Ein während der Unterbrechung fälliger Schulterblick darf den
        // ersten Blick auf den ruhenden Ball nicht verdrängen.
        internal void Reset()
        {
            Array.Clear(Contacts, 0, Contacts.Length);
            Ball = default;
            OwnThrow = null;
            passCheck = null;
            OwnCorner = null;
            Owner = AttackingSide = -1;
            Height = VerticalSpeed = NextScan = BallAge = 0;
            BallAction = default;
            started = missedBall = searchBehind = keeperShoulder = false;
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
            bool keep = keeperShoulder && !glance && owner != p.Index && KeepShoulderLook(p, tick, memory, foresight);
            if (!keep)
            {
                p.LookX = behind ? -p.FacingX : p.FacingX;
                p.LookY = behind ? -p.FacingY : p.FacingY;
            }
            if (p.LookX == 0 && p.LookY == 0) p.LookX = 1000 * p.Direction;

            // Bis zum nächsten Blick kann sich der Körper bereits gedreht
            // haben. Die zuvor verdeckte Passrichtung kontrollieren, nicht
            // pauschal noch einmal über die andere Schulter blicken.
            if (passCheck is { } lane && lane.Tick <= tick)
            {
                passCheck = null;
                if (lane.Tick == tick && owner == p.Index && Owner == p.Index)
                {
                    int dx = lane.X - p.X, dy = lane.Y - p.Y;
                    int length = MatchMath.Length(dx, dy);
                    if (length > 0)
                    {
                        p.LookX = 1000 * dx / length;
                        p.LookY = 1000 * dy / length;
                    }
                }
            }

            // Erst nach gesicherter Kontrolle eines kürzlich beobachteten
            // freien Balls. Einen bereits fälligen Rundblick beibehalten.
            if (!p.Keeper && owner == p.Index && !glance && Owner < 0 &&
                Ball.Known && tick - Ball.SeenAt is >= 0 and <= 16 && ball.Action == MatchAction.Hold)
                CheckInside(p, tick, vision, foresight);
            else if ((!p.Keeper || !glance && p.VX * p.Direction < 0) && owner != p.Index &&
                Owner >= 0 && AttackingSide == 1 - p.Side && Ball.Known && BallAction == MatchAction.Dribble)
                WatchBreak(p, tick, foresight);
            else if (!glance && Owner < 0 && AttackingSide == 1 - p.Side && Ball.Known && BallAction == MatchAction.Cross)
            {
                if (p.Keeper) TrackHighCross(p, tick, foresight);
                else WatchCross(p, tick, foresight);
            }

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
            keeperShoulder = p.Keeper && (behind || keep) && Ball.Known && Ball.SeenAt == tick;
            started = true;
            p.Reaction = Math.Clamp(14 - (p.Skill(Concentration) + anticipation) / 4 +
                p.Fatigue / 18 + delay, 4, 20);
            p.NextThink = tick + p.Reaction;
        }
    }
}
