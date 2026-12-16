using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class AssemblyBoundaryTests
    {
        private static readonly Assembly Simulation = typeof(SimulationSession<,,>).Assembly;

        [Test]
        public void UnityDefinitionDisablesEngineAndImplicitPluginReferences()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "FootballLegacy.Simulation.asmdef");
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var definition = document.RootElement;
            Assert.That(definition.GetProperty("name").GetString(), Is.EqualTo(Simulation.GetName().Name));
            Assert.That(definition.GetProperty("noEngineReferences").GetBoolean(), Is.True);
            Assert.That(definition.GetProperty("overrideReferences").GetBoolean(), Is.True);
            Assert.That(definition.GetProperty("autoReferenced").GetBoolean(), Is.False);
            Assert.That(definition.GetProperty("references").GetArrayLength(), Is.Zero);
            Assert.That(definition.GetProperty("precompiledReferences").GetArrayLength(), Is.Zero);
        }

        [Test]
        public void CompiledSimulationOnlyDependsOnNetStandard()
        {
            var references = Simulation.GetReferencedAssemblies().Select(assembly => assembly.Name);
            Assert.That(references, Is.EquivalentTo(new[] { "netstandard" }));
        }

        [Test]
        public void CompiledSimulationDoesNotUseSystemRandomOrWallClock()
        {
            using var file = File.OpenRead(Simulation.Location);
            using var pe = new PEReader(file);
            var metadata = pe.GetMetadataReader();
            foreach (var handle in metadata.MemberReferences)
            {
                var member = metadata.GetMemberReference(handle);
                if (member.Parent.Kind != HandleKind.TypeReference)
                    continue;

                var owner = metadata.GetTypeReference((TypeReferenceHandle)member.Parent);
                string type = metadata.GetString(owner.Namespace) + "." + metadata.GetString(owner.Name);
                string name = metadata.GetString(member.Name);
                Assert.That(type, Is.Not.EqualTo("System.Random"), name);
                if (type is "System.DateTime" or "System.DateTimeOffset")
                    Assert.That(name, Is.Not.AnyOf("get_Now", "get_UtcNow", "get_Today"), type);
                if (type == "System.Environment")
                    Assert.That(name, Is.Not.AnyOf("get_TickCount", "get_TickCount64"), type);
            }
        }
    }
}
