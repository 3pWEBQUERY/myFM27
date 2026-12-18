using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(3, 20)]
        [TestCase(20, 3)]
        [TestCase(3, 11)]
        [TestCase(0, 20)]
        [TestCase(0, 11)]
        [TestCase(4, 7)]
        [TestCase(19, 14)]
        public void ObserversSeeTheSameInstantBeforeEitherPlayerMoves(int first, int second)
        {
            var match = Game(226);
            match.SetScene(-1);
            var a = match.Players[first];
            var b = match.Players[second];
            foreach (var p in match.Players) p.Active = p == a || p == b;
            match.Ball.X = 52500;
            match.Ball.Y = 34000;
            a.X = 46700; a.Y = 32900; a.VX = 226; a.VY = 39;
            b.X = 58300; b.Y = 35100; b.VX = -281; b.VY = -58;
            a.FacingX = 1000; b.FacingX = -1000;
            match.Step();
            Assert.That(a.X, Is.GreaterThan(46700));
            Assert.That(b.X, Is.LessThan(58300));
            var seenByA = a.Vision.Contacts[second];
            var seenByB = b.Vision.Contacts[first];
            Assert.That((seenByA.SeenAt, seenByB.SeenAt), Is.EqualTo((1, 1)));
            Assert.That((seenByA.X, seenByA.Y, seenByA.VX, seenByA.VY),
                Is.EqualTo((58300, 35100, -281, -58)));
            Assert.That((seenByB.X, seenByB.Y, seenByB.VX, seenByB.VY),
                Is.EqualTo((46700, 32900, 226, 39)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void OnlyPlayersDueForAReactionRefreshTheirView(int side)
        {
            var match = Game(226);
            match.SetScene(-1);
            var moving = match.Players[side * 11 + 5];
            var watching = match.Players[(1 - side) * 11 + 6];
            foreach (var p in match.Players) p.Active = p == moving || p == watching;
            match.Ball.X = 52500;
            match.Ball.Y = 34000;
            moving.X = 42600; moving.Y = moving.TargetY = 34000;
            moving.TargetX = 52500; moving.Speed = 198; moving.VX = 198;
            moving.FacingX = 1000; moving.NextThink = 4;
            watching.X = 57600; watching.Y = 34000; watching.FacingX = -1000;
            match.Step();
            Assert.That(moving.X, Is.EqualTo(42798));
            Assert.That(moving.Vision.Ball.Known, Is.False);
            Assert.That(watching.Vision.Contacts[moving.Index].X, Is.EqualTo(42600));
            match.Step();
            Assert.That(watching.Vision.Contacts[moving.Index].SeenAt, Is.EqualTo(1));
            Assert.That(moving.X, Is.EqualTo(42996));
        }
    }
}
