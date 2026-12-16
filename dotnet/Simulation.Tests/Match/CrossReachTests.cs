using System;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, 970)]
        [TestCase(1, 0, 970)]
        [TestCase(0, 68000, 970)]
        [TestCase(1, 68000, 970)]
        [TestCase(0, 0, 1080)]
        [TestCase(1, 68000, 1080)]
        public void ForecastAcceptsEveryReachableFirstHeader(int side, int edge, int gap)
        {
            var (game, p, _, _) = IncomingCorner(side, edge, wideCover: false);
            var engine = new DecisionEngine(Data.Value.RoleText);
            var b = game.Ball;
            int wing = edge == 0 ? -1 : 1;
            b.X = p.X;
            b.Y = p.Y + wing * (gap + 610);
            b.VX = 0; b.VY = -wing * 610;
            b.Z = 2010; b.VZ = -160; b.Age = 31;
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 100);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(100));
            Assert.That(engine.FindCross(p, 100, out int x, out int y, out int step), Is.True);
            BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(MatchMath.Distance(b.X, b.Y, p), Is.EqualTo(gap));
            Assert.That(Duels.CanReachHeader(p,b), Is.EqualTo(gap <= 980));
            TestContext.Progress.WriteLine($"Erster Kontakt {side}/{edge} · Abstand {gap}, Prognose nach {step} Schritten");
            if (gap <= 980)
            {
                Assert.That(step, Is.EqualTo(1));
                Assert.That((x,y), Is.EqualTo((b.X,b.Y)));
            }
            else Assert.That(step, Is.GreaterThan(1));
        }

        [TestCase(0, 0, false)]
        [TestCase(1, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 0, true)]
        [TestCase(1, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 68000, true)]
        public void ACloserTeammateMustBeAbleToReachTheCrossInHeight(int side, int edge, bool canJump)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge);
            var mate = game.Players[side * 11 + 1];
            int wing = edge == 0 ? -1 : 1;
            mate.X = p.X; mate.Y = p.Y + wing * 700;
            // Gleiche Körpergrösse, nur die Sprungfähigkeit unterscheidet sich.
            mate.Profile = p.Profile;
            mate.Boost(Jumping, (canJump ? 20 : 1) - mate.Skill(Jumping));
            p.Boost(Jumping, 20 - p.Skill(Jumping));
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + wing * 1900;
            b.VX = 0; b.VY = -wing * 600;
            b.Z = p.Profile.JumpReachCm * 10 + 710; b.VZ = -275; b.Age = 36;
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[mate.Index].SeenAt, Is.EqualTo(1));
            var engine = new DecisionEngine(Data.Value.RoleText);
            Assert.That(engine.FindCross(p, 1, out _, out _, out int arrival), Is.True);
            Assert.That(arrival, Is.EqualTo(2));
            for (int i = 0; i < arrival; i++) BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(Duels.CanReachHeader(p, b), Is.True);
            Assert.That(Duels.CanReachHeader(mate, b), Is.EqualTo(canJump));
            TestContext.Progress.WriteLine($"Übergabe {side}/{edge} · Ball {b.Z}, Reichweite {Duels.HeaderReach(mate,b.Age,out _)}, Deckung {p.Mark}");
            Assert.That(p.Mark, Is.EqualTo(canJump ? runner.Index : -1));
        }

        [TestCase(0, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 0, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 0, true)]
        [TestCase(1, 68000, true)]
        public void OnlyYieldACrossToAMateWhoCanAccelerateToTheContact(int side, int edge, bool quick)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge);
            int wing = edge == 0 ? -1 : 1;
            p.VY = wing * 210;
            var mate = game.Players[side * 11 + 1];
            mate.X = p.X; mate.Y = p.Y + wing * 570;
            mate.Boost(Acceleration, (quick ? 20 : 1) - mate.Skill(Acceleration));
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + wing * 4100;
            b.VX = 0; b.VY = -wing * 600; b.Z = 1600; b.VZ = -10; b.Age = 32;
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[mate.Index].SeenAt, Is.EqualTo(1));
            var engine = new DecisionEngine(Data.Value.RoleText);
            Assert.That(engine.FindCross(p, 1, out int x, out int y, out int arrival), Is.True);
            Assert.That(arrival, Is.EqualTo(4));
            int gap = MatchMath.Distance(x, y, mate);
            int reach = Duels.FirstHeaderRange + 10 * Motion.AccelerationLimit(mate);
            TestContext.Progress.WriteLine($"Antritt {side}/{edge} · Abstand {gap} mm, Reichweite {reach} mm, Deckung {p.Mark}");
            Assert.That(gap <= reach, Is.EqualTo(quick));
            Assert.That(p.Mark, Is.EqualTo(quick ? runner.Index : -1));
            if (!quick) Assert.That((p.TargetX, p.TargetY), Is.EqualTo((x, y)));
        }
    }
}
