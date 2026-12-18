using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Ergebnis einer Partie mit den Daten nach V14: Tore, Karten, Wechsel, Mannschafts- und Spielerwerte.
    public sealed class MatchResultTests
    {
        private static readonly int Minute = Pitch.TicksOfMinutes(1);

        private static readonly Lazy<MatchResult[]> results =
            new Lazy<MatchResult[]>(() => MatchKit.Sample.Select(engine => MatchResult.Of(engine, MatchKit.Rules)).ToArray());

        private static readonly Lazy<(MatchEngine Engine, MatchResult Result)[]> cup = new Lazy<(MatchEngine, MatchResult)[]>(() =>
            MatchKit.Cup.Select(engine => (engine, MatchResult.Of(engine, MatchKit.Rules))).ToArray());

        private static int V(P parameter) => MatchKit.Rules.V[(int)parameter];
        private static MatchSide SideOf(MatchEngine engine, int side) => side == 0 ? engine.Input.Home : engine.Input.Away;

        [Test]
        public void TheTeamValuesEqualTheStatisticsOfTheMatch()
        {
            for (int g = 0; g < results.Value.Length; g++)
            {
                var engine = MatchKit.Sample[g];
                var result = results.Value[g];
                var statistics = MatchStatistics.Of(engine);
                Assert.That(result.FullSimulation, Is.True);
                Assert.That((result.Home.TeamId, result.Away.TeamId), Is.EqualTo((engine.Input.Home.TeamId, engine.Input.Away.TeamId)));
                Assert.That((result.Home.Goals, result.Away.Goals), Is.EqualTo((engine.HomeGoals, engine.AwayGoals)));
                Assert.That((result.RegularHomeGoals, result.RegularAwayGoals), Is.EqualTo((engine.HomeGoals, engine.AwayGoals)));
                Assert.That((result.ExtraTime, result.Shootout, result.ShootoutHome, result.ShootoutAway), Is.EqualTo((false, false, 0, 0)));
                Assert.That(result.Winner, Is.EqualTo(engine.HomeGoals > engine.AwayGoals ? 0 : engine.HomeGoals < engine.AwayGoals ? 1 : -1));
                for (int side = 0; side < 2; side++)
                {
                    var team = result[side];
                    var figures = statistics[side];
                    Assert.That((team.Shots, team.ShotsOnTarget, team.ExpectedGoalsMillis, team.Fouls, team.Corners, team.Offsides), Is.EqualTo(
                        (figures[TeamStat.Shots], figures[TeamStat.ShotsOnTarget], figures[TeamStat.ExpectedGoalsMillis], figures[TeamStat.Fouls],
                            figures[TeamStat.Corners], figures[TeamStat.Offsides])));
                    Assert.That(team.PossessionPermille, Is.EqualTo(statistics.PossessionPermille(side)));
                    Assert.That(team.Players.Count, Is.EqualTo(SideOf(engine, side).Squad.Count));
                    Assert.That(team.Players.Select(p => p.PersonId), Is.EqualTo(SideOf(engine, side).Squad.Select(p => p.PersonId)));
                }
                Assert.That(result.Home.PossessionPermille + result.Away.PossessionPermille, Is.InRange(999, 1000));
                Assert.Throws<ArgumentOutOfRangeException>(() => _ = result[2]);
            }
        }

        [Test]
        public void GoalsCardsAndSubstitutionsCarryTheMinuteAndThePersons()
        {
            int goals = 0, assisted = 0, cards = 0, changes = 0;
            for (int g = 0; g < results.Value.Length; g++)
            {
                var engine = MatchKit.Sample[g];
                var result = results.Value[g];
                var squads = new[] { engine.Input.Home.Squad.Select(p => p.PersonId).ToHashSet(), engine.Input.Away.Squad.Select(p => p.PersonId).ToHashSet() };
                var events = engine.Events.Where(e => e.Type == MatchEventType.Goal).ToArray();
                Assert.That(result.Goals.Count, Is.EqualTo(engine.HomeGoals + engine.AwayGoals));
                Assert.That(result.Goals.Count(goal => goal.Side == 0), Is.EqualTo(engine.HomeGoals));
                for (int n = 0; n < result.Goals.Count; n++)
                {
                    var goal = result.Goals[n];
                    var e = events[n];
                    Assert.That(goal.Minute, Is.InRange(1, 90));
                    Assert.That(goal.Added, Is.GreaterThanOrEqualTo(0));
                    if (goal.Added > 0) Assert.That(goal.Minute, Is.EqualTo(45).Or.EqualTo(90), "Ein Tor der Nachspielzeit steht in der letzten Minute des Abschnitts.");
                    Assert.That((int)goal.Kind, Is.EqualTo(e.Detail & 15));
                    if ((goal.Kind & GoalKind.OwnGoal) != 0) Assert.That((goal.ScorerId, goal.AssistId), Is.EqualTo((0, 0)), "Ein Eigentor hat weder Schützen noch Vorlage.");
                    else
                    {
                        Assert.That(squads[goal.Side], Does.Contain(goal.ScorerId));
                        Assert.That(goal.ScorerId, Is.EqualTo(SideOf(engine, goal.Side).Squad[e.Player].PersonId));
                    }
                    if (goal.AssistId != 0)
                    {
                        Assert.That(squads[goal.Side], Does.Contain(goal.AssistId));
                        Assert.That(goal.AssistId, Is.Not.EqualTo(goal.ScorerId));
                        assisted++;
                    }
                    if (n > 0) Assert.That((goal.Minute, goal.Added), Is.GreaterThanOrEqualTo((result.Goals[n - 1].Minute, result.Goals[n - 1].Added)));
                }
                for (int side = 0; side < 2; side++)
                {
                    Assert.That(result.Cards.Count(card => card.Side == side && card.Kind != CardKind.Red), Is.EqualTo(engine.Teams[side].Yellows));
                    Assert.That(result.Cards.Count(card => card.Side == side && card.Kind != CardKind.Yellow), Is.EqualTo(engine.Teams[side].Reds));
                    Assert.That(result.Substitutions.Count(change => change.Side == side), Is.EqualTo(engine.Teams[side].Subs));
                }
                foreach (var card in result.Cards)
                {
                    Assert.That(squads[card.Side], Does.Contain(card.PersonId));
                    Assert.That(card.Minute, Is.InRange(1, 90));
                }
                foreach (var change in result.Substitutions)
                {
                    var squad = SideOf(engine, change.Side).Squad;
                    int off = Enumerable.Range(0, squad.Count).First(i => squad[i].PersonId == change.OffId);
                    int on = Enumerable.Range(0, squad.Count).First(i => squad[i].PersonId == change.OnId);
                    Assert.That(on, Is.GreaterThanOrEqualTo(FormationShape.Slots), "Eingewechselt wird von der Bank.");
                    Assert.That(result[change.Side].Players[off].Played, Is.True);
                    Assert.That(result[change.Side].Players[on].Started, Is.False);
                    Assert.That(change.Minute, Is.InRange(1, 90));
                }
                (goals, cards, changes) = (goals + result.Goals.Count, cards + result.Cards.Count, changes + result.Substitutions.Count);
            }
            TestContext.Progress.WriteLine($"Acht Partien: {goals} Tore, davon {assisted} mit Vorlage, {cards} Karten, {changes} Wechsel");
            Assert.That(goals, Is.GreaterThan(8));
            Assert.That(changes, Is.GreaterThan(16));
        }

        [Test]
        public void TheMinuteCountsFromOneAndNamesStoppageTimeSeparately()
        {
            // Ein Wechsel genau zum Ende der 30. Minute fällt in die 31., ein Pausenwechsel in die 46.
            var engine = MatchKit.Engine(51);
            do
            {
                if (engine.Period == 1 && engine.Tick == 30 * Minute) engine.Issue(MatchCommandType.Substitute, 0, 9, 17);
                if (engine.Period == 2 && engine.Tick == engine.PeriodStart + 1) engine.Issue(MatchCommandType.Substitute, 1, 9, 17);
            }
            while (engine.Step());
            var result = MatchResult.Of(engine, MatchKit.Rules);
            var first = result.Substitutions.Single(change => change.Side == 0);
            var atBreak = result.Substitutions.Single(change => change.Side == 1);
            int tick = engine.Events.First(e => e.Type == MatchEventType.Substitution && e.Side == 0).Tick;
            Assert.That((first.Minute, first.Added), Is.EqualTo((tick / Minute + 1, 0)));
            Assert.That(first.Minute, Is.InRange(31, 36), "Der Wechsel wartet auf die nächste Unterbrechung.");
            Assert.That((atBreak.Minute, atBreak.Added), Is.EqualTo((46, 0)));
            Assert.That((first.OffId, first.OnId), Is.EqualTo((109, 126)));
            Assert.That((atBreak.OffId, atBreak.OnId), Is.EqualTo((209, 226)));
            var home = result.Home.Players;
            Assert.That(home[9].Minutes + home[17].Minutes, Is.EqualTo(90));
            Assert.That(home[9].Minutes, Is.EqualTo(tick / Minute));
            Assert.That((result.Away.Players[9].Minutes, result.Away.Players[17].Minutes), Is.EqualTo((45, 45)));

            // Ereignisse der Nachspielzeit: Minute 45 oder 90 mit den Minuten der Nachspielzeit daneben.
            int stoppage = 0;
            foreach (var game in MatchKit.Sample.Zip(results.Value, (e, r) => (Engine: e, Result: r)))
            {
                var cards = game.Engine.Events.Where(e => e.Type == MatchEventType.Card).ToArray();
                int period = 1, start = 0, n = 0;
                foreach (var e in game.Engine.Events)
                {
                    if (e.Type == MatchEventType.PeriodStart) (period, start) = (e.Detail, e.Tick);
                    if (e.Type != MatchEventType.Card) continue;
                    var card = game.Result.Cards[n++];
                    int elapsed = (e.Tick - start) / Minute;
                    if (elapsed < 45) Assert.That((card.Minute, card.Added), Is.EqualTo(((period - 1) * 45 + elapsed + 1, 0)));
                    else
                    {
                        Assert.That((card.Minute, card.Added), Is.EqualTo((period * 45, elapsed - 44)));
                        stoppage++;
                    }
                }
                Assert.That(n, Is.EqualTo(cards.Length));
            }
            TestContext.Progress.WriteLine($"Karten in der Nachspielzeit in acht Partien: {stoppage}");
        }

        [Test]
        public void ThePlayerLinesAddUpToTheTeam()
        {
            for (int g = 0; g < results.Value.Length; g++)
            {
                var engine = MatchKit.Sample[g];
                var result = results.Value[g];
                for (int side = 0; side < 2; side++)
                {
                    var players = result[side].Players;
                    int ownGoals = result.Goals.Count(goal => goal.Side == side && (goal.Kind & GoalKind.OwnGoal) != 0);
                    Assert.That(players.Sum(p => p.Goals) + ownGoals, Is.EqualTo(result[side].Goals));
                    Assert.That(players.Sum(p => p.Assists), Is.EqualTo(result.Goals.Count(goal => goal.Side == side && goal.AssistId != 0)));
                    Assert.That(players.Sum(p => p.Shots), Is.EqualTo(result[side].Shots));
                    Assert.That(players.Sum(p => p.ShotsOnTarget), Is.EqualTo(result[side].ShotsOnTarget));
                    Assert.That(players.Sum(p => p.YellowCards), Is.EqualTo(engine.Teams[side].Yellows));
                    Assert.That(players.Count(p => p.SentOff), Is.EqualTo(engine.Teams[side].Reds));
                    Assert.That(players.Count(p => p.Started), Is.EqualTo(FormationShape.Slots));
                    Assert.That(players.Take(FormationShape.Slots).All(p => p.Started && p.Played), Is.True);
                    Assert.That(players.Count(p => p.Played), Is.EqualTo(FormationShape.Slots + engine.Teams[side].Subs));
                    foreach (var player in players)
                    {
                        if (!player.Played) Assert.That((player.Minutes, player.RatingTenths, player.Goals, player.Shots), Is.EqualTo((0, 0, 0, 0)));
                        else Assert.That(player.Minutes, Is.InRange(1, 90));
                        var line = engine.Teams[side].Lines[players.ToList().IndexOf(player)];
                        Assert.That((player.Played, player.Goals, player.Assists, player.Shots, player.ShotsOnTarget),
                            Is.EqualTo((line.Played, line.Goals, line.Assists, line.Shots, line.ShotsOnTarget)), "Zählwerte des Spielkerns");
                    }
                    // Elf Spieler über 90 Minuten. Ein Wechsel in der Nachspielzeit zählt für den neuen Spieler eine Minute.
                    int minutes = players.Sum(p => p.Minutes), late = result.Substitutions.Count(change => change.Side == side && change.Added > 0);
                    if (engine.Teams[side].Reds == 0) Assert.That(minutes, Is.EqualTo(990 + late));
                    else Assert.That(minutes, Is.InRange(990 - 90 * engine.Teams[side].Reds, 989 + late));
                }
            }
        }

        [Test]
        public void TheRatingAddsTheWeightsFromTheRuleData()
        {
            int Rate(RatingInput input) => MatchRating.Tenths(MatchKit.Rules, input);
            int Expect(int thousandths) => Math.Clamp((V(P.RateBase) + thousandths + 50) / 100, 10, 100);
            var striker = new RatingInput { Position = Position.Striker, Minutes = 90 };
            Assert.That(Rate(striker), Is.EqualTo(V(P.RateBase) / 100), "Ohne Aktionen bleibt der Ausgangswert.");
            Assert.That(V(P.RateBase), Is.InRange(5500, 7000));

            var cases = new (string Name, Func<RatingInput, RatingInput> Change, int Thousandths)[]
            {
                ("Tor", i => { i.Goals = 1; i.ShotsOnTarget = 1; return i; }, V(P.RateGoal)),
                ("Vorlage", i => { i.Assists = 2; return i; }, 2 * V(P.RateAssist)),
                ("Schuss aufs Tor", i => { i.ShotsOnTarget = 3; return i; }, 3 * V(P.RateOnTarget)),
                ("Schuss daneben", i => { i.ShotsOff = 5; return i; }, 5 * V(P.RateOffTarget)),
                ("Pass", i => { i.PassesMade = 40; return i; }, 40 * V(P.RatePass)),
                ("Fehlpass", i => { i.PassesLost = 10; return i; }, 10 * V(P.RatePassLost)),
                ("Ballgewinn", i => { i.BallWins = 6; return i; }, 6 * V(P.RateBallWin)),
                ("Tackling", i => { i.Tackles = 4; return i; }, 4 * V(P.RateTackle)),
                ("Abfangen", i => { i.Interceptions = 4; return i; }, 4 * V(P.RateInterception)),
                ("Klärung", i => { i.Clearances = 5; return i; }, 5 * V(P.RateClearance)),
                ("Block", i => { i.Blocks = 2; return i; }, 2 * V(P.RateBlock)),
                ("Luftduell", i => { i.Aerials = 5; return i; }, 5 * V(P.RateAerial)),
                ("Parade", i => { i.Saves = 5; return i; }, 5 * V(P.RateSave)),
                ("Ballverlust im Lauf", i => { i.CarriesLost = 5; return i; }, 5 * V(P.RateCarryLost)),
                ("Foul", i => { i.Fouls = 4; return i; }, 4 * V(P.RateFoul)),
                ("Gelbe Karte", i => { i.Yellows = 1; return i; }, V(P.RateYellow)),
                ("Platzverweis", i => { i.SentOff = true; return i; }, V(P.RateRed)),
                ("Sieg", i => { i.Result = 1; return i; }, V(P.RateWin)),
                ("Niederlage", i => { i.Result = -1; return i; }, V(P.RateLoss)),
                ("Gegentore zählen für Stürmer nicht", i => { i.Conceded = 4; return i; }, 0)
            };
            foreach (var (name, change, thousandths) in cases)
                Assert.That(Rate(change(striker)), Is.EqualTo(Expect(thousandths)), name);
            foreach (var parameter in new[] { P.RateGoal, P.RateAssist, P.RateOnTarget, P.RatePass, P.RateBallWin, P.RateTackle, P.RateInterception, P.RateClearance,
                         P.RateBlock, P.RateAerial, P.RateSave, P.RateCleanSheet, P.RateWin })
                Assert.That(V(parameter), Is.GreaterThan(0), parameter.ToString());
            foreach (var parameter in new[] { P.RateOffTarget, P.RatePassLost, P.RateCarryLost, P.RateFoul, P.RateYellow, P.RateRed, P.RateConceded, P.RateLoss })
                Assert.That(V(parameter), Is.LessThan(0), parameter.ToString());

            // Torhüter und Verteidiger tragen die Gegentore und erhalten den Zuschlag für das Spiel ohne Gegentor.
            foreach (var position in new[] { Position.Goalkeeper, Position.CentreBack, Position.RightWingBack })
            {
                var back = new RatingInput { Position = position, Minutes = 90 };
                Assert.That(Rate(back), Is.EqualTo(Expect(V(P.RateCleanSheet))), position.ToString());
                back.Conceded = 2;
                Assert.That(Rate(back), Is.EqualTo(Expect(2 * V(P.RateConceded))), position.ToString());
                back = new RatingInput { Position = position, Minutes = V(P.CleanSheetMinutes) - 1 };
                Assert.That(Rate(back), Is.EqualTo(Expect(0)), "Zu kurz im Einsatz für den Zuschlag.");
            }
            Assert.That(Rate(new RatingInput { Position = Position.DefensiveMidfield, Minutes = 90 }), Is.EqualTo(Expect(0)));

            // Die Note bleibt zwischen 1,0 und 10,0.
            Assert.That(Rate(new RatingInput { Position = Position.Striker, Goals = 9, ShotsOnTarget = 9, Result = 1 }), Is.EqualTo(100));
            Assert.That(Rate(new RatingInput { Position = Position.CentreBack, SentOff = true, Fouls = 40, Conceded = 9, PassesLost = 90, Result = -1 }), Is.EqualTo(10));
        }

        [Test]
        public void RatingsRewardGoalsAndWinnersAndStayInTheirRange()
        {
            var all = new List<int>();
            var scorers = new List<int>();
            var others = new List<int>();
            var winners = new List<int>();
            var losers = new List<int>();
            var byLine = new List<int>[4] { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
            for (int g = 0; g < results.Value.Length; g++)
            {
                var result = results.Value[g];
                for (int side = 0; side < 2; side++)
                    for (int i = 0; i < result[side].Players.Count; i++)
                    {
                        var player = result[side].Players[i];
                        if (!player.Played) continue;
                        Assert.That(player.RatingTenths, Is.InRange(10, 100));
                        // Kurzeinsätze verzerren den Vergleich nicht.
                        if (player.Minutes < 45) continue;
                        all.Add(player.RatingTenths);
                        (player.Goals > 0 ? scorers : others).Add(player.RatingTenths);
                        if (result.Winner >= 0) (result.Winner == side ? winners : losers).Add(player.RatingTenths);
                        var position = SideOf(MatchKit.Sample[g], side).Squad[i].Profile.PrimaryPosition;
                        byLine[position == Position.Goalkeeper ? 0 : position <= Position.RightWingBack ? 1 : position <= Position.AttackingMidfield ? 2 : 3]
                            .Add(player.RatingTenths);
                    }
            }
            double mean = all.Average() / 10, spread = Math.Sqrt(all.Average(x => (x / 10.0 - mean) * (x / 10.0 - mean)));
            TestContext.Progress.WriteLine($"Noten in acht Partien ab 45 Minuten Einsatz: {all.Count} Spieler, Mittel {mean:0.00}, Streuung {spread:0.00}, "
                + $"tiefste {all.Min() / 10.0:0.0}, höchste {all.Max() / 10.0:0.0}; Torschützen {scorers.Average() / 10:0.00}, übrige {others.Average() / 10:0.00}; "
                + $"Sieger {winners.Average() / 10:0.00}, Verlierer {losers.Average() / 10:0.00}; Tor {byLine[0].Average() / 10:0.00}, "
                + $"Abwehr {byLine[1].Average() / 10:0.00}, Mittelfeld {byLine[2].Average() / 10:0.00}, Angriff {byLine[3].Average() / 10:0.00}");
            Assert.That(mean, Is.InRange(6.3, 7.1), "Mittlere Note");
            Assert.That(spread, Is.InRange(0.4, 1.1), "Streuung der Noten");
            Assert.That(all.Count(x => x == 10 || x == 100), Is.LessThanOrEqualTo(all.Count / 50), "Kaum eine Note am Rand");
            Assert.That(scorers.Average(), Is.GreaterThan(others.Average() + 5));
            Assert.That(winners.Average(), Is.GreaterThan(losers.Average() + 2));
            foreach (var line in byLine) Assert.That(line.Average() / 10, Is.InRange(mean - 0.5, mean + 0.5), "Keine Mannschaftslinie ist im Mittel bevorzugt.");
        }

        [Test]
        public void KeepersCarryGoalsConcededAndCleanSheets()
        {
            int clean = 0;
            foreach (var result in results.Value)
                for (int side = 0; side < 2; side++)
                {
                    var players = result[side].Players;
                    var keeper = players[0];
                    Assert.That((keeper.Keeper, keeper.Started, keeper.Minutes), Is.EqualTo((true, true, 90)));
                    Assert.That(keeper.GoalsConceded, Is.EqualTo(result[1 - side].Goals));
                    Assert.That(keeper.CleanSheet, Is.EqualTo(result[1 - side].Goals == 0));
                    if (keeper.CleanSheet) clean++;
                    foreach (var player in players.Where(p => !p.Keeper || !p.Played))
                        Assert.That((player.GoalsConceded, player.CleanSheet), Is.EqualTo((0, false)));
                }
            TestContext.Progress.WriteLine($"Spiele ohne Gegentor in acht Partien: {clean} von 16 Torhütern");

            // Torhüterwechsel in der Pause: Jeder trägt die Gegentore seines Einsatzes.
            MatchEngine? engine = null;
            MatchResult? changed = null;
            for (ulong seed = 60; seed < 80 && engine == null; seed++)
            {
                var game = MatchKit.Engine(seed);
                do
                {
                    if (game.Period == 2 && game.Tick == game.PeriodStart + 1) game.Issue(MatchCommandType.Substitute, 0, 0, 11);
                }
                while (game.Step());
                int before = game.Events.Count(e => e.Type == MatchEventType.Goal && e.Side == 1 && (e.Detail >> 4) == 1);
                int after = game.Events.Count(e => e.Type == MatchEventType.Goal && e.Side == 1 && (e.Detail >> 4) == 2);
                if (before == 0 || after == 0 || before == after) continue;
                (engine, changed) = (game, MatchResult.Of(game, MatchKit.Rules));
                var home = changed.Home.Players;
                Assert.That((home[0].Keeper, home[11].Keeper, home[0].Minutes, home[11].Minutes), Is.EqualTo((true, true, 45, 45)));
                Assert.That((home[0].GoalsConceded, home[11].GoalsConceded), Is.EqualTo((before, after)));
                Assert.That((home[0].CleanSheet, home[11].CleanSheet), Is.EqualTo((false, false)));
                TestContext.Progress.WriteLine($"Torhüterwechsel zur Pause, Startwert {seed}: Gegentore {before} und {after}");
            }
            Assert.That(engine, Is.Not.Null, "Eine Partie mit Gegentoren in beiden Halbzeiten");

            // Ohne Gegentor der Mannschaft zählt das Spiel nur für den Torhüter mit genügend Einsatzzeit.
            MatchResult? shared = null;
            for (ulong seed = 80; seed < 110 && shared == null; seed++)
            {
                var game = MatchKit.Engine(seed, commands: new[] { new MatchCommand(70 * Minute, 0, MatchCommandType.Substitute, 0, 11) });
                game.Run();
                if (game.AwayGoals != 0 || game.Count(MatchEventType.Substitution, 0) != 1) continue;
                shared = MatchResult.Of(game, MatchKit.Rules);
                var home = shared.Home.Players;
                Assert.That(home[0].Minutes, Is.GreaterThanOrEqualTo(V(P.CleanSheetMinutes)));
                Assert.That((home[0].CleanSheet, home[11].CleanSheet, home[11].Played), Is.EqualTo((true, false, true)));
                Assert.That(home[0].Minutes + home[11].Minutes, Is.EqualTo(90));
            }
            Assert.That(shared, Is.Not.Null, "Eine Partie ohne Gegentor mit spätem Torhüterwechsel");
        }

        [Test]
        public void ACupTieCarriesExtraTimeAndTheShootout()
        {
            int extra = 0, shootouts = 0;
            foreach (var (engine, result) in cup.Value)
            {
                Assert.That(result.Winner, Is.InRange(0, 1), "Eine Pokalpartie hat immer einen Sieger.");
                Assert.That(result.Goals.Count, Is.EqualTo(result.Home.Goals + result.Away.Goals), "Das Elfmeterschiessen zählt nicht zu den Toren.");
                Assert.That((result.Home.Goals, result.Away.Goals), Is.EqualTo((engine.HomeGoals, engine.AwayGoals)));
                if (!result.ExtraTime)
                {
                    Assert.That((result.RegularHomeGoals, result.RegularAwayGoals), Is.EqualTo((result.Home.Goals, result.Away.Goals)));
                    Assert.That(result.Shootout, Is.False);
                    Assert.That(result.Home.Players[0].Minutes, Is.EqualTo(90));
                    continue;
                }
                extra++;
                Assert.That(result.RegularHomeGoals, Is.EqualTo(result.RegularAwayGoals), "Verlängerung gibt es nur nach einem Unentschieden.");
                Assert.That(result.Home.Players[0].Minutes, Is.EqualTo(120));
                Assert.That(result.Goals.Count(goal => goal.Minute > 90), Is.EqualTo(result.Home.Goals + result.Away.Goals - 2 * result.RegularHomeGoals));
                Assert.That(result.Goals.All(goal => goal.Minute <= 120), Is.True);
                Assert.That(result.Shootout, Is.EqualTo(result.Home.Goals == result.Away.Goals));
                if (!result.Shootout)
                {
                    Assert.That((result.ShootoutHome, result.ShootoutAway), Is.EqualTo((0, 0)));
                    continue;
                }
                shootouts++;
                Assert.That((result.ShootoutHome, result.ShootoutAway), Is.EqualTo((engine.ShootoutHome, engine.ShootoutAway)));
                Assert.That(result.ShootoutHome, Is.Not.EqualTo(result.ShootoutAway));
                Assert.That(result.Winner, Is.EqualTo(result.ShootoutHome > result.ShootoutAway ? 0 : 1));
                int kicks = engine.Events.Count(e => e.Type == MatchEventType.ShootoutKick);
                Assert.That(result.Home.Shots + result.Away.Shots, Is.EqualTo(engine.Events.Count(e => e.Type == MatchEventType.Shot)),
                    $"Die {kicks} Schüsse des Elfmeterschiessens zählen nicht als Schüsse.");
                foreach (var player in result.Home.Players.Concat(result.Away.Players))
                    Assert.That(player.Goals, Is.LessThanOrEqualTo(result.Goals.Count(goal => goal.ScorerId == player.PersonId)));
            }
            TestContext.Progress.WriteLine($"24 Pokalpartien: {extra} mit Verlängerung, {shootouts} mit Elfmeterschiessen");
            Assert.That(extra, Is.GreaterThan(0));
            Assert.That(shootouts, Is.GreaterThan(0));
        }

        [Test]
        public void OnlyAFinishedMatchHasAResult()
        {
            var engine = MatchKit.Engine(1);
            Assert.Throws<InvalidOperationException>(() => MatchResult.Of(engine, MatchKit.Rules));
            while (engine.Tick < 10 * Minute) engine.Step();
            var error = Assert.Throws<InvalidOperationException>(() => MatchResult.Of(engine, MatchKit.Rules));
            Assert.That(error!.Message, Does.Contain("noch nicht beendet"));
            Assert.Throws<ArgumentNullException>(() => MatchResult.Of(null!, MatchKit.Rules));
            Assert.Throws<ArgumentNullException>(() => MatchResult.Of(MatchKit.Sample[0], null!));
        }
    }
}
