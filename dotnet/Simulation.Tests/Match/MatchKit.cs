using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.Simulation.Tests
{
    // Gemeinsame Grundlage der Engine-Tests: Standardwelt, Regeln und Mannschaften.
    internal static class MatchKit
    {
        internal static readonly string DirectoryPath = Path.Combine(AppContext.BaseDirectory, "Data");
        internal static readonly MatchRules Rules = MatchRules.LoadDirectory(DirectoryPath);
        internal static readonly World World = new WorldGenerator(WorldRules.LoadDirectory(DirectoryPath)).Generate(WorldStart.Standard);
        private static readonly PlayerRules PlayerRules = new PlayerRules(File.ReadAllText(Path.Combine(DirectoryPath, "Positions.txt")));

        // Die Vereine der obersten Liga von England in der Standardwelt (V16).
        internal static int[] TopLeagueTeams()
        {
            var tables = World.Tables;
            var nation = tables.Nations.First(n => n.Code == "EN");
            var league = tables.Competitions.First(c => c.NationId == nation.Id && c.Tier == 1 && c.Format == CompetitionFormat.DoubleRoundRobin);
            return league.ClubIds.Select(club => tables.Teams.First(t => t.ClubId == club && !t.Reserve).Id).ToArray();
        }

        internal static MatchSide Side(int teamId) => LineupBuilder.ForTeam(World, teamId, Rules.Tactics);

        // Mannschaft aus Referenzspielern (V15) in einer Formation, mit Ersatzbank.
        internal static MatchSide Reference(int teamId, string formation = "4-4-2", TeamInstructions instructions = default,
            Func<int, PlayerProfile, PlayerProfile>? change = null, bool aiCoach = false)
        {
            var shape = Rules.Tactics.Formation(formation);
            var squad = new List<MatchSquadPlayer>();
            for (int slot = 0; slot < FormationShape.Slots; slot++)
            {
                var profile = PlayerProfile.Reference(shape.Positions[slot], PlayerRules);
                squad.Add(new MatchSquadPlayer(teamId * 100 + slot, change?.Invoke(slot, profile) ?? profile));
            }
            for (int slot = 0; slot < 7; slot++)
                squad.Add(new MatchSquadPlayer(teamId * 100 + 20 + slot, PlayerProfile.Reference(shape.Positions[slot == 0 ? 0 : slot * 10 / 7 + 1], PlayerRules)));
            var roles = shape.Positions.Select(position => Rules.Tactics.DefaultRole(position)).ToArray();
            return new MatchSide(teamId, shape, roles, instructions, squad, aiCoach, Rules.Tactics);
        }

        // Referenzspieler einer Position, zum Beispiel für einen Einsatz auf fremdem Platz.
        internal static PlayerProfile Profile(Position position) => PlayerProfile.Reference(position, PlayerRules);

        // Partie zweier Referenzmannschaften ohne Publikum und Anreise, noch nicht gespielt.
        internal static MatchEngine Engine(ulong seed, MatchSide? home = null, MatchSide? away = null, PitchState pitch = PitchState.Dry,
            bool needsWinner = false, IReadOnlyList<MatchCommand>? commands = null, int crowd = 0, int travel = 0) =>
            new MatchEngine(Rules, new MatchInput(seed, home ?? Reference(1), away ?? Reference(2), pitch, needsWinner, crowd, travel, commands));

        // Leeres Feld in der genannten Minute. Die Spieler kommen einzeln mit ScenePlayer zurück.
        internal static MatchEngine Scene(ulong seed, MatchSide? home = null, MatchSide? away = null, int minute = 20,
            PitchState pitch = PitchState.Dry)
        {
            var engine = Engine(seed, home, away, pitch);
            engine.SceneClear(minute, false);
            return engine;
        }

        // Setzt ein Attribut bei allen Spielern, die es haben.
        internal static Func<int, PlayerProfile, PlayerProfile> All(PlayerAttribute attribute, int value) =>
            (slot, profile) => profile.HasAttribute(attribute) ? profile.With(attribute, value) : profile;

        // Setzt ein Attribut bei einem Spieler der Startelf.
        internal static Func<int, PlayerProfile, PlayerProfile> One(int player, PlayerAttribute attribute, int value) =>
            (slot, profile) => slot == player ? profile.With(attribute, value) : profile;

        internal static Actor Player(MatchEngine engine, int side, int slot) => engine.Actors[side * FormationShape.Slots + slot];

        // Gibt dem Spieler eine Aktion vor. Er entscheidet in dieser Szene nicht neu.
        internal static void Force(MatchEngine engine, Actor actor, PlanKind plan, int x, int y, PassKind pass = PassKind.Flat)
        {
            (actor.Plan, actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass, actor.PlanTick) = (plan, x, y, -1, pass, engine.Tick);
            actor.NextDecision = engine.Tick + 400;
            actor.Watch(x, y);
        }

        // Ein Spieler, der nur dasteht: Er entscheidet nicht und greift nicht an. Orte in Dezimetern.
        internal static Actor Statue(MatchEngine engine, int side, int slot, int x, int y)
        {
            engine.ScenePlayer(side, slot, x, y);
            var actor = Player(engine, side, slot);
            (actor.NextDecision, actor.NextTackle) = (engine.Tick + 4000, engine.Tick + 4000);
            return actor;
        }

        // Alle 22 Spieler auf dem Feld, das Spiel ruht in der genannten Minute.
        internal static MatchEngine Full(ulong seed, MatchSide? home = null, MatchSide? away = null, int minute = 20,
            PitchState pitch = PitchState.Dry, int crowd = 0, int travel = 0)
        {
            var engine = Engine(seed, home, away, pitch, crowd: crowd, travel: travel);
            engine.SceneClear(minute, true);
            return engine;
        }

        internal static int Count(this MatchEngine engine, MatchEventType type, int side = -1, int from = 0)
        {
            int count = 0;
            for (int i = from; i < engine.Events.Count; i++)
                if (engine.Events[i].Type == type && (side < 0 || engine.Events[i].Side == side)) count++;
            return count;
        }

        // Acht ganze Partien der obersten Liga mit KI-Trainern, einmal gerechnet und von mehreren Tests gelesen.
        private static readonly Lazy<MatchEngine[]> sample = new Lazy<MatchEngine[]>(() =>
        {
            var teams = TopLeagueTeams();
            var games = new MatchEngine[8];
            System.Threading.Tasks.Parallel.For(0, games.Length, g => games[g] = Play(500 + (ulong)g, Side(teams[2 * g]), Side(teams[2 * g + 1])));
            return games;
        });

        internal static MatchEngine[] Sample => sample.Value;

        // 24 Pokalpartien zweier gleich starker Referenzmannschaften, die einen Sieger brauchen.
        private static readonly Lazy<MatchEngine[]> cup = new Lazy<MatchEngine[]>(() =>
        {
            var games = new MatchEngine[24];
            System.Threading.Tasks.Parallel.For(0, games.Length, g =>
            {
                games[g] = Engine(100 + (ulong)g, needsWinner: true);
                games[g].Run();
            });
            return games;
        });

        internal static MatchEngine[] Cup => cup.Value;

        internal static MatchEngine Play(ulong seed, MatchSide home, MatchSide away, bool needsWinner = false, PitchState pitch = PitchState.Dry,
            IReadOnlyList<MatchCommand>? commands = null)
        {
            var engine = new MatchEngine(Rules, new MatchInput(seed, home, away, pitch, needsWinner, 700, 150, commands));
            engine.Run();
            return engine;
        }
    }
}
