using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Storage
{
    public sealed class LocalSaveTests
    {
        private string directory = null!;

        [SetUp]
        public void CreateIsolatedDirectory()
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root != null && !File.Exists(Path.Combine(root.FullName, "FootballLegacy.sln")))
                root = root.Parent;
            if (root == null) throw new DirectoryNotFoundException("Projektordner fehlt.");
            directory = Path.Combine(root.FullName, "Build", "Tests", "Spielstände " + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TearDown]
        public void CleanUp()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void InitialSaveAndReplacementLeaveOnlyThePublishedFile()
        {
            string path = Path.Combine(directory, "Saison.fls");
            AtomicSaveFile.Write(path, new byte[] { 1, 2, 3 });
            Assert.That(File.ReadAllBytes(path), Is.EqualTo(new byte[] { 1, 2, 3 }));
            AtomicSaveFile.Write(path, new byte[] { 4 });
            Assert.That(File.ReadAllBytes(path), Is.EqualTo(new byte[] { 4 }));
            Assert.That(Directory.GetFiles(directory), Is.EqualTo(new[] { path }));
        }

        [Test]
        public void InterruptionAfterFlushKeepsPreviousSaveReadable()
        {
            string path = Path.Combine(directory, "Saison.fls");
            var original = SaveContainer.Encode(new byte[] { 1 }, 1);
            var next = SaveContainer.Encode(new byte[] { 2 }, 1);
            AtomicSaveFile.Write(path, original);
            var interruption = new IOException("Schreibabbruch vor dem Austausch");
            var error = Assert.Throws<IOException>(() => AtomicSaveFile.Write(path, next, (temp, target) =>
            {
                Assert.That(target, Is.EqualTo(path));
                Assert.That(Path.GetDirectoryName(temp), Is.EqualTo(directory));
                Assert.That(File.ReadAllBytes(temp), Is.EqualTo(next));
                Assert.That(File.ReadAllBytes(target), Is.EqualTo(original));
                throw interruption;
            }));
            Assert.That(error, Is.SameAs(interruption));
            Assert.That(Directory.GetFiles(directory), Is.EqualTo(new[] { path }));
            Assert.That(SaveContainer.Decode(File.ReadAllBytes(path), out _), Is.EqualTo(new byte[] { 1 }));
        }

        [TestCase(AutosaveInterval.Daily, "2028-02-28", "2028-02-29", true)]
        [TestCase(AutosaveInterval.Daily, "2028-02-28", "2028-02-28", false)]
        [TestCase(AutosaveInterval.Weekly, "2023-12-31", "2024-01-01", true)]
        [TestCase(AutosaveInterval.Weekly, "2024-12-31", "2025-01-01", false)]
        [TestCase(AutosaveInterval.Weekly, "2024-01-01", "2024-01-07", false)]
        [TestCase(AutosaveInterval.Weekly, "2024-01-01", "2024-01-08", true)]
        [TestCase(AutosaveInterval.Weekly, "2024-01-02", "2024-01-23", true)]
        [TestCase(AutosaveInterval.Monthly, "2028-02-28", "2028-02-29", false)]
        [TestCase(AutosaveInterval.Monthly, "2028-02-29", "2028-03-01", true)]
        [TestCase(AutosaveInterval.Monthly, "2024-12-31", "2025-01-01", true)]
        [TestCase(AutosaveInterval.Monthly, "2024-01-03", "2025-01-03", true)]
        public void OnlyCrossingTheCalendarBoundaryCreatesOneSnapshot(
            AutosaveInterval interval, DateTime previousDay, DateTime currentDay, bool due)
        {
            int calls = 0;
            var rotation = new AutosaveRotation(directory, 3);
            bool saved = rotation.TrySave(interval, previousDay, currentDay.AddHours(18), () =>
            {
                calls++;
                return new byte[] { 1 };
            });
            Assert.That(saved, Is.EqualTo(due));
            Assert.That(calls, Is.EqualTo(due ? 1 : 0));
            Assert.That(Directory.GetFiles(directory).Length, Is.EqualTo(calls));
        }

        [Test]
        public void RollingBackupsSurviveRestartAndDoNotTouchUnrelatedFiles()
        {
            var day = new DateTime(2028, 1, 1);
            string manual = Path.Combine(directory, "autosave-manuell.fls");
            File.WriteAllBytes(manual, new byte[] { 10 });
            for (byte i = 1; i <= 5; i++)
            {
                var saves = new AutosaveRotation(directory, 2);
                saves.TrySave(AutosaveInterval.Daily, day, day.AddDays(1), () => new[] { i });
                day = day.AddDays(1);
            }
            Assert.That(File.ReadAllBytes(manual), Is.EqualTo(new byte[] { 10 }));
            var values = Directory.GetFiles(directory).SelectMany(File.ReadAllBytes);
            Assert.That(values, Is.EquivalentTo(new byte[] { 4, 5, 10 }));
        }

        [Test]
        public void FailedSnapshotLeavesTheLastSlotIntact()
        {
            var day = new DateTime(2028, 1, 1);
            var saves = new AutosaveRotation(directory, 1);
            saves.TrySave(AutosaveInterval.Daily, day, day.AddDays(1), () => new byte[] { 42 });
            Assert.Throws<IOException>(() => saves.TrySave(AutosaveInterval.Daily, day.AddDays(1),
                day.AddDays(2), () => throw new IOException()));
            Assert.That(File.ReadAllBytes(Directory.GetFiles(directory).Single()), Is.EqualTo(new byte[] { 42 }));
        }

        [Test]
        public void EmptyOutputCannotReplaceTheLastGoodSave()
        {
            string manual = Path.Combine(directory, "Saison.fls");
            AtomicSaveFile.Write(manual, new byte[] { 1 });
            var day = new DateTime(2028, 1, 1);
            var saves = new AutosaveRotation(directory, 1);
            saves.TrySave(AutosaveInterval.Daily, day, day.AddDays(1), () => new byte[] { 42 });
            Assert.Throws<ArgumentException>(() => AtomicSaveFile.Write(manual, Array.Empty<byte>()));
            Assert.Throws<ArgumentException>(() => saves.TrySave(AutosaveInterval.Daily, day.AddDays(1),
                day.AddDays(2), Array.Empty<byte>));
            Assert.That(Directory.GetFiles(directory).SelectMany(File.ReadAllBytes),
                Is.EquivalentTo(new byte[] { 1, 42 }));
        }

        [Test]
        public void InvalidIntervalsAndBackwardsTimeDoNotWrite()
        {
            var day = new DateTime(2028, 1, 1);
            Assert.Throws<ArgumentOutOfRangeException>(() => new AutosaveRotation(directory, 0));
            var saves = new AutosaveRotation(directory, 1);
            Assert.Throws<ArgumentOutOfRangeException>(() => saves.TrySave((AutosaveInterval)30,
                day, day.AddDays(1), () => new byte[] { 3 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => saves.TrySave(AutosaveInterval.Daily,
                day, day.AddDays(-1), () => new byte[] { 3 }));
            Assert.That(Directory.GetFiles(directory), Is.Empty);
        }
    }
}
