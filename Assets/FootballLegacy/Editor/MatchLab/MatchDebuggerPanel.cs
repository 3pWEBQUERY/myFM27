using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using FootballLegacy.Simulation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FootballLegacy.Editor.MatchLab
{
    public sealed class MatchDebuggerPanel : VisualElement
    {
        private const string PathPrefix = "Assets/FootballLegacy/Editor/MatchLab/MatchDebugger";
        private static readonly int[] Speeds = { 1, 4, 16, 64 };
        private readonly MatchLabText text;
        private readonly MatchPlayback live;
        private MatchPlayback replay;
        private string previousTarget;
        private readonly MatchPitch pitch;
        private readonly TextField seed, homeId, awayId, startTick;
        private readonly DropdownField scenario, speed, player;
        private readonly Button play, step, owner;
        private readonly Label[] scores = new Label[9];
        private readonly VisualElement[] bars = new VisualElement[9];
        private readonly Dictionary<string, Label> fields = new Dictionary<string, Label>();
        private int selected;
        private MatchFrame displayed;

        public MatchDebuggerPanel(string directory) :
            this(new MatchLabText(directory), new MatchPlayback(directory)) { }

        internal MatchDebuggerPanel(MatchLabText text, MatchPlayback initial)
        {
            this.text = text;
            live = replay = initial;
            style.flexGrow = 1;
            styleSheets.Add(Load<StyleSheet>(".uss"));
            Load<VisualTreeAsset>(".uxml").CloneTree(this);
            foreach (string key in new[] { "title", "subtitle", "home", "away", "scenarioLabel", "seedLabel",
                "homeIdLabel", "awayIdLabel", "startTickLabel", "focus", "optionTitle", "recordingLabel" })
                this.Q<Label>(key).text = text[key];

            scenario = this.Q<DropdownField>("scenario");
            var scenes = new List<string> { text["fullMatch"] };
            for (int i = 0; i < replay.Scenes.Count; i++)
                scenes.Add(text.Format("scene", i + 1, replay.Scenes.Name(i)));
            scenario.choices = scenes;
            scenario.index = 0;
            scenario.tooltip = text["sceneTip"];
            seed = Input("seed", MatchPlayback.DefaultSeed.ToString(CultureInfo.InvariantCulture), "seedTip");
            homeId = Input("homeId", "1", "clubTip");
            awayId = Input("awayId", "2", "clubTip");
            startTick = Input("startTick", "0", "tickTip");
            scenario.RegisterValueChangedCallback(_ => EnableClubInputs());
            speed = this.Q<DropdownField>("speed");
            speed.choices = new List<string>(Array.ConvertAll(Speeds, value => text.Format("speed", value)));
            speed.index = 0;
            speed.tooltip = text["speedTip"];

            Bind("openRecording", () => OpenRecording(EditorUtility.OpenFilePanel(
                text["recordingTitle"], "", "flrp"))).tooltip = text["recordingTip"];
            Bind("closeRecording", CloseRecording).tooltip = text["closeRecordingTip"];
            this.Q<Label>("recordingName").enableRichText = false;
            SetSource(string.Empty);
            Bind("restart", () => Restart());
            play = Bind("play", TogglePlay);
            step = Bind("step", Step);
            step.tooltip = text["stepTip"];
            owner = Bind("owner", () => SelectPlayer(replay.Frame.Owner));
            owner.tooltip = text["ownerTip"];
            player = this.Q<DropdownField>("player");
            player.tooltip = text["playerTip"];
            player.RegisterValueChangedCallback(_ => SelectPlayer(player.index));
            BuildInspector();
            pitch = new MatchPitch(SelectPlayer);
            this.Q("field").Add(pitch);
            foreach (string key in new[] { "vision", "targets", "marking", "offside", "aim" })
            {
                var toggle = this.Q<Toggle>(key);
                toggle.text = text[key];
                toggle.RegisterValueChangedCallback(_ => SetLayers());
            }
            SetLayers();
            ResetSelection();
            schedule.Execute(timer => Advance(timer.deltaTime)).Every(20);
        }

        public void Advance(long milliseconds)
        {
            if (!replay.Playing && !replay.Seeking) return;
            replay.Advance(milliseconds, Speeds[speed.index]);
            if (displayed != replay.Frame) Refresh();
        }

        private static T Load<T>(string extension) where T : UnityEngine.Object
        {
            var path = PathPrefix + extension;
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new FileNotFoundException(path);
            return asset;
        }

        private TextField Input(string name, string initial, string tip)
        {
            var input = this.Q<TextField>(name);
            input.value = initial;
            input.tooltip = text[tip];
            return input;
        }

        private Button Bind(string key, Action onClick)
        {
            var button = this.Q<Button>(key);
            button.text = text[key];
            button.clicked += onClick;
            return button;
        }

        private void EnableClubInputs()
        {
            homeId.SetEnabled(scenario.index == 0);
            awayId.SetEnabled(scenario.index == 0);
        }

        private void SetLayers()
        {
            bool On(string key) => this.Q<Toggle>(key).value;
            pitch.ShowLayers(On("vision"), On("targets"), On("marking"), On("offside"), On("aim"));
        }

        private void BuildInspector()
        {
            foreach (string key in new[] { "position", "target", "angle", "mark", "pass", "aim" })
            {
                var row = new VisualElement();
                row.AddToClassList("row");
                row.AddToClassList("detail");
                var keyLabel = new Label(text[key + "Label"]);
                keyLabel.AddToClassList("muted");
                row.Add(keyLabel);
                var value = new Label { name = key + "Value" };
                row.Add(value);
                this.Q("data").Add(row);
                fields[key] = value;
            }
            this.Q("optionTitle").tooltip = text["optionTip"];
            for (int i = 0; i < scores.Length; i++)
            {
                var row = new VisualElement { tooltip = text["optionTip"] };
                row.AddToClassList("row");
                row.AddToClassList("option");
                var label = new Label(text[((MatchAction)i).ToString()]);
                label.AddToClassList("grow");
                row.Add(label);
                var axis = new VisualElement();
                axis.AddToClassList("axis");
                bars[i] = new VisualElement();
                bars[i].AddToClassList("bar");
                axis.Add(bars[i]);
                row.Add(axis);
                scores[i] = new Label { name = "score-" + i };
                scores[i].AddToClassList("value");
                row.Add(scores[i]);
                this.Q("options").Add(row);
            }
        }

        public bool OpenRecording(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            if (!Number(startTick, out int tick)) return Error(text["tickError"]);
            MatchPlayback imported;
            try
            {
                imported = live.OpenRecording(path, tick);
            }
            catch (InvalidDataException) { return Error(text["recordingInvalid"]); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                System.Security.SecurityException or ArgumentException or NotSupportedException)
            {
                return Error(text["recordingUnreadable"]);
            }
            if (replay == live) previousTarget = startTick.value;
            replay = imported;
            SetSource(Path.GetFileName(path));
            ResetSelection();
            return true;
        }

        public void CloseRecording()
        {
            if (replay == live) return;
            replay = live;
            startTick.value = previousTarget;
            SetSource(string.Empty);
            ResetSelection();
        }

        private void SetSource(string fileName)
        {
            bool active = replay != live;
            this.Q("setup").style.display = active ? DisplayStyle.None : DisplayStyle.Flex;
            this.Q("recording").style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            scenario.SetEnabled(!active);
            var nameLabel = this.Q<Label>("recordingName");
            nameLabel.text = fileName;
            nameLabel.tooltip = fileName;
        }

        public bool Restart()
        {
            if (!Number(startTick, out int tick)) return Error(text["tickError"]);
            if (replay != live)
            {
                replay.RestartRecording(tick);
                ResetSelection();
                return true;
            }
            int home = 1, away = 2;
            if (!ulong.TryParse(seed.value, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value))
                return Error(text["seedError"]);
            if (scenario.index == 0 && (!Number(homeId, out home) || !Number(awayId, out away) ||
                home == away || home < 1 || away < 1 || home > replay.ClubCount || away > replay.ClubCount))
                return Error(text.Format("clubError", replay.ClubCount));
            replay.Restart(value, scenario.index, home, away, tick);
            EnableClubInputs();
            ResetSelection();
            return true;
        }

        private static bool Number(TextField field, out int value) =>
            int.TryParse(field.value, NumberStyles.None, CultureInfo.InvariantCulture, out value);

        private bool Error(string message)
        {
            var error = this.Q<Label>("error");
            error.text = message;
            error.style.display = message.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            return false;
        }

        private void ResetSelection()
        {
            Error(string.Empty);
            var f = replay.Frame;
            this.Q("homeChip").style.backgroundColor = MatchPitch.TeamColor(f.Players[0]);
            this.Q("awayChip").style.backgroundColor = MatchPitch.TeamColor(f.Players[11]);
            var names = new List<string>();
            foreach (var p in f.Players) names.Add(Shirt(p));
            displayed = f;
            player.choices = names;
            SelectPlayer(f.Owner >= 0 ? f.Owner : 9);
        }

        private string Shirt(PlayerFrame p) => text.Format("shirt", text[p.Side == 0 ? "home" : "away"], p.Number);

        public void SelectPlayer(int index)
        {
            if (index < 0 || index >= replay.Frame.Players.Count) return;
            selected = index;
            player.SetValueWithoutNotify(player.choices[index]);
            Refresh();
        }

        public void TogglePlay()
        {
            replay.TogglePlay();
            Refresh();
        }

        public void Step()
        {
            replay.Step();
            Refresh();
        }

        private void Refresh()
        {
            var f = replay.Frame;
            foreach (var p in f.Players)
            {
                if (p.Number == displayed.Players[p.Index].Number) continue;
                player.choices[p.Index] = Shirt(p);
                if (p.Index == selected) player.SetValueWithoutNotify(player.choices[selected]);
            }
            displayed = f;
            bool running = replay.Playing || replay.Seeking;
            this.Q<Label>("state").text = text[replay.Ended ? "ended" : replay.Seeking ? "seeking" :
                replay.Playing ? "running" : "paused"];
            this.Q<Label>("score").text = text.Format("score", f.HomeGoals, f.AwayGoals);
            int ms = f.Tick * MatchPlayback.StepMilliseconds;
            this.Q<Label>("clock").text = text.Format("clock", ms / 60000, ms / 1000 % 60, ms / 10 % 100);
            this.Q<Label>("tick").text = text.Format("tick", f.Tick);
            play.text = text[running ? "pause" : "play"];
            play.SetEnabled(!replay.Ended);
            step.SetEnabled(!replay.Ended);
            owner.SetEnabled(f.Owner >= 0);
            owner.text = text[f.Owner >= 0 ? "owner" : "free"];
            this.Q<Label>("ball").text = text.Format("ball", f.BallX * .001, f.BallY * .001, f.BallZ * .001);
            this.Q<Label>("lines").text = text.Format("lines", f.HomeOffsideX * .001, f.AwayOffsideX * .001);
            pitch.Display(f, selected, player.choices);
            ShowPlayer(f.Players[selected]);
        }

        private void ShowPlayer(PlayerFrame p)
        {
            string missing = text["unavailable"];
            string Point(int x, int y) => p.Active ? text.Format("point", x * .001, y * .001) : missing;
            string Contact(int id) => !p.Active || id < 0 ? missing : player.choices[id];
            this.Q<Label>("person").text = text.Format("person", p.PersonId);
            fields["position"].text = Point(p.X, p.Y);
            fields["target"].text = Point(p.TargetX, p.TargetY);
            fields["angle"].text = p.Active ? text.Format("angle", MatchPitch.HalfAngle(p) * 2) : missing;
            fields["mark"].text = Contact(p.Mark);
            fields["pass"].text = Contact(p.Receiver);
            bool rated = MatchPitch.Rated(p);
            fields["aim"].text = rated ? Point(p.AimX, p.AimY) : missing;
            this.Q<Label>("chosen").text = !p.Active ? text["inactive"] :
                rated ? text.Format("chosen", text[p.Action.ToString()]) : text["noScores"];

            int magnitude = 1;
            foreach (int score in p.Options)
                if (score > -1000) magnitude = Math.Max(magnitude, Math.Abs(score));
            for (int i = 0; i < scores.Length; i++)
            {
                int score = p.Options[i];
                bool available = p.Active && score > -1000;
                scores[i].text = available ? text.Format("value", score) : missing;
                scores[i].parent.EnableInClassList("chosen", available && (int)p.Action == i);
                float width = available ? 50f * Math.Abs(score) / magnitude : 0;
                bars[i].style.width = Length.Percent(width);
                bars[i].style.left = Length.Percent(score < 0 ? 50 - width : 50);
                bars[i].EnableInClassList("negative", score < 0);
            }
        }
    }
}
