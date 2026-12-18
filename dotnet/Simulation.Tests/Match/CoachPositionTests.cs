using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 12, 2, 9, Position.RightWing)]
        [TestCase(1, 12, 2, 9, Position.RightWing)]
        [TestCase(0, 11, 2, 5, Position.DefensiveMidfield)]
        [TestCase(1, 11, 2, 5, Position.DefensiveMidfield)]
        [TestCase(0, 12, 1, 8, Position.LeftWing)]
        [TestCase(1, 12, 1, 8, Position.LeftWing)]
        public void CoachReplacesTheCurrentPositionAfterAFormationChange(int side, int club,
            int formation, int slot, Position position)
        {
            // Die Umschaltung unmittelbar vor dem Trainerentscheid isoliert
            // die Position vom bisherigen Verlauf der Partie.
            var factory = Data.Value;
            var game = factory.Create(new MatchSetup(48, side == 0 ? club : 2, side == 1 ? club : 2)
                { HomeCoach = side == 0, AwayCoach = side == 1 });
            var outgoing = game.Players[11 * side + slot];
            var dismissed = game.Players[11 * side + 1];
            var keeper = game.Players[11 * side];
            var role = factory.Formations[formation][slot];
            Assert.That(role.Position, Is.EqualTo(position));
            Assert.That(outgoing.Profile.PrimaryPosition, Is.Not.EqualTo(position));
            game.Card(dismissed, true);
            dismissed.Fatigue = keeper.Fatigue = 100;
            outgoing.Fatigue = 99;
            const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(MatchEngine).GetField("periodOffset", fields)!.SetValue(game, 45 * 1200);
            typeof(MatchEngine).GetField("periodTicks", fields)!.SetValue(game, 25 * 1200);
            game.Queue(new MatchCommand(game.Tick, side, new TeamPlan { Formation = formation }));
            game.Step();
            game.Step();

            var replacement = game.Players[outgoing.Index];
            Assert.That(replacement, Is.Not.SameAs(outgoing));
            Assert.That((replacement.Role, replacement.DefRole), Is.EqualTo((role.Role, role.DefRole)));
            Assert.That(game.Players[dismissed.Index].Active, Is.False);
            Assert.That(game.Players[keeper.Index], Is.SameAs(keeper));
            Assert.That(replacement.Profile.Suitability(position), Is.EqualTo(PositionSuitability.Natural),
                $"Eingewechselt {replacement.PersonId} mit Hauptposition {replacement.Profile.PrimaryPosition}");
        }
    }
}
