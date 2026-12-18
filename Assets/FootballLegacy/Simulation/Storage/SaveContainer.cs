using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;

namespace FootballLegacy.Simulation
{
    // FLG1 | Modellversion | Nutzlänge | Packlänge | DEFLATE | SHA-256
    // Die drei Zahlen sind Int32 in Little Endian. Die Prüfsumme schützt den
    // gesamten vorangehenden Inhalt vor Beschädigung, sie ist keine Signatur.
    public static class SaveContainer
    {
        private const int Magic = 0x31474C46;
        private const int HeaderSize = 16;
        private const int DigestSize = 32;
        private const int MaxPayload = 256 * 1024 * 1024;
        // Auch wenig komprimierbare Nutzdaten haben Platz für DEFLATE-Blöcke.
        private const int MaxPacked = MaxPayload + MaxPayload / 100;
        internal const int MaxFileBytes = HeaderSize + MaxPacked + DigestSize;
        // DEFLATE liefert je Treffer höchstens 258 Bytes und braucht dafür mindestens 2 Bit.
        private const long MaxExpansion = 1032;

        public static byte[] Encode(byte[] payload, int version)
        {
            if (payload == null) throw new ArgumentNullException(nameof(payload));
            if (version < 1) throw new ArgumentOutOfRangeException(nameof(version));
            if (payload.Length > MaxPayload) throw new ArgumentOutOfRangeException(nameof(payload));

            using var output = new MemoryStream();
            output.Position = HeaderSize;
            using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, true))
                deflate.Write(payload, 0, payload.Length);
            int end = checked((int)output.Position);
            output.SetLength(end + DigestSize);
            var data = output.GetBuffer();
            BinaryPrimitives.WriteInt32LittleEndian(data, Magic);
            BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(4), version);
            BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(8), payload.Length);
            BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(12), end - HeaderSize);
            using var sha = SHA256.Create();
            sha.ComputeHash(data, 0, end).CopyTo(data, end);
            return output.ToArray();
        }

        public static byte[] Decode(byte[] data, out int version)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Length < HeaderSize + DigestSize || BinaryPrimitives.ReadInt32LittleEndian(data) != Magic)
                throw new InvalidDataException("Unbekanntes oder unvollständiges Spielstandformat.");

            version = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(4));
            int length = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8));
            int packed = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(12));
            int end = data.Length - DigestSize;
            // Eine unerreichbare Nutzlänge wird abgelehnt, bevor Speicher dafür angefordert wird.
            if (version < 1 || length < 0 || length > MaxPayload ||
                packed < 0 || packed > MaxPacked || packed != end - HeaderSize ||
                length > packed * MaxExpansion)
                throw new InvalidDataException("Ungültige Version oder Länge des Spielstands.");

            using var sha = SHA256.Create();
            if (!data.AsSpan(end).SequenceEqual(sha.ComputeHash(data, 0, end)))
                throw new InvalidDataException("Die Prüfsumme des Spielstands stimmt nicht.");

            using var input = new MemoryStream(data, HeaderSize, packed, false);
            using var deflate = new DeflateStream(input, CompressionMode.Decompress);
            var payload = new byte[length];
            int offset = 0;
            while (offset < length)
            {
                int read = deflate.Read(payload, offset, length - offset);
                if (read == 0) throw new InvalidDataException("Unvollständiger Spielstand.");
                offset += read;
            }
            if (deflate.ReadByte() != -1)
                throw new InvalidDataException("Spielstand überschreitet die deklarierte Länge.");
            return payload;
        }
    }
}
