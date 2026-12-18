using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    public enum PitchState : byte { Dry, Wet, Poor }
    public enum MatchCommandType : byte { Substitute, SetInstruction, SetFormation, SetRole }

    public readonly struct MatchSquadPlayer
    {
        public int PersonId { get; }
        public PlayerProfile Profile { get; }

        public MatchSquadPlayer(int personId, PlayerProfile profile) =>
            (PersonId, Profile) = (personId, profile ?? throw new ArgumentNullException(nameof(profile)));
    }

    // Eingriff von der Seitenlinie. Zusammen mit dem Startwert bildet die Liste die Matchaufzeichnung (ME-04).
    // Substitute: A verlässt das Feld, B kommt (Plätze im Kader). SetInstruction: A Anweisung, B Stufe.
    // SetFormation: A Formation. SetRole: A Platz der Formation, B Rolle mit Ball.
    public readonly struct MatchCommand
    {
        public int Tick { get; }
        public int Side { get; }
        public MatchCommandType Type { get; }
        public int A { get; }
        public int B { get; }

        public MatchCommand(int tick, int side, MatchCommandType type, int a, int b = 0)
        {
            if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick));
            if (side < 0 || side > 1) throw new ArgumentOutOfRangeException(nameof(side));
            if (type > MatchCommandType.SetRole) throw new ArgumentOutOfRangeException(nameof(type));
            (Tick, Side, Type, A, B) = (tick, side, type, a, b);
        }
    }

    // Kader einer Mannschaft für eine Partie. Die ersten elf Einträge stehen in der Reihenfolge der
    // Plätze der Formation auf dem Feld, danach folgen die Ersatzspieler.
    public sealed class MatchSide
    {
        public int TeamId { get; }
        public FormationShape Formation { get; }
        public TeamInstructions Instructions { get; }
        public bool AiCoach { get; }
        public IReadOnlyList<MatchSquadPlayer> Squad { get; }
        public IReadOnlyList<BallRole> Roles { get; }

        public MatchSide(int teamId, FormationShape formation, IReadOnlyList<BallRole> roles,
            TeamInstructions instructions, IReadOnlyList<MatchSquadPlayer> squad, bool aiCoach, TacticRules rules)
        {
            if (formation == null) throw new ArgumentNullException(nameof(formation));
            if (roles == null) throw new ArgumentNullException(nameof(roles));
            if (squad == null) throw new ArgumentNullException(nameof(squad));
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (formation.Id >= rules.Formations.Count || rules.Formations[formation.Id] != formation)
                throw new ArgumentException("Die Formation stammt nicht aus den Taktikdaten.", nameof(formation));
            if (squad.Count < FormationShape.Slots || squad.Count > FormationShape.Slots + rules.Substitutes)
                throw new ArgumentException($"Ein Kader braucht 11 bis {FormationShape.Slots + rules.Substitutes} Spieler.", nameof(squad));
            if (roles.Count != FormationShape.Slots)
                throw new ArgumentException("Es braucht genau elf Rollen.", nameof(roles));
            var seen = new HashSet<int>();
            var players = new MatchSquadPlayer[squad.Count];
            for (int i = 0; i < squad.Count; i++)
            {
                players[i] = squad[i];
                if (players[i].Profile == null) throw new ArgumentException("Ein Spieler hat kein Profil.", nameof(squad));
                if (!seen.Add(players[i].PersonId)) throw new ArgumentException("Ein Spieler steht doppelt im Kader.", nameof(squad));
                bool keeper = players[i].Profile.PrimaryPosition == Position.Goalkeeper;
                if (i < FormationShape.Slots && keeper != (i == 0))
                    throw new ArgumentException("Auf Platz null steht ein Torhüter, auf den übrigen Plätzen stehen Feldspieler.", nameof(squad));
            }
            var chosen = new BallRole[FormationShape.Slots];
            for (int slot = 0; slot < FormationShape.Slots; slot++)
            {
                chosen[slot] = roles[slot] ?? throw new ArgumentException("Eine Rolle fehlt.", nameof(roles));
                if (chosen[slot].Id >= rules.BallRoles.Count || rules.BallRoles[chosen[slot].Id] != chosen[slot])
                    throw new ArgumentException("Eine Rolle stammt nicht aus den Taktikdaten.", nameof(roles));
                if (!chosen[slot].Allows(formation.Positions[slot]))
                    throw new ArgumentException($"Die Rolle «{chosen[slot].Name}» passt nicht zu «{formation.Positions[slot]}».", nameof(roles));
            }
            (TeamId, Formation, Instructions, AiCoach) = (teamId, formation, instructions, aiCoach);
            Squad = Array.AsReadOnly(players);
            Roles = Array.AsReadOnly(chosen);
        }

        // Mittlere Stärke der Startelf nach V17.
        internal int StartingStrengthTenths
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < FormationShape.Slots; i++) sum += Squad[i].Profile.Ability;
                return sum * 10 / FormationShape.Slots;
            }
        }
    }

    public sealed class MatchInput
    {
        public ulong Seed { get; }
        public MatchSide Home { get; }
        public MatchSide Away { get; }
        public PitchState Pitch { get; }
        // Verlängerung und Elfmeterschiessen, falls nach 90 Minuten kein Sieger feststeht.
        public bool NeedsWinner { get; }
        // Auslastung des Stadions und Anreise der Gäste für den Heimvorteil nach ME-63.
        public int CrowdPermille { get; }
        public int TravelKm { get; }
        public IReadOnlyList<MatchCommand> Commands { get; }

        public MatchInput(ulong seed, MatchSide home, MatchSide away, PitchState pitch = PitchState.Dry,
            bool needsWinner = false, int crowdPermille = 0, int travelKm = 0, IReadOnlyList<MatchCommand> commands = null)
        {
            Home = home ?? throw new ArgumentNullException(nameof(home));
            Away = away ?? throw new ArgumentNullException(nameof(away));
            if (pitch > PitchState.Poor) throw new ArgumentOutOfRangeException(nameof(pitch));
            if (crowdPermille < 0 || crowdPermille > 1000) throw new ArgumentOutOfRangeException(nameof(crowdPermille));
            if (travelKm < 0 || travelKm > 5000) throw new ArgumentOutOfRangeException(nameof(travelKm));
            var seen = new HashSet<int>();
            foreach (var player in home.Squad) seen.Add(player.PersonId);
            foreach (var player in away.Squad)
                if (!seen.Add(player.PersonId))
                    throw new ArgumentException("Ein Spieler steht in beiden Kadern.", nameof(away));
            var list = new MatchCommand[commands?.Count ?? 0];
            for (int i = 0; i < list.Length; i++)
            {
                list[i] = commands[i];
                if (i > 0 && list[i].Tick < list[i - 1].Tick)
                    throw new ArgumentException("Die Eingriffe müssen nach der Zeit geordnet sein.", nameof(commands));
            }
            (Seed, Pitch, NeedsWinner, CrowdPermille, TravelKm) = (seed, pitch, needsWinner, crowdPermille, travelKm);
            Commands = Array.AsReadOnly(list);
        }
    }
}
