using System;
using System.IO;
using FootballLegacy.Simulation;

namespace FootballLegacy.Editor.MatchLab
{
    // Die Wiedergabegeschwindigkeit verändert nur die Zahl der Engine-Schritte.
    public sealed class MatchPlayback
    {
        public const int StepMilliseconds = 50;
        public const ulong DefaultSeed = 42;
        private readonly MatchFactory factory;
        private MatchEngine engine;
        private byte[] recording = Array.Empty<byte>();
        private int remaining = int.MaxValue;
        private int elapsed;
        private int stopAt;

        public SceneSuite Scenes { get; }
        public int ClubCount => factory.ClubCount;
        public MatchFrame Frame { get; private set; }
        public bool Playing { get; private set; }
        public bool Ended { get; private set; }
        public bool Seeking => !Ended && Frame.Tick < stopAt;

        public MatchPlayback(string directory)
        {
            factory = MatchFactory.LoadDirectory(directory);
            Scenes = SceneSuite.LoadDirectory(directory);
            engine = factory.Create(DefaultSeed);
            Frame = engine.Query();
        }

        // Die normale Partie bleibt während der Wiedergabe auf ihrem Schritt stehen.
        // Die bereits erzeugte Welt ist dieselbe, die Engine und die Eingaben sind getrennt.
        private MatchPlayback(MatchPlayback source, byte[] bytes, int startTick)
        {
            factory = source.factory;
            Scenes = source.Scenes;
            recording = bytes;
            engine = MatchEngine.Replay(factory, bytes);
            Frame = engine.Query();
            stopAt = startTick;
        }

        public MatchPlayback OpenRecording(string path, int startTick)
        {
            if (startTick < 0) throw new ArgumentOutOfRangeException(nameof(startTick));
            using var file = File.OpenRead(path);
            // Kein unbeschränktes Einlesen fremder Dateien im Hauptthread des Editors.
            long length = file.Length;
            if (length > 8 * 1024 * 1024) throw new InvalidDataException();
            using var reader = new BinaryReader(file);
            var bytes = reader.ReadBytes((int)length);
            if (bytes.Length != length) throw new InvalidDataException();
            return new MatchPlayback(this, bytes, startTick);
        }

        public void RestartRecording(int startTick)
        {
            if (recording.Length == 0) throw new InvalidOperationException();
            if (startTick < 0) throw new ArgumentOutOfRangeException(nameof(startTick));
            Reset(MatchEngine.Replay(factory, recording), int.MaxValue, startTick);
        }

        // Die Auswahl beginnt mit der ganzen Partie. Darauf folgen die Szenen 1–30.
        public void Restart(ulong seed, int selection, int homeId = 1, int awayId = 2, int startTick = 0)
        {
            if (selection < 0 || selection > Scenes.Count)
                throw new ArgumentOutOfRangeException(nameof(selection));
            if (startTick < 0) throw new ArgumentOutOfRangeException(nameof(startTick));
            var next = selection == 0 ? factory.Create(seed, homeId, awayId) : Scenes.Start(factory, selection - 1, seed);
            Reset(next, selection == 0 ? int.MaxValue : Scenes.Ticks(selection - 1), startTick);
            recording = Array.Empty<byte>();
        }

        private void Reset(MatchEngine next, int duration, int startTick)
        {
            engine = next;
            remaining = duration;
            Playing = Ended = false;
            elapsed = 0;
            stopAt = startTick;
            Frame = engine.Query();
        }

        public void TogglePlay()
        {
            if (Seeking) stopAt = 0;
            else if (!Ended) Playing = !Playing;
        }

        public void Step()
        {
            Playing = false;
            elapsed = 0;
            stopAt = 0;
            if (!Ended) RunSteps(1);
        }

        public void Advance(long milliseconds, int speed)
        {
            // Sprünge ebenfalls von Beginn an nachrechnen. Zwischen zwei Blöcken
            // kann der Editor neu zeichnen und einen Abbruch entgegennehmen.
            if (Seeking)
            {
                RunSteps(Math.Min(stopAt - Frame.Tick, 1200));
                return;
            }
            if (!Playing || milliseconds <= 0) return;
            // Nach einer längeren Editorpause nicht minutenlang nachrechnen.
            elapsed += (int)Math.Min(milliseconds, 250) * speed;
            int count = elapsed / StepMilliseconds;
            elapsed %= StepMilliseconds;
            if (count > 0) RunSteps(count);
        }

        private void RunSteps(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (!engine.Step() || --remaining == 0)
                {
                    Ended = true;
                    Playing = false;
                    break;
                }
            }
            Frame = engine.Query();
        }
    }
}
