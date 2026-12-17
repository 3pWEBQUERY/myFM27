using System;
using System.Collections.Generic;
using System.IO;

namespace FootballLegacy.Simulation
{
    /// <summary>
    /// SPI-17. Eine Zeile pro eingesetztem Spieler, geordnet nach Startplätzen und Einwechslungen.
    /// PlayedTicks zählt 20 Schritte pro Sekunde inklusive Nachspielzeit und Verlängerung.
    /// Das Elfmeterschiessen zählt weder zur Spielzeit noch zu den persönlichen Toren.
    /// </summary>
    public sealed class PlayerMatchStats
    {
        public int PlayerId { get; }
        public int Side { get; }
        public int PlayedTicks { get; internal set; }
        public int Goals { get; internal set; }
        public int OwnGoals { get; internal set; }
        public int Assists { get; internal set; }
        public int YellowCards { get; internal set; }
        public int RedCards { get; internal set; }
        public int Shots { get; internal set; }
        public int ShotsOnTarget { get; internal set; }
        public int Passes { get; internal set; }
        public int CompletedPasses { get; internal set; }
        public int Duels { get; internal set; }
        public int DuelsWon { get; internal set; }
        public int Saves { get; internal set; }
        public int Recoveries { get; internal set; }
        internal int EntryTick { get; }

        internal PlayerMatchStats(int id, int side, int joined, int end)
        {
            PlayerId = id;
            Side = side;
            EntryTick = joined;
            PlayedTicks = end - joined;
        }

        /// <summary>
        /// Note in Zehnteln von 10 bis 100. Ausgangspunkt 60. Tor +9, Vorlage +6,
        /// Eigentor −10, Gelb −2, Rot −15. Eine Parade zählt +2, ein Schuss aufs Tor +1.
        /// Die Beiträge aus Pässen, Zweikämpfen, Ballgewinnen, Paraden und Schüssen sind begrenzt.
        /// Das Ergebnis verändert weder die laufende Partie noch das Spielerprofil.
        /// </summary>
        public int RatingTenths
        {
            get
            {
                int score = 60 + 9 * Goals + 6 * Assists - 10 * OwnGoals - 2 * YellowCards - 15 * RedCards;
                // Bei 80 % Passquote und ausgeglichener Zweikampfbilanz bleibt die Note neutral.
                score += Math.Clamp((5 * CompletedPasses - 4 * Passes) / 10, -5, 5);
                score += Math.Clamp((2 * DuelsWon - Duels) / 3, -5, 5);
                score += Math.Min(4, Recoveries / 4) + Math.Min(14, 2 * Saves) + Math.Min(4, ShotsOnTarget);
                return Math.Clamp(score, 10, 100);
            }
        }
    }

    public static class MatchRatings
    {
        /// <summary>
        /// Wertet in beiden Simulationsarten dieselbe abgeschlossene Ereignisfolge aus.
        /// Eine Vorlage verlangt einen angekommenen Pass unmittelbar zum anschliessenden
        /// Torschützen. Eigenkontakte und Läufe sind zulässig, gegnerische Ballkontrolle,
        /// eine Parade oder ein Neustart unterbrechen die Zuordnung.
        /// </summary>
        public static IReadOnlyList<PlayerMatchStats> Calculate(MatchResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));
            return Calculate(result.StartingIds, result.Events, result.PlayedTicks);
        }

        internal static IReadOnlyList<PlayerMatchStats> Calculate(IReadOnlyList<int> startingIds,
            IReadOnlyList<MatchEvent> events, int ticks)
        {
            if (startingIds.Count != 22 || ticks < 0) throw new InvalidDataException("Ungültige Aufstellung oder Spielzeit.");
            var entries = new List<PlayerMatchStats>();
            var byId = new Dictionary<int, PlayerMatchStats>();
            void Enter(int id, int side, int tick)
            {
                var entry = new PlayerMatchStats(id, side, tick, ticks);
                if (id <= 0 || !byId.TryAdd(id, entry)) throw new InvalidDataException("Ungültige oder doppelte Spieler-ID.");
                entries.Add(entry);
            }
            for (int i = 0; i < startingIds.Count; i++) Enter(startingIds[i], i / 11, 0);

            var departed = new HashSet<int>();
            PlayerMatchStats sender = null;
            int recipient = 0, shooter = 0;
            foreach (var e in events)
            {
                if (e.Kind == EventKind.Shootout) continue;
                if (!byId.TryGetValue(e.PlayerId, out var p) || e.Tick < p.EntryTick || e.Tick > ticks)
                    throw new InvalidDataException("Ereignis ausserhalb des Einsatzes.");
                // Abgelehnte Wechsel und Taktikbefehle können auch einen gesperrten Platz referenzieren.
                if (e.Kind == EventKind.Change && (!e.Success || e.TargetId == 0)) continue;
                // Bei mehreren Ereignissen im selben Schritt entscheidet ihre Reihenfolge.
                if (departed.Contains(p.PlayerId))
                    throw new InvalidDataException("Spieleraktion nach Auswechslung oder Platzverweis.");
                switch (e.Kind)
                {
                    case EventKind.Change:
                    case EventKind.Red:
                        p.PlayedTicks = e.Tick - p.EntryTick;
                        departed.Add(p.PlayerId);
                        if (e.Kind == EventKind.Red) p.RedCards++;
                        else Enter(e.TargetId, p.Side, e.Tick);
                        sender = null;
                        break;
                    case EventKind.Yellow:
                        p.YellowCards++;
                        break;
                    case EventKind.Pass:
                        p.Passes++;
                        if (e.Success) p.CompletedPasses++;
                        sender = e.Success ? p : null;
                        recipient = e.TargetId;
                        shooter = 0;
                        break;
                    case EventKind.Shot:
                        p.Shots++;
                        if (e.Success) p.ShotsOnTarget++;
                        if (shooter != 0 || recipient != p.PlayerId) sender = null;
                        shooter = p.PlayerId;
                        break;
                    case EventKind.Goal:
                        if (p.Side != e.Side) p.OwnGoals++;
                        else
                        {
                            p.Goals++;
                            if (sender != null && sender.Side == p.Side && sender != p && shooter == p.PlayerId)
                                sender.Assists++;
                        }
                        sender = null;
                        break;
                    case EventKind.Duel:
                        p.Duels++;
                        if (e.Success)
                        {
                            p.DuelsWon++;
                            if (p.PlayerId != recipient) sender = null;
                        }
                        break;
                    case EventKind.Recovery:
                        p.Recoveries++;
                        sender = null;
                        break;
                    case EventKind.Save:
                        if (e.Success) p.Saves++;
                        sender = null;
                        break;
                    case EventKind.Touch:
                        if (p.PlayerId != recipient) sender = null;
                        break;
                    case EventKind.Restart:
                    case EventKind.Offside:
                    case EventKind.Period:
                        sender = null;
                        break;
                }
            }
            return entries.AsReadOnly();
        }
    }
}
