using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer DribbleWindow(int side, int along, int across, int vx, int vy,
            bool looking = true, int separation = 21500, int age = 0)
        {
            var game = Game();
            var p = game.Players[side * 11 + 9];
            var marker = game.Players[(1 - side) * 11 + 4];
            foreach (var q in game.Players) q.Active = q == p || q == marker;
            p.Boost(PlayerAttribute.Anticipation, 20);
            p.Boost(PlayerAttribute.Concentration, 20);
            p.Fatigue = 0;
            p.X = side == 0 ? 105000 - separation : separation;
            p.Y = 34000;
            p.VX = p.Direction * 200;
            p.FacingX = p.Direction * (looking ? 1000 : -1000);
            marker.X = p.X + p.Direction * along;
            marker.Y = p.Y + across;
            marker.VX = p.Direction * vx;
            marker.VY = vy;
            game.SetScene(p.Index);
            game.Ball.Action = MatchAction.Dribble;
            game.Ball.X += p.Direction * 450;
            game.Ball.VX = p.VX;
            if (age > 0)
            {
                int steps = System.Math.Min(age, 23);
                p.Vision.Contacts[marker.Index].See(marker.X - steps * marker.VX,
                    marker.Y - steps * vy, marker.VX, vy, 100 - age);
            }
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, side, new TeamPlan(), 100, 0, new SimulationRandom(91));
            Assert.That(p.Reaction, Is.EqualTo(4));
            return p;
        }

        // Der Gegenspieler steht noch auf der Linie zum fernen Dribbelziel.
        // Bis zur nächsten Entscheidung kann er zurückweichen oder den
        // Abstand auf 2,84 m verkürzen. Noch entsteht kein Zweikampf.
        [TestCase(0)]
        [TestCase(1)]
        public void RecedingMarkerLeavesMoreRoomForTheNextTouchThanAnOncomingOne(int side)
        {
            var away = DribbleWindow(side, 4600, 0, 240, 0);
            var closing = DribbleWindow(side, 4600, 0, -240, 0);
            var stationary = DribbleWindow(side, 4600, 0, 0, 0);
            int Carry(MatchPlayer p) => p.Options[(int)MatchAction.Dribble];
            TestContext.Progress.WriteLine($"Dribbling {side} · weicht zurück {Carry(away)}, steht {Carry(stationary)}, rückt vor {Carry(closing)}");
            Assert.That(Carry(away), Is.GreaterThan(Carry(stationary)));
            Assert.That(Carry(stationary), Is.GreaterThan(Carry(closing)));
            Assert.That(away.Options[(int)MatchAction.Shoot], Is.EqualTo(closing.Options[(int)MatchAction.Shoot]));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void ADefenderMovingAcrossTheApproachReducesAvailableSpace(int side, int wing)
        {
            var open = DribbleWindow(side, 2500, wing * 2600, 0, wing * 260);
            var closing = DribbleWindow(side, 2500, wing * 2600, 0, -wing * 260);
            Assert.That(open.Options[(int)MatchAction.Dribble],
                Is.GreaterThan(closing.Options[(int)MatchAction.Dribble]));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void ReachingTheTackleZoneNeverMakesADribbleSafer(int side, int wing)
        {
            int Carry(int speed) => DribbleWindow(side, 800, wing * 3100, 0,
                -wing * speed).Options[(int)MatchAction.Dribble];
            // Nach vier Schritten stehen beide auf gleicher Höhe.
            // Der schnellere Gegner kommt in die Zweikampfzone.
            Assert.That(Carry(350), Is.LessThan(Carry(325)));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void SideBySideApproachIncludesAMarkerAtRightAngles(int side, int wing)
        {
            int Carry(int along, int speed) => DribbleWindow(side, along, wing * 3000,
                0, wing * speed).Options[(int)MatchAction.Dribble];
            Assert.That(Carry(0, -330), Is.LessThan(Carry(0, 330)));
            Assert.That(Carry(0, -330), Is.EqualTo(Carry(1, -330)).Within(1));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 23)]
        [TestCase(1, 23)]
        public void UnseenChangesAndExpiredPredictionsCannotOpenTheApproach(int side, int age)
        {
            var away = DribbleWindow(side, 4600, 0, 240, 0, looking: false, age: age);
            var closing = DribbleWindow(side, 4600, 0, -240, 0, looking: false, age: age);
            Assert.That(away.Options, Is.EqualTo(closing.Options));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ImmediateFinishingChanceDoesNotProjectALongRun(int side)
        {
            var away = DribbleWindow(side, 4600, 0, 240, 0, separation: 7500);
            var closing = DribbleWindow(side, 4600, 0, -240, 0, separation: 7500);
            Assert.That(away.Options, Is.EqualTo(closing.Options));
        }
    }
}
