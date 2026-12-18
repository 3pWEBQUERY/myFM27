using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    internal enum SceneObjective : byte { Shot, Recovery, Goal, Complete, Cross, Duel, OnTarget, Header, Save }

    internal readonly struct ScenePosition
    {
        internal readonly int X, Y, VX, VY;

        internal ScenePosition(string spec)
        {
            var parts = spec.Split(',');
            if (parts.Length != 2 && parts.Length != 4) throw new FormatException("Ungültige Spielerposition.");
            X = SceneDefinition.Number(parts[0], 0, 1050) * 100;
            Y = SceneDefinition.Number(parts[1], 0, 680) * 100;
            VX = parts.Length == 4 ? SceneDefinition.Number(parts[2], -500, 500) : 0;
            VY = parts.Length == 4 ? SceneDefinition.Number(parts[3], -500, 500) : 0;
            if (VX * VX + VY * VY > 500 * 500) throw new FormatException("Unzulässiges Lauftempo.");
        }
    }

    internal sealed class SceneDefinition
    {
        internal readonly int Id, Contact, Ticks, Side, Minimum, Maximum;
        internal readonly string Name;
        internal readonly Restart Restart;
        internal readonly SceneObjective Objective;
        internal readonly ScenePosition[] Positions;
        internal readonly (int X, int Y, int Z, int VX, int VY, int VZ, MatchAction Action)? Flight;

        internal static int Number(string value, int min, int max)
        {
            if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n) ||
                n < min || n > max) throw new FormatException($"Unzulässiger Szenenwert «{value}».");
            return n;
        }

        private static T Symbol<T>(string value) where T : struct, Enum =>
            Enum.IsDefined(typeof(T), value) ? (T)Enum.Parse(typeof(T), value)
                : throw new FormatException($"Unbekannte Szenenangabe «{value}».");

        internal static IReadOnlyList<SceneDefinition> Read(string text)
        {
            using var reader = new StringReader(text);
            var layouts = new Dictionary<string, ScenePosition[]>(StringComparer.Ordinal);
            var scenes = new List<SceneDefinition>();
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                var cells = line.Split('|');
                if (line[0] == '@')
                {
                    if (cells.Length != 2 || cells[0].Length == 1) throw new FormatException("Fehlerhaftes Szenenraster.");
                    var slots = cells[1].Split(' ').Select(s => new ScenePosition(s)).ToArray();
                    if (slots.Length != 22 || !layouts.TryAdd(cells[0].Substring(1), slots))
                        throw new FormatException("Jedes Szenenraster benötigt 22 Plätze und einen eindeutigen Namen.");
                    continue;
                }

                if (cells.Length != 11 || !layouts.TryGetValue(cells[2], out var layout))
                    throw new FormatException("Unvollständige Szene oder unbekanntes Raster.");
                var scene = new SceneDefinition(cells, layout);
                if (scene.Id != scenes.Count + 1 || string.IsNullOrWhiteSpace(scene.Name) ||
                    scenes.Any(s => s.Name == scene.Name))
                    throw new FormatException("Szenen müssen fortlaufend nummeriert und eindeutig benannt sein.");
                scenes.Add(scene);
            }
            if (scenes.Count != 30) throw new FormatException("E1 erfordert genau 30 Szenen.");
            return scenes.AsReadOnly();
        }

        private SceneDefinition(string[] cells, ScenePosition[] layout)
        {
            Id = Number(cells[0], 1, 30);
            Name = cells[1];
            var contact = cells[3].Split('+');
            Contact = Number(contact[0], 0, 21);
            Restart = Symbol<Restart>(cells[4]);
            Ticks = Number(cells[5], 1, 60) * MatchMath.Hertz;
            Side = Number(cells[6], 0, 1);
            Objective = Symbol<SceneObjective>(cells[7]);
            Minimum = Number(cells[8], 0, 1000);
            Maximum = Number(cells[9], 0, 1000);
            if (Minimum >= Maximum || Maximum - Minimum == 1000)
                throw new FormatException("Eine Szene benötigt einen überprüfbaren Anteilskorridor.");

            Positions = (ScenePosition[])layout.Clone();
            if (cells[10] != "-")
            {
                var changed = new HashSet<int>();
                foreach (var item in cells[10].Split(' '))
                {
                    var change = item.Split(':');
                    if (change.Length != 2) throw new FormatException("Ungültige Rasteränderung.");
                    int slot = Number(change[0], 0, 21);
                    if (!changed.Add(slot)) throw new FormatException("Doppelte Rasteränderung.");
                    Positions[slot] = new ScenePosition(change[1]);
                }
            }
            for (int i = 0; i < Positions.Length; i++)
                for (int j = 0; j < i; j++)
                    if (MatchMath.Length(Positions[i].X - Positions[j].X, Positions[i].Y - Positions[j].Y) < 600)
                        throw new FormatException("Spieler überlappen bereits beim Szenenstart.");

            if (contact.Length == 1) CheckRestart();
            else
            {
                var ball = contact[1].Split(',');
                if (contact.Length != 2 || Restart != Restart.None || ball.Length != 7)
                    throw new FormatException("Eine Flugbahn erfordert einen Ball im laufenden Spiel.");
                Flight = (Number(ball[0], 0, MatchMath.LengthMm), Number(ball[1], 0, MatchMath.WidthMm),
                    Number(ball[2], 110, 20000), Number(ball[3], -2500, 2500), Number(ball[4], -2500, 2500),
                    Number(ball[5], -2500, 2500), Symbol<MatchAction>(ball[6]));
            }
        }

        internal string Outcome => (Side == 0 ? "Home." : "Away.") + Objective;

        // Ein Versuch kann höchstens einmal zählen. Der erste Pfiff oder
        // ein Tor beendet die Situation, auch bei noch verbleibender Zeit.
        internal bool Matches(IReadOnlyList<MatchEvent> events, int offset)
        {
            bool penaltyTouched = false;
            for (int i = offset; i < events.Count; i++)
            {
                var e = events[i];
                if (e.Kind == EventKind.Restart || e.Kind == EventKind.Period) break;
                if (e.Kind == EventKind.Goal) return e.Side == Side && Objective == SceneObjective.Goal;
                // Ein nur abgefälschter Strafstoss kann selbst noch ins Tor gehen.
                // Ein Nachschuss gehört nicht mehr zum Versuch.
                if (penaltyTouched && e.Kind == EventKind.Shot) break;
                if (Restart == Restart.Penalty && e.Kind == EventKind.Save)
                {
                    if (e.Success) break;
                    penaltyTouched = true;
                }
                if (e.Side != Side) continue;
                bool hit = Objective switch
                {
                    SceneObjective.Shot => e.Kind == EventKind.Shot,
                    SceneObjective.Recovery => e.Kind == EventKind.Recovery,
                    SceneObjective.Complete => e.Kind == EventKind.Pass && e.Success,
                    SceneObjective.Cross => e.Kind == EventKind.Pass && e.Action == MatchAction.Cross,
                    SceneObjective.Duel => e.Kind == EventKind.Duel,
                    SceneObjective.OnTarget => e.Kind == EventKind.Shot && e.Success,
                    SceneObjective.Header => e.Kind == EventKind.Shot && e.Shot == ShotKind.Header,
                    SceneObjective.Save => e.Kind == EventKind.Save && e.Success,
                    _ => false
                };
                if (hit) return true;
            }
            return false;
        }

        private void CheckRestart()
        {
            int x = Positions[Contact].X, y = Positions[Contact].Y;
            int ownEnd = Contact < 11 ? x : MatchMath.LengthMm - x;
            bool legal = Restart switch
            {
                Restart.KickOff => x == 52500 && y == 34000,
                Restart.GoalKick => ownEnd <= 5500 && Math.Abs(y - 34000) <= 9160,
                Restart.ThrowIn => y == 0 || y == MatchMath.WidthMm,
                Restart.Corner => ownEnd == MatchMath.LengthMm && (y == 0 || y == MatchMath.WidthMm),
                Restart.Penalty => ownEnd == 94000 && y == 34000,
                _ => true
            };
            if (!legal) throw new FormatException($"Unzulässiger Ort des Standards in Szene {Id}.");
        }
    }
}
