using System;
using System.Threading;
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
        public void CommandFromASecondThreadWaitsUntilTheRunningCommandHasFinished()
        {
            using var started = new ManualResetEventSlim();
            using var release = new ManualResetEventSlim();
            int running = 0, overlaps = 0;
            var session = new SimulationSession<int, int, int>(0, (state, value) =>
            {
                if (Interlocked.Increment(ref running) > 1) Interlocked.Increment(ref overlaps);
                started.Set();
                release.Wait();
                Interlocked.Decrement(ref running);
                return state + value;
            }, state => state);
            var first = new Thread(() => session.Execute(1));
            var second = new Thread(() => session.Execute(10));
            first.Start();
            started.Wait();
            second.Start();
            // Der zweite Thread wartet entweder vor dem Befehl oder bereits im Übergang.
            SpinWait.SpinUntil(() => (second.ThreadState & ThreadState.WaitSleepJoin) != 0);
            int entered = Volatile.Read(ref running);
            release.Set();
            first.Join();
            second.Join();

            Assert.That(entered, Is.EqualTo(1));
            Assert.That(overlaps, Is.Zero);
            Assert.That(session.Query(), Is.EqualTo(11));
        }

        [Test]
        public void QueryFromASecondThreadNeverSeesAStateInsideARunningCommand()
        {
            using var started = new ManualResetEventSlim();
            using var release = new ManualResetEventSlim();
            // Der Übergang verändert den Zustand an Ort und Stelle in zwei Schritten.
            var session = new SimulationSession<int[], int, int>(new[] { 0, 0 }, (state, value) =>
            {
                state[0] += value;
                started.Set();
                release.Wait();
                state[1] += value;
                return state;
            }, state => state[0] - state[1]);
            int seen = -1;
            var command = new Thread(() => session.Execute(7));
            var query = new Thread(() => seen = session.Query());
            command.Start();
            started.Wait();
            query.Start();
            // Ohne Sperre endet die Abfrage sofort, mit Sperre wartet sie auf den Befehl.
            SpinWait.SpinUntil(() => (query.ThreadState & (ThreadState.WaitSleepJoin | ThreadState.Stopped)) != 0);
            release.Set();
            command.Join();
            query.Join();

            Assert.That(seen, Is.Zero);
        }

        [Test]
        public void ParallelCommandsAreAllApplied()
        {
            var session = new SimulationSession<long, int, long>(0, (state, value) => state + value, state => state);
            var threads = new Thread[8];
            for (int i = 0; i < threads.Length; i++)
                threads[i] = new Thread(() => { for (int n = 0; n < 100000; n++) session.Execute(1); });
            foreach (var thread in threads) thread.Start();
            foreach (var thread in threads) thread.Join();

            Assert.That(session.Query(), Is.EqualTo(800000));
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
