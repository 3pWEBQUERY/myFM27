using System;
using System.IO;

namespace FootballLegacy.Simulation
{
    public static class AtomicSaveFile
    {
        public static void Write(string path, byte[] data) => Write(path, data, ReplaceOrCreate);

        private static void ReplaceOrCreate(string temp, string path)
        {
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }

        // Autosaves veröffentlichen nur neue Dateien. Beim manuellen Speichern
        // darf der bisherige Stand durch einen atomaren Austausch ersetzt werden.
        internal static void Write(string path, byte[] data, Action<string, string> publish)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Length == 0) throw new ArgumentException("Ein Spielstand darf nicht leer sein.", nameof(data));
            string target = Path.GetFullPath(path);
            string directory = Path.GetDirectoryName(target);
            Directory.CreateDirectory(directory);
            // Immer auf demselben Dateisystem. Der temporäre Name ist kein Teil des Spielstands.
            string temp = Path.Combine(directory, Path.GetRandomFileName() + ".tmp");
            var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (stream)
                {
                    stream.Write(data, 0, data.Length);
                    stream.Flush(true);
                }
                publish(temp, target);
            }
            finally
            {
                File.Delete(temp);
            }
        }
    }
}
