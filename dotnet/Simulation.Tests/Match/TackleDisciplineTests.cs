using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(88300, 88900, Restart.Penalty)]
        [TestCase(88900, 88300, Restart.DirectFreeKick)]
        public void HandballUsesTheContactPointForTheRestart(int feet, int hand, Restart restart)
        {
            var game = Game();
            game.SetScene(-1);
            var defender = game.Players[12];
            defender.X = feet; defender.Y = 34000;
            game.Ball.X = hand; game.Ball.Y = 34000;
            game.Foul(defender, game.Players[10], DuelResult.Foul, true);
            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Restart, Is.EqualTo(restart));
            Assert.That(kick.EndX, Is.EqualTo(restart == Restart.Penalty ? 94000 : hand));
        }

        [Test]
        public void AGoalkeeperMayHandleAnOpponentShotInsideHisArea()
        {
            var game = Game();
            game.SetScene(-1);
            var keeper = game.Players[11];
            keeper.X = game.Ball.X = 99400; keeper.Y = game.Ball.Y = 34000;
            game.Ball.Action = MatchAction.Shoot;
            game.Foul(keeper, game.Players[10], DuelResult.Foul, true);
            Assert.That(game.Events, Is.Empty);
        }

        [TestCase(false, EventKind.Yellow)]
        [TestCase(true, EventKind.Red)]
        public void OnlyAnAttemptAtTheBallMitigatesDenialInTheArea(bool holding, EventKind sanction)
        {
            var game = Game();
            game.SetScene(10);
            foreach (var p in game.Players.Skip(12)) p.X = 70000;
            var defender = game.Players[12];
            var striker = game.Players[10];
            striker.X = game.Ball.X = 93600; striker.Y = game.Ball.Y = 34000;
            striker.VX = 160;
            defender.X = 92900; defender.Y = 34120;
            game.Foul(defender, striker, holding ? DuelResult.TacticalFoul : DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == sanction), Is.True);
            Assert.That(game.Events.Last().Restart, Is.EqualTo(Restart.Penalty));
            Assert.That(defender.Active, Is.EqualTo(!holding));
        }

        [Test]
        public void PersistentCarelessFoulingIsCautionedEvenWithoutARecklessTackle()
        {
            var game = Game();
            game.SetScene(-1);
            var defender = game.Players[12];
            defender.X = 55000; defender.Y = 22000;
            for (int i = 0; i < 4; i++)
            {
                game.Foul(defender, game.Players[10], DuelResult.Foul, false);
                if (i == 0) Assert.That(game.Events.Any(e => e.Kind == EventKind.Yellow), Is.False);
            }
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Yellow), Is.EqualTo(1));
            Assert.That(defender.Active, Is.True);
        }

        [TestCase(90, EventKind.Yellow)]
        [TestCase(350, EventKind.Red)]
        public void RecklessSpeedAtContactDistinguishesDangerousPlay(int speed, EventKind sanction)
        {
            var game = Game();
            game.SetScene(-1);
            var defender = game.Players[12];
            var striker = game.Players[10];
            defender.X = 60000; defender.Y = 34000; defender.VX = -speed;
            striker.X = 59100; striker.Y = 34000; striker.VX = speed;
            game.Foul(defender, striker, DuelResult.Reckless, false);
            Assert.That(game.Events.Any(e => e.Kind == sanction), Is.True);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void DefendersChallengeMoreCarefullyInsideTheirAreaOrAfterACaution(int direction)
        {
            var game = Game();
            var defender = game.Players[12];
            var striker = game.Players[10];
            defender.Direction = -direction; striker.Direction = direction;
            defender.FacingX = -1000 * direction; striker.FacingX = 1000 * direction;
            striker.VX = 135 * direction;
            defender.Y = striker.Y = 34000;
            int Count(int depth, bool booked = false)
            {
                defender.X = direction > 0 ? depth : 105000 - depth;
                striker.X = defender.X - 850 * direction;
                var rng = new SimulationRandom(55);
                int fouls = 0;
                for (int i = 0; i < 1000; i++)
                    if (Duels.Challenge(defender, striker, 50, rng, booked) >= DuelResult.Foul) fouls++;
                return fouls;
            }
            int openPlay = Count(60000);
            Assert.That(Count(95000), Is.InRange(1, openPlay - 1));
            Assert.That(Count(60000, true), Is.InRange(1, openPlay - 1));
        }
    }
}
