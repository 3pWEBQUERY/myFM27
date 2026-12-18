using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace FootballLegacy.Simulation
{
    public enum Occupation : byte { Player, Coach, Scout, Doctor, Agent, Referee, Journalist }
    public enum Philosophy : byte { Academy, Possession, HighPress, Counter, Defence }
    public enum CompetitionFormat : byte { DoubleRoundRobin, Knockout }
    public enum DatabaseSize : byte { Small, Medium, Large }

    public sealed class WorldStart
    {
        public static WorldStart Standard { get; } = new WorldStart(0x464c2d45312d3031UL, true);
        public static WorldStart New(ulong seed) => new WorldStart(seed, false);

        public ulong Seed { get; }
        public bool IsStandard { get; }
        private WorldStart(ulong seed, bool standard) => (Seed, IsStandard) = (seed, standard);
    }

    public readonly struct Season
    {
        public int StartYear { get; }
        public DateTime Day { get; }
        internal Season(int year, DateTime day) => (StartYear, Day) = (year, day);
    }

    public sealed class Nation
    {
        public int Id { get; }
        public string Code { get; }
        internal Nation(int id, string code) => (Id, Code) = (id, code);
    }

    public sealed class Competition
    {
        public int Id { get; }
        public int NationId { get; }
        public string Name { get; }
        public int Tier { get; }
        public CompetitionFormat Format { get; }
        public IReadOnlyList<int> ClubIds { get; }

        internal Competition(int id, int nationId, string name, int tier, CompetitionFormat format, int[] clubs)
        {
            (Id, NationId, Name, Tier, Format) = (id, nationId, name, tier, format);
            ClubIds = Array.AsReadOnly(clubs);
        }
    }

    public readonly struct Stadium
    {
        public int Id { get; }
        public string Name { get; }
        public int Capacity { get; }
        internal Stadium(int id, string name, int capacity) => (Id, Name, Capacity) = (id, name, capacity);
    }

    public sealed class Club
    {
        public int Id { get; }
        public int NationId { get; }
        public string Name { get; }
        public string Place { get; }
        public string Nickname { get; }
        public int Founded { get; }
        public int RivalId { get; }
        public int Fans { get; }
        public Philosophy Philosophy { get; }
        public int FinancialPower { get; }
        public int Infrastructure { get; }
        public Stadium Stadium { get; }
        public ClubDesign Design { get; }

        internal Club(int id, int nationId, string name, string place, string nickname, int founded, int rivalId,
            int fans, Philosophy philosophy, int financialPower, int infrastructure, Stadium stadium, ClubDesign design)
        {
            (Id, NationId, Name, Place, Nickname) = (id, nationId, name, place, nickname);
            (Founded, RivalId, Fans, Philosophy) = (founded, rivalId, fans, philosophy);
            (FinancialPower, Infrastructure, Stadium, Design) = (financialPower, infrastructure, stadium, design);
        }

        internal Club WithRival(int rivalId) => new Club(Id, NationId, Name, Place, Nickname, Founded, rivalId,
            Fans, Philosophy, FinancialPower, Infrastructure, Stadium, Design);
    }

    public sealed class Team
    {
        public int Id { get; }
        public int ClubId { get; }
        public bool Reserve { get; }
        public IReadOnlyList<int> PlayerIds { get; }

        internal Team(int id, int clubId, bool reserve, int[] players)
        {
            (Id, ClubId, Reserve) = (id, clubId, reserve);
            PlayerIds = Array.AsReadOnly(players);
        }
    }

    // Bestandteil der Person. Vereinslose Personen haben keinen laufenden Vertrag.
    public readonly struct Contract
    {
        public int ClubId { get; }
        public int EndYear { get; }
        public int AnnualSalary { get; }

        internal Contract(int clubId, int endYear, int annualSalary)
            => (ClubId, EndYear, AnnualSalary) = (clubId, endYear, annualSalary);
    }

    public sealed class Person
    {
        public int Id { get; }
        public int NationId { get; }
        public string Name { get; }
        public Occupation Job { get; }
        public int Age { get; }
        public int ClubId => Contract.ClubId;
        public Contract Contract { get; }
        public PlayerProfile Profile { get; }

        internal Person(int id, int nationId, string name, Occupation job, int age, Contract contract, PlayerProfile profile)
        {
            (Id, NationId, Name, Job) = (id, nationId, name, job);
            (Age, Contract, Profile) = (age, contract, profile);
        }
    }

    // Eigentum der Simulation. Einsbasierte, dauerhafte IDs, 0 steht für keine Zuordnung.
    internal sealed class WorldTables
    {
        internal readonly Nation[] Nations;
        internal readonly Competition[] Competitions;
        internal readonly Club[] Clubs;
        internal readonly Team[] Teams;
        internal readonly Person[] Persons;

        internal WorldTables(int nations, int clubs, int persons)
        {
            Nations = new Nation[nations];
            Competitions = new Competition[3 * nations];
            Clubs = new Club[clubs];
            Teams = new Team[2 * clubs];
            Persons = new Person[persons];
        }
    }

    public sealed class World
    {
        internal WorldTables Tables { get; }
        internal SimulationRandom Random { get; }
        internal ulong RandomState => Random.State;
        public ulong Seed => Start.Seed;
        public WorldStart Start { get; }
        public DatabaseSize Size { get; }
        public Season Season { get; }
        public CareerRecords Records { get; }
        public IReadOnlyList<Nation> Nations { get; }
        public IReadOnlyList<Competition> Competitions { get; }
        public IReadOnlyList<Club> Clubs { get; }
        public IReadOnlyList<Team> Teams { get; }
        public IReadOnlyList<Person> Persons { get; }

        internal World(WorldTables tables, WorldStart start, DatabaseSize size, Season season,
            ulong randomState, CareerRecords records)
        {
            (Tables, Start, Size, Season, Records) = (tables, start, size, season, records);
            Random = new SimulationRandom(randomState);
            Nations = Array.AsReadOnly(tables.Nations);
            Competitions = Array.AsReadOnly(tables.Competitions);
            Clubs = Array.AsReadOnly(tables.Clubs);
            Teams = Array.AsReadOnly(tables.Teams);
            Persons = Array.AsReadOnly(tables.Persons);
        }

        public Person Person(int id) => Persons[id - 1];
        public Club Club(int id) => Clubs[id - 1];
        public Team Team(int id) => Teams[id - 1];

        // Der Modellvergleich darf nicht von der DEFLATE-Version des Betriebssystems abhängen.
        public string Fingerprint()
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(WorldSave.Payload(this))).Replace("-", "");
        }
    }
}
