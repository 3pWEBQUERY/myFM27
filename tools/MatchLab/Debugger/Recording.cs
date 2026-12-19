using System.Globalization;
using System.Text;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Aufzeichnung für den 2D-Debugger nach ME-82: je Rechenschritt Ort, Blickrichtung, Absicht, Laufziel und Deckung
// aller Spieler, dazu Ball, Abseitslinien, bewertete Optionen und Ereignisse. Alles stammt aus dem Zustand der Engine.
internal sealed class Recording : IMatchProbe
{
    private const int Cm = Pitch.Metre / 100;
    private readonly StringBuilder frames = new();
    private readonly StringBuilder options = new(), chosen = new();
    private readonly List<string> events = new();
    private readonly int[] scans = new int[Actor.Players];
    private MatchEngine? engine;
    private int firstTick = -1, eventCursor, count;

    internal int Frames => count;
    internal string Title { get; set; } = "";
    internal string State { get; set; } = "";

    public void Option(MatchEngine engine, Actor actor, PlanKind kind, PassKind pass, int receiver, int x, int y, int utility)
    {
        if (options.Length > 0) options.Append(',');
        options.Append(actor.Index).Append(',').Append((int)kind).Append(',').Append((int)pass).Append(',').Append(receiver).Append(',')
            .Append(x / Cm).Append(',').Append(y / Cm).Append(',').Append(utility);
    }

    public void Chosen(MatchEngine engine, Actor actor, PlanKind kind, int x, int y, int utility)
    {
        if (chosen.Length > 0) chosen.Append(',');
        chosen.Append(actor.Index).Append(',').Append((int)kind).Append(',').Append(x / Cm).Append(',').Append(y / Cm).Append(',').Append(utility);
    }

    // Beginnt die Aufzeichnung an dieser Partie. Ereignisse davor bleiben draussen.
    internal void Attach(MatchEngine match)
    {
        engine = match;
        match.Debug = this;
        eventCursor = match.Events.Count;
        for (int i = 0; i < Actor.Players; i++) scans[i] = match.Actors[i]?.Scans ?? 0;
    }

    // Hält den Zustand nach einem Rechenschritt fest.
    internal void Capture()
    {
        var e = engine ?? throw new InvalidOperationException("Die Aufzeichnung hängt an keiner Partie.");
        if (firstTick < 0) firstTick = e.Tick;
        if (count++ > 0) frames.Append(",\n");
        frames.Append('[').Append(e.Tick - firstTick).Append(',').Append(e.Ball.X / Cm).Append(',').Append(e.Ball.Y / Cm).Append(',').Append(e.Ball.Z / Cm)
            .Append(',').Append(e.Owner).Append(',').Append(e.Holder).Append(',').Append(e.OffsideLine(e.Teams[0]) / Cm).Append(',')
            .Append(e.OffsideLine(e.Teams[1]) / Cm).Append(',').Append((int)e.Phase).Append(",[");
        for (int i = 0; i < Actor.Players; i++)
        {
            var actor = e.Actors[i];
            if (i > 0) frames.Append(',');
            if (actor == null) { frames.Append("0,0,0,0,0,0,-1,8"); continue; }
            int flags = (actor.DownUntil > e.Tick ? 1 : 0) | (actor.Scans != scans[i] ? 2 : 0) | (actor.Offside ? 4 : 0);
            scans[i] = actor.Scans;
            frames.Append(actor.X / Cm).Append(',').Append(actor.Y / Cm).Append(',').Append(actor.Facing >> 8).Append(',').Append((int)actor.Intent)
                .Append(',').Append(actor.TargetX / Cm).Append(',').Append(actor.TargetY / Cm).Append(',').Append(actor.Mark).Append(',').Append(flags);
        }
        frames.Append("],[").Append(options).Append("],[").Append(chosen).Append("],[");
        options.Clear();
        chosen.Clear();
        bool first = true;
        for (; eventCursor < e.Events.Count; eventCursor++)
        {
            if (!first) frames.Append(',');
            first = false;
            frames.Append(events.Count);
            events.Add(Describe(e.Events[eventCursor]));
        }
        frames.Append("]]");
    }

    private static readonly string[] Types =
    {
        "Beginn des Abschnitts", "Ende des Abschnitts", "Anstoss", "Pass", "Annahme", "Schuss", "Tor", "Parade", "Block", "Tackling", "Foul", "Karte",
        "Abseits", "Ballgewinn", "Abgefangen", "Klärung", "Luftduell", "Laufduell", "Dribbling", "Lauf", "Berührung",
        "Einwurf", "Abstoss", "Ecke", "Freistoss", "Strafstoss", "Schiedsrichterball", "Wechsel", "Taktik", "Ball im Aus",
        "Torhüter greift zu", "Torhüter faustet", "Torhüter spielt ab", "Elfmeter im Schiessen", "Vorteil", "Ballführung"
    };

    private static readonly string[] Positions = { "TW", "LV", "IV", "RV", "LAV", "RAV", "DM", "ZM", "LM", "RM", "OM", "LA", "RA", "HS", "ST" };

    private static readonly string[] Outcomes =
    {
        "", "angekommen", "missglückt", "aufs Tor", "daneben", "geblockt", "Pfosten oder Latte", "Tor", "gewonnen", "verloren", "sauber", "abgefälscht",
        "verfehlt", "gehalten", "abgewehrt", "Vorteil", "Pfiff"
    };

    internal static string Describe(MatchEvent e)
    {
        string who = e.Player == 255 ? "" : " · " + (e.Side == 0 ? "Heim " : "Gast ") + (e.Player + 1).ToString(CultureInfo.InvariantCulture);
        string outcome = Outcomes[(int)e.Outcome];
        return Types[(int)e.Type] + (outcome.Length > 0 ? " (" + outcome + ")" : "") + who;
    }

    private static string Quote(string text) => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    // Daten der Aufzeichnung als JSON für die Vorlage des Debuggers.
    internal string ToJson(MatchRules rules)
    {
        var e = engine ?? throw new InvalidOperationException("Die Aufzeichnung hängt an keiner Partie.");
        var text = new StringBuilder();
        text.Append("{\"titel\":").Append(Quote(Title)).Append(",\"stand\":").Append(Quote(State))
            .Append(",\"sinn\":").Append(rules.V[(int)P.SenseRadius] * 10)
            .Append(",\"rollen\":[");
        for (int i = 0; i < Actor.Players; i++)
        {
            var actor = e.Actors[i];
            text.Append(i > 0 ? "," : "").Append(Quote(actor == null ? "" : Positions[(int)actor.Pos]));
        }
        text.Append("],\"ereignisse\":[");
        for (int i = 0; i < events.Count; i++) text.Append(i > 0 ? "," : "").Append(Quote(events[i]));
        text.Append("],\"schritte\":[\n").Append(frames).Append("\n]}");
        return text.ToString();
    }

    // Eigenständige HTML-Datei: Vorlage aus dem Labor mit eingesetzten Daten.
    internal string ToHtml(MatchRules rules)
    {
        using var stream = typeof(Recording).Assembly.GetManifestResourceStream("Debugger.html")
            ?? throw new InvalidOperationException("Die Vorlage des Debuggers fehlt im Labor.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        string template = reader.ReadToEnd();
        const string mark = "/*DATEN*/null";
        int at = template.IndexOf(mark, StringComparison.Ordinal);
        if (at < 0) throw new InvalidOperationException("Die Vorlage des Debuggers hat keine Stelle für die Daten.");
        return template[..at] + ToJson(rules) + template[(at + mark.Length)..];
    }
}
