using System;
using System.Linq;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private bool shootout;
        private MatchPlayer[][] eligible;
        private MatchPlayer[] shootoutKeepers;
        private int[] kicksTaken;
        private ShotKind shootoutShot;

        // ME-52. Beide Mannschaften schiessen auf dasselbe Tor. Nur auf dem
        // Platz verbliebene Spieler nehmen teil, einschliesslich der Torhüter.
        internal void BeginShootout()
        {
            if (shootout || Finished) throw new InvalidOperationException("Das Elfmeterschiessen kann nicht erneut beginnen.");
            int count = Math.Min(Players.Count(p => p.Side == 0 && p.Active), Players.Count(p => p.Side == 1 && p.Active));
            if (count == 0) throw new InvalidOperationException("Keine berechtigten Schützen.");
            shootoutKeepers = new MatchPlayer[2];
            eligible = new MatchPlayer[2][];
            kicksTaken = new int[2];
            for (int side = 0; side < 2; side++)
            {
                var active = Players.Where(p => p.Side == side && p.Active).ToArray();
                // Nach einem Platzverweis kann ein aktiver Feldspieler ins Tor.
                var keeper = active.FirstOrDefault(p => p.Keeper) ??
                    active.OrderByDescending(p => p.Profile.JumpReachCm).First();
                shootoutKeepers[side] = keeper;
                var field = active.Where(p => p != keeper).OrderByDescending(p => p.Skill(PlayerAttribute.Penalties));
                eligible[side] = field.Take(count - 1).Append(keeper).ToArray();
            }

            shootout = true;
            pending = Restart.None;
            owner = -1;
            team = random.NextInt(0, 2);
            shootoutShot = ShotKind.None;
        }

        private void ShootoutStep()
        {
            var order = eligible[team];
            var taker = order[kicksTaken[team] % order.Length];
            var keeper = shootoutKeepers[1 - team];
            if (shootoutShot == ShotKind.None) LaunchPenalty(taker, keeper);

            if (Ball.LastTouch == taker.Index && Tick >= keeper.NextThink)
                WatchPenalty(keeper);
            Motion.Step(keeper, shootout: true);
            Ball.Age++;
            var exit = BallPhysics.Step(Ball, setup.Surface, ballPath, out int count);
            // Der Torhüter prüft auch den Flugabschnitt bis zum Linienübertritt.
            // Ein Abpraller bleibt live, der Schütze darf nicht nachschiessen.
            bool secured = false;
            if (Ball.LastTouch == taker.Index)
            {
                var save = Keeping.TrySave(keeper, Ball, true, random, ballPath.AsSpan(0, count));
                if (save != SaveResult.Miss)
                {
                    secured = save == SaveResult.Caught;
                    Ball.LastTouch = keeper.Index;
                    exit = BallExit.None;
                }
            }
            bool stopped = Ball.Z == 110 && Ball.VX == 0 && Ball.VY == 0 && Ball.VZ == 0;
            if (exit == BallExit.None && !secured && !stopped) return;

            bool scored = exit == BallExit.RightGoal;
            if (scored) totals[team].PenaltyShootout++;
            events.Add(new MatchEvent(Tick, taker, EventKind.Shootout, scored, 94000, 34000,
                Ball.X, Ball.Y, keeper.PersonId, MatchAction.Shoot, shootoutShot, Restart.Penalty));
            kicksTaken[team]++;
            shootoutShot = ShotKind.None;
            team = 1 - team;

            int lead = totals[0].PenaltyShootout - totals[1].PenaltyShootout;
            if (kicksTaken[0] >= 5 && kicksTaken[1] >= 5)
            {
                if (kicksTaken[0] == kicksTaken[1] && lead != 0) Finish();
            }
            else if (lead > 5 - kicksTaken[1] || -lead > 5 - kicksTaken[0]) Finish();
        }

        private void LaunchPenalty(MatchPlayer taker, MatchPlayer keeper)
        {
            foreach (var p in Players)
            {
                if (!p.Active) continue;
                p.X = p.TargetX = 52500 + (p.Side == 0 ? -1800 : 1800);
                p.Y = p.TargetY = 34000 + (p.Index % 11 - 5) * 1100;
                p.VX = p.VY = p.Speed = p.FacingY = p.LookY = 0;
                p.FacingX = p.LookX = 1000;
                p.Action = MatchAction.Hold;
                p.Receiver = p.Mark = -1;
            }
            var waiting = shootoutKeepers[team];
            waiting.X = waiting.TargetX = 105000;
            waiting.Y = waiting.TargetY = 13840;
            keeper.X = keeper.TargetX = 105000;
            keeper.Y = keeper.TargetY = 34000;
            keeper.Direction = -1;
            keeper.Vision.Reset();
            keeper.NextThink = Tick;
            keeper.LookX = keeper.FacingX = -1000;
            taker.Direction = 1;
            taker.X = taker.TargetX = Ball.X = 94000;
            taker.Y = taker.TargetY = Ball.Y = 34000;
            Ball.Z = 110;
            Ball.Age = Ball.VX = Ball.VY = Ball.VZ = Ball.Spin = 0;
            Ball.LastTouch = taker.Index;
            Ball.Action = taker.Action = MatchAction.Shoot;
            taker.AimX = 105000;
            taker.AimY = Kicking.PenaltyTarget(taker, random);
            shootoutShot = Kicking.Kick(Ball, taker, taker.Action, taker.AimX, taker.AimY,
                0, setup.Surface, setup.Rain, Restart.Penalty, random);
        }
    }
}
