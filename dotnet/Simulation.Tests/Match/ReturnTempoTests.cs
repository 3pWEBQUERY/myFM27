using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Partie 63, Schritt 6880. 337 hat sich für einen Pass in den
        // Lauf von 343 entschieden. Sein nächster Kontakt ist bei 6882.
        // Die Laborszene bildet den letzten Blick mit gespiegelten Seiten ab.
        private bool ReturnAtContact(int side, TeamPlan? plan = null, int teamwork = 0,
            Action<MatchEngine, MatchPlayer, MatchPlayer>? change = null)
        {
            var g = Data.Value.Create(new MatchSetup(63) { Home = plan ?? new TeamPlan(), Away = plan ?? new TeamPlan() });
            int d = 1 - side * 2;
            var p = g.Players[side * 11 + 8];
            var runner = g.Players[side * 11 + 10];
            foreach (var q in g.Players) q.Active = q == p || q == runner;
            p.X = p.TargetX = 52500 + 12946 * d;
            p.Y = p.TargetY = 34000 + 26883 * d;
            p.FacingX = p.LookX = d * 700;
            p.FacingY = p.LookY = -d * 714;
            p.Reaction = 10;
            p.Boost(PlayerAttribute.Anticipation, 10);
            runner.X = runner.TargetX = p.X + 3296 * d;
            runner.Y = runner.TargetY = p.Y - 7254 * d;
            p.AimX = p.X + 5298 * d;
            p.AimY = p.Y - 5406 * d;
            g.SetScene(p.Index);
            g.Ball.Action = MatchAction.Hold;
            foreach (var q in g.Players) q.NextThink = 30;
            p.Action = MatchAction.Lead;
            p.Receiver = runner.Index;
            p.Layoff = (runner.Index, -31);
            p.Vision.Owner = p.Index;
            p.Vision.AttackingSide = side;
            p.Vision.Ball.See(p.X, p.Y, 0, 0, 0);
            p.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 143 * d, 132 * d, 0);
            p.Partnership[10] = 12;
            if (teamwork != 0)
            {
                p.Boost(PlayerAttribute.Teamwork, teamwork);
                runner.Boost(PlayerAttribute.Teamwork, teamwork);
                int a = p.PersonId, b = runner.PersonId;
                var practice = TacticalHistory.Parse(PairRecord(Math.Min(a,b), Math.Max(a,b), 90, 90,
                    club: side + 1)).Practice;
                p.Partnership[10] = (byte)practice.Coordination(p, runner, 0);
            }
            change?.Invoke(g, p, runner);
            for (int i = 0; i < 3; i++) g.Step();
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Pass), Is.False, "Vor der Bereitschaft");
            g.Step();
            return g.Events.Any(e => e.Kind == EventKind.Pass && e.PlayerId == p.PersonId);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReadyForReturnUsesFirstPossibleContactOnlyForAnOpenLayoff(int side)
        {
            Assert.That(ReturnAtContact(side), Is.True);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Layoff = null), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Layoff = (11 * side + 5, -5)), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Action = MatchAction.Foot), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Layoff = (p.Receiver, -57)), Is.False);
            Assert.That(ReturnAtContact(side, new TeamPlan { TimeWasting = 80 }), Is.False);
            Assert.That(ReturnAtContact(side, new TeamPlan { Passing = 90 }), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReadyForReturnDependsOnTeamworkAndJointPractice(int side)
        {
            Assert.That(ReturnAtContact(side, teamwork: 20), Is.True);
            Assert.That(ReturnAtContact(side, teamwork: -20), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Partnership[10] = 0), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReadyForReturnRejectsStaleOrMissingSightAndStoppedRuns(int side)
        {
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Vision.Owner = -1), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) => p.Reaction = 3), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, r) => p.Vision.Contacts[r.Index].SeenAt = -1), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, r) => p.Vision.Contacts[r.Index].Known = false), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, r) => p.Vision.Contacts[r.Index].VX = 0), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, _) =>
            {
                p.LookX = -p.LookX;
                p.LookY = -p.LookY;
            }), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReadyForReturnChecksRunnerAgainstLineAtReleaseAndOpenLane(int side)
        {
            int opposition = 11 * (1 - side);
            Assert.That(ReturnAtContact(side, change: (_, p, r) =>
            {
                p.Vision.Contacts[opposition].See(r.X + p.Direction * 20000, 34000, 0, 0, 0);
                p.Vision.Contacts[opposition + 1].See(r.X + p.Direction * 300, 34000, 0, 0, 0);
            }), Is.False);
            Assert.That(ReturnAtContact(side, change: (_, p, r) =>
            {
                p.Vision.Contacts[opposition + 2].See(p.AimX, p.AimY, 0, 0, 0);
            }), Is.False);
            // Nach dem Blick erscheint ein Block im tatsächlichen Passweg.
            // Die normale Aushol- und Blockprüfung bleibt bestehen.
            Assert.That(ReturnAtContact(side, change: (g, p, r) =>
            {
                var marker = g.Players[opposition + 2];
                marker.Active = true;
                marker.X = marker.TargetX = p.X + 3400 * p.Direction;
                marker.Y = marker.TargetY = p.Y - 4300 * p.Direction;
            }), Is.False);
        }
    }
}
