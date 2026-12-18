using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Storage
{
    public sealed class SaveContainerTests
    {
        [Test]
        public void PayloadIsCompressedAndCanBeReadWithItsVersion()
        {
            var payload = new byte[4 * 1024 * 1024 + 3];
            for (int i = 0; i < payload.Length; i++) payload[i] = (byte)i;
            var data = SaveContainer.Encode(payload, 257);
            var loaded = SaveContainer.Decode(data, out int version);
            Assert.That(data.Length, Is.LessThan(payload.Length));
            Assert.That(version, Is.EqualTo(257));
            Assert.That(payload.AsSpan().SequenceEqual(loaded), Is.True);
            Assert.That(SaveContainer.Encode(payload, version), Is.EqualTo(data));
        }

        [Test]
        public void EveryByteIsCoveredIncludingVersionAndCompressedStream()
        {
            var encoded = SaveContainer.Encode(new byte[] { 74, 35, 99, 10 }, 1);
            for (int i = 0; i < encoded.Length; i++)
            {
                encoded[i] ^= 0x40;
                Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(encoded, out _), $"Byte {i}");
                encoded[i] ^= 0x40;
            }
        }

        [Test]
        public void RejectsEveryTruncationAndAppendedBytes()
        {
            var encoded = SaveContainer.Encode(new byte[] { 42 }, 1);
            for (int size = 0; size < encoded.Length; size++)
                Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(encoded[..size], out _));
            Array.Resize(ref encoded, encoded.Length + 1);
            Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(encoded, out _));
        }

        [TestCase(0, 0)]
        [TestCase(4, 0)]
        [TestCase(4, -1)]
        [TestCase(8, int.MaxValue)]
        [TestCase(8, -1)]
        [TestCase(8, 2)]
        [TestCase(8, 4)]
        [TestCase(12, -1)]
        [TestCase(12, int.MaxValue)]
        public void RejectsInvalidHeadersEvenWithAnUpdatedDigest(int offset, int value)
        {
            var data = SaveContainer.Encode(new byte[] { 1, 2, 3 }, 1);
            BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(offset), value);
            SHA256.HashData(data.AsSpan(0, data.Length - 32)).CopyTo(data.AsSpan(data.Length - 32));
            Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(data, out _));
        }

        [Test]
        public void DeclaredLengthBeyondTheReachOfThePackedDataIsRejectedBeforeAllocating()
        {
            var data = SaveContainer.Encode(new byte[] { 1, 2, 3 }, 1);
            BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(8), 256 * 1024 * 1024);
            SHA256.HashData(data.AsSpan(0, data.Length - 32)).CopyTo(data.AsSpan(data.Length - 32));
            // Aufwärmen, damit nur die Arbeit des zweiten Aufrufs gezählt wird.
            Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(data, out _));
            long before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<InvalidDataException>(() => SaveContainer.Decode(data, out _));
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.That(data.Length, Is.LessThan(64));
            Assert.That(allocated, Is.LessThan(64 * 1024));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(258)]
        [TestCase(70000)]
        [TestCase(16 * 1024 * 1024)]
        public void ExtremelyCompressiblePayloadStaysReadable(int size)
        {
            var payload = new byte[size];
            var data = SaveContainer.Encode(payload, 1);
            Assert.That(payload.AsSpan().SequenceEqual(SaveContainer.Decode(data, out _)), Is.True);
            TestContext.Out.WriteLine($"{size} Bytes Nullen, gepackt {data.Length - 48} Bytes.");
        }

        [Test]
        public void RejectsMissingDataAndInvalidModelVersions()
        {
            Assert.Throws<ArgumentNullException>(() => SaveContainer.Encode(null!, 1));
            Assert.Throws<ArgumentNullException>(() => SaveContainer.Decode(null!, out _));
            Assert.Throws<ArgumentOutOfRangeException>(() => SaveContainer.Encode(new byte[] { 1 }, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => SaveContainer.Encode(new byte[] { 1 }, -1));
        }
    }
}
