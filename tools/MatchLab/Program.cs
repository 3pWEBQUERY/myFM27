using System.Globalization;

namespace FootballLegacy.MatchLab;

// Befehlszeile des Labors. Jeder Befehl schreibt seinen Bericht auf die Konsole und auf Wunsch in eine Datei.
internal static class Program
{
    private const string Help = """
        Football Legacy · Labor der Match-Engine

        Aufruf: lab <Befehl> [--Option Wert …]

          masse        Massensimulation mit Bericht gegen alle Zielwerte (ME-80)
                       --liga EN1|alle  --saisons 1  --erste 1  --startwert 1  --partien N  --mannschaften  --lauf Datei
          vergleich    Vollsimulation gegen Schnellsimulation auf denselben Paarungen (V23)
                       --liga EN1  --saisons 1  --schnell 10  --startwert 1  --lauf Datei
          szenen       Die 30 Szenen mit ihren Zielkorridoren (ME-81, V25)
                       --laeufe 2000  --nur 5,7  --startwert 1  --lauf Datei  --spur N (Ereignisse der ersten N Läufe)  --ausgang Schlüssel (nur Läufe mit diesem Ausgang)
          debugger     2D-Debugger als eigenständige HTML-Datei (ME-82, V24)
                       --ziel Datei.html  (--szene Nr --lauf 0 | --runde R --spiel N --von Minute --dauer 20)  --startwert 1
          pruefsummen  Prüfsummen ganzer Partien für den Wiederholungs- und Gerätevergleich (QS-02, V33)
                       --partien 200  --schreibe Datei  --vergleiche Datei (ohne Angabe: mitgelieferte Referenz)
          build        Vergleich zweier Läufe mit denselben Startwerten (ME-83)
                       <Lauf A> <Lauf B>
          kurve        Siegquote der stärkeren Mannschaft (V19)
                       --partien 2000  --startwert 1
          staerken     Stärke und Aufstellung der Mannschaften einer Liga
                       --liga EN1
          spur         Ereignisse eines Ausschnitts einer Laborpartie
                       --runde R --spiel N  --von Minute  --dauer 60
          optionen     Gewählte Aktionen am Ball nach Abstand des Gegners
                       --partien 4

        Gemeinsame Optionen: --daten Ordner  --auslastung 700  --anreise 150  --kerne N  --bericht Datei
        """;

    private static int Main(string[] args)
    {
        // Zahlen im Bericht sind überall gleich geschrieben. Die Unicode-Daten der Laufzeit bleiben aktiv, weil die
        // Sperrliste der Namen sie wie im Spiel braucht.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length == 0 || args[0] is "hilfe" or "--hilfe" or "-h" or "--help")
        {
            Console.WriteLine(Help);
            return args.Length == 0 ? 2 : 0;
        }
        try
        {
            var options = new Options(args);
            var output = new Output(options.Text("bericht"));
            int code = Commands.Run(args[0], options, output);
            options.RejectUnused();
            output.Flush();
            return code;
        }
        catch (Exception error) when (error is ArgumentException or FormatException or IOException or InvalidOperationException)
        {
            Console.Error.WriteLine("Abbruch – " + error.Message);
            return 2;
        }
    }
}

// Optionen der Befehlszeile: «--name Wert» und Schalter ohne Wert, dazu freie Argumente.
internal sealed class Options
{
    private readonly Dictionary<string, string> values = new();
    private readonly HashSet<string> used = new();
    internal List<string> Free { get; } = new();

    internal Options(string[] args)
    {
        for (int i = 1; i < args.Length; i++)
        {
            if (!args[i].StartsWith("--", StringComparison.Ordinal)) { Free.Add(args[i]); continue; }
            string name = args[i][2..];
            bool hasValue = i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal);
            if (!values.TryAdd(name, hasValue ? args[++i] : "")) throw new ArgumentException($"Die Option «--{name}» steht doppelt.");
        }
    }

    internal string? Text(string name)
    {
        used.Add(name);
        return values.TryGetValue(name, out string? value) && value.Length > 0 ? value : null;
    }

    internal bool Flag(string name)
    {
        used.Add(name);
        return values.ContainsKey(name);
    }

    internal int Int(string name, int fallback, int min = 0, int max = int.MaxValue)
    {
        string? text = Text(name);
        if (text == null) return fallback;
        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < min || value > max)
            throw new ArgumentException($"Die Option «--{name}» braucht eine ganze Zahl von {min} bis {max}.");
        return value;
    }

    internal ulong Seed(string name, ulong fallback)
    {
        string? text = Text(name);
        if (text == null) return fallback;
        return ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value) ? value
            : throw new ArgumentException($"Die Option «--{name}» braucht eine nicht negative ganze Zahl.");
    }

    internal void RejectUnused()
    {
        foreach (string name in values.Keys)
            if (!used.Contains(name)) throw new ArgumentException($"Die Option «--{name}» kennt dieser Befehl nicht.");
    }
}

// Ausgabe auf die Konsole und in die Berichtsdatei.
internal sealed class Output
{
    private readonly string? path;
    private readonly System.Text.StringBuilder text = new();

    internal Output(string? path) => this.path = path;

    internal void Line(string line = "")
    {
        Console.WriteLine(line);
        text.Append(line).Append('\n');
    }

    internal void Block(string block)
    {
        foreach (string line in block.TrimEnd('\n').Split('\n')) Line(line);
    }

    // Fortschritt erscheint nur auf der Konsole.
    internal static void Progress(string line) => Console.Error.WriteLine(line);

    internal void Flush()
    {
        if (path == null) return;
        string full = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, text.ToString());
        Console.Error.WriteLine("Bericht in " + full);
    }
}
