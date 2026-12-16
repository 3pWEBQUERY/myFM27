using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Records
{
    public sealed class CareerRecordsTests
    {
        private static byte[] Write(CareerRecords records)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            records.Write(writer);
            return stream.ToArray();
        }

        private static CareerRecords Read(byte[] bytes)
        {
            using var reader = new BinaryReader(new MemoryStream(bytes));
            var records = CareerRecords.Read(reader);
            records.Validate(5, 3, 2);
            return records;
        }

        private static CareerRecords Sample()
        {
            var records = CareerRecords.Empty;
            records.SetCoach(5, 2, 12, 7380);
            records.AddTransfer(0, 3, 0, 1, 0);
            records.AddTransfer(81, 3, 1, 2, 75_000);
            int first = records.AddMatch(10, 1, 1, 3, 1, 0, 451UL);
            int second = records.AddMatch(90, 2, 1, 2, 2, 1, ulong.MaxValue);
            records.AddEvent(first, 120, 1, 3, RecordedAction.Pass, 4400, 3900, RecordedResult.Success);
            records.AddEvent(second, 71000, 2, 3, RecordedAction.Shot, 9890, 3420, RecordedResult.Goal);
            records.AddMessage(81, 2, 17, 3);
            return records;
        }

        [Test]
        public void BinaryRoundTripPreservesReferencesAndClubHistory()
        {
            var records = Sample();
            var bytes = Write(records);
            Assert.That(bytes.Length, Is.EqualTo(17 + 2 * 24 + 2 * 28 + 2 * 22 + 14 + 13));
            var loaded = Read(bytes);
            Assert.That(Write(loaded), Is.EqualTo(bytes));
            Assert.That(loaded.CoachId, Is.EqualTo(5));
            Assert.That(loaded.Coach, Is.EqualTo((5, 2, (byte)12, 7380)));
            Assert.That(loaded.Transfers, Is.EqualTo(records.Transfers));
            Assert.That(loaded.Matches, Is.EqualTo(records.Matches));
            Assert.That(loaded.Events, Is.EqualTo(records.Events));
            Assert.That(loaded.Messages, Is.EqualTo(records.Messages));
            var history = loaded.HistoryFor(2);
            Assert.That(history.Transfers.Single().Fee, Is.EqualTo(75_000));
            Assert.That(history.Matches.Single().Id, Is.EqualTo(2));
            Assert.That(history.Events.Single().MatchId, Is.EqualTo(2));
            Assert.That(history.Messages.Single().TemplateId, Is.EqualTo(17));
            Assert.That(loaded.HistoryFor(1).Transfers.Count(), Is.EqualTo(2));
            Assert.That(loaded.AddMatch(93, 1, 3, 1, 0, 0, 888UL), Is.EqualTo(3));
            Assert.That(records.Matches.Count, Is.EqualTo(2));
        }

        [Test]
        public void ClubQueryCannotAlterRecordsAndOnlyReturnsRelatedEntries()
        {
            var records = Sample();
            Assert.Throws<NotSupportedException>(() => ((System.Collections.IList)records.Events).Clear());
            var third = records.HistoryFor(3);
            Assert.That(third.Matches.Single().Id, Is.EqualTo(1));
            Assert.That(third.Transfers, Is.Empty);
            Assert.That(third.Events, Is.Empty);
            Assert.That(third.Messages, Is.Empty);
            Assert.Throws<ArgumentOutOfRangeException>(() => records.HistoryFor(0));
        }

        [Test]
        public void ANewWorldDoesNotShareMutableStateOrInventHistoricalEntries()
        {
            var records = CareerRecords.Empty;
            records.SetCoach(4, 0, 1, 0);
            records.AddTransfer(0, 1, 2, 0, 0);
            Assert.DoesNotThrow(() => records.Validate(5, 3, 2));
            var blank = Read(Write(CareerRecords.Empty));
            Assert.That(blank.CoachId, Is.Null);
            Assert.That(blank.Transfers, Is.Empty);
            Assert.That(blank.Matches, Is.Empty);
            Assert.That(blank.Events, Is.Empty);
            Assert.That(blank.Messages, Is.Empty);
        }

        [Test]
        public void RejectsUnknownIdsAndImpossibleRecords()
        {
            var cases = new Action<CareerRecords>[]
            {
                r => r.AddTransfer(-1, 3, 1, 2, 0),
                r => r.AddTransfer(3, 0, 1, 2, 0),
                r => r.AddTransfer(3, 1, 1, 1, 0),
                r => r.AddTransfer(3, 1, 1, 2, -10),
                r => r.AddTransfer(3, 1, 0, 2, 10),
                r => r.AddMatch(3, 3, 1, 2, 0, 0, 0),
                r => r.AddMatch(3, 2, 0, 2, 0, 0, 0),
                r => r.AddMatch(3, 2, 2, 2, 0, 0, 0),
                r => r.AddEvent(3, 1, 1, 2, RecordedAction.Run, 500, 40, RecordedResult.Success),
                r => r.AddEvent(1, 1, 2, 2, RecordedAction.Run, 500, 40, RecordedResult.Success),
                r => r.AddEvent(1, 1, 1, 6, RecordedAction.Run, 500, 40, RecordedResult.Success),
                r => r.AddEvent(1, -1, 1, 2, RecordedAction.Run, 500, 40, RecordedResult.Success),
                r => r.AddEvent(1, 1, 1, 2, RecordedAction.Run, 10501, 40, RecordedResult.Success),
                r => r.AddEvent(1, 1, 1, 2, (RecordedAction)99, 500, 40, RecordedResult.Success),
                r => r.AddEvent(1, 1, 1, 2, RecordedAction.Run, 500, 40, (RecordedResult)99),
                r => r.AddMessage(3, 4, 2, 1),
                r => r.AddMessage(3, 1, 0, 1),
                r => r.AddMessage(3, 1, 2, 6),
                r => r.SetCoach(6, 2, 1, 0),
                r => r.SetCoach(4, 2, 101, 0),
                r => r.SetCoach(4, 2, 1, -1)
            };
            for (int i = 0; i < cases.Length; i++)
            {
                var records = Sample();
                cases[i](records);
                Assert.Throws<InvalidDataException>(() => Read(Write(records)), $"Fall {i}");
            }
        }

        [Test]
        public void InvalidCountsMarkersAndTruncationsCannotBeLoaded()
        {
            var bytes = Write(CareerRecords.Empty);
            Array.Fill(bytes, (byte)0xff, 0, 4);
            Assert.Throws<InvalidDataException>(() => Read(bytes));
            bytes[3] = 0x7f;
            Assert.Throws<InvalidDataException>(() => Read(bytes));
            bytes = Write(CareerRecords.Empty);
            bytes[^1] = 2;
            Assert.Throws<InvalidDataException>(() => Read(bytes));
            bytes = Write(Sample());
            for (int i = 0; i < bytes.Length; i++)
                Assert.Throws<InvalidDataException>(() => Read(bytes[..i]), $"Kürzung auf {i} Bytes");
        }
    }
}
