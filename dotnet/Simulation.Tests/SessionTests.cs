using System;
using FootballLegacy.Simulation;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class SessionTests
    {
        [Test]
        public void ReadingThroughTheQueryPortDoesNotApplyACommand()
        {
            var session = new SimulationSession<int, int, string>(
                3, (state, change) => throw new InvalidOperationException(), state => $"[{state}]");
            ISimulationQueries<string> queries = session;

            Assert.That(queries.Query(), Is.EqualTo("[3]"));
            Assert.That(queries.Query(), Is.EqualTo("[3]"));
        }

        [Test]
        public void CommandsAreAppliedOnceAndInInputOrder()
        {
            var session = new SimulationSession<int, int, int>(
                1, (state, digit) => state * 10 + digit, state => state);
            ISimulationCommands<int> commands = session;

            commands.Execute(2);
            Assert.That(session.Query(), Is.EqualTo(12));
            commands.Execute(3);
            Assert.That(session.Query(), Is.EqualTo(123));
        }

        [Test]
        public void RejectedTransitionPreservesTheLastAcceptedValue()
        {
            var session = new SimulationSession<int, int, int>(
                6, (state, divisor) => state / divisor, state => state);
            session.Execute(2);
            Assert.Throws<DivideByZeroException>(() => session.Execute(0));
            Assert.That(session.Query(), Is.EqualTo(3));
        }

        [Test]
        public void BothHandlersAreRequired()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SimulationSession<int, int, int>(0, null!, state => state));
            Assert.Throws<ArgumentNullException>(() =>
                new SimulationSession<int, int, int>(0, (state, value) => value, null!));
        }
    }
}
