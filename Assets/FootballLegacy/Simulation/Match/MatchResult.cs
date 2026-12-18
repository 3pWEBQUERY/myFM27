using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    [Flags]
    public enum GoalKind : byte { OpenPlay = 0, Header = 1, SetPiece = 2, Penalty = 4, OwnGoal = 8 }

    // Spielminute ab 1 innerhalb des Spielabschnitts, Minuten der Nachspielzeit getrennt («45+2»).
    public readonly struct MatchGoal
    {
        public int Side { get; }
        public int Minute { get; }
        public int Added { get; }
        // Null bei einem Eigentor und ohne Vorlage.
        public int ScorerId { get; }
        public int AssistId { get; }
        public GoalKind Kind { get; }

        internal MatchGoal(int side, int minute, int added, int scorerId, int assistId, GoalKind kind) =>
            (Side, Minute, Added, ScorerId, AssistId, Kind) = (side, minute, added, scorerId, assistId, kind);
    }

    public readonly struct MatchCard
    {
        public int Side { get; }
        public int Minute { get; }
        public int Added { get; }
        public int PersonId { get; }
        public CardKind Kind { get; }

        internal MatchCard(int side, int minute, int added, int personId, CardKind kind) =>
            (Side, Minute, Added, PersonId, Kind) = (side, minute, added, personId, kind);
    }

    public readonly struct MatchSubstitution
    {
        public int Side { get; }
        public int Minute { get; }
        public int Added { get; }
        public int OffId { get; }
        public int OnId { get; }

        internal MatchSubstitution(int side, int minute, int added, int offId, int onId) =>
            (Side, Minute, Added, OffId, OnId) = (side, minute, added, offId, onId);
    }

    public sealed class MatchPlayerResult
    {
        public int PersonId { get; internal set; }
        public bool Started { get; internal set; }
        public bool Played { get; internal set; }
        public int Minutes { get; internal set; }
        public int Goals { get; internal set; }
        public int Assists { get; internal set; }
        public int Shots { get; internal set; }
        public int ShotsOnTarget { get; internal set; }
        public int YellowCards { get; internal set; }
        public bool SentOff { get; internal set; }
        // Note von 1,0 bis 10,0 in Zehnteln. Null, wenn der Spieler nicht eingesetzt wurde.
        public int RatingTenths { get; internal set; }
        // Nur bei Torhütern: Gegentore während des Einsatzes und Spiel ohne Gegentor.
        public bool Keeper { get; internal set; }
        public int GoalsConceded { get; internal set; }
        public bool CleanSheet { get; internal set; }
    }

    public sealed class MatchTeamResult
    {
        public int TeamId { get; internal set; }
        public int Goals { get; internal set; }
        public int Shots { get; internal set; }
        public int ShotsOnTarget { get; internal set; }
        public int ExpectedGoalsMillis { get; internal set; }
        public int PossessionPermille { get; internal set; }
        public int Fouls { get; internal set; }
        public int Corners { get; internal set; }
        public int Offsides { get; internal set; }
        // Alle Spieler des Kaders in der Reihenfolge der Aufstellung: zuerst die Startelf, dann die Bank.
        public IReadOnlyList<MatchPlayerResult> Players { get; internal set; }
    }

    // Eingaben der Spielernote. Die Schnellsimulation füllt nur, was sie kennt.
    internal struct RatingInput
    {
        internal Position Position;
        internal int Minutes, Goals, Assists, ShotsOnTarget, ShotsOff, PassesMade, PassesLost, BallWins, Tackles, Interceptions;
        internal int Clearances, Blocks, Aerials, Saves, CarriesLost, Fouls, Yellows, Conceded, Result;
        internal bool SentOff;
    }

    // Spielernote aus den Stellgrössen «Rate…» in Match.txt, gerechnet in Tausendsteln einer Note.
    internal static class MatchRating
    {
        internal static int Tenths(MatchRules rules, in RatingInput input)
        {
            int[] v = rules.V;
            int V(P parameter) => v[(int)parameter];
            int sum = V(P.RateBase) + input.Goals * V(P.RateGoal) + input.Assists * V(P.RateAssist)
                + Math.Max(0, input.ShotsOnTarget - input.Goals) * V(P.RateOnTarget) + input.ShotsOff * V(P.RateOffTarget)
                + input.PassesMade * V(P.RatePass) + input.PassesLost * V(P.RatePassLost) + input.BallWins * V(P.RateBallWin)
                + input.Tackles * V(P.RateTackle) + input.Interceptions * V(P.RateInterception) + input.Clearances * V(P.RateClearance)
                + input.Blocks * V(P.RateBlock) + input.Aerials * V(P.RateAerial) + input.Saves * V(P.RateSave)
                + input.CarriesLost * V(P.RateCarryLost) + input.Fouls * V(P.RateFoul) + input.Yellows * V(P.RateYellow)
                + (input.SentOff ? V(P.RateRed) : 0)
                + (input.Result > 0 ? V(P.RateWin) : input.Result < 0 ? V(P.RateLoss) : 0);
            // Torhüter und Verteidiger tragen die Gegentore ihres Einsatzes.
            if (input.Position <= Position.RightWingBack)
                sum += input.Conceded * V(P.RateConceded) + (input.Conceded == 0 && input.Minutes >= V(P.CleanSheetMinutes) ? V(P.RateCleanSheet) : 0);
            return Math.Clamp((sum + 50) / 100, 10, 100);
        }
    }

    // Ergebnis einer Partie mit den Daten nach V14. Vollsimulation und Schnellsimulation liefern dieselbe
    // Form. Kennzahlen mit Ort stehen nur bei voll simulierten Partien in MatchStatistics.
    public sealed class MatchResult
    {
        public bool FullSimulation { get; internal set; }
        public MatchTeamResult Home { get; internal set; }
        public MatchTeamResult Away { get; internal set; }
        public int RegularHomeGoals { get; internal set; }
        public int RegularAwayGoals { get; internal set; }
        public bool ExtraTime { get; internal set; }
        public bool Shootout { get; internal set; }
        public int ShootoutHome { get; internal set; }
        public int ShootoutAway { get; internal set; }
        public IReadOnlyList<MatchGoal> Goals { get; internal set; }
        public IReadOnlyList<MatchCard> Cards { get; internal set; }
        public IReadOnlyList<MatchSubstitution> Substitutions { get; internal set; }

        public MatchTeamResult this[int side] => side == 0 ? Home : side == 1 ? Away : throw new ArgumentOutOfRangeException(nameof(side));

        // Sieger: 0 Heimelf, 1 Gäste, -1 unentschieden. Ein Elfmeterschiessen entscheidet, die Tore zählen nicht zum Ergebnis.
        public int Winner => Home.Goals != Away.Goals ? (Home.Goals > Away.Goals ? 0 : 1)
            : Shootout && ShootoutHome != ShootoutAway ? (ShootoutHome > ShootoutAway ? 0 : 1) : -1;

        internal MatchResult() { }

        private static int PeriodOffset(int period) => period <= 1 ? 0 : period == 2 ? 45 : period == 3 ? 90 : 105;
        private static int PeriodLength(int period) => period <= 2 ? Pitch.HalfMinutes : Pitch.ExtraHalfMinutes;

        // Ergebnis einer beendeten, voll simulierten Partie aus ihren Ereignissen.
        public static MatchResult Of(MatchEngine engine, MatchRules rules)
        {
            if (engine == null) throw new ArgumentNullException(nameof(engine));
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (!engine.Finished) throw new InvalidOperationException("Die Partie ist noch nicht beendet.");
            var events = engine.Events;
            var sides = new[] { engine.Input.Home, engine.Input.Away };
            var inputs = new RatingInput[2][];
            var onPitch = new bool[2][];
            var entered = new int[2][];
            var left = new int[2][];
            var players = new MatchPlayerResult[2][];
            for (int side = 0; side < 2; side++)
            {
                int count = sides[side].Squad.Count;
                (inputs[side], onPitch[side], entered[side], left[side], players[side]) =
                    (new RatingInput[count], new bool[count], new int[count], new int[count], new MatchPlayerResult[count]);
                for (int i = 0; i < count; i++)
                {
                    var profile = sides[side].Squad[i].Profile;
                    bool starter = i < FormationShape.Slots;
                    onPitch[side][i] = starter;
                    (entered[side][i], left[side][i]) = (starter ? 0 : -1, -1);
                    inputs[side][i].Position = profile.PrimaryPosition;
                    players[side][i] = new MatchPlayerResult
                    {
                        PersonId = sides[side].Squad[i].PersonId, Started = starter, Played = starter,
                        Keeper = profile.PrimaryPosition == Position.Goalkeeper
                    };
                }
            }
            var goals = new List<MatchGoal>();
            var cards = new List<MatchCard>();
            var substitutions = new List<MatchSubstitution>();
            var statistics = MatchStatistics.Of(engine);
            int period = 1, periodStart = 0;
            bool shootout = false;
            for (int n = 0; n < events.Count; n++)
            {
                var e = events[n];
                if (e.Type == MatchEventType.PeriodStart)
                {
                    if (e.Detail > 4) shootout = true; else (period, periodStart) = (e.Detail, e.Tick);
                    continue;
                }
                if (shootout || e.Side > 1) continue;
                int side = e.Side, elapsed = (e.Tick - periodStart) / Pitch.TicksOfMinutes(1), length = PeriodLength(period);
                // Gespielte Minuten zählen ohne Nachspielzeit, die Anzeige nennt die Nachspielzeit getrennt.
                int played = PeriodOffset(period) + Math.Min(elapsed, length);
                int minute = PeriodOffset(period) + Math.Min(elapsed + 1, length), added = Math.Max(0, elapsed + 1 - length);
                if (e.Type == MatchEventType.Substitution)
                {
                    (onPitch[side][e.Other], left[side][e.Other]) = (false, played);
                    (onPitch[side][e.Player], entered[side][e.Player]) = (true, played);
                    players[side][e.Player].Played = true;
                    substitutions.Add(new MatchSubstitution(side, minute, added, players[side][e.Other].PersonId, players[side][e.Player].PersonId));
                    continue;
                }
                if (e.Type == MatchEventType.Goal)
                {
                    var kind = (GoalKind)(e.Detail & 15);
                    goals.Add(new MatchGoal(side, minute, added, e.Player == 255 ? 0 : players[side][e.Player].PersonId,
                        e.Other == 255 ? 0 : players[side][e.Other].PersonId, kind));
                    if (e.Player != 255) players[side][e.Player].Goals++;
                    if (e.Other != 255) players[side][e.Other].Assists++;
                    for (int i = 0; i < onPitch[1 - side].Length; i++)
                        if (onPitch[1 - side][i]) inputs[1 - side][i].Conceded++;
                    continue;
                }
                if (e.Player == 255) continue;
                var player = players[side][e.Player];
                ref var input = ref inputs[side][e.Player];
                switch (e.Type)
                {
                    case MatchEventType.Shot:
                        player.Shots++;
                        if (e.Outcome == EventOutcome.Scored || e.Outcome == EventOutcome.Held || e.Outcome == EventOutcome.Parried
                            || e.Outcome == EventOutcome.OnTarget) player.ShotsOnTarget++;
                        break;
                    case MatchEventType.Pass:
                        if (e.Outcome == EventOutcome.Completed) input.PassesMade++; else input.PassesLost++;
                        break;
                    case MatchEventType.Recovery: input.BallWins++; break;
                    case MatchEventType.Tackle: if (e.Outcome == EventOutcome.Clean) input.Tackles++; break;
                    case MatchEventType.Interception: input.Interceptions++; break;
                    case MatchEventType.Clearance: input.Clearances++; break;
                    case MatchEventType.Block: input.Blocks++; break;
                    case MatchEventType.AerialDuel: input.Aerials++; break;
                    case MatchEventType.Save: input.Saves++; break;
                    case MatchEventType.Carry: if (e.Outcome == EventOutcome.Lost) input.CarriesLost++; break;
                    case MatchEventType.Foul: input.Fouls++; break;
                    case MatchEventType.Card:
                        var card = (CardKind)e.Detail;
                        cards.Add(new MatchCard(side, minute, added, player.PersonId, card));
                        if (card != CardKind.Red) player.YellowCards++;
                        if (card != CardKind.Yellow)
                        {
                            player.SentOff = true;
                            (onPitch[side][e.Player], left[side][e.Player]) = (false, played);
                        }
                        break;
                }
            }
            int end = PeriodOffset(period) + PeriodLength(period);
            var result = new MatchResult
            {
                FullSimulation = true, Goals = goals.AsReadOnly(), Cards = cards.AsReadOnly(), Substitutions = substitutions.AsReadOnly(),
                RegularHomeGoals = statistics.Home[TeamStat.RegularGoals], RegularAwayGoals = statistics.Away[TeamStat.RegularGoals],
                ExtraTime = period > 2, Shootout = shootout, ShootoutHome = engine.ShootoutHome, ShootoutAway = engine.ShootoutAway
            };
            for (int side = 0; side < 2; side++)
            {
                var own = statistics[side];
                int against = statistics[1 - side][TeamStat.Goals], outcome = Math.Sign(own[TeamStat.Goals] - against);
                for (int i = 0; i < players[side].Length; i++)
                {
                    var player = players[side][i];
                    if (!player.Played) continue;
                    ref var input = ref inputs[side][i];
                    // Wer eingesetzt wurde, hat mindestens eine Minute gespielt.
                    player.Minutes = Math.Max(1, (left[side][i] >= 0 ? left[side][i] : end) - entered[side][i]);
                    (input.Minutes, input.Goals, input.Assists, input.ShotsOnTarget, input.ShotsOff, input.Yellows, input.SentOff, input.Result) =
                        (player.Minutes, player.Goals, player.Assists, player.ShotsOnTarget, player.Shots - player.ShotsOnTarget,
                            player.YellowCards, player.SentOff, outcome);
                    player.RatingTenths = MatchRating.Tenths(rules, input);
                    if (!player.Keeper) continue;
                    player.GoalsConceded = input.Conceded;
                    player.CleanSheet = against == 0 && player.Minutes >= rules.V[(int)P.CleanSheetMinutes];
                }
                var team = new MatchTeamResult
                {
                    TeamId = sides[side].TeamId, Goals = own[TeamStat.Goals], Shots = own[TeamStat.Shots], ShotsOnTarget = own[TeamStat.ShotsOnTarget],
                    ExpectedGoalsMillis = own[TeamStat.ExpectedGoalsMillis], PossessionPermille = statistics.PossessionPermille(side),
                    Fouls = own[TeamStat.Fouls], Corners = own[TeamStat.Corners], Offsides = own[TeamStat.Offsides],
                    Players = Array.AsReadOnly(players[side])
                };
                if (side == 0) result.Home = team; else result.Away = team;
            }
            return result;
        }
    }
}
