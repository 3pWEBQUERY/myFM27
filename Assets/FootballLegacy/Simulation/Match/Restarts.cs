using System;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private Restart pending;
        private int kickerIndex, wait, stoppage;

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

        private void Stop(int side, Restart type, int x, int y, int kicker = -1)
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
            ProcessWindow();
            kickerIndex = kicker < 0 ? FindKicker(side, type, x, y) : kicker;
            if (!Players[kickerIndex].Active) kickerIndex = FindKicker(side, type, x, y);
            Ball.LastTouch = kickerIndex;
            Log(Players[kickerIndex], EventKind.Restart, true, type);
            wait = type switch
            {
                Restart.KickOff => periodTicks == 0 ? 16 : 240,
                Restart.ThrowIn => 72,
                Restart.Penalty => 210,
                Restart.Corner => 155,
                Restart.GoalKick => 124,
                Restart.DropBall => 32,
                _ => 100
            };
            if (plans[side].TimeWasting > 50 && periodTicks > 0)
                wait += (plans[side].TimeWasting - 50) * 2;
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
                tx = Depth(p.Side, Math.Min(47500, depth * 4 / 5)); ty = p.BaseY;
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
            else if (p.Side != team && !p.Keeper && MatchMath.Distance(x, y, p) < 9150)
            {
                int gap = type == Restart.ThrowIn ? 2100 : 9250;
                tx = Math.Clamp(x + Direction(team) * gap, 0, 105000);
                ty = Math.Clamp(y + (p.Y > y ? 1 : -1) * gap, 0, 68000);
            }
            else if (type == Restart.ThrowIn && p.Side == team && slot == (kickerIndex % 11 == 6 ? 7 : 6))
            {
                tx = Math.Clamp(x + Direction(team) * 5000, 1000, 104000);
                ty = y == 0 ? 8000 : 60000;
            }
            p.TargetX = tx; p.TargetY = ty; p.Speed = p.Index == kickerIndex ? 340 : 215;
            p.Mark = p.Receiver = -1;
        }

        private void DeadBall()
        {
            var p = Players[kickerIndex];
            if (wait > 0 || MatchMath.Distance(Ball.X, Ball.Y, p) > 680)
            {
                foreach (var q in Players) if (q.Active) Motion.Step(q);
                if (wait > 0) wait--;
                if (periodTicks > 0 && !(pending == Restart.KickOff && periodTicks <= 16)) lostTicks++;
                return;
            }
            var type = pending;
            pending = Restart.None; owner = p.Index; Ball.LastTouch = owner;
            attackStart = setAt = Tick; attackZone = Ball.Y / 23000; attackPasses = 0; buildRestart = type;
            foreach (var q in Players) q.NextThink = Tick + 1;
            if (type == Restart.DropBall)
            {
                owner = -1; Ball.Z = 1200; Ball.VZ = -20; Ball.Action = MatchAction.Hold;
                return;
            }
            var target = RestartTarget(p, type);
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

        private MatchPlayer RestartTarget(MatchPlayer p, Restart type)
        {
            int best = int.MaxValue; MatchPlayer target = p;
            for (int i = p.Side * 11; i < (p.Side + 1) * 11; i++)
            {
                var q = Players[i]; if (!q.Active || q == p || q.Keeper) continue;
                int length = MatchMath.Distance(p.X, p.Y, q);
                int cost = Math.Abs(length - (type == Restart.GoalKick ? 46000 : type == Restart.KickOff ? 5000 : 11000));
                cost += Pressure(q) * 100 + random.NextInt(0, 3600);
                if (cost < best) { target = q; best = cost; }
            }
            return target;
        }
    }
}
