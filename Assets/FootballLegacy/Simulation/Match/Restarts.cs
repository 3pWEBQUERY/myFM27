using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private Restart pending;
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

        private void Prepare(MatchPlayer p, Restart type, int x, int y)
        {
            int slot = p.Index % 11;
            int depth = Depth(p.Side, p.BaseX);
            int tx = p.X, ty = p.Y;
            if (p.Index == kickerIndex) { tx = x; ty = y; }
            else if (type == Restart.KickOff)
            {
                tx = Depth(p.Side, Math.Min(p.Side == team ? 47500 : 43000, depth * 4 / 5)); ty = p.BaseY;
            }
            else if (type == Restart.Penalty)
            {
                if (p.Keeper && p.Side != team) { tx = Depth(team, 105000); ty = 34000; }
                else if (!p.Keeper) { tx = Depth(team, 86000 - slot % 3 * 2300); ty = 5000 + slot * 5500 + (p.Side == team ? 0 : 1200); }
            }
            else if (type == Restart.Corner && !p.Keeper)
            {
                int lane = (slot - 1) % 5;
                bool front = p.Side == team ? slot >= 6 : slot <= 5;
                int d = front ? 97000 - (slot % 3) * 1300 : 55000 + lane * 5500;
                tx = Depth(team, d + (p.Side == team ? 0 : 1150)); ty = front ? 23000 + lane * 5500 : 4500 + lane * 14000;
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
                        tx = x + Direction(team) * gap;
                        ty = y + (34000 - y) * gap / range + (2 * slot - 5) * 360;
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

        private void DeadBall()
        {
            var p = Players[kickerIndex];
            // Bei einem Wechsel läuft die zusätzliche Wartezeit voll ab.
            bool quick = wait > 0 && wait == normalPreparation && CanRestartEarly();
            if (wait > 0 && !quick || MatchMath.Distance(Ball.X, Ball.Y, p) > 680)
            {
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
            foreach (var q in Players) q.NextThink = Tick + 1;
            if (type == Restart.DropBall)
            {
                owner = -1; Ball.Z = 1200; Ball.VZ = -20; Ball.Action = MatchAction.Hold;
                return;
            }
            var target = RestartTarget(p, type, quick);
            int tx = target.X, ty = target.Y;
            p.Receiver = target.Index;
            var action = MatchAction.Foot;
            if (type == Restart.Penalty || type == Restart.DirectFreeKick &&
                Depth(team, Ball.X) > 77000 && Math.Abs(Ball.Y - 34000) < 17000)
            {
                action = MatchAction.Shoot;
                tx = Depth(team, 105000); ty = 34000 + (random.NextInt(0, 2) == 0 ? -1 : 1) * random.NextInt(1000, 3001);
                p.Receiver = -1;
            }
            if (type == Restart.Corner)
            {
                action = MatchAction.Cross;
                tx = Depth(team, random.NextInt(94700, 100000)); ty = 34000 + random.NextInt(-6200, 6201);
            }
            if (type == Restart.GoalKick) action = MatchAction.Switch;
            if (type == Restart.ThrowIn) Ball.Z = p.Profile.HeightCm * 10 + 200;
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            Send(p, action, tx, ty, type);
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
