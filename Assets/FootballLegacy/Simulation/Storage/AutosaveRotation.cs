using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    public enum AutosaveInterval { Daily, Weekly, Monthly }

    // Pro Karriere ein eigenes Verzeichnis. Die Reihenfolge folgt den
    // Sicherungsnummern, auch nach dem Laden eines älteren Spielstands.
    public sealed class AutosaveRotation
    {
        private readonly string directory;
        private readonly int capacity;

        public AutosaveRotation(string directory, int capacity)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            this.directory = Path.GetFullPath(directory);
            this.capacity = capacity;
        }

        // Bei übersprungenen Tagen existiert nur der Zustand am Zieltag.
        public bool TrySave(AutosaveInterval interval, DateTime previousDay, DateTime currentDay,
            Func<byte[]> createSave)
        {
            if (createSave == null) throw new ArgumentNullException(nameof(createSave));
            if (currentDay.Date < previousDay.Date) throw new ArgumentOutOfRangeException(nameof(currentDay));
            bool due = interval switch
            {
                AutosaveInterval.Daily => previousDay.Date != currentDay.Date,
                AutosaveInterval.Weekly => Monday(previousDay) != Monday(currentDay),
                AutosaveInterval.Monthly => previousDay.Year != currentDay.Year || previousDay.Month != currentDay.Month,
                _ => throw new ArgumentOutOfRangeException(nameof(interval))
            };
            if (!due) return false;

            byte[] data = createSave();
            Directory.CreateDirectory(directory);
            long[] saves = Directory.EnumerateFiles(directory, "autosave-*.fls")
                .Select(ParseNumber).Where(number => number > 0).OrderBy(number => number).ToArray();
            long next = checked(saves.LastOrDefault() + 1);
            AtomicSaveFile.Write(Path.Combine(directory, FileName(next)), data, File.Move);
            // Erst nach erfolgreichem Schreiben alte Stände entfernen. Ein
            // Abbruch lässt so höchstens zusätzliche Sicherungen zurück.
            for (int i = 0; i <= saves.Length - capacity; i++)
                File.Delete(Path.Combine(directory, FileName(saves[i])));
            return true;
        }

        private static DateTime Monday(DateTime day) => day.Date.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        private static string FileName(long number) =>
            "autosave-" + number.ToString("D19", CultureInfo.InvariantCulture) + ".fls";

        private static long ParseNumber(string path)
        {
            string name = Path.GetFileName(path);
            if (name.Length == "autosave-".Length + 19 + ".fls".Length &&
                long.TryParse(name.Substring("autosave-".Length, 19), NumberStyles.None,
                    CultureInfo.InvariantCulture, out long number) && name == FileName(number))
                return number;
            return 0;
        }
    }
}
