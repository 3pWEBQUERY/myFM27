using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Aufstellung der KI nach V10. Dieselbe Regel gilt für jede Mannschaft, die sie nutzt (ME-73).
    public static class LineupBuilder
    {
        public static MatchSide ForTeam(World world, int teamId, TacticRules rules, bool aiCoach = true)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            var team = world.Team(teamId);
            var squad = new List<MatchSquadPlayer>(team.PlayerIds.Count);
            foreach (int id in team.PlayerIds) squad.Add(new MatchSquadPlayer(id, world.Person(id).Profile));
            return ForSquad(teamId, squad, world.Club(team.ClubId).Philosophy, rules, aiCoach);
        }

        // Von den zwei Formationen der Philosophie gilt jene mit der höheren Gesamtstärke der besten Elf.
        public static MatchSide ForSquad(int teamId, IReadOnlyList<MatchSquadPlayer> squad, Philosophy philosophy,
            TacticRules rules, bool aiCoach = true)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (philosophy > Philosophy.Defence) throw new ArgumentOutOfRangeException(nameof(philosophy));
            var style = rules.Style(philosophy);
            var first = Pick(squad, style.First, rules, out int firstStrength);
            var second = Pick(squad, style.Second, rules, out int secondStrength);
            bool useSecond = secondStrength > firstStrength;
            return Build(teamId, squad, useSecond ? second : first, useSecond ? style.Second : style.First,
                style.Instructions, rules, aiCoach);
        }

        public static MatchSide ForSquad(int teamId, IReadOnlyList<MatchSquadPlayer> squad, FormationShape formation,
            TeamInstructions instructions, TacticRules rules, bool aiCoach = true)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (formation == null) throw new ArgumentNullException(nameof(formation));
            return Build(teamId, squad, Pick(squad, formation, rules, out _), formation, instructions, rules, aiCoach);
        }

        // Gesamtstärke der besten Elf in einer Formation, gewichtet mit der Eignung auf dem Platz.
        internal static int Strength(IReadOnlyList<MatchSquadPlayer> squad, FormationShape formation, TacticRules rules)
        {
            Pick(squad, formation, rules, out int strength);
            return strength;
        }

        private static int[] Pick(IReadOnlyList<MatchSquadPlayer> squad, FormationShape formation, TacticRules rules, out int strength)
        {
            if (squad == null) throw new ArgumentNullException(nameof(squad));
            var chosen = new int[FormationShape.Slots];
            var used = new bool[squad.Count];
            strength = 0;
            for (int slot = 0; slot < FormationShape.Slots; slot++)
            {
                var position = formation.Positions[slot];
                int best = -1, bestValue = -1;
                for (int i = 0; i < squad.Count; i++)
                {
                    var profile = squad[i].Profile;
                    if (used[i] || (profile.PrimaryPosition == Position.Goalkeeper) != (slot == 0)) continue;
                    // Die beste Elf steht nach V10 auf ihren Hauptpositionen. Nur wenn dort niemand
                    // verfügbar ist, rückt der geeignetste übrige Spieler nach.
                    int value = profile.Ability * rules.Suitability(profile.Suitability(position));
                    if (profile.PrimaryPosition == position) value += 1_000_000;
                    if (value > bestValue) (best, bestValue) = (i, value);
                }
                if (best < 0)
                    throw new ArgumentException(slot == 0 ? "Im Kader fehlt ein Torhüter." : "Im Kader fehlen Feldspieler.", nameof(squad));
                used[best] = true;
                chosen[slot] = best;
                strength += bestValue % 1_000_000;
            }
            return chosen;
        }

        private static MatchSide Build(int teamId, IReadOnlyList<MatchSquadPlayer> squad, int[] eleven, FormationShape formation,
            TeamInstructions instructions, TacticRules rules, bool aiCoach)
        {
            var players = new List<MatchSquadPlayer>(FormationShape.Slots + rules.Substitutes);
            var used = new bool[squad.Count];
            var roles = new BallRole[FormationShape.Slots];
            for (int slot = 0; slot < FormationShape.Slots; slot++)
            {
                players.Add(squad[eleven[slot]]);
                used[eleven[slot]] = true;
                roles[slot] = rules.DefaultRole(formation.Positions[slot]);
            }

            // Bank: zuerst ein Torhüter, dann je Position der Formation der beste Spieler mit dieser
            // Hauptposition, damit positionsgetreue Wechsel möglich sind. Der Rest folgt der Stärke.
            int Best(Func<PlayerProfile, bool> filter)
            {
                int best = -1;
                for (int i = 0; i < squad.Count; i++)
                    if (!used[i] && filter(squad[i].Profile) && (best < 0 || squad[i].Profile.Ability > squad[best].Profile.Ability))
                        best = i;
                return best;
            }
            void Add(int index)
            {
                if (index < 0 || players.Count >= FormationShape.Slots + rules.Substitutes) return;
                used[index] = true;
                players.Add(squad[index]);
            }
            Add(Best(profile => profile.PrimaryPosition == Position.Goalkeeper));
            var covered = new HashSet<Position>();
            for (int slot = 1; slot < FormationShape.Slots; slot++)
            {
                var position = formation.Positions[slot];
                if (covered.Add(position))
                    Add(Best(profile => profile.PrimaryPosition == position));
            }
            while (players.Count < FormationShape.Slots + rules.Substitutes)
            {
                int next = Best(profile => profile.PrimaryPosition != Position.Goalkeeper);
                if (next < 0) break;
                Add(next);
            }
            return new MatchSide(teamId, formation, roles, instructions, players, aiCoach, rules);
        }
    }
}
