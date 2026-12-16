using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ClubDesignTests
    {
        [Test]
        public void EveryColourPairIsOpaqueAndContrastsOnBothKits()
        {
            var colours = new HashSet<(uint, uint)>();
            var random = new SimulationRandom(41);
            for (int i = 0; i < 4096; i++)
            {
                var design = ClubDesign.Generate(random);
                colours.Add((design.PrimaryColor, design.SecondaryColor));
            }

            Assert.That(colours.Count, Is.EqualTo(8 * 8 * 2));
            foreach (var (primary, secondary) in colours)
            {
                Assert.That(primary & 255, Is.EqualTo(255));
                Assert.That(secondary & 255, Is.EqualTo(255));
                double a = Luminance(primary) + 0.05;
                double b = Luminance(secondary) + 0.05;
                Assert.That(Math.Max(a, b) / Math.Min(a, b), Is.GreaterThanOrEqualTo(5.0));
            }
        }

        [Test]
        public void EveryShapeAndPatternChangesTheRaster()
        {
            var random = new SimulationRandom(7);
            var crests = new HashSet<string>();
            var shirts = new HashSet<string>();
            for (int i = 0; i < 256; i++)
            {
                var design = ClubDesign.Generate(random);
                string Mask(uint[] image) => new string(image.Select(pixel =>
                    pixel == 0 ? '.' : pixel == design.PrimaryColor ? 'P' : 'S').ToArray());
                crests.Add(Mask(design.RenderCrest(32)));
                shirts.Add(Mask(design.RenderShirt(32)));
            }
            Assert.That(crests.Count, Is.EqualTo(3 * 5));
            Assert.That(shirts.Count, Is.EqualTo(2 * 5));
        }

        [TestCase(16)]
        [TestCase(63)]
        [TestCase(128)]
        public void CrestAndShirtsHaveTransparentSilhouettesAndReverseAwayColours(int size)
        {
            var design = ClubDesign.Generate(new SimulationRandom(8));
            var crest = design.RenderCrest(size);
            var home = design.RenderShirt(size);
            var away = design.RenderShirt(size, away: true);
            foreach (var pixels in new[] { crest, home, away })
            {
                Assert.That(pixels.Length, Is.EqualTo(size * size));
                Assert.That(pixels.Distinct(), Is.EquivalentTo(new[] { 0u, design.PrimaryColor, design.SecondaryColor }));
                Assert.That(pixels[0], Is.Zero);
                Assert.That(pixels[(size / 2) * size + size / 2], Is.Not.Zero);
            }
            Assert.That(home, Is.Not.EqualTo(crest));
            Assert.That(away, Is.EqualTo(home.Select(pixel => pixel == 0 ? 0u :
                pixel == design.PrimaryColor ? design.SecondaryColor : design.PrimaryColor)));
        }

        [Test]
        public void ShirtHasAnOpenNeckTwoSleevesAndAContrastingHem()
        {
            const int size = 128;
            var design = ClubDesign.Generate(new SimulationRandom(26));
            var home = design.RenderShirt(size);
            Assert.That(home[16 * size + 64], Is.Zero);
            Assert.That(home[48 * size + 12], Is.EqualTo(design.PrimaryColor));
            Assert.That(home[48 * size + 115], Is.EqualTo(design.PrimaryColor));
            Assert.That(home[90 * size + 12], Is.Zero);
            Assert.That(home[117 * size + 64], Is.EqualTo(design.SecondaryColor));
            home[117 * size + 64] = 0;
            Assert.That(design.RenderShirt(size)[117 * size + 64], Is.EqualTo(design.SecondaryColor));
        }

        [Test]
        public void IdenticalSeedsAndSavedDesignsYieldIdenticalPixels()
        {
            var first = new SimulationRandom(19);
            var second = new SimulationRandom(19);
            for (int i = 0; i < 32; i++)
            {
                var original = ClubDesign.Generate(first);
                byte[] data = Save(original);
                Assert.That(Save(ClubDesign.Generate(second)), Is.EqualTo(data));
                Assert.That(data.Length, Is.EqualTo(12));
                var restored = Load(data);
                Assert.That(Save(restored), Is.EqualTo(data));
                Assert.That(restored.RenderCrest(32), Is.EqualTo(original.RenderCrest(32)));
                Assert.That(restored.RenderShirt(32), Is.EqualTo(original.RenderShirt(32)));
                Assert.That(restored.RenderShirt(32, true), Is.EqualTo(original.RenderShirt(32, true)));
            }
        }

        [TestCase(0)]
        [TestCase(4)]
        [TestCase(8)]
        [TestCase(9)]
        [TestCase(10)]
        [TestCase(11)]
        public void InvalidColourShapePatternOrCollarIsRejected(int offset)
        {
            var data = Save(ClubDesign.Generate(new SimulationRandom(81)));
            data[offset] = offset < 8 ? (byte)0 : byte.MaxValue;
            Assert.Throws<InvalidDataException>(() => Load(data));
        }

        [Test]
        public void LoadingTwoIdenticalClubColoursOrAnIncompleteDesignFails()
        {
            var data = Save(ClubDesign.Generate(new SimulationRandom(123)));
            Assert.Throws<EndOfStreamException>(() => Load(data[..^1]));
            Array.Copy(data, 0, data, 4, 4);
            Assert.Throws<InvalidDataException>(() => Load(data));
        }

        [TestCase(15)]
        [TestCase(1025)]
        [TestCase(int.MaxValue)]
        public void InvalidImageDimensionsAreRejectedBeforeAllocation(int size)
        {
            var design = ClubDesign.Generate(new SimulationRandom(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => design.RenderCrest(size));
            Assert.Throws<ArgumentOutOfRangeException>(() => design.RenderShirt(size));
        }

        private static double Luminance(uint colour)
        {
            static double Linear(uint value)
            {
                double v = (value & 255) / 255.0;
                return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
            }
            return 0.2126 * Linear(colour >> 24) + 0.7152 * Linear(colour >> 16) + 0.0722 * Linear(colour >> 8);
        }

        private static byte[] Save(ClubDesign design)
        {
            using var output = new MemoryStream();
            using var writer = new BinaryWriter(output);
            design.Write(writer);
            return output.ToArray();
        }

        private static ClubDesign Load(byte[] data)
        {
            using var reader = new BinaryReader(new MemoryStream(data));
            return ClubDesign.Read(reader);
        }
    }
}
