using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Matchdaten und Eingaben: V1, V4, V9, V10, V15 und ME-73.
    public sealed class MatchDataTests
    {
        private static string DirectoryPath => Path.Combine(AppContext.BaseDirectory, "Data");
        private static string Text => File.ReadAllText(Path.Combine(DirectoryPath, "Tactics.txt"));
        private WorldRules worldRules = null!;
        private World world = null!;
        private TacticRules rules = null!;

        [OneTimeSetUp]
        public void Load()
        {
            worldRules = WorldRules.LoadDirectory(DirectoryPath);
            world = new WorldGenerator(worldRules).Generate(WorldStart.Standard);
            rules = TacticRules.LoadDirectory(DirectoryPath);
        }

        [Test]
        public void SixFormationsCoverAllFifteenPositions()
        {
            Assert.That(rules.Formations.Select(f => f.Name),
                Is.EqualTo(new[] { "4-4-2", "4-3-3", "4-2-3-1", "3-5-2", "4-4-1-1", "5-4-1" }));
            Assert.That(rules.Formations.SelectMany(f => f.Positions).Distinct().Count(), Is.EqualTo(15));
            foreach (var formation in rules.Formations)
            {
                Assert.That(formation.Positions.Count, Is.EqualTo(11));
                Assert.That(formation.Positions[0], Is.EqualTo(Position.Goalkeeper));
                Assert.That(formation.Positions.Skip(1), Has.None.EqualTo(Position.Goalkeeper));
                // Links und rechts sind gespiegelt besetzt.
                Assert.That(Enumerable.Range(1, 10).Sum(formation.Side), Is.Zero, formation.Name);
            }
            var counts = rules.Formation("3-5-2").Positions.GroupBy(p => p).ToDictionary(g => g.Key, g => g.Count());
            Assert.That(counts[Position.CentreBack], Is.EqualTo(3));
            Assert.That(counts[Position.Striker], Is.EqualTo(2));
            Assert.That(rules.Formation("5-4-1").Positions.Count(p => p == Position.CentreBack), Is.EqualTo(3));
            Assert.That(rules.Formation("4-2-3-1").Positions.Count(p => p == Position.DefensiveMidfield), Is.EqualTo(2));
            Assert.That(rules.Formation("4-4-1-1").Positions, Does.Contain(Position.SecondStriker));
        }

        [Test]
        public void SixteenRolesMatchTheConfirmedListAndEveryPositionHasBoth()
        {
            Assert.That(rules.BallRoles.Count, Is.EqualTo(11));
            Assert.That(rules.GuardRoles.Count, Is.EqualTo(5));
            Assert.That(rules.BallRoles.Select((role, index) => role.Id == index).All(ok => ok), Is.True);
            foreach (Position position in Enum.GetValues<Position>())
            {
                Assert.That(rules.DefaultRole(position).Allows(position), Is.True);
                Assert.That(rules.GuardRoles.Count(role => role.Allows(position)), Is.EqualTo(1));
                Assert.That(rules.GuardRole(position).Allows(position), Is.True);
            }
            string Choices(Position position) =>
                string.Join(",", rules.BallRoles.Where(role => role.Allows(position)).Select(role => role.Name));
            Assert.That(Choices(Position.Goalkeeper), Is.EqualTo("ClassicGoalkeeper"));
            Assert.That(Choices(Position.CentreBack), Is.EqualTo("ClassicCentreBack"));
            Assert.That(Choices(Position.LeftBack), Is.EqualTo("DefensiveFullBack,AttackingFullBack"));
            Assert.That(Choices(Position.RightWingBack), Is.EqualTo("AttackingFullBack"));
            Assert.That(Choices(Position.DefensiveMidfield), Is.EqualTo("BallWinner"));
            Assert.That(Choices(Position.CentralMidfield), Is.EqualTo("BoxToBox,Playmaker"));
            Assert.That(Choices(Position.LeftMidfield), Is.EqualTo("ClassicWinger,InvertedWinger"));
            Assert.That(Choices(Position.RightWing), Is.EqualTo("ClassicWinger,InvertedWinger"));
            Assert.That(Choices(Position.AttackingMidfield), Is.EqualTo("NumberTen"));
            Assert.That(Choices(Position.SecondStriker), Is.EqualTo("CompleteForward"));
            Assert.That(Choices(Position.Striker), Is.EqualTo("CompleteForward"));
            Assert.That(rules.GuardRole(Position.Goalkeeper).Name, Is.EqualTo("LineKeeper"));
            Assert.That(rules.GuardRole(Position.LeftWingBack).Name, Is.EqualTo("ZonalDefender"));
            Assert.That(rules.GuardRole(Position.AttackingMidfield).Name, Is.EqualTo("SpaceCloser"));
            Assert.That(rules.GuardRole(Position.RightMidfield).Name, Is.EqualTo("SupportingWinger"));
            Assert.That(rules.GuardRole(Position.SecondStriker).Name, Is.EqualTo("PressingForward"));
        }

        [Test]
        public void TenInstructionsHaveTheConfirmedLevelsAndBalancedIsTheDefault()
        {
            Assert.That(Enum.GetValues<Instruction>().Length, Is.EqualTo(TeamInstructions.Count));
            Assert.That(Enum.GetValues<Instruction>().Select(TeamInstructions.Levels),
                Is.EqualTo(new[] { 5, 3, 3, 3, 3, 2, 3, 3, 3, 3 }));
            var balanced = default(TeamInstructions);
            Assert.That(balanced, Is.EqualTo(TeamInstructions.Balanced));
            Assert.That(Enum.GetValues<Instruction>().Select(i => balanced[i]),
                Is.EqualTo(new[] { 2, 1, 1, 1, 1, 0, 1, 1, 1, 1 }));
            var changed = balanced.With(Instruction.Mentality, 4).With(Instruction.TimeWasting, 1).With(Instruction.Width, 0);
            Assert.That(changed[Instruction.Mentality], Is.EqualTo(4));
            Assert.That(changed[Instruction.TimeWasting], Is.EqualTo(1));
            Assert.That(changed[Instruction.Width], Is.Zero);
            Assert.That(changed[Instruction.Tempo], Is.EqualTo(1));
            Assert.That(changed, Is.Not.EqualTo(balanced));
            Assert.That(TeamInstructions.FromPacked(changed.Packed), Is.EqualTo(changed));
            Assert.Throws<ArgumentOutOfRangeException>(() => balanced.With(Instruction.Mentality, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => balanced.With(Instruction.Tempo, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => balanced.With(Instruction.TimeWasting, 2));
            Assert.Throws<FormatException>(() => TeamInstructions.FromPacked(7));
            Assert.Throws<FormatException>(() => TeamInstructions.FromPacked(1 << 30));
        }

        [Test]
        public void CoachStyleFollowsThePhilosophyTable()
        {
            string Describe(Philosophy philosophy)
            {
                var style = rules.Style(philosophy);
                var deviations = Enum.GetValues<Instruction>()
                    .Where(i => style.Instructions[i] != TeamInstructions.Balanced[i])
                    .Select(i => $"{i}={style.Instructions[i]}");
                return $"{style.First.Name}/{style.Second.Name}/{string.Join(",", deviations)}";
            }
            Assert.That(Describe(Philosophy.Academy), Is.EqualTo("4-4-2/3-5-2/"));
            Assert.That(Describe(Philosophy.Possession), Is.EqualTo("4-2-3-1/4-3-3/Tempo=0,PassLength=0"));
            Assert.That(Describe(Philosophy.HighPress), Is.EqualTo("4-3-3/4-2-3-1/PressHeight=2,PressIntensity=2,DefensiveLine=2"));
            Assert.That(Describe(Philosophy.Counter), Is.EqualTo("4-4-1-1/4-4-2/Tempo=2,PressHeight=0"));
            Assert.That(Describe(Philosophy.Defence), Is.EqualTo("5-4-1/4-4-1-1/Mentality=1,PressHeight=0,DefensiveLine=0"));
            Assert.That(new[] { rules.TiredFromMinute, rules.ChaseFromMinute, rules.ChaseHarderFromMinute, rules.ProtectFromMinute },
                Is.EqualTo(new[] { 60, 70, 80, 80 }));
            Assert.That(new[] { rules.Substitutes, rules.Substitutions, rules.Windows, rules.ExtraTimeSubstitutions, rules.ExtraTimeWindows },
                Is.EqualTo(new[] { 9, 5, 3, 1, 1 }));
        }

        // V9: Jeder Profikader der Standardwelt besetzt jede der sechs Formationen mit Spielern auf ihrer Hauptposition.
        [Test]
        public void EveryProfessionalSquadFillsEveryFormationOnMainPositions()
        {
            int sides = 0;
            foreach (var team in world.Teams.Where(t => !t.Reserve))
            {
                var squad = team.PlayerIds.Select(id => new MatchSquadPlayer(id, world.Person(id).Profile)).ToList();
                foreach (var formation in rules.Formations)
                {
                    var side = LineupBuilder.ForSquad(team.Id, squad, formation, TeamInstructions.Balanced, rules);
                    for (int slot = 0; slot < FormationShape.Slots; slot++)
                        Assert.That(side.Squad[slot].Profile.PrimaryPosition, Is.EqualTo(formation.Positions[slot]),
                            $"Team {team.Id}, {formation.Name}, Platz {slot}");
                    Assert.That(side.Squad.Count, Is.EqualTo(20));
                    Assert.That(side.Squad.Skip(11).Count(p => p.Profile.PrimaryPosition == Position.Goalkeeper), Is.EqualTo(1));
                    Assert.That(side.Squad.Select(p => p.PersonId).Distinct().Count(), Is.EqualTo(20));
                    sides++;
                }
            }
            TestContext.Progress.WriteLine($"Aufstellungen: {sides} Formationen von {sides / 6} Profikadern mit Spielern auf der Hauptposition besetzt.");
        }

        [Test]
        public void CoachPicksTheStrongerOfTheTwoFormationsAndTheBestPlayerPerSlot()
        {
            var chosenSecond = 0;
            foreach (var team in world.Teams.Where(t => !t.Reserve))
            {
                var club = world.Club(team.ClubId);
                var style = rules.Style(club.Philosophy);
                var squad = team.PlayerIds.Select(id => new MatchSquadPlayer(id, world.Person(id).Profile)).ToList();
                int first = LineupBuilder.Strength(squad, style.First, rules), second = LineupBuilder.Strength(squad, style.Second, rules);
                var side = LineupBuilder.ForTeam(world, team.Id, rules);
                Assert.That(side.Formation, Is.SameAs(second > first ? style.Second : style.First));
                Assert.That(side.Instructions, Is.EqualTo(style.Instructions));
                Assert.That(side.AiCoach, Is.True);
                if (second > first) chosenSecond++;
                for (int slot = 0; slot < FormationShape.Slots; slot++)
                {
                    var position = side.Formation.Positions[slot];
                    Assert.That(side.Roles[slot], Is.SameAs(rules.DefaultRole(position)));
                    // Kein Spieler ausserhalb der Startelf ist auf dieser Hauptposition stärker.
                    int best = squad.Where(p => p.Profile.PrimaryPosition == position &&
                            !side.Squad.Take(11).Any(s => s.PersonId == p.PersonId))
                        .Select(p => p.Profile.Ability).DefaultIfEmpty(0).Max();
                    Assert.That(side.Squad[slot].Profile.Ability, Is.GreaterThanOrEqualTo(best));
                }
            }
            TestContext.Progress.WriteLine($"Formationswahl: {chosenSecond} von {world.Teams.Count / 2} Profikadern wählen die zweite Formation ihrer Philosophie.");
            Assert.That(chosenSecond, Is.InRange(1, world.Teams.Count / 2 - 1));
        }

        [Test]
        public void MissingMainPositionIsFilledByTheMostSuitablePlayer()
        {
            var players = new List<MatchSquadPlayer>();
            int id = 1;
            void Add(Position position, int count)
            {
                for (int i = 0; i < count; i++) players.Add(new MatchSquadPlayer(id++, PlayerProfile.Reference(position, worldRules.Players)));
            }
            Add(Position.Goalkeeper, 2);
            Add(Position.CentreBack, 4);
            Add(Position.LeftBack, 1);
            Add(Position.RightBack, 1);
            Add(Position.CentralMidfield, 4);
            Add(Position.LeftWing, 1);          // gut geeignet für das linke Mittelfeld
            Add(Position.RightWingBack, 1);     // bedingt geeignet für das rechte Mittelfeld
            Add(Position.Striker, 3);
            var side = LineupBuilder.ForSquad(9, players, rules.Formation("4-4-2"), TeamInstructions.Balanced, rules, aiCoach: false);
            Assert.That(side.Squad[5].Profile.PrimaryPosition, Is.EqualTo(Position.LeftWing));
            Assert.That(side.Squad[8].Profile.PrimaryPosition, Is.EqualTo(Position.RightWingBack));
            Assert.That(side.AiCoach, Is.False);
            Assert.That(side.StartingStrengthTenths, Is.EqualTo(1290));
            Assert.That(Assert.Throws<ArgumentException>(() => LineupBuilder.ForSquad(9, players.Skip(2).ToList(),
                rules.Formation("4-4-2"), TeamInstructions.Balanced, rules))!.Message, Does.Contain("Torhüter"));
            Assert.That(Assert.Throws<ArgumentException>(() => LineupBuilder.ForSquad(9, players.Take(11).ToList(),
                rules.Formation("4-4-2"), TeamInstructions.Balanced, rules))!.Message, Does.Contain("Feldspieler"));
        }

        [Test]
        public void ReferencePlayerMatchesTheMeasurementProtocol()
        {
            foreach (Position position in Enum.GetValues<Position>())
            {
                var profile = PlayerProfile.Reference(position, worldRules.Players);
                foreach (PlayerAttribute attribute in Enum.GetValues<PlayerAttribute>())
                    if (profile.HasAttribute(attribute))
                        Assert.That(profile.Attribute(attribute), Is.EqualTo(12));
                Assert.That(profile.WeakFootSkill, Is.EqualTo(10));
                Assert.That(profile.Condition, Is.EqualTo(100));
                Assert.That(profile.AccumulatedFatigue, Is.Zero);
                Assert.That(profile.HeightCm, Is.EqualTo(worldRules.Players.For(position).HeightCm));
                Assert.That(profile.WeightKg, Is.EqualTo(profile.HeightCm - 105));
                Assert.That(profile.JumpReachCm, Is.EqualTo(profile.HeightCm + 54));
                Assert.That(profile.Suitability(position), Is.EqualTo(PositionSuitability.Natural));
            }
            var reference = PlayerProfile.Reference(Position.Striker, worldRules.Players);
            var better = reference.With(PlayerAttribute.Finishing, 15);
            Assert.That(better.Attribute(PlayerAttribute.Finishing), Is.EqualTo(15));
            Assert.That(reference.Attribute(PlayerAttribute.Finishing), Is.EqualTo(12));
            Assert.That(Enum.GetValues<PlayerAttribute>().Where(a => better.HasAttribute(a) && a != PlayerAttribute.Finishing)
                .All(a => better.Attribute(a) == 12), Is.True);
            Assert.Throws<InvalidOperationException>(() => reference.With(PlayerAttribute.Handling, 15));
            Assert.Throws<ArgumentOutOfRangeException>(() => reference.With(PlayerAttribute.Finishing, 21));
        }

        [Test]
        public void MatchSideAndInputRejectInvalidCombinations()
        {
            var squad = world.Team(1).PlayerIds.Select(id => new MatchSquadPlayer(id, world.Person(id).Profile)).ToList();
            var formation = rules.Formation("4-4-2");
            var home = LineupBuilder.ForSquad(1, squad, formation, TeamInstructions.Balanced, rules);
            var away = LineupBuilder.ForTeam(world, 3, rules);
            var input = new MatchInput(7, home, away, PitchState.Wet, crowdPermille: 800, travelKm: 120,
                commands: new[] { new MatchCommand(100, 0, MatchCommandType.SetInstruction, (int)Instruction.Tempo, 2) });
            Assert.That(input.Commands.Count, Is.EqualTo(1));
            Assert.That(input.Pitch, Is.EqualTo(PitchState.Wet));

            var roles = home.Roles.ToArray();
            var eleven = home.Squad.ToList();
            MatchSide Side(IReadOnlyList<BallRole> r, IReadOnlyList<MatchSquadPlayer> s) =>
                new MatchSide(1, formation, r, TeamInstructions.Balanced, s, true, rules);
            Assert.That(Side(roles, eleven).Squad.Count, Is.EqualTo(20));
            var wrongRole = (BallRole[])roles.Clone();
            wrongRole[1] = rules.BallRole("Playmaker");
            Assert.That(Assert.Throws<ArgumentException>(() => Side(wrongRole, eleven))!.Message, Does.Contain("Playmaker"));
            var swapped = eleven.ToList();
            (swapped[0], swapped[1]) = (swapped[1], swapped[0]);
            Assert.Throws<ArgumentException>(() => Side(roles, swapped));
            Assert.Throws<ArgumentException>(() => Side(roles, eleven.Take(10).ToList()));
            Assert.Throws<ArgumentException>(() => Side(roles, eleven.Concat(new[] { eleven[3] }).ToList()));
            Assert.Throws<ArgumentException>(() => Side(roles, eleven.Concat(squad.Where(p => eleven.All(e => e.PersonId != p.PersonId))).ToList()));
            Assert.Throws<ArgumentException>(() => new MatchSide(1, new TacticRules(Text).Formation("4-4-2"), roles,
                TeamInstructions.Balanced, eleven, true, rules));
            Assert.Throws<ArgumentException>(() => new MatchInput(1, home, home));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchInput(1, home, away, crowdPermille: 1001));
            Assert.Throws<ArgumentException>(() => new MatchInput(1, home, away, commands: new[]
            {
                new MatchCommand(50, 0, MatchCommandType.Substitute, 3, 12), new MatchCommand(49, 1, MatchCommandType.Substitute, 3, 12)
            }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(-1, 0, MatchCommandType.Substitute, 1, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 2, MatchCommandType.Substitute, 1, 12));
        }

        private static string Change(string from, string to)
        {
            string text = Text;
            Assert.That(text, Does.Contain(from), from);
            return text.Replace(from, to);
        }

        [TestCase("|SecondStriker:57:0|", "|AttackingMidfield:57:0|", "SecondStriker")]
        [TestCase("formation|4-3-3|LeftBack:22:-72", "formation|4-3-3|Goalkeeper:22:-72", "Platz null")]
        [TestCase("formation|4-3-3|LeftBack:22:-72", "formation|4-3-3|LeftBack:22:-101", "Ungültige Zahl")]
        [TestCase("formation|4-3-3|", "formation|4-4-2|", "doppelter Formationsname")]
        [TestCase("|Striker:66:-16|Striker:66:16\nformation|4-3-3", "|Striker:66:16|Striker:66:16\nformation|4-3-3", "selben Ort")]
        [TestCase("with|6|Playmaker", "with|7|Playmaker", "lückenlos")]
        [TestCase("with|6|Playmaker", "with|6|BoxToBox", "doppelter Rollenname")]
        [TestCase("with|9|NumberTen|AttackingMidfield", "with|9|NumberTen|Striker", "AttackingMidfield")]
        [TestCase("with|9|NumberTen|AttackingMidfield|10", "with|9|NumberTen|AttackingMidfield|101", "Ungültige Zahl")]
        [TestCase("against|4|PressingForward|SecondStriker,Striker", "against|4|PressingForward|Striker", "SecondStriker")]
        [TestCase("against|4|PressingForward|SecondStriker,Striker", "against|4|PressingForward|SecondStriker,Striker,LeftWing", "LeftWing")]
        [TestCase("default|Striker|CompleteForward", "default|Striker|NumberTen", "passt nicht")]
        [TestCase("default|Striker|CompleteForward\n", "", "Standardrolle")]
        [TestCase("philosophy|Counter|4-4-1-1|4-4-2|", "philosophy|Counter|4-4-2|4-4-2|", "verschiedene Formationen")]
        [TestCase("philosophy|Counter|4-4-1-1|4-4-2|", "philosophy|Counter|4-4-1-1|4-1-4-1|", "Unbekannte Formation")]
        [TestCase("PressHeight=0,Tempo=2", "PressHeight=0,Tempo=3", "Ungültige Zahl")]
        [TestCase("PressHeight=0,Tempo=2", "Tempo=0,Tempo=2", "Doppelte Anweisung")]
        [TestCase("philosophy|Defence|", "philosophy|Counter|", "Doppelte Philosophie")]
        [TestCase("philosophy|Academy|4-4-2|3-5-2|\n", "", "Academy")]
        [TestCase("coach|Windows|3\n", "", "Windows")]
        [TestCase("coach|Windows|3", "coach|Windows|3\ncoach|Pause|3", "Unbekannter Trainerwert")]
        [TestCase("coach|ChaseHarderFromMinute|80", "coach|ChaseHarderFromMinute|65", "ChaseHarderFromMinute")]
        [TestCase("suitability|820|900|960|1000", "suitability|820|900|960|990\nsuitability|820|900|960|1000", "Doppelte Zeile")]
        [TestCase("suitability|820|900|960|1000", "suitability|920|900|960|1000", "steigen")]
        [TestCase("suitability|820|900|960|1000", "", "suitability")]
        [TestCase("coach|Windows|3", "trainer|Windows|3", "Unbekannte Taktikzeile")]
        public void InvalidTacticDataIsRejectedBeforeAMatch(string from, string to, string message)
        {
            var error = Assert.Throws<FormatException>(() => new TacticRules(Change(from, to)));
            Assert.That(error!.Message, Does.Contain(message));
        }
    }
}
