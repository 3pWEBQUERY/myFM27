using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 17000)]
        [TestCase(1, 17000)]
        [TestCase(0, 18000)]
        [TestCase(1, 18000)]
        public void LastStrideBeforeTheBoxStillDependsOnTheVisibleDefender(int side, int distance)
        {
            var open = DribbleWindow(side, 4600, 0, 240, 0, separation: distance);
            var closing = DribbleWindow(side, 4600, 0, -240, 0, separation: distance);
            Assert.That(open.Options[(int)MatchAction.Shoot], Is.EqualTo(closing.Options[(int)MatchAction.Shoot]));
            Assert.That(open.Options[(int)MatchAction.Dribble],
                Is.GreaterThan(closing.Options[(int)MatchAction.Dribble]));
        }

        [TestCase(0, 16500, true)]
        [TestCase(1, 16500, true)]
        [TestCase(0, 17000, false)]
        [TestCase(1, 17000, false)]
        public void ProjectedEntryRequiresAnOutsidePositionAndSight(int side, int distance, bool looking)
        {
            var open = DribbleWindow(side, 4600, 0, 240, 0, looking, distance);
            var closing = DribbleWindow(side, 4600, 0, -240, 0, looking, distance);
            Assert.That(open.Options, Is.EqualTo(closing.Options));
        }

        [TestCase(0, 21000)]
        [TestCase(1, 21000)]
        [TestCase(0, 17000)]
        [TestCase(1, 17000)]
        public void FreeCarryCreditsTheShorterShotOnTheSameScale(int side, int distance)
        {
            // Vier Schritte zu je 20 cm. Der Gegenspieler bleibt in beiden
            // Fällen weit ausserhalb des Laufwegs. Der Ball ist am Fuss.
            var moving = DribbleWindow(side, 10000, 5000, 0, 0, separation: distance);
            var after = DribbleWindow(side, 10000, 5000, 0, 0, separation: distance - 800);
            int Shoot(MatchPlayer p) => p.Options[(int)MatchAction.Shoot];
            var inside = DribbleWindow(side, 10000, 5000, 0, 0, separation: 16000);
            int Carry(MatchPlayer p) => p.Options[(int)MatchAction.Dribble];
            int difference = Shoot(after) - Shoot(moving);
            TestContext.Progress.WriteLine($"Abstand {distance} · Laufgewinn {Carry(moving) - Carry(inside)} · Schussgewinn {difference}");
            Assert.That(difference, Is.Positive);
            Assert.That(Carry(moving) - Carry(inside), Is.GreaterThanOrEqualTo(difference));
        }
    }
}
