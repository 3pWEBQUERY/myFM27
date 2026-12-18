using System;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FootballLegacy.Editor.MatchLab
{
    public sealed class MatchDebuggerWindow : EditorWindow
    {
        private int loadNumber;

        [MenuItem("Football Legacy/ME-82")]
        private static void Open() => GetWindow<MatchDebuggerWindow>().Show();

        public async void CreateGUI()
        {
            int request = ++loadNumber;
            minSize = new Vector2(1100, 660);
            rootVisualElement.Clear();
            var directory = Path.Combine(Application.streamingAssetsPath, "FootballLegacy");
            MatchLabText labels = null;
            try
            {
                labels = new MatchLabText(directory);
                titleContent = new GUIContent(labels["title"]);
                rootVisualElement.Add(new Label(labels["loading"]));
                // Nur Daten im Hintergrund laden. Alle Editor-Aufrufe bleiben auf dem Hauptthread.
                var playback = await Task.Run(() => new MatchPlayback(directory));
                if (this == null || request != loadNumber) return;
                var debugger = new MatchDebuggerPanel(labels, playback);
                rootVisualElement.Clear();
                rootVisualElement.Add(debugger);
            }
            catch (Exception error)
            {
                if (this == null || request != loadNumber) return;
                rootVisualElement.Clear();
                var message = labels?.MessageOrDefault("loadError", "{0}");
                var detail = string.Format(message ?? "{0}", error.Message);
                rootVisualElement.Add(new HelpBox(detail + "\n" + directory, HelpBoxMessageType.Error));
                rootVisualElement.Add(new Button(CreateGUI) { text = labels?.MessageOrDefault("retry", "↻") ?? "↻" });
            }
        }
    }
}
