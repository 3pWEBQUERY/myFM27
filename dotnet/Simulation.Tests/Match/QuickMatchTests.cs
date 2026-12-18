using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Rechenkern der Schnellsimulation nach ME-02 und V13 mit den Daten nach V14.
    public sealed class QuickMatchTests
    {
        private enum K { Goals, Shots, OnTarget, Xg, Fouls, Corners, Offsides, Subs, SubMinutes, Yellows, Reds, Headers, Possession, Wins, Count }

        // Summen über viele Partien. Platz 0 gehört der ersten genannten Mannschaft, auch wenn sie auswärts spielt.
        private sealed class Tally
        {
            private readonly long[,] sum = new long[2, (int)K.Count];
            internal int Games, Draws;

            internal void Add(MatchResult result, bool swapped)
            {
                Games++;
                if (result.Winner < 0) Draws++;
                for (int side = 0; side < 2; side++)
                {
                    int who = swapped ? 1 - side : side;
                    var team = result[side];
                    sum[who, (int)K.Goals] += team.Goals;
                    sum[who, (int)K.Shots] += team.Shots;
                    sum[who, (int)K.OnTarget] += team.ShotsOnTarget;
                    sum[who, (int)K.Xg] += team.ExpectedGoalsMillis;
                    sum[who, (int)K.Fouls] += team.Fouls;
                    sum[who, (int)K.Corners] += team.Corners;
                    sum[who, (int)K.Offsides] += team.Offsides;
                    sum[who, (int)K.Possession] += team.PossessionPermille;
                    if (result.Winner == side) sum[who, (int)K.Wins]++;
                }
                foreach (var goal in result.Goals)
                    if (goal.Kind == GoalKind.Header) sum[swapped ? 1 - goal.Side : goal.Side, (int)K.Headers]++;
                foreach (var card in result.Cards)
                {
                    int who = swapped ? 1 - card.Side : card.Side;
                    if (card.Kind != CardKind.Red) sum[who, (int)K.Yellows]++;
                    if (card.Kind != CardKind.Yellow) sum[who, (int)K.Reds]++;
                }
                foreach (var change in result.Substitutions)
                {
                    int who = swapped ? 1 - change.Side : change.Side;
                    sum[who, (int)K.Subs]++;
                    sum[who, (int)K.SubMinutes] += change.Minute;
                }
            }

            internal void Merge(Tally other)
            {
                Games += other.Games;
                Draws += other.Draws;
                for (int who = 0; who < 2; who++)
                    for (int k = 0; k < (int)K.Count; k++) sum[who, k] += other.sum[who, k];
            }

            internal long Sum(K what, int who) => sum[who, (int)what];
            internal double Per(K what, int who) => (double)sum[who, (int)what] / Games;
            internal double Wins(int who) => 100.0 * sum[who, (int)K.Wins] / Games;
            internal double SubMinute(int who) => sum[who, (int)K.Subs] == 0 ? 0 : (double)sum[who, (int)K.SubMinutes] / sum[who, (int)K.Subs];
        }

        private static MatchRules Rules => MatchKit.Rules;
        private static int V(P parameter) => Rules.V[(int)parameter];
        private static string Read(string file) => File.ReadAllText(Path.Combine(MatchKit.DirectoryPath, file));

        private static MatchRules RulesWith(params (string From, string To)[] changes)
        {
            string text = Read("Match.txt");
            foreach (var (from, to) in changes)
            {
                Assert.That(text, Does.Contain(from + "\n"), $"Die Regeldaten enthalten «{from}» nicht mehr.");
                text = text.Replace(from + "\n", to + "\n");
            }
            return new MatchRules(text, new TacticRules(Read("Tactics.txt")), new PlayerRules(Read("Positions.txt")));
        }

        private static MatchResult Play(ulong seed, MatchSide home, MatchSide away, bool needsWinner = false, PitchState pitch = PitchState.Dry,
            int crowd = 0, int travel = 0, MatchRules? rules = null) =>
            QuickMatch.Play(rules ?? Rules, new MatchInput(seed, home, away, pitch, needsWinner, crowd, travel));

        // Viele Partien derselben Paarung. Mit Tausch spielt jede zweite Partie mit getauschtem Heimrecht.
        private static Tally Duel(MatchSide a, MatchSide b, int games, ulong seed, bool swap = true, int crowd = 0, int travel = 0,
            PitchState pitch = PitchState.Dry, MatchRules? rules = null)
        {
            var total = new Tally();
            Parallel.For(0, games, () => new Tally(), (g, _, local) =>
            {
                bool swapped = swap && (g & 1) == 1;
                local.Add(Play(seed + (ulong)g, swapped ? b : a, swapped ? a : b, false, pitch, crowd, travel, rules), swapped);
                return local;
            }, local => { lock (total) total.Merge(local); });
            return total;
        }

        private static MatchSide With(Instruction instruction, int level, int teamId = 1, string formation = "4-4-2") =>
            MatchKit.Reference(teamId, formation, TeamInstructions.Balanced.With(instruction, level));

        // Dieselbe Mannschaft mit der niedrigsten und der höchsten Stufe einer Anweisung gegen denselben ausgewogenen Gegner.
        private static (Tally Low, Tally High) Levels(Instruction instruction, int games, MatchRules? rules = null)
        {
            var foe = MatchKit.Reference(2);
            return (Duel(With(instruction, 0), foe, games, 31_000, rules: rules),
                Duel(With(instruction, TeamInstructions.Levels(instruction) - 1), foe, games, 31_000, rules: rules));
        }

        // Setzt die genannten Attribute bei allen Spielern, die sie haben.
        private static Func<int, PlayerProfile, PlayerProfile> Set(int value, params PlayerAttribute[] attributes) => (slot, profile) =>
        {
            foreach (var attribute in attributes)
                if (profile.HasAttribute(attribute)) profile = profile.With(attribute, value);
            return profile;
        };

        // Kader einheitlicher Stärke aus dem Profilgenerator im 4-4-2 (V19).
        private static MatchSide Squad(int teamId, int ability, ulong seed)
        {
            var random = new SimulationRandom(seed);
            var shape = Rules.Tactics.Formation("4-4-2");
            var squad = new List<MatchSquadPlayer>();
            for (int slot = 0; slot < FormationShape.Slots; slot++)
                squad.Add(new MatchSquadPlayer(teamId * 100 + slot, PlayerProfile.Generate(random, shape.Positions[slot], ability, 25, Rules.Players)));
            for (int slot = 0; slot < 7; slot++)
                squad.Add(new MatchSquadPlayer(teamId * 100 + 20 + slot,
                    PlayerProfile.Generate(random, shape.Positions[slot == 0 ? 0 : slot * 10 / 7 + 1], ability, 25, Rules.Players)));
            var roles = shape.Positions.Select(position => Rules.Tactics.DefaultRole(position)).ToArray();
            return new MatchSide(teamId, shape, roles, default, squad, false, Rules.Tactics);
        }

        // Alle 380 Paarungen der obersten Liga, einmal gerechnet und von mehreren Tests gelesen.
        private static readonly Lazy<(MatchSide Home, MatchSide Away, MatchResult Result)[]> league =
            new Lazy<(MatchSide, MatchSide, MatchResult)[]>(() =>
            {
                var sides = MatchKit.TopLeagueTeams().Select(MatchKit.Side).ToArray();
                var games = new List<(MatchSide, MatchSide, MatchResult)>();
                for (int home = 0; home < sides.Length; home++)
                    for (int away = 0; away < sides.Length; away++)
                        if (home != away) games.Add((sides[home], sides[away], Play(7000 + (ulong)games.Count, sides[home], sides[away], crowd: 700, travel: 150)));
                return games.ToArray();
            });

        private static MatchSide SideOf((MatchSide Home, MatchSide Away, MatchResult Result) game, int side) => side == 0 ? game.Home : game.Away;

        private static string Signature(MatchResult result)
        {
            var text = new StringBuilder();
            text.Append(result.FullSimulation).Append(' ').Append(result.RegularHomeGoals).Append(':').Append(result.RegularAwayGoals).Append(' ')
                .Append(result.ExtraTime).Append(result.Shootout).Append(result.ShootoutHome).Append(':').Append(result.ShootoutAway).Append('\n');
            for (int side = 0; side < 2; side++)
            {
                var team = result[side];
                text.Append(team.TeamId).Append(' ').Append(team.Goals).Append(' ').Append(team.Shots).Append(' ').Append(team.ShotsOnTarget).Append(' ')
                    .Append(team.ExpectedGoalsMillis).Append(' ').Append(team.PossessionPermille).Append(' ').Append(team.Fouls).Append(' ')
                    .Append(team.Corners).Append(' ').Append(team.Offsides).Append('\n');
                foreach (var p in team.Players)
                    text.Append(p.PersonId).Append(p.Started ? 's' : '-').Append(p.Played ? 'p' : '-').Append(p.Minutes).Append(' ').Append(p.Goals).Append(p.Assists)
                        .Append(' ').Append(p.Shots).Append('/').Append(p.ShotsOnTarget).Append(' ').Append(p.YellowCards).Append(p.SentOff ? 'r' : '-')
                        .Append(p.RatingTenths).Append(p.Keeper ? 'k' : '-').Append(p.GoalsConceded).Append(p.CleanSheet ? 'c' : '-').Append(';');
                text.Append('\n');
            }
            foreach (var goal in result.Goals)
                text.Append(goal.Side).Append('g').Append(goal.Minute).Append('+').Append(goal.Added).Append(' ').Append(goal.ScorerId).Append(' ')
                    .Append(goal.AssistId).Append(' ').Append((int)goal.Kind).Append(';');
            foreach (var card in result.Cards)
                text.Append(card.Side).Append('k').Append(card.Minute).Append('+').Append(card.Added).Append(' ').Append(card.PersonId).Append(' ')
                    .Append((int)card.Kind).Append(';');
            foreach (var change in result.Substitutions)
                text.Append(change.Side).Append('w').Append(change.Minute).Append('+').Append(change.Added).Append(' ').Append(change.OffId).Append('>')
                    .Append(change.OnId).Append(';');
            return text.ToString();
        }

        [Test]
        public void TheSameSeedAndTheSameInputsGiveTheSameMatch()
        {
            var sides = MatchKit.TopLeagueTeams().Take(2).Select(MatchKit.Side).ToArray();
            var signatures = new HashSet<string>();
            for (ulong seed = 1; seed <= 40; seed++)
            {
                string first = Signature(Play(seed, sides[0], sides[1], crowd: 700, travel: 150));
                Assert.That(Signature(Play(seed, sides[0], sides[1], crowd: 700, travel: 150)), Is.EqualTo(first));
                signatures.Add(first);
            }
            Assert.That(signatures.Count, Is.EqualTo(40), "Jeder Startwert ergibt eine andere Partie.");
            string plain = Signature(Play(5, sides[0], sides[1]));
            Assert.That(Signature(Play(5, sides[0], sides[1], pitch: PitchState.Poor)), Is.Not.EqualTo(plain), "Der Platz ist eine Eingabe der Partie.");
            Assert.That(Signature(Play(5, sides[0], sides[1], crowd: 1000)), Is.Not.EqualTo(plain), "Die Zuschauer sind eine Eingabe der Partie.");
            Assert.That(Signature(Play(5, sides[0], sides[1], travel: 800)), Is.Not.EqualTo(plain), "Die Anreise ist eine Eingabe der Partie.");
            Assert.That(Signature(Play(5, sides[1], sides[0])), Is.Not.EqualTo(plain));
            var result = Play(5, sides[0], sides[1]);
            Assert.That(result.FullSimulation, Is.False);
            Assert.That((result.Home.TeamId, result.Away.TeamId), Is.EqualTo((sides[0].TeamId, sides[1].TeamId)));
        }

        [Test]
        public void InterventionsAndMissingInputsAreRejected()
        {
            MatchSide home = MatchKit.Reference(1), away = MatchKit.Reference(2);
            Assert.Throws<ArgumentNullException>(() => QuickMatch.Play(null!, new MatchInput(1, home, away)));
            Assert.Throws<ArgumentNullException>(() => QuickMatch.Play(Rules, null!));
            var commands = new[] { new MatchCommand(Pitch.TicksOfMinutes(60), 0, MatchCommandType.SetInstruction, (int)Instruction.Mentality, 4) };
            var error = Assert.Throws<ArgumentException>(() => QuickMatch.Play(Rules, new MatchInput(1, home, away, commands: commands)));
            Assert.That(error!.Message, Does.Contain("keine Eingriffe"));
        }

        // V13: Die Schnellsimulation weiss nicht, ob ein Mensch oder die KI eine Mannschaft führt.
        [Test]
        public void TheMatchDoesNotKnowWhoLeadsATeam()
        {
            int changes = 0;
            for (ulong seed = 1; seed <= 30; seed++)
            {
                var human = Play(seed, MatchKit.Reference(1), MatchKit.Reference(2));
                var machine = Play(seed, MatchKit.Reference(1, aiCoach: true), MatchKit.Reference(2, aiCoach: true));
                var mixed = Play(seed, MatchKit.Reference(1, aiCoach: true), MatchKit.Reference(2));
                Assert.That(Signature(machine), Is.EqualTo(Signature(human)));
                Assert.That(Signature(mixed), Is.EqualTo(Signature(human)));
                changes += human.Substitutions.Count;
            }
            Assert.That(changes, Is.GreaterThan(100), "Beide Mannschaften führt derselbe Trainer, er wechselt auch ohne Kennzeichen.");
        }

        // V13: Ein Endstand wird nie gezogen. Jedes Tor ist ein Schuss aufs Tor mit Schützen und Minute.
        [Test]
        public void NoScoreIsDrawnEveryGoalComesFromAShot()
        {
            long goals = 0, onTarget = 0, shots = 0, xg = 0;
            foreach (var game in league.Value)
            {
                var result = game.Result;
                Assert.That(result.Goals.Count, Is.EqualTo(result.Home.Goals + result.Away.Goals));
                for (int side = 0; side < 2; side++)
                {
                    var team = result[side];
                    Assert.That(team.Goals, Is.LessThanOrEqualTo(team.ShotsOnTarget));
                    Assert.That(team.ShotsOnTarget, Is.LessThanOrEqualTo(team.Shots));
                    Assert.That(result.Goals.Count(goal => goal.Side == side), Is.EqualTo(team.Goals));
                    Assert.That(team.ExpectedGoalsMillis, Is.InRange(team.Shots * Rules.Xg[5] * Rules.Xg[6] / 1000, team.Shots * Rules.Xg[8]),
                        "Jeder Schuss trägt einen Wert der Tabelle nach V18.");
                    var squad = SideOf(game, side).Squad.Select(p => p.PersonId).ToHashSet();
                    foreach (var goal in result.Goals.Where(goal => goal.Side == side))
                    {
                        Assert.That(squad, Does.Contain(goal.ScorerId));
                        Assert.That(goal.Kind & GoalKind.OwnGoal, Is.EqualTo(GoalKind.OpenPlay), "Die Schnellsimulation kennt keine Eigentore.");
                        var scorer = team.Players.First(p => p.PersonId == goal.ScorerId);
                        Assert.That(scorer.ShotsOnTarget, Is.GreaterThanOrEqualTo(scorer.Goals));
                    }
                    (goals, onTarget, shots, xg) = (goals + team.Goals, onTarget + team.ShotsOnTarget, shots + team.Shots, xg + team.ExpectedGoalsMillis);
                }
            }
            TestContext.Out.WriteLine($"380 Ligapartien der Schnellsimulation: {shots} Schüsse, {onTarget} aufs Tor, {goals} Tore, {xg / 1000.0:F1} erwartete Tore");
            Assert.That(goals, Is.GreaterThan(800));

            // Ohne Schuss fällt kein Tor, wie gross der Unterschied der Mannschaften auch ist.
            var noShots = RulesWith(($"QuickChance|{V(P.QuickChance)}", "QuickChance|0"), ($"QuickCorner|{V(P.QuickCorner)}", "QuickCorner|0"),
                ($"QuickPenalty|{V(P.QuickPenalty)}", "QuickPenalty|0"), ($"QuickFreeKickShot|{V(P.QuickFreeKickShot)}", "QuickFreeKickShot|0"),
                ($"QuickFreeKickCross|{V(P.QuickFreeKickCross)}", "QuickFreeKickCross|0"));
            MatchSide strong = MatchKit.Reference(1, change: Set(20, PlayerAttribute.Finishing, PlayerAttribute.OffTheBall, PlayerAttribute.Passing)),
                weak = MatchKit.Reference(2, change: Set(1, PlayerAttribute.Tackling, PlayerAttribute.Marking, PlayerAttribute.Positioning, PlayerAttribute.Reflexes));
            var silent = Duel(strong, weak, 300, 11, rules: noShots);
            Assert.That((silent.Sum(K.Shots, 0), silent.Sum(K.Goals, 0), silent.Sum(K.Shots, 1), silent.Sum(K.Goals, 1)), Is.EqualTo((0L, 0L, 0L, 0L)));
            Assert.That(silent.Draws, Is.EqualTo(300));
            Assert.That(silent.Sum(K.Fouls, 0) + silent.Sum(K.Offsides, 0), Is.GreaterThan(1000), "Die übrigen Ereignisse laufen weiter.");

            // Schüsse ohne Torwahrscheinlichkeit bleiben Schüsse.
            var noGoals = RulesWith(($"QuickGoal|{V(P.QuickGoal)}", "QuickGoal|0"));
            var blunt = Duel(strong, weak, 300, 11, rules: noGoals);
            Assert.That(blunt.Sum(K.Goals, 0) + blunt.Sum(K.Goals, 1), Is.EqualTo(0));
            Assert.That(blunt.Sum(K.Shots, 0), Is.GreaterThan(3000));
            Assert.That(blunt.Sum(K.OnTarget, 0), Is.GreaterThan(500), "Gehaltene Schüsse zählen als Schüsse aufs Tor.");
        }

        // V14: Aufstellung, Wechsel, Tore und Karten, Mannschafts- und Spielerwerte passen zusammen.
        [Test]
        public void TheDataOfAQuickMatchAddUp()
        {
            int played = 0, cleanSheets = 0, sendingOffs = 0;
            long ratings = 0;
            foreach (var game in league.Value)
            {
                var result = game.Result;
                Assert.That((result.ExtraTime, result.Shootout, result.ShootoutHome, result.ShootoutAway), Is.EqualTo((false, false, 0, 0)));
                Assert.That((result.RegularHomeGoals, result.RegularAwayGoals), Is.EqualTo((result.Home.Goals, result.Away.Goals)));
                Assert.That(result.Home.PossessionPermille + result.Away.PossessionPermille, Is.EqualTo(1000));
                Assert.That(result.Winner, Is.EqualTo(Math.Sign(result.Away.Goals - result.Home.Goals) switch { -1 => 0, 1 => 1, _ => -1 }));
                for (int side = 0; side < 2; side++)
                {
                    var team = result[side];
                    var source = SideOf(game, side);
                    var cards = result.Cards.Where(card => card.Side == side).ToArray();
                    Assert.That(team.TeamId, Is.EqualTo(source.TeamId));
                    Assert.That(team.Players.Select(p => p.PersonId), Is.EqualTo(source.Squad.Select(p => p.PersonId)));
                    Assert.That(team.Players.Count(p => p.Started), Is.EqualTo(11));
                    Assert.That(team.Players.Take(11).All(p => p.Started && p.Played), Is.True);
                    Assert.That(team.Players.Sum(p => p.Goals), Is.EqualTo(team.Goals));
                    Assert.That(team.Players.Sum(p => p.Shots), Is.EqualTo(team.Shots));
                    Assert.That(team.Players.Sum(p => p.ShotsOnTarget), Is.EqualTo(team.ShotsOnTarget));
                    Assert.That(team.Players.Sum(p => p.Assists), Is.EqualTo(result.Goals.Count(goal => goal.Side == side && goal.AssistId != 0)));
                    Assert.That(team.Players.Sum(p => p.YellowCards), Is.EqualTo(cards.Count(card => card.Kind != CardKind.Red)));
                    Assert.That(team.Players.Count(p => p.SentOff), Is.EqualTo(cards.Count(card => card.Kind != CardKind.Yellow)));
                    Assert.That(cards.Length, Is.LessThanOrEqualTo(team.Fouls), "Eine Karte folgt auf ein Foul.");
                    Assert.That(team.Players.Count(p => p.Played), Is.EqualTo(11 + result.Substitutions.Count(change => change.Side == side)));
                    int lost = 0;
                    foreach (var card in cards.Where(card => card.Kind != CardKind.Yellow))
                    {
                        var player = team.Players.First(p => p.PersonId == card.PersonId);
                        Assert.That(player.SentOff, Is.True);
                        Assert.That(card.Kind == CardKind.SecondYellow ? player.YellowCards : 2, Is.EqualTo(2), "Gelb-Rot folgt auf die zweite Verwarnung.");
                        lost += 90 - (card.Minute - 1);
                        sendingOffs++;
                    }
                    Assert.That(team.Players.Sum(p => p.Minutes), Is.InRange(990 - lost, 990 - lost + team.Players.Count(p => p.SentOff)),
                        "Elf Plätze über 90 Minuten, abzüglich der Zeit nach Platzverweisen. Wer eingesetzt wurde, zählt mindestens eine Minute.");
                    int against = result[1 - side].Goals;
                    foreach (var player in team.Players)
                    {
                        var profile = source.Squad.First(p => p.PersonId == player.PersonId).Profile;
                        Assert.That(player.Keeper, Is.EqualTo(profile.PrimaryPosition == Position.Goalkeeper));
                        if (!player.Played)
                        {
                            Assert.That((player.Minutes, player.Goals, player.Assists, player.Shots, player.YellowCards, player.RatingTenths, player.GoalsConceded),
                                Is.EqualTo((0, 0, 0, 0, 0, 0, 0)));
                            Assert.That(player.SentOff || player.CleanSheet || player.Started, Is.False);
                            continue;
                        }
                        played++;
                        ratings += player.RatingTenths;
                        Assert.That(player.Minutes, Is.InRange(1, 90));
                        Assert.That(player.RatingTenths, Is.InRange(10, 100));
                        Assert.That(player.ShotsOnTarget, Is.InRange(player.Goals, player.Shots));
                        Assert.That(player.YellowCards, Is.InRange(0, 2));
                        if (!player.Keeper)
                        {
                            Assert.That((player.GoalsConceded, player.CleanSheet), Is.EqualTo((0, false)), "Gegentore führt die Schnellsimulation nur bei Torhütern.");
                            continue;
                        }
                        Assert.That(player.GoalsConceded, Is.LessThanOrEqualTo(against));
                        if (player.Minutes == 90) Assert.That(player.GoalsConceded, Is.EqualTo(against));
                        Assert.That(player.CleanSheet, Is.EqualTo(against == 0 && player.Minutes >= V(P.CleanSheetMinutes)));
                        if (player.CleanSheet) cleanSheets++;
                    }
                }
                foreach (var goal in result.Goals)
                {
                    Assert.That(goal.Minute, Is.InRange(1, 90));
                    Assert.That(goal.Added, Is.EqualTo(0), "Die Schnellsimulation kennt keine Nachspielzeit.");
                    if (goal.AssistId == 0) continue;
                    Assert.That(goal.AssistId, Is.Not.EqualTo(goal.ScorerId));
                    Assert.That(SideOf(game, goal.Side).Squad.Any(p => p.PersonId == goal.AssistId), Is.True, "Die Vorlage kommt aus der eigenen Mannschaft.");
                }
            }
            TestContext.Out.WriteLine($"Einsätze {played}, mittlere Note {ratings / 10.0 / played:F2}, Spiele ohne Gegentor {cleanSheets} von 760 Torhütern, " +
                $"Platzverweise {sendingOffs}");
            Assert.That(ratings / 10.0 / played, Is.InRange(6.0, 7.0));
            Assert.That(cleanSheets, Is.GreaterThan(50));
        }

        // Derselbe Trainer wie in der Vollsimulation: müde Feldspieler positionsgetreu ersetzen, höchstens fünf Wechsel in drei Fenstern.
        [Test]
        public void TheCoachReplacesTiredPlayersTrueToPosition()
        {
            var tactics = Rules.Tactics;
            int changes = 0, sides = 0;
            foreach (var game in league.Value)
                for (int side = 0; side < 2; side++)
                {
                    var source = SideOf(game, side);
                    var own = game.Result.Substitutions.Where(change => change.Side == side).ToArray();
                    var team = game.Result[side];
                    Assert.That(own.Length, Is.LessThanOrEqualTo(tactics.Substitutions));
                    Assert.That(own.Select(change => change.Minute).Distinct().Count(), Is.LessThanOrEqualTo(tactics.Windows));
                    Assert.That(own.Select(change => change.Minute), Is.Ordered);
                    // Platz jedes Spielers auf dem Feld, damit die Position des Ersetzten bekannt ist.
                    var slotOf = new Dictionary<int, int>();
                    for (int slot = 0; slot < FormationShape.Slots; slot++) slotOf[source.Squad[slot].PersonId] = slot;
                    var used = new HashSet<int>();
                    foreach (var change in own)
                    {
                        Assert.That(change.Minute, Is.GreaterThan(tactics.TiredFromMinute), "Vor der Minute aus den Taktikdaten wechselt der Trainer nicht.");
                        Assert.That(change.Added, Is.EqualTo(0));
                        Assert.That(slotOf.ContainsKey(change.OffId), Is.True, "Wer geht, steht auf dem Feld.");
                        int slot = slotOf[change.OffId];
                        Assert.That(slot, Is.GreaterThan(0), "Der Torhüter bleibt.");
                        int bench = -1;
                        for (int i = FormationShape.Slots; i < source.Squad.Count; i++)
                            if (source.Squad[i].PersonId == change.OnId) bench = i;
                        Assert.That(bench, Is.GreaterThanOrEqualTo(FormationShape.Slots), "Wer kommt, sass auf der Bank.");
                        Assert.That(used.Add(change.OnId), Is.True, "Niemand wird zweimal eingewechselt.");
                        Assert.That(source.Squad[bench].Profile.PrimaryPosition, Is.EqualTo(source.Formation.Positions[slot]), "Der Ersatz hat die Hauptposition des Platzes.");
                        slotOf.Remove(change.OffId);
                        slotOf[change.OnId] = slot;
                        MatchPlayerResult off = team.Players.First(p => p.PersonId == change.OffId), on = team.Players.First(p => p.PersonId == change.OnId);
                        Assert.That((on.Played, on.Started), Is.EqualTo((true, false)));
                        if (!on.SentOff && own.All(later => later.OffId != on.PersonId)) Assert.That(on.Minutes, Is.EqualTo(90 - (change.Minute - 1)));
                        if (off.Started) Assert.That(off.Minutes, Is.EqualTo(change.Minute - 1));
                    }
                    changes += own.Length;
                    sides++;
                }
            TestContext.Out.WriteLine($"Wechsel {changes} in {sides} Einsätzen von Mannschaften, {(double)changes / sides:F2} je Mannschaft");
            Assert.That((double)changes / sides, Is.InRange(2.0, 5.0));
        }

        // Eine Partie, die einen Sieger braucht, geht in die Verlängerung und ins Elfmeterschiessen.
        [Test]
        public void ACupTieIsPlayedUntilThereIsAWinner()
        {
            const int Games = 3000;
            var results = new MatchResult[Games];
            Parallel.For(0, Games, g => results[g] = Play(40_000 + (ulong)g, MatchKit.Reference(1), MatchKit.Reference(2), needsWinner: true));
            int extraTime = 0, shootouts = 0, level = 0, suddenDeath = 0, decidedLate = 0;
            for (int g = 0; g < Games; g++)
            {
                var result = results[g];
                Assert.That(result.Winner, Is.InRange(0, 1), "Eine Pokalpartie hat immer einen Sieger.");
                Assert.That(result.Goals.Count, Is.EqualTo(result.Home.Goals + result.Away.Goals), "Die Tore des Elfmeterschiessens zählen nicht zum Ergebnis.");
                Assert.That(result.Goals.Count(goal => goal.Minute <= 90), Is.EqualTo(result.RegularHomeGoals + result.RegularAwayGoals));
                var plain = Play(40_000 + (ulong)g, MatchKit.Reference(1), MatchKit.Reference(2));
                Assert.That((plain.Home.Goals, plain.Away.Goals), Is.EqualTo((result.RegularHomeGoals, result.RegularAwayGoals)),
                    "Die reguläre Spielzeit verläuft mit und ohne Pflicht zum Sieger gleich.");
                Assert.That((plain.ExtraTime, plain.Shootout), Is.EqualTo((false, false)));
                if (plain.Home.Goals == plain.Away.Goals) level++;
                if (!result.ExtraTime)
                {
                    Assert.That(result.RegularHomeGoals, Is.Not.EqualTo(result.RegularAwayGoals));
                    Assert.That((result.Shootout, result.ShootoutHome, result.ShootoutAway), Is.EqualTo((false, 0, 0)));
                    Assert.That(Signature(result), Is.EqualTo(Signature(plain)));
                    continue;
                }
                extraTime++;
                Assert.That(result.RegularHomeGoals, Is.EqualTo(result.RegularAwayGoals));
                Assert.That(result.Goals.All(goal => goal.Minute <= 120), Is.True);
                for (int side = 0; side < 2; side++)
                {
                    var team = result[side];
                    var own = result.Substitutions.Where(change => change.Side == side).ToArray();
                    Assert.That(own.Length, Is.LessThanOrEqualTo(Rules.Tactics.Substitutions + Rules.Tactics.ExtraTimeSubstitutions));
                    Assert.That(own.Select(change => change.Minute).Distinct().Count(), Is.LessThanOrEqualTo(Rules.Tactics.Windows + Rules.Tactics.ExtraTimeWindows));
                    Assert.That(own.Count(change => change.Minute <= 90), Is.LessThanOrEqualTo(Rules.Tactics.Substitutions));
                    if (!team.Players.Any(p => p.SentOff)) Assert.That(team.Players.Sum(p => p.Minutes), Is.EqualTo(11 * 120));
                    var keeper = team.Players[0];
                    if (keeper.Minutes == 120) Assert.That(keeper.GoalsConceded, Is.EqualTo(result[1 - side].Goals));
                }
                if (!result.Shootout)
                {
                    decidedLate++;
                    Assert.That(result.Home.Goals, Is.Not.EqualTo(result.Away.Goals));
                    Assert.That((result.ShootoutHome, result.ShootoutAway), Is.EqualTo((0, 0)));
                    continue;
                }
                shootouts++;
                Assert.That(result.Home.Goals, Is.EqualTo(result.Away.Goals));
                Assert.That(result.ShootoutHome, Is.Not.EqualTo(result.ShootoutAway));
                Assert.That(result.Winner, Is.EqualTo(result.ShootoutHome > result.ShootoutAway ? 0 : 1));
                int high = Math.Max(result.ShootoutHome, result.ShootoutAway), low = Math.Min(result.ShootoutHome, result.ShootoutAway);
                // Nach je fünf Schützen geht es paarweise weiter: Dann entscheidet genau ein Treffer.
                if (high > 5)
                {
                    suddenDeath++;
                    Assert.That(high - low, Is.EqualTo(1));
                }
                else Assert.That(high - low, Is.InRange(1, 5));
                Assert.That(high, Is.GreaterThanOrEqualTo(1));
            }
            TestContext.Out.WriteLine($"{Games} Pokalpartien gleich starker Mannschaften: {level} nach 90 Minuten unentschieden, {extraTime} mit Verlängerung, " +
                $"{decidedLate} in der Verlängerung entschieden, {shootouts} Elfmeterschiessen, davon {suddenDeath} mit mehr als fünf Treffern einer Seite");
            Assert.That(extraTime, Is.EqualTo(level));
            Assert.That(decidedLate, Is.GreaterThan(100));
            Assert.That(shootouts, Is.GreaterThan(100));
        }

        // Jede Fähigkeitsgruppe wirkt dort, wo sie hingehört: Abschluss, Torhüter, Abwehr, Aufbau und Angriff.
        [Test]
        public void EverySkillGroupActsWhereItBelongs()
        {
            const int Games = 6000;
            var foe = MatchKit.Reference(2);
            var even = Duel(MatchKit.Reference(1), foe, Games, 51_000);
            Tally Raised(params PlayerAttribute[] attributes) => Duel(MatchKit.Reference(1, change: Set(16, attributes)), foe, Games, 51_000);
            double Rate(Tally tally, int who) => (double)tally.Sum(K.Goals, who) / tally.Sum(K.Shots, who);

            var finishing = Raised(PlayerAttribute.Finishing, PlayerAttribute.Composure);
            var keeping = Raised(PlayerAttribute.Reflexes, PlayerAttribute.Handling, PlayerAttribute.GoalPositioning);
            var defending = Raised(PlayerAttribute.Tackling, PlayerAttribute.Marking, PlayerAttribute.Positioning);
            var building = Raised(PlayerAttribute.Passing, PlayerAttribute.FirstTouch, PlayerAttribute.Vision);
            var attacking = Raised(PlayerAttribute.OffTheBall, PlayerAttribute.Dribbling, PlayerAttribute.Acceleration);
            var heading = Raised(PlayerAttribute.Heading, PlayerAttribute.Jumping);
            TestContext.Out.WriteLine($"Ausgangslage: Tore je Schuss {Rate(even, 0):P1} gegen {Rate(even, 1):P1}, Schüsse {even.Per(K.Shots, 0):F2} gegen {even.Per(K.Shots, 1):F2}, " +
                $"Ballbesitz {even.Per(K.Possession, 0) / 10:F1} %, Kopfballtore {even.Per(K.Headers, 0):F3}");
            TestContext.Out.WriteLine($"Abschluss 16: Tore je Schuss {Rate(finishing, 0):P1}, Schüsse {finishing.Per(K.Shots, 0):F2}");
            TestContext.Out.WriteLine($"Torhüter 16: Tore je Schuss des Gegners {Rate(keeping, 1):P1}, Schüsse des Gegners {keeping.Per(K.Shots, 1):F2}");
            TestContext.Out.WriteLine($"Abwehr 16: Schüsse des Gegners {defending.Per(K.Shots, 1):F2}, eigene Schüsse {defending.Per(K.Shots, 0):F2}");
            TestContext.Out.WriteLine($"Aufbau 16: Ballbesitz {building.Per(K.Possession, 0) / 10:F1} %, eigene Schüsse {building.Per(K.Shots, 0):F2}");
            TestContext.Out.WriteLine($"Angriff 16: eigene Schüsse {attacking.Per(K.Shots, 0):F2}, Ballbesitz {attacking.Per(K.Possession, 0) / 10:F1} %");
            TestContext.Out.WriteLine($"Kopfball 16: Kopfballtore {heading.Per(K.Headers, 0):F3}");

            Assert.That(Rate(even, 0), Is.EqualTo(Rate(even, 1)).Within(0.006), "Gleiche Mannschaften verwerten gleich.");
            Assert.That(Rate(finishing, 0), Is.GreaterThan(Rate(even, 0) * 1.08));
            Assert.That(finishing.Per(K.Shots, 0), Is.EqualTo(even.Per(K.Shots, 0)).Within(0.25), "Der Abschluss schafft keine Schüsse.");
            Assert.That(Rate(keeping, 1), Is.LessThan(Rate(even, 1) * 0.92));
            Assert.That(keeping.Per(K.Shots, 1), Is.EqualTo(even.Per(K.Shots, 1)).Within(0.25), "Der Torhüter verhindert keine Schüsse.");
            Assert.That(defending.Per(K.Shots, 1), Is.LessThan(even.Per(K.Shots, 1) * 0.92));
            Assert.That(defending.Per(K.Shots, 0), Is.EqualTo(even.Per(K.Shots, 0)).Within(0.25));
            Assert.That(building.Per(K.Possession, 0), Is.GreaterThan(even.Per(K.Possession, 0) + 15));
            Assert.That(building.Per(K.Shots, 0), Is.GreaterThan(even.Per(K.Shots, 0) * 1.04));
            Assert.That(attacking.Per(K.Shots, 0), Is.GreaterThan(even.Per(K.Shots, 0) * 1.04));
            Assert.That(attacking.Per(K.Possession, 0), Is.EqualTo(even.Per(K.Possession, 0)).Within(4), "Der Ballbesitz folgt dem Aufbau.");
            Assert.That(heading.Per(K.Headers, 0), Is.GreaterThan(even.Per(K.Headers, 0) * 1.08));
        }

        // Form der Siegquote nach V19, gemessen am Rechenkern der Schnellsimulation.
        [Test]
        public void TheStrongerSquadWinsMoreOftenWithoutJumps()
        {
            int[] gaps = { 0, 10, 20, 30, 40, 60, 80, 100, 120 };
            var line = new StringBuilder("Siegquote der stärkeren Mannschaft nach Unterschied:");
            double before = 0;
            for (int n = 0; n < gaps.Length; n++)
            {
                // Beide Kader entstehen aus demselben Startwert: Sie unterscheiden sich nur in der Stärke.
                MatchSide strong = Squad(1, 110 + gaps[n] / 2, 81), weak = Squad(2, 110 - gaps[n] / 2, 81);
                var tally = Duel(strong, weak, 20_000, 60_000 + (ulong)n * 100_000);
                double wins = tally.Wins(0);
                line.Append($" {gaps[n]} → {wins:F1} %");
                if (n == 0)
                    Assert.That(Math.Abs(wins - tally.Wins(1)), Is.LessThanOrEqualTo(3.0), "Gleich starke Kader gewinnen gleich oft.");
                else
                {
                    Assert.That(wins, Is.GreaterThanOrEqualTo(before - 2.0), $"Stetig steigend bis {gaps[n]} Punkte.");
                    Assert.That(wins, Is.LessThanOrEqualTo(before + 15.0), $"Ohne Sprung bis {gaps[n]} Punkte.");
                }
                before = wins;
            }
            TestContext.Out.WriteLine(line.ToString());
            Assert.That(before, Is.GreaterThanOrEqualTo(90.0), "Bei 120 Punkten gewinnt die stärkere Mannschaft mindestens 90 %.");
        }

        [Test]
        public void MentalityMovesOwnShotsAndShotsAgainst()
        {
            var foe = MatchKit.Reference(2);
            var line = new StringBuilder("Mentalität 0 bis 4, eigene Schüsse und Schüsse des Gegners:");
            double own = 0, against = 0;
            for (int level = 0; level < 5; level++)
            {
                var tally = Duel(With(Instruction.Mentality, level), foe, 4000, 31_000);
                line.Append($" {tally.Per(K.Shots, 0):F2}/{tally.Per(K.Shots, 1):F2}");
                if (level > 0)
                {
                    Assert.That(tally.Per(K.Shots, 0), Is.GreaterThan(own + 0.2), "Eine offensivere Mentalität bringt mehr eigene Schüsse.");
                    Assert.That(tally.Per(K.Shots, 1), Is.GreaterThan(against + 0.2), "Sie lässt mehr Schüsse des Gegners zu.");
                }
                (own, against) = (tally.Per(K.Shots, 0), tally.Per(K.Shots, 1));
            }
            TestContext.Out.WriteLine(line.ToString());
        }

        [Test]
        public void TempoBringsShotsAndCostsPossessionAndStamina()
        {
            var (low, high) = Levels(Instruction.Tempo, 4000);
            TestContext.Out.WriteLine($"Tempo tief/hoch: Schüsse {low.Per(K.Shots, 0):F2}/{high.Per(K.Shots, 0):F2}, Ballbesitz {low.Per(K.Possession, 0) / 10:F1}/" +
                $"{high.Per(K.Possession, 0) / 10:F1} %, mittlere Minute der Wechsel {low.SubMinute(0):F1}/{high.SubMinute(0):F1}");
            Assert.That(high.Per(K.Shots, 0), Is.GreaterThan(low.Per(K.Shots, 0) * 1.04));
            Assert.That(high.Per(K.Possession, 0), Is.LessThan(low.Per(K.Possession, 0) - 5));
            Assert.That(high.SubMinute(0), Is.LessThan(low.SubMinute(0) - 3), "Hohes Tempo kostet Ausdauer: Der Trainer wechselt früher.");
            Assert.That(high.SubMinute(1), Is.EqualTo(low.SubMinute(1)).Within(0.5), "Die Ausdauer des Gegners bleibt.");
        }

        [Test]
        public void LongPassesCostPossessionAndRunIntoOffside()
        {
            var (low, high) = Levels(Instruction.PassLength, 4000);
            // Für sich gemessen: Ohne die Kosten des Abseits zeigt sich die Torgefahr des direkten Spiels.
            var (patient, direct) = Levels(Instruction.PassLength, 4000, RulesWith(($"QuickOffsideCost|{V(P.QuickOffsideCost)}", "QuickOffsideCost|0")));
            TestContext.Out.WriteLine($"Passlänge kurz/lang: eigenes Abseits {low.Per(K.Offsides, 0):F2}/{high.Per(K.Offsides, 0):F2}, Ballbesitz " +
                $"{low.Per(K.Possession, 0) / 10:F1}/{high.Per(K.Possession, 0) / 10:F1} %, eigene Schüsse {low.Per(K.Shots, 0):F2}/{high.Per(K.Shots, 0):F2}; " +
                $"ohne Kosten des Abseits {patient.Per(K.Shots, 0):F2}/{direct.Per(K.Shots, 0):F2}");
            Assert.That(high.Per(K.Offsides, 0), Is.GreaterThan(low.Per(K.Offsides, 0) * 1.3));
            Assert.That(high.Per(K.Offsides, 1), Is.EqualTo(low.Per(K.Offsides, 1)).Within(0.15));
            Assert.That(high.Per(K.Possession, 0), Is.LessThan(low.Per(K.Possession, 0) - 6));
            Assert.That(direct.Per(K.Shots, 0), Is.GreaterThan(patient.Per(K.Shots, 0) + 0.3), "Lange Pässe sind direkter.");
            Assert.That(high.Per(K.Shots, 0), Is.EqualTo(low.Per(K.Shots, 0)).Within(0.5), "Mit dem Abseits hält es sich die Waage.");
        }

        [Test]
        public void WidthAndWingPlayBringHeaders()
        {
            var (narrow, wide) = Levels(Instruction.Width, 8000);
            var (centre, wings) = Levels(Instruction.BuildUp, 8000);
            TestContext.Out.WriteLine($"Kopfballtore aus dem Spiel je Partie: Breite eng/breit {narrow.Per(K.Headers, 0):F3}/{wide.Per(K.Headers, 0):F3}, " +
                $"Spielaufbau Zentrum/Flügel {centre.Per(K.Headers, 0):F3}/{wings.Per(K.Headers, 0):F3}");
            Assert.That(wide.Per(K.Headers, 0), Is.GreaterThan(narrow.Per(K.Headers, 0) * 1.25));
            Assert.That(wings.Per(K.Headers, 0), Is.GreaterThan(centre.Per(K.Headers, 0) * 1.12));
            Assert.That(wide.Per(K.Shots, 0), Is.EqualTo(narrow.Per(K.Shots, 0)).Within(0.25), "Die Breite ändert die Art der Schüsse, nicht ihre Zahl.");
        }

        [Test]
        public void TimeWastingTakesTimeFromBothTeams()
        {
            var foe = MatchKit.Reference(2);
            Tally plain = Duel(MatchKit.Reference(1), foe, 6000, 31_000), wasting = Duel(With(Instruction.TimeWasting, 1), foe, 6000, 31_000);
            TestContext.Out.WriteLine($"Zeitspiel aus/ein: eigene Schüsse {plain.Per(K.Shots, 0):F2}/{wasting.Per(K.Shots, 0):F2}, Schüsse des Gegners " +
                $"{plain.Per(K.Shots, 1):F2}/{wasting.Per(K.Shots, 1):F2}, Fouls beider {plain.Per(K.Fouls, 0) + plain.Per(K.Fouls, 1):F2}/" +
                $"{wasting.Per(K.Fouls, 0) + wasting.Per(K.Fouls, 1):F2}, Ballbesitz {plain.Per(K.Possession, 0) / 10:F1}/{wasting.Per(K.Possession, 0) / 10:F1} %, " +
                $"Siege/Niederlagen {plain.Wins(0):F1}/{plain.Wins(1):F1} und {wasting.Wins(0):F1}/{wasting.Wins(1):F1} %");
            Assert.That(wasting.Per(K.Shots, 0), Is.LessThan(plain.Per(K.Shots, 0) * 0.96));
            Assert.That(wasting.Per(K.Shots, 1), Is.LessThan(plain.Per(K.Shots, 1) * 0.96), "Auch dem Gegner bleibt weniger Zeit.");
            Assert.That(wasting.Per(K.Fouls, 0) + wasting.Per(K.Fouls, 1), Is.LessThan((plain.Per(K.Fouls, 0) + plain.Per(K.Fouls, 1)) * 0.96));
            Assert.That(wasting.Per(K.Possession, 0), Is.GreaterThan(plain.Per(K.Possession, 0) + 25), "Wer auf Zeit spielt, hält den Ball.");
            Assert.That(Math.Abs(wasting.Wins(0) - wasting.Wins(1)), Is.LessThan(3.0), "Zeitspiel allein entscheidet keine ausgeglichene Partie.");
        }

        [Test]
        public void PressingIntensityWinsTheBallAndCostsFoulsAndStamina()
        {
            var (low, high) = Levels(Instruction.PressIntensity, 4000);
            TestContext.Out.WriteLine($"Pressingintensität tief/hoch: eigene Fouls {low.Per(K.Fouls, 0):F2}/{high.Per(K.Fouls, 0):F2}, Ballbesitz " +
                $"{low.Per(K.Possession, 0) / 10:F1}/{high.Per(K.Possession, 0) / 10:F1} %, mittlere Minute der Wechsel {low.SubMinute(0):F1}/{high.SubMinute(0):F1}");
            Assert.That(high.Per(K.Fouls, 0), Is.GreaterThan(low.Per(K.Fouls, 0) * 1.15));
            Assert.That(high.Per(K.Possession, 0), Is.GreaterThan(low.Per(K.Possession, 0) + 8), "Der Gegner baut unter Druck schlechter auf.");
            Assert.That(high.SubMinute(0), Is.LessThan(low.SubMinute(0) - 3));
        }

        [Test]
        public void AHighPressDisturbsTheBuildUpAndOpensSpace()
        {
            var (low, high) = Levels(Instruction.PressHeight, 8000);
            // Für sich gemessen: Ohne die Wirkung auf den Aufbau bleibt der Raum hinter der hohen Linie.
            var spaceOnly = RulesWith(("QuickPressHeightBuild|" + string.Join("|", Rules.QuickPressHeightBuild), "QuickPressHeightBuild|0|0|0"));
            var (deep, open) = Levels(Instruction.PressHeight, 8000, spaceOnly);
            TestContext.Out.WriteLine($"Pressinghöhe tief/hoch: Ballbesitz {low.Per(K.Possession, 0) / 10:F1}/{high.Per(K.Possession, 0) / 10:F1} %; " +
                $"ohne Wirkung auf den Aufbau Schüsse des Gegners {deep.Per(K.Shots, 1):F2}/{open.Per(K.Shots, 1):F2}");
            Assert.That(high.Per(K.Possession, 0), Is.GreaterThan(low.Per(K.Possession, 0) + 4));
            Assert.That(open.Per(K.Shots, 1), Is.GreaterThan(deep.Per(K.Shots, 1) + 0.3));
            Assert.That(open.Per(K.Possession, 0), Is.EqualTo(deep.Per(K.Possession, 0)).Within(2));
        }

        [Test]
        public void AHighLineCatchesOffsideAndLeavesSpaceBehind()
        {
            var (low, high) = Levels(Instruction.DefensiveLine, 4000);
            // Für sich gemessen: Ohne die Kosten des Abseits bleibt der Raum hinter der hohen Linie, ohne diesen Raum bleibt die Abseitsfalle.
            var (deep, open) = Levels(Instruction.DefensiveLine, 4000, RulesWith(($"QuickOffsideCost|{V(P.QuickOffsideCost)}", "QuickOffsideCost|0")));
            var (loose, trap) = Levels(Instruction.DefensiveLine, 4000,
                RulesWith(("QuickLineThreat|" + string.Join("|", Rules.QuickLineThreat), "QuickLineThreat|0|0|0")));
            TestContext.Out.WriteLine($"Abwehrlinie tief/hoch: Abseits des Gegners {low.Per(K.Offsides, 1):F2}/{high.Per(K.Offsides, 1):F2}, Schüsse des Gegners " +
                $"{low.Per(K.Shots, 1):F2}/{high.Per(K.Shots, 1):F2}; nur der Raum hinter der Linie {deep.Per(K.Shots, 1):F2}/{open.Per(K.Shots, 1):F2}, " +
                $"nur die Abseitsfalle {loose.Per(K.Shots, 1):F2}/{trap.Per(K.Shots, 1):F2}");
            Assert.That(high.Per(K.Offsides, 1), Is.GreaterThan(low.Per(K.Offsides, 1) * 1.6));
            Assert.That(high.Per(K.Offsides, 0), Is.EqualTo(low.Per(K.Offsides, 0)).Within(0.15));
            Assert.That(open.Per(K.Shots, 1), Is.GreaterThan(deep.Per(K.Shots, 1) + 0.5), "Hinter einer hohen Linie ist Raum.");
            Assert.That(trap.Per(K.Shots, 1), Is.LessThan(loose.Per(K.Shots, 1) - 0.5), "Ein Abseits beendet einen Angriff, aus dem sonst ein Schuss geworden wäre.");
            Assert.That(high.Per(K.Shots, 1), Is.EqualTo(low.Per(K.Shots, 1)).Within(0.5), "Beides zusammen hält sich die Waage.");
        }

        [Test]
        public void HardTacklingBringsFoulsCardsAndFewerOpenShots()
        {
            var (low, high) = Levels(Instruction.TackleHardness, 4000);
            double Cards(Tally tally) => (double)(tally.Sum(K.Yellows, 0) + tally.Sum(K.Reds, 0)) / tally.Sum(K.Fouls, 0);
            // Für sich gemessen: Ohne zusätzliche Fouls und Freistösse zeigt sich die härtere Abwehr.
            var stopOnly = RulesWith(("QuickHardnessFoul|" + string.Join("|", Rules.QuickHardnessFoul), "QuickHardnessFoul|0|0|0"));
            var (soft, hard) = Levels(Instruction.TackleHardness, 8000, stopOnly);
            TestContext.Out.WriteLine($"Zweikampfhärte tief/hoch: eigene Fouls {low.Per(K.Fouls, 0):F2}/{high.Per(K.Fouls, 0):F2}, Karten je Foul {Cards(low):P1}/{Cards(high):P1}, " +
                $"Platzverweise {low.Per(K.Reds, 0):F3}/{high.Per(K.Reds, 0):F3}; ohne zusätzliche Fouls Schüsse des Gegners {soft.Per(K.Shots, 1):F2}/{hard.Per(K.Shots, 1):F2}");
            Assert.That(high.Per(K.Fouls, 0), Is.GreaterThan(low.Per(K.Fouls, 0) * 1.4));
            Assert.That(Cards(high), Is.GreaterThan(Cards(low) * 1.3));
            Assert.That(high.Per(K.Reds, 0), Is.GreaterThan(low.Per(K.Reds, 0) * 1.5));
            Assert.That(high.Per(K.Fouls, 1), Is.EqualTo(low.Per(K.Fouls, 1)).Within(0.3));
            Assert.That(hard.Per(K.Shots, 1), Is.LessThan(soft.Per(K.Shots, 1) - 0.3));
        }

        // Eine Formation mit mehr Verteidigern verteidigt stärker und greift schwächer an.
        [Test]
        public void TheFormationShiftsTheWeightBetweenAttackAndDefence()
        {
            var foe = MatchKit.Reference(2);
            var line = new StringBuilder("Schüsse für und gegen die Formation, Siege/Niederlagen in % gegen ein ausgewogenes 4-4-2:");
            var shots = new Dictionary<string, (double Own, double Against)>();
            foreach (var shape in Rules.Tactics.Formations)
            {
                var tally = Duel(MatchKit.Reference(1, shape.Name), foe, 4000, 33_000);
                shots[shape.Name] = (tally.Per(K.Shots, 0), tally.Per(K.Shots, 1));
                line.Append($" {shape.Name} {tally.Per(K.Shots, 0):F2}:{tally.Per(K.Shots, 1):F2} {tally.Wins(0):F1}/{tally.Wins(1):F1};");
            }
            TestContext.Out.WriteLine(line.ToString());
            Assert.That(shots["4-4-2"].Own, Is.EqualTo(shots["4-4-2"].Against).Within(0.25));
            Assert.That(shots["5-4-1"].Against, Is.LessThan(shots["4-4-2"].Against - 0.5), "Fünf Verteidiger lassen weniger zu.");
            Assert.That(shots["5-4-1"].Own, Is.LessThan(shots["4-4-2"].Own - 0.5), "Ein einzelner Stürmer schiesst seltener.");
            Assert.That(shots["3-5-2"].Against, Is.LessThan(shots["4-4-2"].Against - 0.5), "Drei Innenverteidiger und ein Sechser lassen weniger zu.");
            Assert.That(shots["3-5-2"].Own, Is.LessThan(shots["4-4-2"].Own - 0.5));
            Assert.That(shots["4-2-3-1"].Own, Is.GreaterThan(shots["5-4-1"].Own + 0.5), "Vier Offensive schiessen öfter als ein einzelner Stürmer.");
        }

        // Form von V22 am Rechenkern: Keine Formation und keine einzelne Anweisung schlägt denselben Kader in mehr als 60 % der Partien.
        [Test]
        public void NoFormationAndNoSingleInstructionDominates()
        {
            const int Games = 3000;
            var foe = MatchKit.Reference(2);
            (string Name, double Wins) best = ("", 0), worst = ("", 100);
            var all = new StringBuilder("Siege/Niederlagen in % gegen das ausgewogene 4-4-2:");
            void Note(string name, Tally tally)
            {
                double wins = tally.Wins(0);
                all.Append($" {name} {wins:F1}/{tally.Wins(1):F1};");
                if (wins > best.Wins) best = (name, wins);
                if (wins < worst.Wins) worst = (name, wins);
            }
            foreach (var shape in Rules.Tactics.Formations)
                Note(shape.Name, Duel(MatchKit.Reference(1, shape.Name), foe, Games, 35_000));
            for (var instruction = Instruction.Mentality; (int)instruction < TeamInstructions.Count; instruction++)
                for (int level = 0; level < TeamInstructions.Levels(instruction); level++)
                {
                    if (level == TeamInstructions.Balanced[instruction]) continue;
                    Note($"{instruction}={level}", Duel(With(instruction, level), foe, Games, 35_000));
                }
            TestContext.Out.WriteLine(all.ToString());
            TestContext.Out.WriteLine($"Beste Abweichung vom ausgewogenen 4-4-2: {best.Name} mit {best.Wins:F1} % Siegen, schwächste: {worst.Name} mit {worst.Wins:F1} %");
            Assert.That(best.Wins, Is.LessThanOrEqualTo(60.0));
            Assert.That(worst.Wins, Is.GreaterThanOrEqualTo(15.0), "Keine einzelne Einstellung macht eine Mannschaft chancenlos.");
        }

        // Heimvorteil nach ME-63: Zuschauer, Anreise und der fremde Platz. Einen festen Bonus gibt es nicht.
        [Test]
        public void CrowdAndTheAwayPitchMakeTheHomeAdvantage()
        {
            const int Games = 20_000;
            MatchSide home = MatchKit.Reference(1), away = MatchKit.Reference(2);
            Tally empty = Duel(home, away, Games, 70_000, swap: false), full = Duel(home, away, Games, 70_000, swap: false, crowd: 1000);
            TestContext.Out.WriteLine($"Heimsieg/Remis/Auswärtssieg ohne Zuschauer {empty.Wins(0):F1}/{100.0 * empty.Draws / Games:F1}/{empty.Wins(1):F1} %, " +
                $"volles Stadion {full.Wins(0):F1}/{100.0 * full.Draws / Games:F1}/{full.Wins(1):F1} %; Tore {empty.Per(K.Goals, 0):F2}:{empty.Per(K.Goals, 1):F2} und " +
                $"{full.Per(K.Goals, 0):F2}:{full.Per(K.Goals, 1):F2}");
            Assert.That(empty.Wins(0), Is.GreaterThan(empty.Wins(1) + 1.5), "Der fremde Platz bleibt auch ohne Zuschauer.");
            Assert.That(full.Wins(0), Is.GreaterThan(empty.Wins(0) + 2.0));
            Assert.That(full.Wins(1), Is.LessThan(empty.Wins(1) - 2.0));

            // Der Schiedsrichter pfeift vor vollem Haus strenger gegen die Gäste.
            double Cards(Tally tally, int who) => (double)tally.Sum(K.Yellows, who) / tally.Sum(K.Fouls, who);
            TestContext.Out.WriteLine($"Verwarnungen je Foul Heim/Gäste ohne Zuschauer {Cards(empty, 0):P1}/{Cards(empty, 1):P1}, volles Stadion {Cards(full, 0):P1}/{Cards(full, 1):P1}");
            Assert.That(Cards(empty, 1), Is.EqualTo(Cards(empty, 0)).Within(0.006));
            Assert.That(Cards(full, 1), Is.GreaterThan(Cards(full, 0) * 1.12));

            // Getauschtes Heimrecht tauscht den Vorteil.
            var swapped = Duel(away, home, Games, 70_000, swap: false, crowd: 1000);
            Assert.That(swapped.Wins(0), Is.EqualTo(full.Wins(0)).Within(1.5));
            Assert.That(swapped.Wins(1), Is.EqualTo(full.Wins(1)).Within(1.5));
        }

        [Test]
        public void TheJourneyCostsTheGuestsStamina()
        {
            MatchSide home = MatchKit.Reference(1), away = MatchKit.Reference(2);
            Tally near = Duel(home, away, 2000, 72_000, swap: false), far = Duel(home, away, 2000, 72_000, swap: false, travel: V(P.TravelCap)),
                beyond = Duel(home, away, 2000, 72_000, swap: false, travel: 5000);
            TestContext.Out.WriteLine($"Mittlere Minute der Wechsel der Gäste ohne Anreise {near.SubMinute(1):F1}, mit {V(P.TravelCap)} km {far.SubMinute(1):F1}; " +
                $"Heimelf {near.SubMinute(0):F1} und {far.SubMinute(0):F1}");
            Assert.That(far.SubMinute(1), Is.LessThan(near.SubMinute(1) - 2), "Die Gäste beginnen müder und werden früher ersetzt.");
            Assert.That(far.SubMinute(0), Is.EqualTo(near.SubMinute(0)).Within(0.5));
            for (ulong seed = 1; seed <= 20; seed++)
                Assert.That(Signature(Play(seed, home, away, travel: 5000)), Is.EqualTo(Signature(Play(seed, home, away, travel: V(P.TravelCap)))),
                    "Über der Obergrenze kostet die Anreise nicht mehr.");
            Assert.That(beyond.SubMinute(1), Is.EqualTo(far.SubMinute(1)));
        }

        [Test]
        public void AWetOrPoorPitchCostsChances()
        {
            MatchSide home = MatchKit.Reference(1), away = MatchKit.Reference(2);
            double Shots(PitchState pitch)
            {
                var tally = Duel(home, away, 6000, 74_000, pitch: pitch);
                return tally.Per(K.Shots, 0) + tally.Per(K.Shots, 1);
            }
            double dry = Shots(PitchState.Dry), wet = Shots(PitchState.Wet), poor = Shots(PitchState.Poor);
            TestContext.Out.WriteLine($"Schüsse je Partie auf trockenem Platz {dry:F2}, nassem {wet:F2}, schlechtem {poor:F2}");
            Assert.That(wet, Is.LessThan(dry - 0.2));
            Assert.That(poor, Is.LessThan(wet - 0.2));
        }

        // Ausdauer entscheidet, wie lange ein Spieler durchhält. Müde Spieler leisten weniger und werden ersetzt.
        [Test]
        public void StaminaDecidesHowLongAPlayerLasts()
        {
            var foe = MatchKit.Reference(2);
            Tally frail = Duel(MatchKit.Reference(1, change: Set(4, PlayerAttribute.Stamina)), foe, 6000, 76_000),
                tough = Duel(MatchKit.Reference(1, change: Set(20, PlayerAttribute.Stamina)), foe, 6000, 76_000);
            TestContext.Out.WriteLine($"Ausdauer 4/20: Wechsel {frail.Per(K.Subs, 0):F2}/{tough.Per(K.Subs, 0):F2}, mittlere Minute {frail.SubMinute(0):F1}/{tough.SubMinute(0):F1}, " +
                $"Siege {frail.Wins(0):F1}/{tough.Wins(0):F1} %, Schüsse {frail.Per(K.Shots, 0):F2}/{tough.Per(K.Shots, 0):F2}");
            Assert.That(frail.Per(K.Subs, 0), Is.GreaterThan(tough.Per(K.Subs, 0) + 2));
            Assert.That(frail.SubMinute(0), Is.InRange(Rules.Tactics.TiredFromMinute + 1, Rules.Tactics.TiredFromMinute + 3), "Gewechselt wird, sobald es der Trainer erlaubt.");
            Assert.That(tough.Wins(0), Is.GreaterThan(frail.Wins(0) + 3.0));
            Assert.That(tough.Per(K.Shots, 0), Is.GreaterThan(frail.Per(K.Shots, 0) + 0.3));
        }

        // In Unterzahl ist eine Mannschaft schwächer: Der Platz des Spielers bleibt leer.
        [Test]
        public void ASendingOffWeakensTheTeam()
        {
            const int Games = 40_000;
            MatchSide home = MatchKit.Reference(1, instructions: TeamInstructions.Balanced.With(Instruction.TackleHardness, 2)), away = MatchKit.Reference(2);
            long cases = 0, minutes = 0, against = 0, own = 0, fullMinutes = 0, fullAgainst = 0, fullOwn = 0, exact = 0;
            Parallel.For(0, Games, g =>
            {
                var result = Play(80_000 + (ulong)g, home, away);
                var dismissals = result.Cards.Where(card => card.Kind != CardKind.Yellow).ToArray();
                if (dismissals.Length == 0)
                {
                    Interlocked.Add(ref fullMinutes, 90);
                    Interlocked.Add(ref fullAgainst, result.Away.Goals);
                    Interlocked.Add(ref fullOwn, result.Home.Goals);
                    return;
                }
                if (dismissals.Length != 1 || dismissals[0].Side != 0) return;
                var card = dismissals[0];
                var player = result.Home.Players.First(p => p.PersonId == card.PersonId);
                if (player.Keeper) return;
                // Die Einsatzzeit endet mit der Minute der Karte, niemand rückt nach.
                int entered = player.Started ? 0 : result.Substitutions.First(change => change.Side == 0 && change.OnId == player.PersonId).Minute - 1;
                int time = card.Minute - 1 - entered;
                if (player.Minutes == Math.Max(1, time) && result.Home.Players.Count(p => p.Played) == 11 + result.Substitutions.Count(c => c.Side == 0)
                    && result.Home.Players.Sum(p => p.Minutes) == 990 - (90 - (card.Minute - 1)) + (time == 0 ? 1 : 0)) Interlocked.Increment(ref exact);
                Interlocked.Increment(ref cases);
                Interlocked.Add(ref minutes, 90 - card.Minute);
                Interlocked.Add(ref against, result.Goals.Count(goal => goal.Side == 1 && goal.Minute > card.Minute));
                Interlocked.Add(ref own, result.Goals.Count(goal => goal.Side == 0 && goal.Minute > card.Minute));
            });
            double Rate(long goals, long time) => 90.0 * goals / time;
            TestContext.Out.WriteLine($"Tore je 90 Minuten zu elft {Rate(fullOwn, fullMinutes):F2}:{Rate(fullAgainst, fullMinutes):F2}, nach dem Platzverweis eines Feldspielers " +
                $"{Rate(own, minutes):F2}:{Rate(against, minutes):F2} ({cases} Fälle)");
            Assert.That(cases, Is.GreaterThan(1000));
            Assert.That(exact, Is.EqualTo(cases));
            Assert.That(Rate(against, minutes), Is.GreaterThan(Rate(fullAgainst, fullMinutes) * 1.08), "Zehn Spieler lassen mehr zu.");
            Assert.That(Rate(own, minutes), Is.LessThan(Rate(fullOwn, fullMinutes) * 0.96), "Zehn Spieler treffen seltener.");
        }

        // Geht der Torhüter vom Platz, hütet wie in der Vollsimulation der Feldspieler vom letzten besetzten Platz das Tor.
        [Test]
        public void AfterTheKeeperIsSentOffAnOutfieldPlayerKeepsGoal()
        {
            const int Games = 20_000;
            // Regeldaten für diese Messung: Fouls begeht fast nur der Torhüter. So häufen sich seine Platzverweise.
            var rules = RulesWith(("QuickFoulWeight|" + string.Join("|", Rules.QuickFoulWeight), "QuickFoulWeight|100|" + string.Join("|", Rules.QuickFoulWeight.Skip(1))));
            MatchSide home = MatchKit.Reference(1, instructions: TeamInstructions.Balanced.With(Instruction.TackleHardness, 2),
                change: (slot, profile) => profile.With(PlayerAttribute.Aggression, slot == 0 ? 20 : 2)), away = MatchKit.Reference(2);
            long early = 0, earlyShots = 0, earlyGoals = 0, fullShots = 0, fullGoals = 0, standIns = 0, wrong = 0;
            Parallel.For(0, Games, g =>
            {
                var result = Play(85_000 + (ulong)g, home, away, rules: rules);
                var dismissals = result.Cards.Where(card => card.Kind != CardKind.Yellow && card.Side == 0).ToArray();
                if (dismissals.Length == 0)
                {
                    Interlocked.Add(ref fullShots, result.Away.Shots);
                    Interlocked.Add(ref fullGoals, result.Away.Goals);
                    return;
                }
                var keeper = result.Home.Players[0];
                if (dismissals.Length != 1 || !keeper.SentOff) return;
                Interlocked.Increment(ref standIns);
                // Der Torhüter trägt nur die Gegentore seines Einsatzes. Ein Ersatztorhüter kommt nicht: Der Trainer ersetzt nur müde Feldspieler.
                int before = result.Goals.Count(goal => goal.Side == 1 && goal.Minute < dismissals[0].Minute);
                int until = result.Goals.Count(goal => goal.Side == 1 && goal.Minute <= dismissals[0].Minute);
                if (keeper.GoalsConceded < before || keeper.GoalsConceded > until || keeper.CleanSheet && result.Away.Goals > 0
                    || result.Home.Players.Skip(11).Any(p => p.Keeper && p.Played)) Interlocked.Increment(ref wrong);
                if (dismissals[0].Minute > 20) return;
                Interlocked.Increment(ref early);
                Interlocked.Add(ref earlyShots, result.Away.Shots);
                Interlocked.Add(ref earlyGoals, result.Away.Goals);
            });
            double normal = (double)fullGoals / fullShots, standIn = (double)earlyGoals / earlyShots;
            TestContext.Out.WriteLine($"Tore je Schuss des Gegners mit Torhüter {normal:P1}; in {early} Partien mit Platzverweis des Torhüters bis zur 20. Minute {standIn:P1} " +
                $"({standIns} Platzverweise des Torhüters in {Games} Partien)");
            Assert.That(early, Is.GreaterThan(300));
            Assert.That(wrong, Is.EqualTo(0));
            Assert.That(standIn, Is.GreaterThan(normal * 1.12), "Ein Feldspieler im Tor hält weniger.");
        }

        // Strafstösse und direkte Freistösse schiesst der beste Schütze auf dem Feld. Bei gleichen Werten ist es der erste Feldspieler.
        [Test]
        public void TheBestTakerTakesPenaltiesAndFreeKicks()
        {
            // Der rechte Verteidiger: Für ihn sitzt kein Ersatz auf der Bank, er bleibt bis zu einem Platzverweis auf dem Feld.
            const int Games = 20_000, Taker = 4, First = 1;
            var foe = MatchKit.Reference(2);
            MatchSide plain = MatchKit.Reference(1),
                penalties = MatchKit.Reference(1, change: (slot, profile) => slot == Taker ? profile.With(PlayerAttribute.Penalties, 20) : profile),
                freeKicks = MatchKit.Reference(1, change: (slot, profile) => slot == Taker ? profile.With(PlayerAttribute.FreeKicks, 20) : profile);
            (long Goals, long FromSpot, long Others, long Assisted) Count(MatchSide home, int expected)
            {
                long goals = 0, fromSpot = 0, others = 0, assisted = 0;
                int id = home.Squad[expected].PersonId;
                Parallel.For(0, Games, g =>
                {
                    var result = Play(90_000 + (ulong)g, home, foe);
                    Interlocked.Add(ref goals, result.Home.Players[Taker].Goals);
                    foreach (var goal in result.Goals)
                    {
                        if (goal.Side != 0 || (goal.Kind & GoalKind.Penalty) == 0) continue;
                        if (goal.AssistId != 0 || (goal.Kind & GoalKind.Header) != 0) Interlocked.Increment(ref assisted);
                        bool gone = result.Cards.Any(card => card.Side == 0 && card.PersonId == id && card.Kind != CardKind.Yellow && card.Minute <= goal.Minute);
                        if (goal.ScorerId == id) Interlocked.Increment(ref fromSpot);
                        else if (!gone) Interlocked.Increment(ref others);
                    }
                });
                return (goals, fromSpot, others, assisted);
            }
            var even = Count(plain, First);
            var spot = Count(penalties, Taker);
            var kick = Count(freeKicks, First);
            TestContext.Out.WriteLine($"Tore des rechten Verteidigers in {Games} Partien: ohne besondere Stärke {even.Goals}, als bester Strafstossschütze {spot.Goals} " +
                $"(davon {spot.FromSpot} Strafstösse), als bester Freistossschütze {kick.Goals}; Strafstosstore des ersten Feldspielers ohne besondere Stärke {even.FromSpot}");
            Assert.That(even.Others + spot.Others + kick.Others, Is.EqualTo(0), "Solange der beste Schütze auf dem Feld steht, schiesst er die Strafstösse.");
            Assert.That(even.Assisted + spot.Assisted + kick.Assisted, Is.EqualTo(0), "Ein Strafstosstor hat keine Vorlage und ist kein Kopfball.");
            Assert.That(even.FromSpot, Is.GreaterThan(1000));
            Assert.That(spot.FromSpot, Is.GreaterThan(even.FromSpot * 1.04), "Der bessere Schütze verwandelt öfter.");
            Assert.That(spot.Goals, Is.GreaterThan(even.Goals + spot.FromSpot * 9 / 10));
            Assert.That(kick.FromSpot, Is.EqualTo(even.FromSpot).Within(even.FromSpot / 20), "Die Strafstösse bleiben beim ersten Feldspieler.");
            Assert.That(kick.Goals, Is.GreaterThan(even.Goals * 1.6), "Direkte Freistösse schiesst der beste Freistossschütze.");
        }

        // Wer schiesst, vorlegt und foult, folgt der Position.
        [Test]
        public void ShotsAssistsAndFoulsFollowThePosition()
        {
            var goals = new long[3];
            var shots = new long[3];
            var assists = new long[3];
            var cards = new long[3];
            var starts = new long[3];
            long keeperShots = 0;
            foreach (var game in league.Value)
                for (int side = 0; side < 2; side++)
                {
                    var source = SideOf(game, side);
                    var team = game.Result[side];
                    keeperShots += team.Players[0].Shots;
                    for (int slot = 1; slot < FormationShape.Slots; slot++)
                    {
                        var position = source.Formation.Positions[slot];
                        int row = position <= Position.RightWingBack ? 0 : position <= Position.RightMidfield ? 1 : 2;
                        var player = team.Players[slot];
                        starts[row]++;
                        (goals[row], shots[row], assists[row], cards[row]) =
                            (goals[row] + player.Goals, shots[row] + player.Shots, assists[row] + player.Assists, cards[row] + player.YellowCards);
                    }
                }
            double Per(long[] values, int row) => (double)values[row] / starts[row];
            TestContext.Out.WriteLine($"Je Einsatz in der Startelf Abwehr/Mittelfeld/Angriff: Schüsse {Per(shots, 0):F2}/{Per(shots, 1):F2}/{Per(shots, 2):F2}, Tore " +
                $"{Per(goals, 0):F3}/{Per(goals, 1):F3}/{Per(goals, 2):F3}, Vorlagen {Per(assists, 0):F3}/{Per(assists, 1):F3}/{Per(assists, 2):F3}, Verwarnungen " +
                $"{Per(cards, 0):F3}/{Per(cards, 1):F3}/{Per(cards, 2):F3}; Schüsse der Torhüter {keeperShots}");
            Assert.That(Per(shots, 2), Is.GreaterThan(Per(shots, 1) * 1.5));
            Assert.That(Per(shots, 1), Is.GreaterThan(Per(shots, 0) * 1.5));
            Assert.That(Per(goals, 2), Is.GreaterThan(Per(goals, 0) * 3));
            Assert.That(Per(assists, 1), Is.GreaterThan(Per(assists, 0)));
            Assert.That(Per(cards, 0), Is.GreaterThan(Per(cards, 2)), "Verteidiger foulen öfter als Angreifer.");
            Assert.That(keeperShots, Is.EqualTo(0), "Der Torhüter schiesst nicht aufs Tor.");
        }

        // Schusszonen nach V18 und Arten der Tore.
        [Test]
        public void ShotsCarryTheValuesOfTheZoneTable()
        {
            MatchSide home = MatchKit.Reference(1), away = MatchKit.Reference(2);
            var normal = Duel(home, away, 4000, 95_000);
            double perShot = (double)(normal.Sum(K.Xg, 0) + normal.Sum(K.Xg, 1)) / (normal.Sum(K.Shots, 0) + normal.Sum(K.Shots, 1)) / 1000;
            // Nur Schüsse aus dem Spiel, alle aus der besten Zone und ohne Kopfball: Jeder Schuss trägt den höchsten Tabellenwert.
            var close = RulesWith(("QuickZoneOpen|" + string.Join("|", Rules.QuickZoneOpen), "QuickZoneOpen|1000|0|0|0|0|0"), ($"QuickHeader|{V(P.QuickHeader)}", "QuickHeader|0"),
                ($"QuickCorner|{V(P.QuickCorner)}", "QuickCorner|0"), ($"QuickCornerAfterShot|{V(P.QuickCornerAfterShot)}", "QuickCornerAfterShot|0"),
                ($"QuickPenalty|{V(P.QuickPenalty)}", "QuickPenalty|0"), ($"QuickFreeKickShot|{V(P.QuickFreeKickShot)}", "QuickFreeKickShot|0"),
                ($"QuickFreeKickCross|{V(P.QuickFreeKickCross)}", "QuickFreeKickCross|0"));
            var near = Duel(home, away, 500, 95_000, rules: close);
            // Nur Schüsse aus der Distanz.
            var far = Duel(home, away, 500, 95_000, rules: RulesWith(("QuickZoneOpen|" + string.Join("|", Rules.QuickZoneOpen), "QuickZoneOpen|0|0|0|0|0|1000"),
                ($"QuickHeader|{V(P.QuickHeader)}", "QuickHeader|0"), ($"QuickCorner|{V(P.QuickCorner)}", "QuickCorner|0"),
                ($"QuickCornerAfterShot|{V(P.QuickCornerAfterShot)}", "QuickCornerAfterShot|0"), ($"QuickPenalty|{V(P.QuickPenalty)}", "QuickPenalty|0"),
                ($"QuickFreeKickShot|{V(P.QuickFreeKickShot)}", "QuickFreeKickShot|0"), ($"QuickFreeKickCross|{V(P.QuickFreeKickCross)}", "QuickFreeKickCross|0")));
            double Rate(Tally tally) => (double)(tally.Sum(K.Goals, 0) + tally.Sum(K.Goals, 1)) / (tally.Sum(K.Shots, 0) + tally.Sum(K.Shots, 1));
            TestContext.Out.WriteLine($"Erwartete Tore je Schuss {perShot:F3}, Tore je Schuss {Rate(normal):F3}; nur beste Zone {Rate(near):F3}, nur Distanz {Rate(far):F3}");
            Assert.That(perShot, Is.InRange(0.09, 0.14), "Im Bereich der Rechenprobe nach V18.");
            Assert.That(near.Sum(K.Xg, 0), Is.EqualTo(near.Sum(K.Shots, 0) * Rules.Xg[0]));
            Assert.That(far.Sum(K.Xg, 0), Is.EqualTo(far.Sum(K.Shots, 0) * Rules.Xg[5]));
            Assert.That(Rate(near), Is.GreaterThan(Rate(far) * 10));

            int headers = 0, setPieces = 0, penalties = 0, open = 0;
            foreach (var game in league.Value)
                foreach (var goal in game.Result.Goals)
                {
                    if ((goal.Kind & GoalKind.Penalty) != 0)
                    {
                        penalties++;
                        Assert.That(goal.Kind, Is.EqualTo(GoalKind.Penalty | GoalKind.SetPiece));
                    }
                    else if ((goal.Kind & GoalKind.SetPiece) != 0) setPieces++;
                    else open++;
                    if ((goal.Kind & GoalKind.Header) != 0) headers++;
                }
            TestContext.Out.WriteLine($"Tore der 380 Ligapartien: {open} aus dem Spiel, {setPieces} nach Standards, {penalties} Strafstösse, {headers} Kopfballtore");
            Assert.That(open, Is.GreaterThan(setPieces * 2));
            Assert.That(setPieces, Is.GreaterThan(penalties));
            Assert.That(penalties, Is.GreaterThan(20));
            Assert.That(headers, Is.GreaterThan(100));
        }

        [TestCase("QuickZoneOpen|60|", "QuickZoneOpen|61|", "«QuickZoneOpen» muss zusammen 1000 Promille ergeben")]
        [TestCase("QuickZoneSet|180|", "QuickZoneSet|179|", "«QuickZoneSet» muss zusammen 1000 Promille ergeben")]
        [TestCase("QuickTempoChance|-80|0|80", "QuickTempoChance|-80|0", "«QuickTempoChance» benötigt 3 Werte")]
        [TestCase("QuickMentalityThreat|-240|", "QuickMentalityThreat|-501|", "«QuickMentalityThreat» liegt ausserhalb")]
        [TestCase("QuickStopWeight|14|54|70|54|46|46|49|43|31|31|22|15|15|15|14", "QuickStopWeight|14|54|70|54|46|46|49|43|31|31|22|15|15|15", "«QuickStopWeight» benötigt 15 Werte")]
        [TestCase("QuickStopWeight|14|54|70|54|46|46|49|43|31|31|22|15|15|15|14", "QuickStopWeight|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0", "ergeben für die erste Formation null")]
        [TestCase("QuickPitchBuild|0|", "QuickPitchBuild|10|", "«QuickPitchBuild» liegt ausserhalb")]
        [TestCase("QuickPhases|4", "QuickPhases|0", "«QuickPhases» liegt ausserhalb von 1 bis 60")]
        [TestCase("QuickChance|", "QuickChance|-", "«QuickChance» darf nicht negativ sein")]
        [TestCase("QuickBlocked|240", "QuickBlocked|800", "höchstens 1000 Promille")]
        [TestCase("QuickFreeKickCross|110", "QuickFreeKickCross|950", "höchstens 1000 Promille")]
        [TestCase("QuickTimeWasting|80", "QuickTimeWasting|501", "«QuickTimeWasting» liegt ausserhalb von 0 bis 500")]
        [TestCase("QuickPassLengthThreat|-70|0|90\n", "", "Es fehlt der Wert «QuickPassLengthThreat»")]
        [TestCase("QuickAssist|550\n", "", "Es fehlt der Wert «QuickAssist»")]
        public void InvalidQuickDataIsRejected(string from, string to, string message)
        {
            string text = Read("Match.txt");
            Assert.That(text, Does.Contain(from));
            var error = Assert.Throws<FormatException>(() => new MatchRules(text.Replace(from, to),
                new TacticRules(Read("Tactics.txt")), new PlayerRules(Read("Positions.txt"))));
            Assert.That(error!.Message, Does.Contain(message));
        }

        // ME-02: Die Schnellsimulation folgt den Ligawerten der Vollsimulation. Bezug sind dieselben 380 Paarungen der obersten
        // Liga, voll simuliert mit den Regeldaten von Schritt 3.8 (Startwerte 2000 bis 2379, Zuschauer 700 Promille, 150 km).
        // Das Labor misst den Bezug neu, sobald sich die Vollsimulation ändert. Der Nachweis nach V23 gehört zur Abnahme.
        [Test]
        public void TheLeagueFollowsTheFullSimulation()
        {
            const int Repeats = 100;
            const double FullGoals = 3.23, FullHome = 44.7, FullAway = 35.3, FullShots = 26.05, FullOnTarget = 9.97, FullFouls = 20.80, FullYellows = 3.23,
                FullReds = 0.14, FullCorners = 4.94, FullOffsides = 4.21;
            var sides = MatchKit.TopLeagueTeams().Select(MatchKit.Side).ToArray();
            var pairs = new List<(int Home, int Away)>();
            for (int home = 0; home < sides.Length; home++)
                for (int away = 0; away < sides.Length; away++)
                    if (home != away) pairs.Add((home, away));
            var total = new Tally();
            Parallel.For(0, pairs.Count * Repeats, () => new Tally(), (n, _, local) =>
            {
                int g = n / Repeats, r = n % Repeats;
                local.Add(Play(900_000 + (ulong)g * 1000 + (ulong)r, sides[pairs[g].Home], sides[pairs[g].Away], crowd: 700, travel: 150), false);
                return local;
            }, local => { lock (total) total.Merge(local); });
            double Both(K what) => total.Per(what, 0) + total.Per(what, 1);
            TestContext.Out.WriteLine($"{total.Games} Partien der Schnellsimulation gegen 380 der Vollsimulation: Tore {Both(K.Goals):F2} ({FullGoals:F2}), Heimsiege " +
                $"{total.Wins(0):F1} % ({FullHome:F1}), Auswärtssiege {total.Wins(1):F1} % ({FullAway:F1}), Schüsse {Both(K.Shots):F2} ({FullShots:F2}), aufs Tor " +
                $"{Both(K.OnTarget):F2} ({FullOnTarget:F2}), Fouls {Both(K.Fouls):F2} ({FullFouls:F2}), Gelb {Both(K.Yellows):F2} ({FullYellows:F2}), Rot " +
                $"{Both(K.Reds):F2} ({FullReds:F2}), Ecken {Both(K.Corners):F2} ({FullCorners:F2}), Abseits {Both(K.Offsides):F2} ({FullOffsides:F2})");
            Assert.That(Both(K.Goals), Is.EqualTo(FullGoals).Within(0.05), "Tore je Partie nach V23.");
            Assert.That(total.Wins(0), Is.EqualTo(FullHome).Within(1.0), "Heimsiege nach V23.");
            // Offen: Die Vollsimulation trennt starke und schwache Mannschaften schärfer und kennt darum weniger Unentschieden.
            Assert.That(total.Wins(1), Is.EqualTo(FullAway).Within(2.5));
            Assert.That(Both(K.Shots), Is.EqualTo(FullShots).Within(0.8));
            Assert.That(Both(K.OnTarget), Is.EqualTo(FullOnTarget).Within(0.4));
            Assert.That(Both(K.Fouls), Is.EqualTo(FullFouls).Within(0.8));
            Assert.That(Both(K.Yellows), Is.EqualTo(FullYellows).Within(0.2));
            Assert.That(Both(K.Reds), Is.EqualTo(FullReds).Within(0.03));
            Assert.That(Both(K.Corners), Is.EqualTo(FullCorners).Within(0.3));
            Assert.That(Both(K.Offsides), Is.EqualTo(FullOffsides).Within(0.3));
        }

        // Leistungsbudget: Ein Spieltag aller Ligen in Schnellsimulation höchstens 1,5 Sekunden. Der Rechenkern braucht davon einen Bruchteil.
        [Test]
        public void AMatchDayFitsTheBudget()
        {
            var sides = MatchKit.TopLeagueTeams().Select(MatchKit.Side).ToArray();
            for (int g = 0; g < 200; g++) Play(1 + (ulong)g, sides[g % 20], sides[(g + 7) % 20], crowd: 700, travel: 150);
            const int Games = 4000;
            var watch = Stopwatch.StartNew();
            long goals = 0;
            for (int g = 0; g < Games; g++)
            {
                var result = Play(1000 + (ulong)g, sides[g % 20], sides[(g + 1 + g / 20 % 19) % 20], crowd: 700, travel: 150);
                goals += result.Home.Goals + result.Away.Goals;
            }
            watch.Stop();
            double micros = watch.Elapsed.TotalMilliseconds * 1000 / Games;
            // 288 Vereine der Standardwelt ergeben höchstens 144 Partien an einem Spieltag.
            TestContext.Out.WriteLine($"Rechenzeit {micros:F0} µs je Partie auf einem Kern ({Games} Partien, {(double)goals / Games:F2} Tore je Partie); " +
                $"144 Partien eines Spieltags aller Ligen: {micros * 144 / 1000:F1} ms");
            Assert.That(micros, Is.LessThan(2000), "Grosszügige Schranke für einen belasteten Rechner: 144 Partien bleiben weit unter 1,5 Sekunden.");
        }
    }
}
