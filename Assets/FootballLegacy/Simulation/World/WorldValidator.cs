using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace FootballLegacy.Simulation
{
    internal static class WorldValidator
    {
        private static void Require(bool valid, string reason)
        {
            if (!valid) throw new InvalidDataException(reason);
        }

        internal static void Check(World world, WorldRules rules, NameBlocklist blocklist, CancellationToken token = default)
        {
            void Name(string value)
            {
                Require(!string.IsNullOrWhiteSpace(value) && value.Length <= 128 && value.Any(char.IsLetter)
                    && !value.Any(char.IsControl) && !blocklist.Contains(value), "Unzulässiger Name in der Spielwelt.");
            }

            bool NationId(int id) => id > 0 && id <= world.Nations.Count;
            bool ClubId(int id) => id > 0 && id <= world.Clubs.Count;
            Require(world.Nations.Count == rules.Countries.Length && world.Clubs.Count == rules.ClubCount &&
                world.Persons.Count == rules.PersonCount(world.Size), "Ungültiger Weltumfang.");
            Require(world.Season.StartYear == world.Season.Day.Year || world.Season.StartYear == world.Season.Day.Year - 1,
                "Ungültiges Saisonjahr.");
            foreach (var n in world.Nations)
                Require(NationId(n.Id) && world.Nations[n.Id-1] == n && n.Code == rules.Countries[n.Id-1].Code,
                    "Ungültige Startnation.");

            var clubNames = new HashSet<(int, string)>();
            var nicknames = new HashSet<(int, string)>();
            var colours = new HashSet<(int, uint, uint)>();
            var stadiums = new HashSet<int>();
            foreach (var club in world.Clubs)
            {
                Require(ClubId(club.Id) && world.Club(club.Id) == club && NationId(club.NationId), "Ungültiger Vereinsbezug.");
                Name(club.Name);
                Name(club.Nickname);
                Name(club.Place);
                Name(club.Stadium.Name);
                Require(clubNames.Add((club.NationId, NameBlocklist.Fingerprint(club.Name))), "Doppelter Vereinsname.");
                Require(nicknames.Add((club.NationId, NameBlocklist.Fingerprint(club.Nickname))), "Doppelter Spitzname.");
                Require(colours.Add((club.NationId, club.Design.PrimaryColor, club.Design.SecondaryColor)),
                    "Doppeltes Farbpaar.");
                Require(ClubId(club.RivalId) && club.RivalId != club.Id && world.Club(club.RivalId).NationId == club.NationId
                    && world.Club(club.RivalId).RivalId == club.Id, "Ungültige Rivalität.");
                Require(club.Founded > 0 && club.Founded <= world.Season.StartYear && club.Fans > 0 &&
                    club.Philosophy <= Philosophy.Defence && club.FinancialPower >= 1 && club.FinancialPower <= 100 &&
                    club.Infrastructure >= 1 && club.Infrastructure <= 20 && club.Stadium.Capacity > 0 &&
                    club.Stadium.Id > 0 && stadiums.Add(club.Stadium.Id), "Ungültige Vereinsdaten.");
            }

            foreach (var competition in world.Competitions) Name(competition.Name);
            CheckCompetitions(world, rules);
            var squad = new bool[world.Persons.Count + 1];
            var teams = new HashSet<(int, bool)>();
            foreach (var team in world.Teams)
            {
                Require(team.Id > 0 && team.Id <= world.Teams.Count && world.Team(team.Id) == team &&
                    ClubId(team.ClubId) && teams.Add((team.ClubId, team.Reserve)), "Doppelte oder ungültige Mannschaft.");
                var template = team.Reserve ? rules.Reserve : rules.First;
                Require(team.PlayerIds.Count == template.Length, "Unvollständiger Kader.");
                var positions = new int[(int)Position.Striker+1];
                foreach (int playerId in team.PlayerIds)
                {
                    Require(playerId > 0 && playerId <= world.Persons.Count && !squad[playerId], "Doppelte oder ungültige Spieler-ID.");
                    var p = world.Person(playerId);
                    Require(p.Job == Occupation.Player && p.Profile != null && p.ClubId == team.ClubId, "Falsche Kaderzuordnung.");
                    squad[playerId] = true;
                    positions[(int)p.Profile.PrimaryPosition]++;
                }
                foreach (var position in template)
                    Require(--positions[(int)position] >= 0, "Fehlende Kaderposition.");
            }

            var staff = new int[world.Clubs.Count+1];
            foreach (var p in world.Persons)
            {
                if ((p.Id & 255) == 0) token.ThrowIfCancellationRequested();
                Require(p.Id > 0 && p.Id <= world.Persons.Count && world.Person(p.Id) == p && NationId(p.NationId),
                    "Ungültige Personen-ID.");
                Name(p.Name);
                bool player = p.Job == Occupation.Player;
                Require(p.Job <= Occupation.Journalist && player == (p.Profile != null) && p.Age >= 16 &&
                    p.Age <= (player ? 42 : 85), "Ungültige Personendaten.");
                if (p.ClubId == 0)
                    Require(p.Contract.AnnualSalary == 0 && p.Contract.EndYear == 0, "Vertrag ohne Verein.");
                else
                {
                    Require(ClubId(p.ClubId) && p.Contract.AnnualSalary > 0 && p.Contract.EndYear > world.Season.StartYear,
                        "Ungültiger Vertrag.");
                    if (player) Require(squad[p.Id], "Vertragsspieler fehlt im Kader.");
                    else
                    {
                        Require(p.Job == Occupation.Coach || p.Job == Occupation.Scout || p.Job == Occupation.Doctor,
                            "Ungültige Stabsfunktion.");
                        staff[p.ClubId]++;
                    }
                }
            }
            Require(staff.Skip(1).All(count => count == rules.Staff.Length), "Unvollständiger Stab.");
            var history = world.Records;
            history.Validate(world.Persons.Count, world.Clubs.Count, world.Competitions.Count);
            if (history.CoachId is int coach) Require(world.Person(coach).Job == Occupation.Coach, "Ungültiges Trainerprofil.");
            Require(history.Events.All(e => world.Person(e.PlayerId).Job == Occupation.Player) &&
                history.Transfers.All(t => world.Person(t.PlayerId).Job == Occupation.Player), "Spielerbezug fehlt.");
        }

        private static void CheckCompetitions(World world, WorldRules rules)
        {
            foreach (var nation in world.Nations)
            {
                var home = world.Clubs.Where(c => c.NationId == nation.Id).Select(c => c.Id).ToHashSet();
                var entries = world.Competitions.Where(c => c.NationId == nation.Id).OrderBy(c => c.Tier).ToArray();
                Require(entries.Length == 3, "Zwei Ligen und ein Pokal sind erforderlich.");
                var divisions = rules.Countries[nation.Id-1].Divisions;
                for (int tier = 0; tier <= 2; tier++)
                {
                    var c = entries[tier];
                    Require(c.Id > 0 && c.Id <= world.Competitions.Count && world.Competitions[c.Id-1] == c &&
                        c.Tier == tier, "Ungültige Wettbewerbs-ID oder Stufe.");
                    if (tier == 0)
                        Require(c.Format == rules.CupFormat && c.ClubIds.Count == home.Count && home.SetEquals(c.ClubIds),
                            "Ungültiger Pokal oder fehlende Teilnehmer.");
                    else
                        Require(c.Format == rules.LeagueFormat && c.ClubIds.Count == divisions[tier-1].Clubs &&
                            c.ClubIds.All(home.Remove), "Ungültige Liga oder doppelte Teilnehmer.");
                }
                Require(home.Count == 0, "Verein ohne Liga.");
            }
        }
    }
}
