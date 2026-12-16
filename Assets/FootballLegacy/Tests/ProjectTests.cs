using System;
using System.Linq;
using FootballLegacy.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace FootballLegacy.Tests
{
    public sealed class ProjectTests
    {
        [Test]
        public void EditorUsesTheIndependentSimulationAssembly()
        {
            var assembly = typeof(SimulationSession<,,>).Assembly;
            Assert.That(assembly.GetName().Name, Is.EqualTo("FootballLegacy.Simulation"));
            var forbidden = assembly.GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .Where(name => name.StartsWith("Unity", StringComparison.Ordinal) ||
                               name.StartsWith("FootballLegacy.", StringComparison.Ordinal));
            Assert.That(forbidden, Is.Empty);
        }

        [Test]
        public void ActiveQualityUsesUniversalRenderPipeline()
        {
            var pipeline = QualitySettings.renderPipeline ?? GraphicsSettings.defaultRenderPipeline;
            Assert.That(pipeline, Is.InstanceOf<UniversalRenderPipelineAsset>());
        }

        [Test]
        public void ToolkitCanRenderTheResultOfASimulationCommand()
        {
            var session = new SimulationSession<int, int, int>(
                1, (state, value) => state + value, state => state);
            ISimulationQueries<int> queries = session;
            ISimulationCommands<int> commands = session;
            var label = new Label(queries.Query().ToString());
            Assert.That(label.text, Is.EqualTo("1"));
            commands.Execute(2);
            label.text = queries.Query().ToString();
            Assert.That(label.text, Is.EqualTo("3"));
        }

        [Test]
        public void EnabledBuildScenesResolveToSceneAssets()
        {
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).ToArray();
            Assert.That(scenes, Is.Not.Empty);
            foreach (var scene in scenes)
                Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path), Is.Not.Null, scene.path);
        }
    }
}
