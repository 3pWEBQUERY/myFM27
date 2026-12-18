using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Grundregeln der Vollsimulation: gleiche Eingaben ergeben dieselbe Partie (ME-04), ein Tor fällt nur,
    // wenn der Ball die Linie überquert (ME-01), und jedes aktive Attribut wirkt (ME-05, V11).
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchCoreTests
    {
        private static readonly PlayerAttribute[] Inactive =
        {
            PlayerAttribute.Leadership, PlayerAttribute.NaturalFitness, PlayerAttribute.Resilience, PlayerAttribute.Communication
        };

        private static IEnumerable<PlayerAttribute> Active()
        {
            for (var attribute = PlayerAttribute.FirstTouch; attribute <= PlayerAttribute.SavingPenalties; attribute++)
                if (Array.IndexOf(Inactive, attribute) < 0) yield return attribute;
        }

        private static bool SameState(MatchEngine a, MatchEngine b)
        {
            if (a.Tick != b.Tick || a.Phase != b.Phase || a.Events.Count != b.Events.Count) return false;
            if (a.Ball.X != b.Ball.X || a.Ball.Y != b.Ball.Y || a.Ball.Z != b.Ball.Z) return false;
            for (int i = 0; i < Actor.Players; i++)
            {
                var x = a.Actors[i];
                var y = b.Actors[i];
                if ((x == null) != (y == null)) return false;
                if (x != null && (x.X != y!.X || x.Y != y.Y || x.Facing != y.Facing || x.SquadIndex != y.SquadIndex)) return false;
            }
            return true;
        }

        private static bool SameEvents(MatchEngine a, MatchEngine b)
        {
            if (a.Events.Count != b.Events.Count) return false;
            for (int i = 0; i < a.Events.Count; i++)
            {
                var x = a.Events[i];
                var y = b.Events[i];
                if (x.Tick != y.Tick || x.Type != y.Type || x.Outcome != y.Outcome || x.Side != y.Side || x.Player != y.Player || x.Other != y.Other
                    || x.Detail != y.Detail || x.X != y.X || x.Y != y.Y || x.EndX != y.EndX || x.EndY != y.EndY || x.Value != y.Value) return false;
            }
            return true;
        }

        // Rechnet zwei Partien im Gleichschritt und meldet, ob sie sich bis zum Ende irgendwo unterscheiden.
        private static bool Diverges(MatchEngine a, MatchEngine b, int ticks = int.MaxValue)
        {
            for (int n = 0; n < ticks; n++)
            {
                bool more = a.Step();
                b.Step();
                if (!SameState(a, b)) return true;
                if (!more) break;
            }
            return !SameEvents(a, b);
        }

        [Test]
        public void TheSameSeedGivesExactlyTheSameMatch()
        {
            var teams = MatchKit.TopLeagueTeams();
            var first = MatchKit.Sample[0];
            MatchEngine? again = null, other = null;
            Parallel.Invoke(
                () => again = MatchKit.Play(500, MatchKit.Side(teams[0]), MatchKit.Side(teams[1])),
                () => other = MatchKit.Play(501, MatchKit.Side(teams[0]), MatchKit.Side(teams[1])));
            Assert.That(SameEvents(first, again!), Is.True, "Gleicher Startwert, gleiche Eingaben: dieselben Ereignisse");
            Assert.That(SameState(first, again!), Is.True);
            Assert.That((again!.HomeGoals, again.AwayGoals), Is.EqualTo((first.HomeGoals, first.AwayGoals)));
            Assert.That(SameEvents(first, other!), Is.False, "Ein anderer Startwert ergibt eine andere Partie");
        }

        [Test]
        public void AMatchCanBeSteppedOrRunWithTheSameResult()
        {
            var run = MatchKit.Engine(77);
            var stepped = MatchKit.Engine(77);
            run.Run();
            int steps = 0;
            while (stepped.Step()) steps++;
            Assert.That(SameEvents(run, stepped), Is.True);
            Assert.That(steps, Is.GreaterThan(Pitch.TicksOfMinutes(90)), "Zwei Halbzeiten zu 45 Minuten in Schritten von 50 ms");
            Assert.That(run.Finished && stepped.Finished, Is.True);
        }

        [Test]
        public void AGoalOnlyCountsWhenTheBallCrossedTheLineInsideTheGoal()
        {
            int goals = 0;
            foreach (var match in MatchKit.Sample)
            {
                var events = match.Events.Where(e => e.Type == MatchEventType.Goal).ToArray();
                Assert.That(events.Count(e => e.Side == 0), Is.EqualTo(match.HomeGoals));
                Assert.That(events.Count(e => e.Side == 1), Is.EqualTo(match.AwayGoals));
                foreach (var goal in events)
                {
                    Assert.That(Math.Abs(goal.X), Is.GreaterThanOrEqualTo(Pitch.HalfLength / 1000), "Der Ball liegt hinter der Torlinie");
                    Assert.That(Math.Abs(goal.Y), Is.LessThan(Pitch.GoalHalfWidth / 1000), "Der Ball liegt zwischen den Pfosten");
                    // In der ersten Halbzeit greift die Heimelf nach rechts an, in der zweiten nach links.
                    int period = goal.Detail >> 4;
                    bool own = (goal.Detail & 8) != 0;
                    int attackDirection = (goal.Side == 0) == (period % 2 == 1) ? 1 : -1;
                    Assert.That(Math.Sign(goal.X), Is.EqualTo(attackDirection), own ? "Eigentor im eigenen Tor" : "Tor im Tor des Gegners");
                    goals++;
                }
            }
            Assert.That(goals, Is.GreaterThan(8), "In acht Partien fallen Tore");
        }

        [Test]
        public void TheScoreIsNeverSetWithoutAGoalEvent()
        {
            // Nach jedem Schritt stimmt der Spielstand mit den bisherigen Torereignissen überein.
            var engine = MatchKit.Engine(5);
            int seen = 0, goals = 0;
            while (engine.Step())
            {
                for (; seen < engine.Events.Count; seen++)
                    if (engine.Events[seen].Type == MatchEventType.Goal) goals++;
                Assert.That(engine.HomeGoals + engine.AwayGoals, Is.EqualTo(goals));
            }
        }

        private static MatchSide Boosted(PlayerAttribute attribute) => MatchKit.Reference(1, change: MatchKit.All(attribute, 17));

        // Seltene Lagen werden gestellt, damit das Attribut zum Zug kommt. Beide Partien erhalten dieselbe Lage.
        private static void Arrange(PlayerAttribute attribute, MatchEngine engine)
        {
            switch (attribute)
            {
                case PlayerAttribute.Penalties:
                    // Strafstoss für die Heimelf.
                    engine.SceneClear(30, true);
                    engine.SceneRestart(RestartKind.Penalty, 0, 415, 0);
                    break;
                case PlayerAttribute.SavingPenalties:
                    // Strafstoss gegen den Torhüter der Heimelf.
                    engine.SceneClear(30, true);
                    engine.SceneRestart(RestartKind.Penalty, 1, -415, 0);
                    break;
                case PlayerAttribute.ClaimingCrosses:
                case PlayerAttribute.Punching:
                    // Hohe Flanke vor das Tor der Heimelf, ein Stürmer geht mit in den Ball.
                    engine.SceneClear(30, false);
                    engine.ScenePlayer(0, 0, -515, 0);
                    engine.ScenePlayer(1, 9, -500, 20);
                    engine.SceneBall(-470, 250, 0, -3000, -17500, 9500, 1);
                    break;
                case PlayerAttribute.SprintRecovery:
                    // Nach einem langen Sprint ist die Sprintreserve der Heimelf leer.
                    for (int i = 0; i < FormationShape.Slots; i++) (engine.Actors[i].SprintReserve, engine.Actors[i].Winded) = (0, true);
                    break;
                case PlayerAttribute.Determination:
                    // Entschlossenheit wirkt bei Rückstand.
                    engine.Teams[1].Goals = 1;
                    break;
            }
        }

        private static int Tries(PlayerAttribute attribute) =>
            attribute == PlayerAttribute.Penalties || attribute == PlayerAttribute.SavingPenalties
            || attribute == PlayerAttribute.ClaimingCrosses || attribute == PlayerAttribute.Punching ? 80 : 12;

        [TestCaseSource(nameof(Active))]
        public void EveryActiveAttributeChangesThePlay(PlayerAttribute attribute)
        {
            // Zwei Partien mit demselben Startwert. In der zweiten hat die Heimelf fünf Punkte mehr im Attribut.
            // Wirkt ein Attribut nur über seltene Zufallsentscheide, braucht es mehr als eine Partie bis zum Unterschied.
            int tries = Tries(attribute);
            bool differs = false;
            for (ulong seed = 1; seed <= (ulong)tries && !differs; seed++)
            {
                var plain = MatchKit.Engine(seed);
                var better = MatchKit.Engine(seed, Boosted(attribute));
                Arrange(attribute, plain);
                Arrange(attribute, better);
                differs = Diverges(plain, better, tries > 12 ? 20 * Pitch.TicksPerSecond : int.MaxValue);
            }
            Assert.That(differs, Is.True, $"«{attribute}» verändert die Partie nicht");
        }

        [Test]
        public void TheFourInactiveAttributesChangeNothingInE1()
        {
            // V11: Führung, Kommunikation, Grundfitness und Belastbarkeit wirken erst ausserhalb der Partie oder ab E2.
            var differs = new bool[Inactive.Length];
            Parallel.For(0, Inactive.Length, i =>
                differs[i] = Diverges(MatchKit.Engine(9), MatchKit.Engine(9, Boosted(Inactive[i]))));
            for (int i = 0; i < Inactive.Length; i++)
                Assert.That(differs[i], Is.False, $"«{Inactive[i]}» verändert die Partie");
        }

        [Test]
        public void ThereAreFortySevenActiveAndFourInactiveAttributes()
        {
            Assert.That(Active().Count(), Is.EqualTo(47));
            Assert.That(Inactive.Length, Is.EqualTo(4));
        }
    }
}
