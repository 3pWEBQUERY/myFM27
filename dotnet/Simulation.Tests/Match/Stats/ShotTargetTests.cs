using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(34000, 800, 1000, 12, true)]
        [TestCase(29000, 800, 1000, 12, false)] // neben das Tor
        [TestCase(34000, 800, 1000, 550, false)] // über die Latte
        [TestCase(30280, 800, 1000, 12, false)] // zurück vom Pfosten
        [TestCase(34000, 110, 100, 0, false)] // bleibt vor der Linie liegen
        public void KeeperCreditRequiresAnUnopposedGoal(int y, int z, int vx, int vz, bool expected)
        {
            var game = ShotAtStationaryKeeper(101000, y, z, vx, vz, 101050, y);
            game.Step();
            var contact = game.Events.Single(e => e.Kind == EventKind.Save);
            Assert.That(contact.Success, Is.EqualTo(expected));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Goal), Is.False);
        }

        [TestCase(34000, true)]
        [TestCase(29000, false)]
        public void KeeperCreditUsesAnExitAlreadyReachedInTheContactStep(int y, bool expected)
        {
            var game = ShotAtStationaryKeeper(104100, y, 800, 1400, 12, 104400, y);
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).Success, Is.EqualTo(expected));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Goal), Is.False);
        }

        [TestCase(PitchSurface.Dry, false)]
        [TestCase(PitchSurface.Poor, false)]
        [TestCase(PitchSurface.Wet, true)]
        public void KeeperCreditAccountsForRollingResistance(PitchSurface surface, bool expected)
        {
            var game = ShotAtStationaryKeeper(101000, 34000, 110, 190, 0, 101050, 34000, surface);
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).Success, Is.EqualTo(expected));
        }

        [TestCase(0, true)]
        [TestCase(-58, false)]
        [TestCase(58, true)]
        public void KeeperCreditRetainsSpinBeforeTheGloveResetsIt(int spin, bool expected)
        {
            var game = ShotAtStationaryKeeper(101000, 30650, 800, 900, 12, 101050, 30650);
            game.Ball.Spin = spin;
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).Success, Is.EqualTo(expected));
            Assert.That(game.Ball.Spin, Is.Zero);
        }

        // Ein echter Abschluss erzeugt Schuss und Statistik. Anschliessend werden
        // nur Flugbahn und Torwart für den nächsten Kontakt genau positioniert.
        private MatchEngine HeaderWithKeeperContact(int y)
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[9];
            foreach (var player in game.Players) player.Active = player == p;
            p.X = p.TargetX = 94700;
            p.Y = p.TargetY = 34000;
            p.NextThink = 100;
            p.Boost(PlayerAttribute.Heading, 20 - p.Skill(PlayerAttribute.Heading));
            p.Boost(PlayerAttribute.Anticipation, 12 - p.Skill(PlayerAttribute.Anticipation));
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y - 600; b.VY = 600;
            b.Z = Duels.HeaderReach(p, 6, out _); b.Action = MatchAction.Cross; b.LastTouch = 7; b.Age = 29;
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Shot, Is.EqualTo(ShotKind.Header));
            var keeper = game.Players[11];
            keeper.Active = true;
            keeper.NextThink = 100;
            keeper.X = keeper.TargetX = 101500;
            keeper.Y = keeper.TargetY = y + 700;
            b.X = 101000; b.Y = y; b.Z = 800; b.Age = 12; b.Spin = 0;
            b.VX = 1600; b.VY = 0; b.VZ = 12;
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).PlayerId, Is.EqualTo(keeper.PersonId));
            return game;
        }

        [TestCase(29000, false)]
        [TestCase(34000, true)]
        public void KeeperContactAndShotShareTheSameTargetVerdict(int y, bool onTarget)
        {
            var game = HeaderWithKeeperContact(y);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Success, Is.EqualTo(onTarget));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).Success, Is.EqualTo(onTarget));
        }

        [TestCase(29000)]
        [TestCase(34000)]
        public void AReboundAcrossTheLineCreditsTheShotButNotTheKeeper(int y)
        {
            var game = HeaderWithKeeperContact(y);
            var b = game.Ball;
            Assert.That(b.Action, Is.EqualTo(MatchAction.Clear), "Ein Abpraller ist erforderlich.");
            b.X = 104900; b.Y = 34000; b.Z = 300;
            b.VX = 600; b.VY = 0; b.VZ = 0;
            game.Step();
            var shot = game.Events.Single(e => e.Kind == EventKind.Shot);
            var contact = game.Events.Single(e => e.Kind == EventKind.Save);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Goal).PlayerId, Is.EqualTo(shot.PlayerId));
            Assert.That(shot.Success, Is.True);
            Assert.That(contact.Success, Is.False);
        }
    }
}
