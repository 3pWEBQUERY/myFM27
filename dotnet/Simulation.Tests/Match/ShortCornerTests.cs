using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine ShortCornerSetup(int side, int edge, int slot, int passing,
            int press = 50, bool protect = false, bool noSupport = false)
        {
            var setup = new MatchSetup(979);
            var attack = side == 0 ? setup.Home : setup.Away;
            attack.Passing = passing;
            if (protect)
            {
                attack.Mentality = 44;
                attack.TimeWasting = 70;
            }
            (side == 0 ? setup.Away : setup.Home).Press = press;
            var game = Data.Value.Create(setup);
            var kicker = game.Players[11 * side + slot];
            kicker.X = side == 0 ? 105000 : 0;
            kicker.Y = edge;
            if (noSupport)
                for (int i = 1; i <= 5; i++)
                    if (i != slot) game.Players[11 * side + i].Active = false;
            game.Stop(side, Restart.Corner, kicker.X, edge, kicker.Index);
            return game;
        }

        [TestCase(0, 0, 1)]
        [TestCase(1, 0, 1)]
        [TestCase(0, 68000, 1)]
        [TestCase(1, 68000, 1)]
        [TestCase(0, 0, 6)]
        [TestCase(1, 68000, 6)]
        public void ShortCornerUsesASeenOutletAndKeepsTheBallOnTheGrass(int side, int edge, int slot)
        {
            var game = ShortCornerSetup(side, edge, slot, 25);
            var kicker = game.Players[side * 11 + slot];
            var receiver = game.Players[side * 11 + (slot == 1 ? 2 : 1)];
            int run = MatchMath.Distance(receiver.TargetX, receiver.TargetY, receiver);
            var kick = DeliverCorner(game);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(run, Is.GreaterThan(0));
            Assert.That(kick.Tick, Is.EqualTo(491));
            Assert.That(kick.TargetId, Is.EqualTo(receiver.PersonId));
            Assert.That(kicker.Vision.Contacts[receiver.Index].SeenAt, Is.EqualTo(kick.Tick));
            Assert.That(MatchMath.Distance(kick.X, kick.Y, receiver), Is.InRange(6000, 11000));
            Assert.That((kick.EndX, kick.EndY), Is.EqualTo((receiver.X, receiver.Y)));
            int speed = MatchMath.Length(game.Ball.VX, game.Ball.VY);
            Assert.That(speed, Is.InRange(320, 750));
            Assert.That(game.Ball.VZ, Is.Zero);
            while (game.Tick <= kick.Tick + 35 && game.Ball.LastTouch == kicker.Index)
            {
                game.Step();
                Assert.That(game.Ball.Z, Is.EqualTo(110));
                if (game.Tick == kick.Tick + 1)
                {
                    Assert.That((kicker.TargetX - kicker.X) * kicker.Direction, Is.LessThan(0));
                    Assert.That(kicker.TargetY, Is.Not.EqualTo(receiver.Y));
                }
            }
            Assert.That(game.Ball.LastTouch, Is.EqualTo(receiver.Index));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Offside), Is.False);
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Pass && e.Restart == Restart.Corner), Is.EqualTo(1));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void ShortCornerCanKeepPossessionWhenThePlanProtectsALead(int side, int edge)
        {
            var game = ShortCornerSetup(side, edge, 3, 50, protect: true);
            var kick = DeliverCorner(game);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(kick.Restart, Is.EqualTo(Restart.Corner));
        }

        [TestCase(0, 0, 25, 75, false)]
        [TestCase(1, 68000, 25, 75, false)]
        [TestCase(0, 68000, 25, 50, true)]
        [TestCase(1, 0, 25, 50, true)]
        [TestCase(0, 0, 50, 50, false)]
        [TestCase(1, 68000, 75, 50, false)]
        public void ShortCornerFallsBackToACrossWithoutAnOpenOffer(int side, int edge, int passing, int press, bool absent)
        {
            var game = ShortCornerSetup(side, edge, 3, passing, press, noSupport: absent);
            var kick = DeliverCorner(game);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(game.Ball.VZ, Is.GreaterThan(100));
            if (press > 50)
            {
                var marker = game.Players[11 * (1 - side) + 6];
                var outlet = game.Players[11 * side + 1];
                Assert.That(MatchMath.Distance(kick.X, kick.Y, marker), Is.InRange(9150, 12000));
                Assert.That(MatchMath.Distance(outlet.X, outlet.Y, marker), Is.LessThan(3000));
            }
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        public void ShortCornerTakerGetsOnsideBeforeTheFirstPossibleReturn(int side, int edge)
        {
            var game = ShortCornerSetup(side, edge, 1, 25);
            var kicker = game.Players[side * 11 + 1];
            var receiver = game.Players[side * 11 + 2];
            var kick = DeliverCorner(game);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            while (game.Tick < kick.Tick + 35 && game.Ball.LastTouch == kicker.Index) game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(receiver.Index));
            int readyAt = (int)typeof(MatchEngine).GetField("ready", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)!.GetValue(game)!;
            Assert.That(readyAt - game.Tick, Is.InRange(1, 22));
            while (game.Tick < readyAt - 1) game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(receiver.Index));
            int gap = (game.OffsideLine(side) - kicker.X) * kicker.Direction;
            TestContext.Progress.WriteLine($"Kurze Ecke {side}/{edge} · Rückpass ab {readyAt} · Abstand zur Linie {gap} mm");
            Assert.That(gap, Is.GreaterThanOrEqualTo(0));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void ShortCornerCannotUseLastStepsSighting(int side, int edge)
        {
            var game = ShortCornerSetup(side, edge, 1, 25);
            var kicker = game.Players[side * 11 + 1];
            var receiver = game.Players[side * 11 + 2];
            var kick = DeliverCorner(game);
            var engine = new DecisionEngine(Data.Value.RoleText);
            Assert.That(engine.OpenCornerPass(kicker, receiver.Index, kick.Tick), Is.True);
            kicker.Vision.Ball.SeenAt++;
            Assert.That(engine.OpenCornerPass(kicker, receiver.Index, kick.Tick + 1), Is.False);
        }
    }
}
