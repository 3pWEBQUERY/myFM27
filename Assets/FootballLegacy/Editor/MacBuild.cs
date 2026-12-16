using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FootballLegacy.Editor
{
    public static class MacBuild
    {
        public static void Build()
        {
            const BuildTarget target = BuildTarget.StandaloneOSX;
            if (Application.platform != RuntimePlatform.OSXEditor ||
                EditorUserBuildSettings.activeBuildTarget != target ||
                !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target))
                throw new BuildFailedException("Der aktive Editor muss macOS-Player bauen können.");

            var output = Environment.GetEnvironmentVariable("FL_MAC_OUTPUT");
            if (string.IsNullOrEmpty(output) || !Path.IsPathRooted(output) ||
                !Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any())
                throw new BuildFailedException("Ein neues, leeres Ausgabeverzeichnis ist erforderlich.");

            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
                .Select(scene => scene.path).ToArray();
            if (scenes.Length == 0 || scenes.Any(path => !File.Exists(path)))
                throw new BuildFailedException("Die Szenenliste ist leer oder enthält fehlende Szenen.");

            var platform = BuildPipeline.GetBuildTargetName(target);
            EditorUserBuildSettings.SetPlatformSettings(platform, "Architecture", "arm64");
            PlayerSettings.macOS.targetOSVersion = "12.0";

            var options = new BuildPlayerOptions
            {
                target = target,
                scenes = scenes,
                locationPathName = Path.Combine(output, "Football Legacy.app"),
                options = BuildOptions.StrictMode
            };
            var summary = BuildPipeline.BuildPlayer(options).summary;
            if (summary.result != BuildResult.Succeeded || summary.totalErrors != 0)
                throw new BuildFailedException($"Mac-Build {summary.result} mit {summary.totalErrors} Fehlern.");
            Debug.Log($"Mac-Build {summary.outputPath}, {summary.totalSize} Bytes, {summary.totalTime}.");
        }
    }
}
