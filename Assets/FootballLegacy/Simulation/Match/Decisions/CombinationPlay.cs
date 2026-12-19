using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal sealed partial class MatchPlayer
    {
        internal (int Partner, int Tick, int Origin)? Outgoing;
        internal (int Partner, int Tick)? Layoff;
    }

    public sealed partial class MatchEngine
    {
        private MatchPlayer combinationRunner, combinationWall;

        private void ResetCombination()
        {
            if (combinationRunner != null) combinationRunner.Outgoing = null;
            if (combinationWall != null) combinationWall.Layoff = null;
            combinationRunner = combinationWall = null;
        }

        // Das eigene Zuspiel ist bekannt. Eine Antwort des Mitspielers
        // darf der Passgeber erst nach dessen tatsächlicher Annahme erwarten.
        private void StartCombination(MatchPlayer p, MatchAction action, Restart restart)
        {
            ResetCombination();
            if (restart != Restart.None || action is not (MatchAction.Foot or MatchAction.Lead) ||
                p.Keeper || p.Role is 1 or 2 or 4 || p.DefRole is 10 or 11 ||
                p.CoordinationWith(p.Receiver) == 0 || p.Receiver % 11 == 0) return;

            int depth = Depth(p.Side, p.X);
            if (depth < 34000 || depth > 92000) return;
            ref var mate = ref p.Vision.Contacts[p.Receiver];
            if (!mate.Known || mate.SeenAt > Tick || Tick - mate.SeenAt > Math.Max(4, p.Reaction) ||
                Math.Abs(mate.Y - p.Y) < 2300 || MatchMath.Distance(mate.X, mate.Y, p) > 16500) return;
            combinationRunner = p;
            combinationWall = Players[p.Receiver];
            p.Outgoing = (p.Receiver, Tick, depth);
        }

        private void ReceiveCombination(MatchPlayer p)
        {
            if (combinationRunner == null) return;
            if (p != combinationWall || p.Layoff != null || passIndex < 0 ||
                combinationRunner.Outgoing is not { } pass || Tick - pass.Tick > 3 * MatchMath.Hertz ||
                lastRelease != combinationRunner.Index || Ball.LastTouch != lastRelease ||
                Players[lastRelease] != combinationRunner || !combinationRunner.Active ||
                p.CoordinationWith(lastRelease) == 0)
            {
                ResetCombination();
                return;
            }
            p.Layoff = (lastRelease, pass.Tick);
        }
    }

    internal sealed partial class DecisionEngine
    {
        private static bool Combine(TeamPlan plan, int tick, int release) =>
            tick > release && tick - release <= 3 * MatchMath.Hertz &&
            plan.TimeWasting <= plan.Tempo && plan.Passing <= 75;

        // Nach dem Abspiel neben der Anspielstation durchlaufen. Bereits
        // gesehene Gegner können den Korridor wieder schliessen.
        private static bool FollowPass(MatchPlayer p, DecisionRole role, TeamPlan plan, int tick)
        {
            if (p.Outgoing is not { } pass || !Combine(plan, tick, pass.Tick) ||
                role.Runs < 20 || p.DefRole is 10 or 11 || p.Vision.Ball.SeenAt != tick) return false;
            int familiarity = p.CoordinationWith(pass.Partner);
            ref var mate = ref p.Vision.Contacts[pass.Partner];
            if (familiarity == 0 || !mate.Known || mate.SeenAt != tick ||
                !Nearby(p, mate.X, mate.Y)) return false;
            if (p.Vision.Owner != pass.Partner)
            {
                // Ein noch rollender Pass muss sich auf das Ziel zubewegen.
                ref var ball = ref p.Vision.Ball;
                if (p.Vision.Owner >= 0 || p.Vision.BallAction is not (MatchAction.Foot or MatchAction.Lead) ||
                    (long)(mate.X - ball.X) * ball.VX + (long)(mate.Y - ball.Y) * ball.VY <= 0) return false;
            }
            int depth = Depth(p, p.X), other = Depth(p, mate.X);
            int target = Math.Min(pass.Origin + 5500 + 160 * familiarity, other + 3100 + 120 * familiarity);
            target = Math.Min(target, Math.Min(100500, ObservedLine(p) - 1000));
            if (target < other + 800 || target <= depth + 800) return false;
            int x = Depth(p, target);
            int y = Math.Clamp(p.Y + Math.Clamp((mate.Y - p.Y) / 5, -2000, 2000), 2300, 65700);
            if (!PitchVision.Visible(p, x, y) || LaneRisk(p, x, y) > 16) return false;
            Move(p, x, y, 165 + role.Runs / 2 + 3 * p.Skill(OffTheBall) + 3 * familiarity);
            return true;
        }

        // Die Ablage konkurriert mit allen anderen Optionen. Nur einen
        // neu gesehenen, freien Lauf in Richtung Tor im Passfenster belohnen.
        private static int ReturnBenefit(MatchPlayer p, int runner, int tick, TeamPlan plan,
            int x, int y, int risk)
        {
            if (p.Layoff is not { } pass || pass.Partner != runner ||
                !Combine(plan, tick, pass.Tick) || risk > 8 || !PitchVision.Visible(p, x, y)) return 0;
            ref var mate = ref p.Vision.Contacts[runner];
            if (mate.SeenAt != tick || mate.VX * p.Direction <= WalkingSpeed ||
                (x - p.X) * p.Direction < 1800 || !Nearby(p, mate.X, mate.Y)) return 0;
            return p.CoordinationWith(runner);
        }
    }
}
