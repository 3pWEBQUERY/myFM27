using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class PlayerProfileTests
    {
        private static string RuleData => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt"));
        private readonly PlayerRules rules = new PlayerRules(RuleData);

        private PlayerProfile Generate(Position position = Position.CentralMidfield,
            int ability = 115, int age = 23, ulong seed = 141)
            => PlayerProfile.Generate(new SimulationRandom(seed), position, ability, age, rules);

        private static byte[] Save(PlayerProfile profile)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            profile.Write(writer);
            return stream.ToArray();
        }

        private static PlayerProfile Load(byte[] data)
        {
            using var reader = new BinaryReader(new MemoryStream(data));
            var profile = PlayerProfile.Read(reader);
            Assert.That(reader.BaseStream.Position, Is.EqualTo(data.Length));
            return profile;
        }

        [Test]
        public void PositionSettingsArePerWorldAndIndependentOfRowOrder()
        {
            var original = RuleData;
            var row = "LeftBack|179|78|LeftWingBack|LeftMidfield|Tackling|Pace|Stamina";
            var custom = new PlayerRules(original.Replace(row, "LeftBack|180|100|RightBack|LeftWing|Finishing|Pace|Stamina"));
            var reordered = new PlayerRules(string.Join("\r\n", original.Split('\n').Reverse().Select(line => line.Trim())));
            var baseline = Generate(Position.LeftBack);
            var changed = PlayerProfile.Generate(new SimulationRandom(141), Position.LeftBack, 115, 23, custom);
            Assert.That(changed.HeightCm, Is.EqualTo(baseline.HeightCm + 1));
            Assert.That(changed.StrongFoot, Is.EqualTo(Foot.Left));
            Assert.That(changed.Suitability(Position.RightBack), Is.EqualTo(PositionSuitability.Competent));
            Assert.That(changed.Suitability(Position.LeftWing), Is.EqualTo(PositionSuitability.Limited));
            Assert.That(changed.Attribute(PlayerAttribute.Finishing), Is.GreaterThan(baseline.Attribute(PlayerAttribute.Finishing)));
            var replay = PlayerProfile.Generate(new SimulationRandom(141), Position.LeftBack, 115, 23, reordered);
            Assert.That(Save(replay), Is.EqualTo(Save(baseline)));
            Assert.That(Save(Generate(Position.LeftBack)), Is.EqualTo(Save(baseline)));
        }

        [TestCase("LeftBack|179", "Undefined|179")]
        [TestCase("LeftBack|179", "1|179")]
        [TestCase("LeftBack|179", "LeftBack|165")]
        [TestCase("LeftBack|179", "LeftBack|211")]
        [TestCase("LeftBack|179", "LeftBack|a")]
        [TestCase("LeftBack|179|78", "LeftBack|179|101")]
        [TestCase("LeftBack|179|78", "LeftBack|179|-1")]
        [TestCase("LeftWingBack|LeftMidfield", "LeftBack|LeftMidfield")]
        [TestCase("LeftWingBack|LeftMidfield", "LeftWingBack|LeftWingBack")]
        [TestCase("LeftWingBack|LeftMidfield", "Goalkeeper|LeftMidfield")]
        [TestCase("Goalkeeper|Goalkeeper", "Goalkeeper|RightBack")]
        [TestCase("Tackling|Pace", "Tackling|Reflexes")]
        [TestCase("Tackling|Pace", "Tackling|Tackling")]
        [TestCase("Tackling|Pace", "Tackling|Unknown")]
        [TestCase("Handling|Reflexes", "Handling|Passing")]
        [TestCase("Handling|Reflexes", "Reflexes")]
        public void InvalidPositionSettingsAreRejected(string from, string to)
        {
            Assert.Throws<FormatException>(() => new PlayerRules(RuleData.Replace(from, to)));
        }

        [Test]
        public void AllFifteenPositionRowsAreRequiredExactlyOnce()
        {
            var text = RuleData;
            var striker = text.Split('\n').Single(line => line.StartsWith("Striker|", StringComparison.Ordinal));
            Assert.Throws<ArgumentNullException>(() => new PlayerRules(null!));
            Assert.Throws<FormatException>(() => new PlayerRules(""));
            Assert.Throws<FormatException>(() => new PlayerRules(text.Replace(striker, "")));
            Assert.Throws<FormatException>(() => new PlayerRules(text + "\n" + striker));
        }

        [Test]
        public void OutfieldAndGoalkeeperShareOnlyMentalAndPhysicalAttributes()
        {
            var keeper = Generate(Position.Goalkeeper);
            var outfield = Generate();
            var attributes = Enum.GetValues<PlayerAttribute>();
            Assert.That(attributes, Has.Length.EqualTo(51));
            Assert.That(attributes.Count(outfield.HasAttribute), Is.EqualTo(38));
            Assert.That(attributes.Count(keeper.HasAttribute), Is.EqualTo(13 + 14 + 10));
            Assert.That(attributes.Where(keeper.HasAttribute).Where(outfield.HasAttribute),
                Is.EqualTo(attributes[(int)PlayerAttribute.Anticipation..((int)PlayerAttribute.SprintRecovery + 1)]));
            Assert.Throws<InvalidOperationException>(() => keeper.Attribute(PlayerAttribute.Corners));
            Assert.Throws<InvalidOperationException>(() => outfield.Attribute(PlayerAttribute.Reflexes));
            Assert.Throws<ArgumentOutOfRangeException>(() => outfield.Attribute((PlayerAttribute)255));
        }

        [Test]
        public void AllPositionsReceiveValidSkillsAndFourLevelsOfSuitability()
        {
            var positions = Enum.GetValues<Position>();
            Assert.That(positions, Has.Length.EqualTo(15));
            Assert.That(Enum.GetValues<PositionSuitability>(), Has.Length.EqualTo(4));
            Assert.That(Enum.GetValues<HiddenTrait>(), Has.Length.EqualTo(12));
            foreach (var position in positions)
            {
                var profile = Generate(position);
                Assert.That(profile.PrimaryPosition, Is.EqualTo(position));
                Assert.That(profile.Suitability(position), Is.EqualTo(PositionSuitability.Natural));
                Assert.That(positions.Select(profile.Suitability), Is.All.InRange(PositionSuitability.Unfamiliar, PositionSuitability.Natural));
                var visible = Enum.GetValues<PlayerAttribute>().Where(profile.HasAttribute);
                Assert.That(visible.Select(profile.Attribute), Is.All.InRange(1, 20));
                Assert.That(Enum.GetValues<HiddenTrait>().Select(profile.Trait), Is.All.InRange(1, 20));
                Assert.That(Save(Load(Save(profile))), Is.EqualTo(Save(profile)));
            }
            var leftBack = Generate(Position.LeftBack);
            Assert.That(leftBack.Suitability(Position.LeftWingBack), Is.EqualTo(PositionSuitability.Competent));
            Assert.That(leftBack.Suitability(Position.Striker), Is.EqualTo(PositionSuitability.Unfamiliar));
            Assert.Throws<ArgumentOutOfRangeException>(() => leftBack.Suitability((Position)255));
            Assert.Throws<ArgumentOutOfRangeException>(() => leftBack.Trait((HiddenTrait)255));
        }

        [Test]
        public void OnlyUncertainStaffEstimatesArePublic()
        {
            var members = typeof(PlayerProfile).GetMembers().Select(member => member.Name);
            Assert.That(members, Has.None.EqualTo("Ability"));
            Assert.That(members, Has.None.EqualTo("Potential"));
            Assert.That(members, Has.None.EqualTo("Trait"));
            Assert.That(typeof(HiddenTrait).IsPublic, Is.False);
            foreach (var property in typeof(PlayerProfile).GetProperties())
            {
                Assert.That(property.CanWrite, Is.False, property.Name);
                Assert.That(property.PropertyType.IsArray, Is.False, property.Name);
            }
            for (int value = 1; value <= 200; value++)
            {
                var profile = Generate(ability: value);
                Assert.That(profile.Ability, Is.EqualTo(value));
                Assert.That(profile.Potential, Is.InRange(value, 200));
                AssertEstimate(profile.AbilityEstimate, value);
                AssertEstimate(profile.PotentialEstimate, profile.Potential);
            }
        }

        private static void AssertEstimate(StaffEstimate estimate, int value)
        {
            Assert.That(estimate.Minimum, Is.InRange(1, value));
            Assert.That(estimate.Maximum, Is.InRange(value, 200));
            Assert.That(estimate.Maximum, Is.GreaterThan(estimate.Minimum));
        }

        [Test]
        public void StrengthAgeAndPositionShapeComparablePlayers()
        {
            var top = Generate(ability: 200);
            var beginner = Generate(ability: 1);
            var visible = Enum.GetValues<PlayerAttribute>().Where(top.HasAttribute).ToArray();
            Assert.That(visible.Select(top.Attribute), Is.All.InRange(1, 20));
            Assert.That(visible.Select(beginner.Attribute), Is.All.InRange(1, 20));
            Assert.That(visible.Average(top.Attribute), Is.GreaterThan(visible.Average(beginner.Attribute)));
            Assert.That(Generate(age: 16).Potential, Is.GreaterThan(Generate(age: 42).Potential));
            var defender = Generate(Position.CentreBack);
            var striker = Generate(Position.Striker);
            Assert.That(defender.Attribute(PlayerAttribute.Tackling), Is.GreaterThan(striker.Attribute(PlayerAttribute.Tackling)));
            Assert.That(striker.Attribute(PlayerAttribute.Finishing), Is.GreaterThan(defender.Attribute(PlayerAttribute.Finishing)));
        }

        [Test]
        public void StartingHealthAndBodyRemainPlausible()
        {
            var samples = Enumerable.Range(0, 300).Select(i => Generate((Position)(i % 15), seed: (ulong)i)).ToArray();
            Assert.That(samples.Select(p => p.StrongFoot).Distinct(), Is.EquivalentTo(new[] { Foot.Left, Foot.Right }));
            Assert.That(samples.Select(p => p.WeakFootSkill), Is.All.InRange(1, 20));
            Assert.That(samples.Select(p => p.HeightCm), Is.All.InRange(150, 220));
            Assert.That(samples.Select(p => p.WeightKg), Is.All.InRange(45, 130));
            Assert.That(samples.Select(p => p.JumpReachCm - p.HeightCm), Is.All.InRange(20, 100));
            Assert.That(samples.Select(p => p.Condition), Is.All.InRange(0, 100));
            Assert.That(samples.Select(p => p.MatchSharpness), Is.All.InRange(0, 100));
            Assert.That(samples.Select(p => p.AccumulatedFatigue), Is.All.InRange(0, 100));
            Assert.That(samples.Select(p => p.InjuryRisk), Is.All.InRange(0, 100));
            Assert.That(samples.Select(p => p.Morale), Is.All.InRange(0, 100));
        }

        [Test]
        public void FormIsEmptyUntilPlayedThenRetainsTheTenNewestRatingsAcrossSaveAndLoad()
        {
            var start = Generate();
            var current = start;
            for (int rating = 60; rating <= 71; rating++)
                current = current.WithMatchRating(rating);
            var restored = Load(Save(current));
            Assert.That(start.FormCount, Is.Zero);
            Assert.That(restored.FormCount, Is.EqualTo(10));
            Assert.That(Enumerable.Range(0, 10).Select(restored.MatchRatingTenths),
                Is.EqualTo(new[] { 71, 70, 69, 68, 67, 66, 65, 64, 63, 62 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => restored.MatchRatingTenths(10));
            Assert.Throws<ArgumentOutOfRangeException>(() => restored.MatchRatingTenths(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => start.MatchRatingTenths(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => start.WithMatchRating(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => start.WithMatchRating(101));
        }

        [Test]
        public void SameSeedGivesSameCompactPayloadAndDifferentSeedsVary()
        {
            var payload = Save(Generate());
            Assert.That(payload.Length, Is.EqualTo(101));
            Assert.That(Save(Generate()), Is.EqualTo(payload));
            Assert.That(Save(Generate(seed: 142)), Is.Not.EqualTo(payload));
        }

        [Test]
        public void AllStartingAgesAndAbilityValuesRoundTripInAllPositions()
        {
            var rng = new SimulationRandom(7);
            using var buffer = new MemoryStream();
            using var writer = new BinaryWriter(buffer);
            int count = 0;
            foreach (var position in Enum.GetValues<Position>())
            {
                for (int age = 16; age <= 42; age++)
                for (int ability = 1; ability <= 200; ability++)
                {
                    PlayerProfile.Generate(rng, position, ability, age, rules).Write(writer);
                    count++;
                }
            }
            Assert.That(count, Is.EqualTo(81000));
            Assert.That(buffer.Length, Is.EqualTo(101L * count));
            buffer.Position = 0;
            using var reader = new BinaryReader(buffer);
            using var restored = new MemoryStream();
            using var copy = new BinaryWriter(restored);
            for (int i = 0; i < count; i++)
                PlayerProfile.Read(reader).Write(copy);
            Assert.That(restored.Length, Is.EqualTo(buffer.Length));
            var original = buffer.GetBuffer().AsSpan(0, (int)buffer.Length);
            Assert.That(original.SequenceEqual(restored.GetBuffer().AsSpan(0, (int)restored.Length)), Is.True);
            TestContext.Progress.WriteLine($"{count} Spielerprofile, {buffer.Length} Bytes unkomprimiert, nach dem Laden bytegleich.");
        }

        [Test]
        public void GenerationRejectsInvalidInputsBeforeAdvancingTheRandomStream()
        {
            var rng = new SimulationRandom(42);
            var state = rng.State;
            Assert.Throws<ArgumentNullException>(() => PlayerProfile.Generate(null!, Position.LeftBack, 100, 23, rules));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerProfile.Generate(rng, (Position)15, 100, 23, rules));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerProfile.Generate(rng, Position.LeftBack, 0, 23, rules));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerProfile.Generate(rng, Position.LeftBack, 201, 23, rules));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerProfile.Generate(rng, Position.LeftBack, 100, 15, rules));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerProfile.Generate(rng, Position.LeftBack, 100, 43, rules));
            Assert.Throws<ArgumentNullException>(() => PlayerProfile.Generate(rng, Position.LeftBack, 100, 23, null!));
            Assert.That(rng.State, Is.EqualTo(state));
        }

        [Test]
        public void InvalidBytesTruncationAndInconsistentDerivedStateAreRejected()
        {
            var payload = Save(Generate());
            for (int index = 0; index < payload.Length; index++)
            {
                var invalid = (byte[])payload.Clone();
                invalid[index] = byte.MaxValue;
                Assert.Throws<InvalidDataException>(() => Load(invalid), $"Byte {index}");
                Assert.Throws<InvalidDataException>(() => Load(payload[..index]), $"Länge {index}");
            }
            var lowerPotential = (byte[])payload.Clone();
            lowerPotential[2] = (byte)(lowerPotential[1] - 1);
            Assert.Throws<InvalidDataException>(() => Load(lowerPotential));
            var changedPosition = (byte[])payload.Clone();
            changedPosition[0] = (byte)Position.Goalkeeper;
            Assert.Throws<InvalidDataException>(() => Load(changedPosition));
            var gap = (byte[])payload.Clone();
            gap[^1] = 70;
            Assert.Throws<InvalidDataException>(() => Load(gap));
        }
    }
}
