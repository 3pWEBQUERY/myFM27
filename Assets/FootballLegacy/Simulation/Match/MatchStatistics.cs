using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Zählwerte einer Mannschaft nach V8 und V17. Die Reihenfolge ist Teil gespeicherter Statistiken.
    public enum TeamStat : byte
    {
        Goals, RegularGoals, SecondHalfGoals, HeadedGoals, SetPieceGoals, PenaltyGoals, OwnGoalsFor,
        Shots, ShotsOnTarget, ShotsInBox, ShotsBlocked, ShotsWoodwork, HeadedShots, ExpectedGoalsMillis,
        Passes, PassesCompleted, ShortPasses, ShortPassesCompleted, MediumPasses, MediumPassesCompleted,
        LongPasses, LongPassesCompleted, Crosses, CrossesCompleted, ThrowIns,
        Tackles, TacklesWon, Interceptions, Clearances, Blocks, Saves, AerialsWon,
        BallWins, BallWinsOwnThird, BallWinsMiddleThird, BallWinsFinalThird,
        Fouls, YellowCards, RedCards, Offsides, Corners, FreeKicks, Penalties,
        Runs, RunsServed, Carries, CarriesLost,
        PossessionTicks, DistanceMetres
    }

    public sealed class TeamStatistics
    {
        public const int Count = (int)TeamStat.DistanceMetres + 1;
        private readonly int[] values = new int[Count];

        public int this[TeamStat stat] => values[(int)stat];
        internal void Add(TeamStat stat, int amount = 1) => values[(int)stat] += amount;

        // Angekommene Pässe durch gespielte Pässe in Promille, mit Flanken und Standards, ohne Einwürfe
        // und Befreiungsschläge (V17).
        public int PassAccuracyPermille => Share(TeamStat.PassesCompleted, TeamStat.Passes);
        // Schussqualität nach V8: erwartete Tore je Schuss in Tausendsteln.
        public int ShotQualityMillis => this[TeamStat.Shots] == 0 ? 0 : this[TeamStat.ExpectedGoalsMillis] / this[TeamStat.Shots];
        // Tacklings, abgefangene Bälle und Fouls.
        public int DefensiveActions => this[TeamStat.Tackles] + this[TeamStat.Interceptions] + this[TeamStat.Fouls];

        private int Share(TeamStat part, TeamStat whole) => this[whole] == 0 ? 0 : (int)((long)this[part] * 1000 / this[whole]);
    }

    // Kennzahlen einer Partie (DAT-02). Alle Zählwerte folgen aus den Ereignissen nach DAT-01. Nur Ballbesitz
    // und Laufleistung liefert die Engine direkt, weil sie kein Ereignis sind.
    public sealed class MatchStatistics
    {
        // Grenzen der Passlängen in Dezimetern und der Spielfelddrittel in Feldschritten von 5 cm (V8).
        private const int ShortTo = 150, MediumTo = 300, ThirdLine = 350;

        public TeamStatistics Home { get; } = new TeamStatistics();
        public TeamStatistics Away { get; } = new TeamStatistics();

        public TeamStatistics this[int side] => side == 0 ? Home : side == 1 ? Away : throw new ArgumentOutOfRangeException(nameof(side));

        // Pressingintensität nach V8: Pässe des Gegners je eigene Defensivaktion, in Hundertsteln. Ohne
        // Defensivaktion ist der Wert null.
        public int PressingHundredths(int side)
        {
            int actions = this[side].DefensiveActions;
            return actions == 0 ? 0 : (int)((long)this[1 - side][TeamStat.Passes] * 100 / actions);
        }

        public int PossessionPermille(int side)
        {
            long own = this[side][TeamStat.PossessionTicks], all = own + this[1 - side][TeamStat.PossessionTicks];
            return all == 0 ? 500 : (int)(own * 1000 / all);
        }

        // Torlose Partie nach V17: 0:0 nach der regulären Spielzeit.
        public bool Goalless => Home[TeamStat.RegularGoals] == 0 && Away[TeamStat.RegularGoals] == 0;

        public static MatchStatistics Of(MatchEngine engine)
        {
            if (engine == null) throw new ArgumentNullException(nameof(engine));
            var statistics = FromEvents(engine.Events);
            for (int side = 0; side < 2; side++)
            {
                statistics[side].Add(TeamStat.PossessionTicks, engine.Teams[side].PossessionTicks);
                statistics[side].Add(TeamStat.DistanceMetres, (int)(engine.RegularDistance[side] / Pitch.Metre));
            }
            return statistics;
        }

        public static MatchStatistics FromEvents(IReadOnlyList<MatchEvent> events)
        {
            if (events == null) throw new ArgumentNullException(nameof(events));
            var statistics = new MatchStatistics();
            int period = 1;
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                if (e.Type == MatchEventType.PeriodStart) { period = e.Detail; continue; }
                if (e.Side > 1) continue;
                var team = statistics[e.Side];
                switch (e.Type)
                {
                    case MatchEventType.Goal:
                        team.Add(TeamStat.Goals);
                        int goalPeriod = e.Detail >> 4;
                        if (goalPeriod <= 2) team.Add(TeamStat.RegularGoals);
                        if (goalPeriod == 2) team.Add(TeamStat.SecondHalfGoals);
                        if ((e.Detail & 1) != 0) team.Add(TeamStat.HeadedGoals);
                        if ((e.Detail & 2) != 0) team.Add(TeamStat.SetPieceGoals);
                        if ((e.Detail & 4) != 0) team.Add(TeamStat.PenaltyGoals);
                        if ((e.Detail & 8) != 0) team.Add(TeamStat.OwnGoalsFor);
                        break;
                    case MatchEventType.Shot:
                        team.Add(TeamStat.Shots);
                        team.Add(TeamStat.ExpectedGoalsMillis, e.Value);
                        if ((e.Detail & 8) != 0) team.Add(TeamStat.ShotsInBox);
                        if ((ShotKind)(e.Detail & 7) == ShotKind.Header) team.Add(TeamStat.HeadedShots);
                        if (e.Outcome == EventOutcome.Scored || e.Outcome == EventOutcome.Held || e.Outcome == EventOutcome.Parried
                            || e.Outcome == EventOutcome.OnTarget) team.Add(TeamStat.ShotsOnTarget);
                        else if (e.Outcome == EventOutcome.Blocked) team.Add(TeamStat.ShotsBlocked);
                        else if (e.Outcome == EventOutcome.Woodwork) team.Add(TeamStat.ShotsWoodwork);
                        break;
                    case MatchEventType.Pass:
                        bool made = e.Outcome == EventOutcome.Completed;
                        team.Add(TeamStat.Passes);
                        if (made) team.Add(TeamStat.PassesCompleted);
                        var length = e.Value <= ShortTo ? TeamStat.ShortPasses : e.Value <= MediumTo ? TeamStat.MediumPasses : TeamStat.LongPasses;
                        team.Add(length);
                        if (made) team.Add(length + 1);
                        if ((PassKind)(e.Detail & 7) == PassKind.Cross)
                        {
                            team.Add(TeamStat.Crosses);
                            if (made) team.Add(TeamStat.CrossesCompleted);
                        }
                        break;
                    case MatchEventType.ThrowIn: team.Add(TeamStat.ThrowIns); break;
                    case MatchEventType.Tackle:
                        team.Add(TeamStat.Tackles);
                        if (e.Outcome == EventOutcome.Clean) team.Add(TeamStat.TacklesWon);
                        break;
                    case MatchEventType.Interception: team.Add(TeamStat.Interceptions); break;
                    case MatchEventType.Clearance: team.Add(TeamStat.Clearances); break;
                    case MatchEventType.Block: team.Add(TeamStat.Blocks); break;
                    case MatchEventType.Save: team.Add(TeamStat.Saves); break;
                    case MatchEventType.AerialDuel: team.Add(TeamStat.AerialsWon); break;
                    case MatchEventType.Recovery:
                        // Die Heimelf spielt in den ungeraden Spielabschnitten in Richtung der positiven x-Achse.
                        int forward = e.X * ((e.Side == 0) == (period % 2 == 1) ? 1 : -1);
                        team.Add(TeamStat.BallWins);
                        team.Add(forward < -ThirdLine ? TeamStat.BallWinsOwnThird : forward <= ThirdLine ? TeamStat.BallWinsMiddleThird
                            : TeamStat.BallWinsFinalThird);
                        break;
                    case MatchEventType.Foul: team.Add(TeamStat.Fouls); break;
                    case MatchEventType.Card:
                        if ((CardKind)e.Detail != CardKind.Red) team.Add(TeamStat.YellowCards);
                        if ((CardKind)e.Detail != CardKind.Yellow) team.Add(TeamStat.RedCards);
                        break;
                    case MatchEventType.Offside: team.Add(TeamStat.Offsides); break;
                    case MatchEventType.Corner: team.Add(TeamStat.Corners); break;
                    case MatchEventType.FreeKick: team.Add(TeamStat.FreeKicks); break;
                    case MatchEventType.Penalty: team.Add(TeamStat.Penalties); break;
                    case MatchEventType.Run:
                        team.Add(TeamStat.Runs);
                        if (e.Outcome == EventOutcome.Completed) team.Add(TeamStat.RunsServed);
                        break;
                    case MatchEventType.Carry:
                        team.Add(TeamStat.Carries);
                        if (e.Outcome == EventOutcome.Lost) team.Add(TeamStat.CarriesLost);
                        break;
                }
            }
            return statistics;
        }
    }
}
