using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private Restart pending;
        private const int CornerLaneWidth = 5500;
        private int detourUntil;
        private int kickerIndex, wait, stoppage, normalPreparation, preparationAtStart;

        private int FindKicker(int side, Restart type, int x, int y)
        {
            int choice = -1, best = int.MaxValue;
            for (int i = side * 11; i < (side + 1) * 11; i++)
            {
                var p = Players[i]; if (!p.Active) continue;
                if (type == Restart.GoalKick && p.Keeper) return i;
                int value = MatchMath.Distance(x, y, p);
                if (type == Restart.KickOff && i % 11 == 9) return i;
                if (p.Keeper) value += 160000;
                if (type == Restart.Penalty) value -= 15000 * p.Skill(PlayerAttribute.Penalties);
                if (type == Restart.Corner) value -= 1200 * p.Skill(PlayerAttribute.Corners);
                if (type == Restart.DirectFreeKick) value -= 1400 * p.Skill(PlayerAttribute.FreeKicks);
                if (value < best) { choice = i; best = value; }
            }
            return choice;
        }

        internal void Stop(int side, Restart type, int x, int y, int kicker = -1)
        {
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
            detourUntil = 0;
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
            Ball.LastTouch = kickerIndex;
            Log(Players[kickerIndex], EventKind.Restart, true, type);
            foreach (var p in Players) if (p.Active) Prepare(p, type, x, y);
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
                bool front = p.Side == team ? slot >= 6 : slot <= 5;
                // Angreifer und Bewacher beziehen dieselbe Spur. Der
                // Verteidiger steht jeweils zwischen Gegenspieler und Tor.
                int d = front ? 97000 - (lane % 3) * 1300 : 55000 + lane * 5500;
                tx = Depth(team, d + (p.Side == team ? 0 : 1150));
                int width = front ? 23000 + lane * CornerLaneWidth : 4500 + lane * 14000;
                ty = y == 0 ? width : MatchMath.WidthMm - width;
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
                }
            }
            p.TargetX = tx; p.TargetY = ty; p.Speed = p.Index == kickerIndex ? 340 : 215;
            p.Mark = p.Receiver = -1;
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
            bool option = false;
            foreach (var player in Players)
            {
                if (!player.Active || player.Index == kickerIndex) continue;
                int distance = MatchMath.Distance(Ball.X, Ball.Y, player);
                if (player.Side == team)
                {
                    if (!player.Keeper && EarlyTarget(pending, distance)) option = true;
                }
                else if (pending == Restart.GoalKick ? InBox(1 - team, player.X, player.Y)
                    : distance < (pending == Restart.ThrowIn ? 2000 : 9150)) return false;
            }
            return option;
        }

        // Steht der Schütze unmittelbar vor einem anderen Spieler, läuft
        // er erst seitlich an diesem vorbei. Er bleibt an Beschleunigung,
        // Körperkontakt und den tatsächlichen Ort des ruhenden Balls gebunden.
        private void ApproachRestart(MatchPlayer taker)
        {
            if (taker.TargetX != Ball.X || taker.TargetY != Ball.Y)
            {
                if (Tick < detourUntil && MatchMath.Distance(taker.TargetX, taker.TargetY, taker) > 240) return;
                taker.TargetX = Ball.X;
                taker.TargetY = Ball.Y;
            }
            if (Math.Abs(taker.VX) + Math.Abs(taker.VY) > 30) return;
            int dx = Ball.X - taker.X, dy = Ball.Y - taker.Y;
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
                detourUntil = Tick + MatchMath.Hertz;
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
                ApproachRestart(p);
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
                p.Vision.OwnCorner = (Tick, Ball.Y);
                Send(p, MatchAction.Cross, x, y, type);
                return;
            }
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            if (type == Restart.DirectFreeKick && Depth(team, Ball.X) > 77000)
            {
                p.Vision.Observe(p, Players, Ball, owner, team, Tick);
                int receiver = DecisionEngine.FreeKickReceiver(p, random);
                if (Math.Abs(Ball.Y - 34000) >= 17000)
                {
                    var wide = DecisionEngine.WideFreeKick(p, setup.Surface, receiver);
                    if (wide.Receiver >= 0)
                    {
                        p.Receiver = wide.Receiver;
                        Motion.Face(p, wide.X, wide.Y);
                        Send(p, wide.Action, wide.X, wide.Y, type);
                        return;
                    }
                }
                else if (receiver >= 0)
                {
                    p.Receiver = receiver;
                    var target = p.Vision.Contacts[receiver];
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

    internal sealed partial class DecisionEngine
    {
        // Auf dem Flügel kann der Schütze nach der Prüfung des freien
        // Kurzpasses in den Strafraum flanken oder den Ball sichern.
        internal static (int Receiver, MatchAction Action, int X, int Y) WideFreeKick(
            MatchPlayer p, PitchSurface surface, int shortPass)
        {
            ref var ball = ref p.Vision.Ball;
            // Ohne zwei beobachtete Gegner ist nur ein Abnehmer bis zur
            // Höhe des Balls sicher vor einem Abseitspfiff.
            int opponents = 0;
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
                if (p.Vision.Contacts[i].Known) opponents++;
            int line = opponents >= 2 ? ObservedLine(p) : Depth(p, ball.X);
            if (shortPass >= 0)
            {
                ref var free = ref p.Vision.Contacts[shortPass];
                if (Depth(p, free.X) <= line) return (shortPass, MatchAction.Foot, free.X, free.Y);
            }

            int threat = Threat(Depth(p, ball.X), Math.Abs(ball.Y - Centre));
            int best = int.MinValue;
            var choice = (-1, MatchAction.Foot, 0, 0);
            for (int i = 11 * p.Side + 1; i < 11 * (p.Side + 1); i++)
            {
                ref var mate = ref p.Vision.Contacts[i];
                if (i == p.Index || !mate.Known) continue;
                int depth = Depth(p, mate.X), wide = Math.Abs(mate.Y - Centre);
                if (depth > line) continue;
                int distance = MatchMath.Length(mate.X - ball.X, mate.Y - ball.Y);
                if (distance < 2000) continue;
                if (distance <= 18000)
                {
                    int steps = Kicking.FlightSteps(distance, Kicking.GroundSpeed(distance, MatchAction.Foot, surface));
                    int risk = LaneRisk(p, mate.X, mate.Y, steps, fromBall: true);
                    int value = Threat(depth, wide) - risk - distance / 1000;
                    if (risk < 28 && value > best)
                    {
                        best = value;
                        choice = (i, MatchAction.Foot, mate.X, mate.Y);
                    }
                }
                // Abseits zählt am Start. Der Vorhalt darf die Linie kreuzen.
                int target = Math.Min(100000, depth + 1700);
                if (target < Length - 16500 || wide >= 15000) continue;
                int x = Depth(p, target);
                int lead = Math.Clamp(distance / (400 + distance / 52), 3, 27);
                int y = mate.Y + Math.Clamp(mate.VY * lead, -4800, 4800);
                int flight = AerialFlight(p, x, y, true);
                // Gleiche Reaktions- und Bremszeit wie beim Flankenentscheid
                // aus dem Spiel, danach höchstens 5 m/s zum Kopfball.
                int drift = Math.Min(flight, 9 + MatchMath.Length(mate.VX, mate.VY) / 40);
                int remaining = MatchMath.Length(x - mate.X - mate.VX * drift, y - mate.Y - mate.VY * drift);
                if (remaining > Duels.FirstHeaderRange + 250 * (flight - drift)) continue;
                int interception = LaneRisk(p, x, y, flight, 1680, fromBall: true);
                int gain = Threat(target, Math.Abs(y - Centre)) - interception / 3;
                if (gain <= threat || gain <= best) continue;
                choice = (i, MatchAction.Cross, x, y);
                best = gain;
            }
            return choice;
        }
    }
}
