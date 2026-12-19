using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private Restart pending;
        private const int CornerLaneWidth = 5500;
        private int detourUntil, supportDetourUntil;
        // Schütze und anvisierter Kopfballspieler der letzten Ecke.
        // Nach einem kurzen Zuspiel bleibt die Kopfballposition leer.
        // Der tatsächliche Abnehmer oder Ausgang der Ecke bleibt ohne Einfluss.
        private readonly (int Taker, int Runner)[] lastCornerDelivery = new (int, int)[2];
        private int cornerSupport = -1, cornerRebound = -1;
        private int kickerIndex, wait, stoppage, normalPreparation, preparationAtStart;

        private bool DirectShotArea(int side, int x, int y) =>
            Depth(side, x) > 77000 && Math.Abs(y - 34000) < 17000;

        private int FindKicker(int side, Restart type, int x, int y)
        {
            // Bei vorbereiteten Abschlüssen und Ecken kann ein Spezialist
            // zum Ball laufen. Bei gleicher Eignung bleiben die fünf
            // vorgesehenen Kopfballspieler nach Möglichkeit im Strafraum.
            PlayerAttribute? speciality = type switch
            {
                Restart.Penalty => PlayerAttribute.Penalties,
                Restart.Corner => PlayerAttribute.Corners,
                Restart.DirectFreeKick when DirectShotArea(side, x, y) => PlayerAttribute.FreeKicks,
                _ => null
            };
            int choice = -1, best = int.MaxValue, bestSkill = -1;
            bool bestRunner = false;
            for (int i = side * 11; i < (side + 1) * 11; i++)
            {
                var p = Players[i]; if (!p.Active) continue;
                if (type == Restart.GoalKick && p.Keeper) return i;
                if (type == Restart.KickOff && i % 11 == 9) return i;
                int value = MatchMath.Distance(x, y, p);
                if (p.Keeper) value += 160000;
                if (speciality is PlayerAttribute attribute)
                {
                    int skill = p.Keeper ? -1 : p.Skill(attribute);
                    bool runner = type == Restart.Corner && CornerAttackSlot(i);
                    if (skill < bestSkill || skill == bestSkill &&
                        (runner != bestRunner ? runner : value >= best)) continue;
                    bestSkill = skill;
                    bestRunner = runner;
                }
                else
                {
                    if (type == Restart.DirectFreeKick) value -= 1400 * p.Skill(PlayerAttribute.FreeKicks);
                    if (value >= best) continue;
                }
                choice = i;
                best = value;
            }
            return choice;
        }

        private static bool CornerAttackSlot(int index) => index % 11 >= 6;

        internal void Stop(int side, Restart type, int x, int y, int kicker = -1)
        {
            // Im gegnerischen Torraum liegt der indirekte Freistoss auf
            // der parallelen Torraumlinie, ohne seitliche Verschiebung.
            if (type == Restart.IndirectFreeKick && Depth(side, x) > 99500 &&
                Math.Abs(y - 34000) <= 9160)
                x = Depth(side, 99500);
            ResetCombination();
            ResolveFlight(-1, false);
            caught = false;
            advantageUntil = 0;
            for (int i = 0; i < 22; i++) EndRun(i);
            owner = -1; team = side;
            offsideMask = 0;
            attempt = shooter = lastRelease = -1; lastRestart = Restart.None;
            Ball.X = x; Ball.Y = y; Ball.Z = 110;
            Ball.VX = Ball.VY = Ball.VZ = Ball.Spin = Ball.Age = 0;
            pending = type; stoppage++;
            detourUntil = supportDetourUntil = 0;
            if (type == Restart.Corner) totals[side].Corners++;
            // Regelmässige Rüstzeit läuft auf der Spieluhr. Nur der wirkliche
            // Zeitverlust darüber hinaus zählt zur Nachspielzeit.
            normalPreparation = type switch
            {
                Restart.KickOff => periodTicks == 0 ? 16 : 360,
                Restart.ThrowIn => 260,
                Restart.Penalty => 440,
                Restart.Corner => 490,
                Restart.GoalKick => 420,
                Restart.DropBall => 80,
                _ => 340
            };
            preparationAtStart = normalPreparation;
            wait = normalPreparation;
            if (type == Restart.KickOff && periodTicks > 0) wait += 480;
            if (plans[side].TimeWasting > 50 && periodTicks > 0)
                wait += (plans[side].TimeWasting - 50) * 2;
            ProcessWindow();
            kickerIndex = kicker < 0 ? FindKicker(side, type, x, y) : kicker;
            if (!Players[kickerIndex].Active) kickerIndex = FindKicker(side, type, x, y);
            if (type == Restart.Corner) PrepareCornerOptions();
            Ball.LastTouch = kickerIndex;
            Log(Players[kickerIndex], EventKind.Restart, true, type);
            foreach (var p in Players) if (p.Active) Prepare(p, type, x, y);
            if (type is Restart.DirectFreeKick or Restart.IndirectFreeKick)
                CheckWallClearance(preparing: true);
        }

        // Beim Zurückziehen in die eigene Hälfte dürfen ein Spielmacher
        // und die Spitze auf derselben Spur nicht denselben Punkt belegen.
        private int KickOffX(MatchPlayer p, int kickingSide)
        {
            int cap = p.Side == kickingSide ? 47500 : 43000;
            int depth = Depth(p.Side, p.BaseX) * 4 / 5;
            if (depth >= cap)
            {
                foreach (var q in Players)
                {
                    if (q.Side != p.Side || !q.Active || Math.Abs(p.BaseY - q.BaseY) >= 600) continue;
                    if ((q.BaseX - p.BaseX) * p.Direction > 0) cap -= 2400;
                }
            }
            return Depth(p.Side, Math.Min(cap, depth));
        }

        private bool PreferShortCorner()
        {
            var plan = plans[team];
            return plan.Passing < 50 || plan.TimeWasting > 50 && plan.Mentality < 50;
        }

        // Am ersten Eckball darf der Schütze das eigene Flankenziel aus
        // dem letzten Spiel erkennen. Der aktuelle Einsatz und die Rolle
        // vor dem Tor sind Voraussetzung. Die Deckung wird neu beobachtet.
        private (int Taker, int Runner) CornerReference(MatchPlayer taker)
        {
            var last = lastCornerDelivery[team];
            int target = taker.Attack.PreviousCornerTarget;
            if (last.Taker != 0 || target == 0) return last;
            for (int i = team * 11 + 6; i < team * 11 + 11; i++)
            {
                var mate = Players[i];
                if (mate.Active && !mate.Keeper && mate.PersonId == target)
                    return (taker.PersonId, target);
            }
            return last;
        }

        private void RememberCorner(MatchPlayer taker, int intendedRunner)
        {
            lastCornerDelivery[team] = (taker.PersonId, intendedRunner);
            taker.Attack.RecordCorner(intendedRunner);
        }

        // Die fünf Abnehmer vor dem Tor behalten ihre Laufwege. Neben dem
        // kurzen Angebot besetzt ein weiterer Spieler den Rückraum für eine
        // Kopfballablage oder einen zweiten Ball. Zwei Spieler sichern ab.
        private void PrepareCornerOptions()
        {
            cornerSupport = cornerRebound = -1;
            var last = CornerReference(Players[kickerIndex]);
            if (!PreferShortCorner())
            {
                if (plans[team].Passing > 50) return;
                if (last.Taker == Players[kickerIndex].PersonId)
                {
                    // Ein kurzer Empfänger steht bei einer Folgeecke oft
                    // noch am Flügel. Das ist kein erneutes Hinterlaufen.
                    if (last.Runner == 0) return;
                }
                else
                {
                    // Ohne eigene letzte Flanke bietet sich der bereits
                    // aufgerückte Spieler am ballnahen Flügel an. Es zählt
                    // seine Position beim Aus, vor dem Ordnen der Teams.
                    int nearest = int.MaxValue;
                    for (int i = team * 11 + 1; i <= team * 11 + 5; i++)
                    {
                        var p = Players[i];
                        if (!p.Active || i == kickerIndex || p.Keeper ||
                            Depth(team, p.X) < MatchMath.LengthMm * 2 / 3 ||
                            Math.Abs(p.Y - Ball.Y) >= 34000 - 20160) continue;
                        int distance = MatchMath.Distance(Ball.X, Ball.Y, p);
                        if (distance >= nearest) continue;
                        nearest = distance;
                        cornerSupport = i;
                    }
                    if (cornerSupport < 0) return;
                }
            }
            int available = 0;
            for (int i = team * 11 + 1; i <= team * 11 + 5; i++)
            {
                if (!Players[i].Active || i == kickerIndex || Players[i].Keeper) continue;
                available++;
                if (cornerSupport < 0) cornerSupport = i;
                else if (i != cornerSupport) cornerRebound = i;
            }
            if (available < 4) cornerRebound = -1;
            if (available < 3) cornerSupport = -1;
        }

        // Der Schütze prüft sein letztes Flankenziel. Bei einem
        // aufgerückten Mitspieler ohne eigene vorherige Flanke behält ein
        // freier Abnehmer in den drei zentralen Spuren Vorrang.
        private bool CornerTargetsMarked(MatchPlayer taker)
        {
            var last = CornerReference(taker);
            bool repeat = last.Taker == taker.PersonId;
            int first = team * 11, marked = 0;
            for (int i = first + 1; i < first + 11; i++)
            {
                ref var runner = ref taker.Vision.Contacts[i];
                if (!runner.Known || runner.SeenAt != Tick || !InBox(team, runner.X, runner.Y)) continue;
                if (repeat ? Players[i].PersonId != last.Runner : Math.Abs(runner.Y - 34000) > CornerLaneWidth)
                    continue;
                if (!CornerMarkerSeen(taker, runner.X, runner.Y)) return false;
                marked++;
            }
            return marked >= (repeat ? 1 : 2);
        }

        private bool CornerMarkerSeen(MatchPlayer taker, int x, int y)
        {
            // Beide Spieler können vor dem Kopfball zum Ball springen.
            int rival = (1 - team) * 11;
            for (int j = rival; j < rival + 11; j++)
            {
                ref var marker = ref taker.Vision.Contacts[j];
                if (marker.Known && marker.SeenAt == Tick &&
                    MatchMath.Length(marker.X - x, marker.Y - y) <= 2 * Duels.FirstHeaderRange)
                    return true;
            }
            return false;
        }

        private void Prepare(MatchPlayer p, Restart type, int x, int y)
        {
            int slot = p.Index % 11;
            int depth = Depth(p.Side, p.BaseX);
            int tx = p.X, ty = p.Y;
            if (p.Index == kickerIndex) { tx = x; ty = y; }
            else if (type == Restart.KickOff)
            {
                tx = KickOffX(p, team); ty = p.BaseY;
            }
            else if (type == Restart.Penalty)
            {
                if (p.Keeper && p.Side != team) { tx = Depth(team, 105000); ty = 34000; }
                else
                {
                    if (!p.Keeper)
                    {
                        tx = Depth(team, 86000 - slot % 3 * 2300);
                        ty = 5000 + slot * 5500 + (p.Side == team ? 0 : 1200);
                    }
                    // Auch der eigene Torhüter wartet ausserhalb des
                    // Strafraums hinter dem Punkt. Legale Plätze bleiben erhalten.
                    if (InBox(team, tx, ty) || Depth(team, tx) >= Depth(team, x) ||
                        MatchMath.Length(tx - x, ty - y) < 9150)
                        tx = x - Direction(team) * 9250;
                }
            }
            else if (type == Restart.Corner && !p.Keeper)
            {
                int lane = (slot - 1) % 5;
                bool front = p.Side == team ? CornerAttackSlot(p.Index) : slot <= 5;
                // Angreifer und Bewacher beziehen dieselbe Spur. Der
                // Verteidiger steht jeweils zwischen Gegenspieler und Tor.
                int d = front ? 97000 - (lane % 3) * 1300 : 55000 + lane * 5500;
                tx = Depth(team, d + (p.Side == team ? 0 : 1150));
                int width = front ? 23000 + lane * CornerLaneWidth : 4500 + lane * 14000;
                ty = y == 0 ? width : MatchMath.WidthMm - width;
                if (p.Index == cornerSupport)
                {
                    tx = Depth(team, 99000);
                    ty = y == 0 ? 5300 : MatchMath.WidthMm - 5300;
                }
                else if (p.Index == cornerRebound)
                {
                    tx = Depth(team, 87000);
                    ty = y == 0 ? 29500 : 38500;
                }
                // Bei hohem Pressing die kurze Ecke abschirmen, ohne
                // den gegnerischen Plan oder das Anspielziel zu kennen.
                if (p.Side != team && slot == 6 && plans[p.Side].Press > 50)
                {
                    tx = Depth(team, 97500);
                    ty = y == 0 ? 7000 : MatchMath.WidthMm - 7000;
                }
            }
            else if (type == Restart.GoalKick || type == Restart.Corner && p.Keeper)
            {
                tx = p.Keeper ? Depth(p.Side, 2200) : p.BaseX; ty = p.BaseY;
            }
            else if (p.Keeper)
            {
                tx = Depth(p.Side, 2100);
                ty = 34000 + Math.Clamp((y - 34000) / 8, -2400, 2400);
            }
            else
            {
                // Während der Ausführung rücken beide Blöcke zum Ort der
                // Spielfortsetzung. Jeder Platz behält seine eigene Breite.
                int ballDepth = Depth(p.Side, x);
                int shift = (ballDepth - 52500) * 3 / 5;
                int shape = depth + shift + (p.Side == team ? -1800 : 2400);
                tx = Depth(p.Side, Math.Clamp(shape, 5500, 96500));
                ty = Math.Clamp((3 * p.BaseY + y) / 4, 2400, 65600);
                // Vor langen Freistössen kann die letzte Spitze schon
                // hinter der Mauer stehen. Ein Mittelfeldspieler bietet
                // sich seitlich vor dem Schützen an.
                if (type == Restart.DirectFreeKick && p.Side == team &&
                    ballDepth is >= 65000 and <= 77000 && slot == (kickerIndex % 11 == 6 ? 7 : 6))
                {
                    tx = x + Direction(team) * 5500;
                    int inward = y == 34000 ? Direction(team) : Math.Sign(34000 - y);
                    ty = y + inward * 8500;
                }
                if (type == Restart.ThrowIn && p.Side == team)
                {
                    int shortSlot = kickerIndex % 11 == 6 ? 7 : 6;
                    if (slot == shortSlot || slot == 5 || slot == 8)
                    {
                        int step = slot == shortSlot ? 5000 : slot == 5 ? -8500 : 13300;
                        tx = Math.Clamp(x + Direction(team) * step, 1000, 104000);
                        int width = slot == shortSlot ? 6500 : slot == 5 ? 5150 : 9300;
                        ty = y == 0 ? width : 68000 - width;
                    }
                }
                if (p.Side != team)
                {
                    int gap = type == Restart.ThrowIn ? 2100 : type == Restart.DropBall ? 4050 : 9250;
                    int range = 105000 - Depth(team, x);
                    bool wall = type == Restart.DirectFreeKick && range >= 10000 && range < 30000 &&
                        Math.Abs(y - 34000) < 17500 && slot <= 4;
                    if (wall)
                    {
                        // Abstand entlang der Verbindung zur Tormitte,
                        // Schulterabstand senkrecht dazu, auch von der Seite.
                        int lateral = 34000 - y;
                        int length = MatchMath.Length(range, lateral);
                        int offset = (2 * slot - 5) * 360;
                        tx = x + Direction(team) * ((gap * range - offset * lateral) / length);
                        ty = y + (gap * lateral + offset * range) / length;
                    }
                    else if (MatchMath.Length(tx - x, ty - y) < gap)
                    {
                        int sign = Depth(team, x) + gap < 105000 ? 1 : -1;
                        tx = x + Direction(team) * gap * sign;
                        ty = Math.Clamp(ty + slot * 85, 1000, 67000);
                    }
                    // Bei einem Freistoss der verteidigenden Mannschaft
                    // im eigenen Strafraum müssen Gegner zusätzlich den
                    // Strafraum verlassen. Sie laufen zum neuen Ziel.
                    if (type is Restart.DirectFreeKick or Restart.IndirectFreeKick &&
                        InBox(1 - team, x, y) && InBox(1 - team, tx, ty))
                        tx = Depth(team, Math.Max(17000, Depth(team, x) + gap));
                }
            }
            p.TargetX = tx; p.TargetY = ty; p.Speed = p.Index == kickerIndex ? 340 : 215;
            p.Mark = p.Receiver = -1;
        }

        // Regel 13. Beim Aufstellen die Laufziele prüfen, vor dem
        // Freistoss die tatsächlichen Positionen. Der Schiedsrichter
        // benutzt dieselbe Mauergeometrie wie die Verteidiger.
        private MatchPlayer CheckWallClearance(bool preparing)
        {
            int dx = Depth(team, MatchMath.LengthMm) - Ball.X, dy = 34000 - Ball.Y;
            int length = MatchMath.Length(dx, dy);
            Span<(int X, int Y)> wall = stackalloc (int, int)[11];
            int count = 0, left = MatchMath.LengthMm, right = 0;
            foreach (var defender in Players)
            {
                if (!defender.Active || defender.Side == team) continue;
                int x = preparing ? defender.TargetX : defender.X;
                int y = preparing ? defender.TargetY : defender.Y;
                if (WallDistance(dx, dy, length, x - Ball.X, y - Ball.Y) == 0) continue;
                wall[count++] = (x, y);
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
            if (count < 3) return null;

            foreach (var runner in Players)
            {
                if (!runner.Active || runner.Side != team || runner.Index == kickerIndex) continue;
                int x = preparing ? runner.TargetX : runner.X;
                int y = preparing ? runner.TargetY : runner.Y;
                for (int i = 0; i < count; i++)
                {
                    if (MatchMath.Length(x - wall[i].X, y - wall[i].Y) >= 1000) continue;
                    if (!preparing) return runner;
                    // Auf der näheren freien Seite mit 20 cm Bremsreserve
                    // aufstellen. Die Bewegung selbst bleibt unverändert.
                    int low = left - 1200, high = right + 1200;
                    runner.TargetX = low >= 0 && (high > MatchMath.LengthMm || x - low < high - x)
                        ? low : high;
                    break;
                }
            }
            return null;
        }

        // Massgebend ist der tatsächliche Standort in der Vierermauer.
        // Der Ausführungsort ist allen Spielern aus der Unterbrechung bekannt.
        private bool InFreeKickWall(MatchPlayer p)
        {
            if (lastRestart != Restart.DirectFreeKick || shotIndex < 0 || p.Side == team) return false;
            var origin = events[shotIndex];
            int dx = Depth(team, MatchMath.LengthMm) - origin.X, dy = 34000 - origin.Y;
            int length = MatchMath.Length(dx, dy);
            return WallDistance(dx, dy, length, p.X - origin.X, p.Y - origin.Y) > 0;
        }

        internal static int ObservedWallGap(MatchPlayer p, in PitchVision.Contact opponent)
        {
            ref var ball = ref p.Vision.Ball;
            if (!ball.Known || !opponent.Known) return 0;
            int dx = (p.Direction > 0 ? MatchMath.LengthMm : 0) - ball.X;
            int dy = 34000 - ball.Y;
            return WallDistance(dx, dy, MatchMath.Length(dx, dy), opponent.X - ball.X, opponent.Y - ball.Y);
        }

        internal static int VisibleWallDistance(MatchPlayer p)
        {
            int first = (1 - p.Side) * 11;
            int nearest = 0;
            for (int i = first + 1; i < first + 11; i++)
            {
                int gap = ObservedWallGap(p, p.Vision.Contacts[i]);
                if (gap > 0 && (nearest == 0 || gap < nearest)) nearest = gap;
            }
            return nearest;
        }

        // Ein Körperdurchmesser Toleranz um den zugewiesenen Standort.
        // Bei der Schusswahl stammen die Koordinaten aus dem Sichtfeld.
        private static int WallDistance(int dx, int dy, int length, int rx, int ry)
        {
            long along = (long)rx * dx + (long)ry * dy;
            if (length <= 0 || Math.Abs(along - 9250L * length) > 600L * length ||
                Math.Abs((long)rx * dy - (long)ry * dx) > 1680L * length) return 0;
            return (int)(along / length);
        }

        private static bool EarlyTarget(Restart type, int distance) =>
            distance >= 2000 && distance <= (type == Restart.GoalKick ? 56000 : 22000);

        private bool CanRestartEarly()
        {
            if (pending is not (Restart.ThrowIn or Restart.GoalKick or Restart.IndirectFreeKick)) return false;
            // Der Trainer kann während der Unterbrechung eine andere
            // Anweisung geben. Die ursprüngliche Vorbereitungszeit bleibt.
            var plan = plans[team];
            int hurry = Math.Clamp(Math.Min(50 - plan.TimeWasting, 2 * (plan.Tempo - 50)), 0, 35);
            if (wait > preparationAtStart * hurry / 100) return false;
            bool leaveArea = pending == Restart.GoalKick ||
                pending == Restart.IndirectFreeKick && InBox(1 - team, Ball.X, Ball.Y);
            bool option = false;
            foreach (var player in Players)
            {
                if (!player.Active || player.Index == kickerIndex) continue;
                int distance = MatchMath.Distance(Ball.X, Ball.Y, player);
                if (player.Side == team)
                {
                    if (!player.Keeper && EarlyTarget(pending, distance)) option = true;
                }
                else if (leaveArea && InBox(1 - team, player.X, player.Y) ||
                    pending != Restart.GoalKick && distance < (pending == Restart.ThrowIn ? 2000 : 9150))
                    return false;
            }
            return option;
        }

        // Steht der Schütze oder der kurze Anspielpartner unmittelbar vor einem anderen Spieler, läuft
        // er erst seitlich an diesem vorbei. Er bleibt an Beschleunigung,
        // Körperkontakt und den tatsächlichen Ort des ruhenden Balls gebunden.
        private void ApproachRestart(MatchPlayer taker, int xGoal, int yGoal, ref int avoidUntil)
        {
            if (taker.TargetX != xGoal || taker.TargetY != yGoal)
            {
                if (Tick < avoidUntil && MatchMath.Distance(taker.TargetX, taker.TargetY, taker) > 240) return;
                taker.TargetX = xGoal;
                taker.TargetY = yGoal;
            }
            if (Math.Abs(taker.VX) + Math.Abs(taker.VY) > 30) return;
            int dx = xGoal - taker.X, dy = yGoal - taker.Y;
            int distance = MatchMath.Length(dx, dy);
            if (distance <= 680) return;
            foreach (var q in Players)
            {
                if (q == taker || !q.Active || MatchMath.Distance(q.X, q.Y, taker) > 750) continue;
                int x = q.X - taker.X, y = q.Y - taker.Y;
                if (x * dx + y * dy <= 0) continue;
                int cross = dx * y - dy * x;
                int sign = cross == 0 ? taker.Direction : -Math.Sign(cross);
                int sx = -dy * 1400 / distance, sy = dx * 1400 / distance;
                if (taker.X + sign * sx < 0 || taker.X + sign * sx > MatchMath.LengthMm ||
                    taker.Y + sign * sy < 0 || taker.Y + sign * sy > MatchMath.WidthMm) sign = -sign;
                avoidUntil = Tick + MatchMath.Hertz;
                taker.TargetX = Math.Clamp(taker.X + sign * sx, 0, MatchMath.LengthMm);
                taker.TargetY = Math.Clamp(taker.Y + sign * sy, 0, MatchMath.WidthMm);
                return;
            }
        }

        private void DeadBall()
        {
            var p = Players[kickerIndex];
            // Bei einem Wechsel läuft die zusätzliche Wartezeit voll ab.
            bool quick = wait > 0 && wait == normalPreparation && CanRestartEarly();
            if (wait > 0 && !quick || MatchMath.Distance(Ball.X, Ball.Y, p) > 680)
            {
                ApproachRestart(p, Ball.X, Ball.Y, ref detourUntil);
                if (pending == Restart.Corner && cornerSupport >= 0)
                    ApproachRestart(Players[cornerSupport], Depth(team, 99000),
                        Ball.Y == 0 ? 5300 : MatchMath.WidthMm - 5300, ref supportDetourUntil);
                foreach (var q in Players)
                {
                    if (!q.Active) continue;
                    Motion.Step(q);
                    TrackRun(q);
                    if (q.Index != kickerIndex && q.VX == 0 && q.VY == 0)
                        Motion.Face(q, Ball.X, Ball.Y);
                }
                SeparateBodies();
                if (wait > 0) wait--;
                if (normalPreparation > 0) normalPreparation--;
                else lostTicks++;
                return;
            }
            if (pending is Restart.DirectFreeKick or Restart.IndirectFreeKick &&
                CheckWallClearance(preparing: false) is MatchPlayer offender)
            {
                Stop(1 - team, Restart.IndirectFreeKick, offender.X, offender.Y);
                return;
            }
            var type = pending;
            pending = Restart.None; owner = p.Index; Ball.LastTouch = owner;
            attackStart = setAt = Tick; attackZone = AttackZone(Ball.Y); attackPasses = 0; buildRestart = type;
            foreach (var q in Players)
            {
                q.Vision.Reset();
                q.NextThink = Tick + 1;
            }
            if (type == Restart.DropBall)
            {
                owner = -1; Ball.Z = 1200; Ball.VZ = -20; Ball.Action = MatchAction.Hold;
                return;
            }
            if (type == Restart.Corner)
            {
                int support = cornerSupport;
                if (support >= 0)
                {
                    p.FacingX = 0;
                    p.FacingY = Ball.Y == 0 ? 1000 : -1000;
                    p.Vision.Observe(p, Players, Ball, owner, team, Tick);
                    if ((PreferShortCorner() || plans[team].Passing == 50 && CornerTargetsMarked(p)) &&
                        decisions.OpenCornerPass(p, support, Tick))
                    {
                        var mate = p.Vision.Contacts[support];
                        RememberCorner(p, 0);
                        p.Receiver = support;
                        Motion.Face(p, mate.X, mate.Y);
                        p.Vision.OwnCorner = (Tick, Ball.Y, MatchAction.Foot);
                        Send(p, MatchAction.Foot, mate.X, mate.Y, type);
                        DecisionEngine.SupportCorner(p, Ball.Y, MatchAction.Foot);
                        return;
                    }
                }
                // Der Eckball wird in einen Raum vor dem Tor geschlagen.
                // Das Vorzeichen des Versatzes folgt der Eckseite.
                int x = Depth(team, random.NextInt(94700, 100000));
                int y = 34000 + (Ball.Y == 0 ? 1 : -1) * random.NextInt(-6200, 6201);
                // Vor der Flanke entlang der Torlinie ins Feld schauen.
                p.LookX = 0;
                p.LookY = Ball.Y == 0 ? 1000 : -1000;
                y = OccupiedCornerLane(p, y);
                int dx = x - Ball.X, dy = y - Ball.Y;
                int distance = MatchMath.Length(dx, dy);
                p.FacingX = dx * 1000 / distance;
                p.FacingY = dy * 1000 / distance;
                // Der vorgesehene Empfänger kann den Ball verfehlen.
                // ResolveFlight erfasst später den wirklichen Kontakt.
                p.Receiver = -1;
                int nearest = int.MaxValue;
                for (int i = team * 11; i < (team + 1) * 11; i++)
                {
                    var mate = Players[i];
                    if (!CornerRunner(p, mate)) continue;
                    int gap = MatchMath.Distance(x, y, mate);
                    if (gap >= nearest) continue;
                    nearest = gap;
                    p.Receiver = i;
                }
                RememberCorner(p, p.Receiver < 0 ? 0 : Players[p.Receiver].PersonId);
                p.Vision.OwnCorner = (Tick, Ball.Y, MatchAction.Cross);
                Send(p, MatchAction.Cross, x, y, type);
                if (support >= 0) DecisionEngine.SupportCorner(p, Ball.Y, MatchAction.Cross);
                return;
            }
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            bool longFreeKick = type == Restart.DirectFreeKick && Depth(team, Ball.X) is >= 65000 and <= 77000;
            if (longFreeKick || (type is Restart.IndirectFreeKick or Restart.DirectFreeKick) &&
                InBox(1 - team, Ball.X, Ball.Y))
            {
                p.Vision.Observe(p, Players, Ball, owner, team, Tick);
                var outlet = decisions.FreeKickOutlet(p, random, quick, longFreeKick);
                p.Receiver = outlet.Receiver;
                Motion.Face(p, outlet.X, outlet.Y);
                Send(p, outlet.Action, outlet.X, outlet.Y, type);
                return;
            }
            if (type == Restart.DirectFreeKick && DirectShotArea(team, Ball.X, Ball.Y))
            {
                p.Vision.Observe(p, Players, Ball, owner, team, Tick);
                p.Receiver = DecisionEngine.FreeKickReceiver(p, random);
                if (p.Receiver >= 0)
                {
                    var target = p.Vision.Contacts[p.Receiver];
                    Motion.Face(p, target.X, target.Y);
                    Send(p, MatchAction.Foot, target.X, target.Y, type);
                    return;
                }
            }
            else
            {
                var target = RestartTarget(p, type, quick);
                if (type != Restart.Penalty)
                {
                    p.Receiver = target.Index;
                    if (type == Restart.ThrowIn)
                    {
                        Ball.Z = p.Profile.HeightCm * 10 + 200;
                        p.Vision.OwnThrow = (Tick, Ball.X, Ball.Y);
                    }
                    var action = type == Restart.GoalKick ? MatchAction.Switch : MatchAction.Foot;
                    Send(p, action, target.X, target.Y, type);
                    return;
                }
            }
            int aim = type == Restart.Penalty ? Kicking.PenaltyTarget(p, random)
                : 34000 + (random.NextInt(0, 2) == 0 ? -1 : 1) * random.NextInt(1000, 3001);
            p.Receiver = -1;
            Send(p, MatchAction.Shoot, Depth(team, 105000), aim, type);
        }

        private bool CornerRunner(MatchPlayer taker, MatchPlayer mate) =>
            mate.Active && mate != taker && !mate.Keeper && PitchVision.Visible(taker, mate.X, mate.Y) &&
            InBox(team, mate.X, mate.Y);

        // Führt ein Angreifer selbst aus, kann seine Spur leer bleiben.
        // Den Vorhalt an der nächsten besetzten Spurgrenze spiegeln,
        // bei grösseren Lücken höchstens bis zum Mitspieler verschieben.
        private int OccupiedCornerLane(MatchPlayer taker, int y)
        {
            int nearest = int.MaxValue, target = y;
            for (int i = team * 11; i < (team + 1) * 11; i++)
            {
                var mate = Players[i];
                if (!CornerRunner(taker, mate)) continue;
                int gap = Math.Abs(mate.Y - y);
                if (gap <= CornerLaneWidth / 2) return y;
                if (gap >= nearest) continue;
                nearest = gap;
                target = mate.Y + Math.Sign(y - mate.Y) * Math.Max(0, CornerLaneWidth - gap);
            }
            return target;
        }

        private MatchPlayer RestartTarget(MatchPlayer p, Restart type, bool quick)
        {
            int best = int.MaxValue; MatchPlayer target = p;
            for (int i = p.Side * 11; i < (p.Side + 1) * 11; i++)
            {
                var q = Players[i]; if (!q.Active || q == p || q.Keeper) continue;
                if (quick && !EarlyTarget(type, MatchMath.Distance(Ball.X, Ball.Y, q))) continue;
                int length = MatchMath.Distance(p.X, p.Y, q);
                int cost = Math.Abs(length - (type == Restart.GoalKick ? 46000 : type == Restart.KickOff ? 5000 : 11000));
                cost += Pressure(q) * 100 + random.NextInt(0, 3600);
                if (cost < best) { target = q; best = cost; }
            }
            return target;
        }
    }
}
