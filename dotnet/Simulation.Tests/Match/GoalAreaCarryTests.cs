using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Partie 374, Schritt 98893. 113 hat eine Flanke abgefangen.
        // Der zweite Kontakt steht an, 502 läuft aus 5 m Entfernung an.
        private MatchPlayer GoalAreaCarry(int side, bool closing, int depth = 3122, int lateral = 4060,
            int across = 2742, bool hidden = false, bool stale = false, bool fastReaction = false,
            int wait = 0, int gap = 4224, int offset = 552, int outlet = 0)
        {
            var game = Game(374);
            var p = game.Players[11 * side + 3];
            var q = game.Players[11 * (1 - side) + 9];
            foreach (var player in game.Players) player.Active = player == p || player == q;
            int d = p.Direction, run = closing ? -d : d;
            p.X = side == 0 ? depth : 105000 - depth;
            p.Y = 34000 + lateral * d;
            p.FacingX = (hidden ? -942 : 942) * d;
            p.FacingY = (hidden ? 333 : -333) * d;
            p.VX = 25 * d; p.VY = 13 * d;
            p.Fatigue = fastReaction ? 0 : 90;
            p.Boost(PlayerAttribute.Anticipation, (fastReaction ? 20 : 7) - p.Skill(PlayerAttribute.Anticipation));
            p.Boost(PlayerAttribute.Concentration, (fastReaction ? 20 : 5) - p.Skill(PlayerAttribute.Concentration));
            q.X = p.X + gap * d; q.Y = p.Y + across * d;
            q.VX = 154 * run; q.VY = 92 * run;
            if (outlet > 0)
            {
                var mate = game.Players[11 * side + 7];
                mate.Active = true;
                mate.X = p.X + outlet * d;
                mate.Y = p.Y - 11500 * d;
                mate.VX = 130 * d;
                mate.VY = -60 * d;
            }
            game.SetScene(p.Index);
            var b = game.Ball;
            b.X += offset * d; b.Y -= 277 * d;
            b.VX = 268 * d; b.VY = -101 * d;
            b.Z = 110; b.Action = MatchAction.Hold;
            if (stale)
                p.Vision.Contacts[q.Index].See(q.X - q.VX, q.Y - q.VY, q.VX, q.VY, 98892);
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, b, p.Index, side,
                new TeamPlan(), 98893, 0, new SimulationRandom(374), preparation: wait);
            Assert.That(p.Vision.Contacts[q.Index].Known, Is.EqualTo(!hidden || stale));
            Assert.That(p.Reaction, Is.EqualTo(fastReaction ? 4 : 16));
            return p;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void GoalAreaCarrySeesAnApproachingOpponentBeforeTheNextDecision(int side)
        {
            var pressing = GoalAreaCarry(side, true);
            var retreat = GoalAreaCarry(side, false);
            int Option(MatchPlayer p, MatchAction a) => p.Options[(int)a];
            TestContext.Progress.WriteLine($"Torraum {side} · Anlauf {Option(pressing, MatchAction.Clear)}/{Option(pressing, MatchAction.Dribble)} · Rückzug {Option(retreat, MatchAction.Clear)}/{Option(retreat, MatchAction.Dribble)}");
            Assert.That(Option(pressing, MatchAction.Clear), Is.GreaterThan(Option(retreat, MatchAction.Clear)));
            Assert.That(Option(pressing, MatchAction.Dribble), Is.LessThan(Option(retreat, MatchAction.Dribble)));
            Assert.That(Option(pressing, MatchAction.Shoot), Is.EqualTo(Option(retreat, MatchAction.Shoot)));
            Assert.That(pressing.Action, Is.EqualTo(MatchAction.Clear));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void GoalAreaCarryNeedsCurrentSightAndAReachableChallenge(int side)
        {
            foreach (var mode in new[] { "hidden", "stale", "later", "far", "wide", "outside", "ball", "wing", "wait", "lost" })
            {
                MatchPlayer Scene(bool closing) => GoalAreaCarry(side, closing,
                    hidden: mode is "hidden" or "stale", stale: mode == "stale", fastReaction: mode == "later",
                    gap: mode == "far" ? 10300 : 4224, across: mode == "wide" ? 8600 : 2742,
                    depth: mode == "outside" ? 6500 : mode == "ball" ? 5200 : 3122,
                    lateral: mode == "wing" ? 11000 : 4060, wait: mode == "wait" ? 1 : 0,
                    offset: mode == "lost" ? 1400 : 552);
                Assert.That(Scene(true).Options, Is.EqualTo(Scene(false).Options), mode);
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void GoalAreaCarryRiskDoesNotOverrideAnImmediateExitPass(int side)
        {
            var p = GoalAreaCarry(side, true, outlet: 20700);
            TestContext.Progress.WriteLine($"Ausweg {side} · {p.Action} · {string.Join(",", p.Options)}");
            Assert.That(p.Action, Is.AnyOf(MatchAction.Foot, MatchAction.Lead, MatchAction.Through));
            Assert.That(p.Receiver, Is.EqualTo(side * 11 + 7));
            Assert.That(p.Options[(int)p.Action], Is.GreaterThan(p.Options[(int)MatchAction.Clear]));
        }
    }
}
