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
        private bool sawPasser;

        private void ResetCombination()
        {
            if (combinationRunner != null) combinationRunner.Outgoing = null;
            if (combinationWall != null) combinationWall.Layoff = null;
            combinationRunner = combinationWall = null;
            sawPasser = false;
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
            var view = combinationWall.Vision;
            int age = Tick - view.Ball.SeenAt;
            ref var source = ref view.Contacts[p.Index];
            sawPasser = view.Ball.Known && view.Owner == p.Index && view.AttackingSide == p.Side &&
                age >= 0 && age <= Math.Max(4, combinationWall.Reaction) && source.Known &&
                source.SeenAt == view.Ball.SeenAt;
        }

        // Vom ersten Teil der gesehenen Flugbahn bis zum vermuteten
        // Abspielpunkt zurückrechnen. Mehrere mögliche Quellen bleiben
        // mehrdeutig, auch wenn nur eine davon ein eingespielter Partner ist.
        private static bool RecognisedFlight(MatchPlayer p, int release, int passer)
        {
            var view = p.Vision;
            ref var ball = ref view.Ball;
            int age = ball.SeenAt - release;
            if (!ball.Known || view.Owner >= 0 || view.AttackingSide != p.Side ||
                view.BallAction is not (MatchAction.Foot or MatchAction.Lead) ||
                age <= 0 || age > Math.Min(12, 3 + p.Skill(Anticipation)) || view.BallAge != age)
                return false;
            // Der Sichtkontakt speichert die ursprüngliche Position auch
            // dann, wenn ein späterer Blick nur eine Schätzung liefert.
            var (bx, by) = ball.RelativeTo(p, 0);
            int radius = 1250 + age * 90;
            int candidate = -1;
            for (int i = 0; i < view.Contacts.Length; i++)
            {
                ref var seen = ref view.Contacts[i];
                if (!seen.Known || seen.SeenAt != ball.SeenAt) continue;
                var (x, y) = seen.RelativeTo(p, 0);
                int dx = bx - x - age * (ball.VX - seen.VX);
                int dy = by - y - age * (ball.VY - seen.VY);
                if (Math.Abs(dx) > radius || Math.Abs(dy) > radius ||
                    dx * dx + dy * dy > radius * radius) continue;
                if (candidate >= 0) return false;
                candidate = i;
            }
            return candidate == passer;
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
            // Der Passgeber kennt seinen Lauf. Dem Empfänger fehlt ohne
            // eigene Beobachtung die Zuordnung zur eingeübten Rückgabe.
            if (sawPasser || RecognisedFlight(p, pass.Tick, lastRelease))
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

        // Die Entscheidung für die Ablage muss noch zum Lauf passen.
        // Je besser die Abstimmung, desto länger reicht der letzte Blick.
        // Reaktion und Antizipation begrenzen den gemeinsamen Rhythmus.
        internal static bool ReadyForReturn(MatchPlayer p, int tick, TeamPlan plan)
        {
            if (p.Action != MatchAction.Lead || p.Layoff is not { } pass ||
                pass.Partner != p.Receiver || !Combine(plan, tick, pass.Tick)) return false;
            var view = p.Vision;
            int seen = view.Ball.SeenAt, age = tick - seen;
            int trust = p.CoordinationWith(pass.Partner);
            if (trust == 0 || !view.Ball.Known || view.Owner != p.Index || age < 0 ||
                age > trust || age > p.Reaction || age > 3 + p.Skill(Anticipation)) return false;
            ref var runner = ref view.Contacts[pass.Partner];
            if (!runner.Known || runner.SeenAt != seen) return false;
            int x = runner.X + age * runner.VX, y = runner.Y + age * runner.VY;
            if (!PitchVision.Visible(p, x, y) || Depth(p, x) > ObservedLine(p)) return false;

            int distance = MatchMath.Length(p.AimX - p.X, p.AimY - p.Y);
            int flight = Math.Clamp(distance / (400 + distance / 52), 3, 27);
            int risk = ProjectedLaneRisk(p, p.AimX, p.AimY, flight, 0, -1, false, Math.Min(age, 14));
            return ReturnBenefit(p, pass.Partner, seen, plan, p.AimX, p.AimY, risk) > 0;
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
