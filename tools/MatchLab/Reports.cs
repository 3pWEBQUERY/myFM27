using System.Globalization;
using System.Text;

namespace FootballLegacy.MatchLab;

public sealed record Difference(string Key, string Name, string Unit, decimal? Baseline, decimal? Candidate, decimal? Change);

public sealed record Comparison(
    string BaselineBuild, string CandidateBuild, string DataSha256, ulong Seed,
    Report Baseline, Report Candidate, int Games, int ChangedTraces, ulong? FirstChangedSeed,
    int ChangedFastTraces, int ChangedScenes, int ChangedStrengthProbes, Difference[] Differences,
    bool BaselineMemory, bool CandidateMemory, int? ChangedStarts, int? ChangedEnds)
{
    public bool SameBuild => BaselineBuild == CandidateBuild;
    public bool SameProtocol => BaselineMemory == CandidateMemory;
    public bool IdenticalTraces => SameProtocol && ChangedTraces == 0 && ChangedFastTraces == 0
        && ChangedStarts is null or 0 && ChangedEnds is null or 0;
    public bool Passed => SameProtocol && !SameBuild && Baseline.Passed && Candidate.Passed;

    public static Comparison Between(Evaluation baseline, Evaluation candidate)
    {
        var a = baseline.Run;
        var b = candidate.Run;
        static object SceneParameters(Scenario s) => (s.Id, s.Name, s.Outcome, s.FirstSeed, s.Trials, s.Minimum, s.Maximum);
        if (a.Seed != b.Seed || a.DataSha256 != b.DataSha256 ||
            !a.Games.Select(g => g.Input).SequenceEqual(b.Games.Select(g => g.Input)) ||
            !a.StrengthProbes.Select(p => p.Input).SequenceEqual(b.StrengthProbes.Select(p => p.Input)) ||
            !a.Scenes.Select(SceneParameters).SequenceEqual(b.Scenes.Select(SceneParameters)))
            throw new InvalidDataException("Vergleich erfordert identische Daten, Startwerte, Paarungen und Szenenreihen.");
        // Fehlende Reihen bleiben im Einzelbericht offen. Bei vorhandenen
        // Reihen gehört auch die Länge der Startwertfolge zu den Eingaben.
        static void CheckTrials<T>(T[]? left, T[]? right, Func<T, string> name, Func<T, int> trials)
        {
            if (left == null || right == null) return;
            foreach (var pair in left.Join(right, name, name, (x, y) => (x, y)))
                if (trials(pair.x) != trials(pair.y))
                    throw new InvalidDataException($"Abweichende Versuchszahlen für «{name(pair.x)}» im Build-Vergleich.");
        }
        CheckTrials(baseline.Evidence?.Attributes, candidate.Evidence?.Attributes, e => e.Name, e => e.Trials);
        CheckTrials(baseline.Evidence?.Instructions, candidate.Evidence?.Instructions, e => e.Name, e => e.Trials);
        CheckTrials(baseline.Evidence?.Tactics, candidate.Evidence?.Tactics, s => s.Name, s => s.Trials);
        if (baseline.Evidence?.Pressing is { } first && candidate.Evidence?.Pressing is { } second &&
            first.Low.Games != second.Low.Games)
            throw new InvalidDataException("Abweichende Zahl an Pressingpaaren im Build-Vergleich.");

        var changed = a.Games.Zip(b.Games).Where(pair => pair.First.TraceHash != pair.Second.TraceHash)
            .Select(pair => pair.First.Input.Seed).ToArray();
        int changedFast = a.Games.Zip(b.Games).Count(pair => pair.First.FastTraceHash != pair.Second.FastTraceHash);
        int scenes = a.Scenes.Zip(b.Scenes).Count(pair => pair.First.Successes != pair.Second.Successes);
        int probes = a.StrengthProbes.Zip(b.StrengthProbes).Count(pair => pair.First != pair.Second);
        var differences = baseline.Report.Criteria.Join(candidate.Report.Criteria, x => x.Key, x => x.Key,
            (x, y) => new Difference(x.Key, x.Name, x.Unit, x.Actual, y.Actual, y.Actual - x.Actual)).ToArray();
        int? starts = null, ends = null;
        if (a.TacticalMemory && b.TacticalMemory)
        {
            var pairs = a.Games.Zip(b.Games, (x, y) => (Left: x.History!, Right: y.History!));
            starts = pairs.Count(p => p.Left.HomeBefore != p.Right.HomeBefore || p.Left.AwayBefore != p.Right.AwayBefore);
            ends = pairs.Count(p => p.Left.HomeAfter != p.Right.HomeAfter || p.Left.AwayAfter != p.Right.AwayAfter);
        }
        return new Comparison(a.BuildSha256, b.BuildSha256, a.DataSha256, a.Seed, baseline.Report, candidate.Report,
            a.Games.Length, changed.Length, changed.Length == 0 ? null : changed[0], changedFast, scenes, probes, differences,
            a.TacticalMemory, b.TacticalMemory, starts, ends);
    }
}

public static class Reports
{
    private static string Number(decimal? value) =>
        value?.ToString("0.######", CultureInfo.InvariantCulture).Replace('.', ',') ?? "–";

    private static string Goal(Criterion c) => c.Min == c.Max ? Number(c.Min) :
        c.Min == null ? $"≤ {Number(c.Max)}" : c.Max == null ? $"≥ {Number(c.Min)}" : $"{Number(c.Min)}–{Number(c.Max)}";

    private static string Cell(string value) => value.Replace("|", "&#124;").ReplaceLineEndings(" ");
    private static string Status(bool passed) => passed ? "alle Messkriterien erfüllt" : "gesperrt";

    public static string Review(Run run, string digest)
    {
        var builder = new StringBuilder("# Sichtprüfung · E1\n\n");
        builder.AppendLine($"Lauf `{digest}`\n");
        builder.AppendLine("Jede Zeile entspricht einem Eintrag in `review.json`. Für jede Szene den Verlauf um den " +
            "angegebenen Tick prüfen. Besonders auf Stillstand bei freiem Ball, Durchlaufen von Gegnern und " +
            "ausbleibende Torhüterreaktion achten. Nur im Feld `plausible` den Wert `true` oder `false` einsetzen. " +
            "Ohne Beobachtung den Wert `null` belassen.\n");
        if (run.TacticalMemory)
            builder.AppendLine("Für die Wiederholung die gespeicherte taktische Erinnerung aus `run.json` laden. " +
                "Startwert und Vereins-IDs allein reichen ab dem zweiten Spieltag nicht aus.\n");
        builder.AppendLine("| Nr. | Spielindex | Startwert | Heim-ID | Gast-ID | Tick |");
        builder.AppendLine("|---:|---:|---:|---:|---:|---:|");
        int index = 0;
        foreach (var (match, tick) in Criteria.ReviewSample(run.Seed, run.Games.Length))
        {
            var fixture = run.Games[match].Input;
            builder.AppendLine($"| {++index} | {match} | {fixture.Seed} | {fixture.Home} | {fixture.Away} | {tick} |");
        }
        return builder.ToString();
    }

    private static string Metadata(Evaluation evaluation)
    {
        var run = evaluation.Run;
        string protocol = run.TacticalMemory ? "Taktische Erinnerung je Saison" : "Unabhängige Ligaspiele";
        return $"Simulation `{run.BuildSha256}`  \nDaten `{run.DataSha256}`  \nLauf `{evaluation.Report.RunSha256}`  \n" +
            $"{run.Platform} · {run.Threads} Threads · Startwert {run.Seed} · {protocol}  \n" +
            $"{run.Games.Length} Ligapartien je Modus in {run.MatchMilliseconds} ms zusammen, " +
            $"{run.Scenes.Length} Szenenreihen in {run.SceneMilliseconds} ms, " +
            $"{run.StrengthProbes.Length} zusätzliche Stärkespiele in {run.ProbeMilliseconds} ms";
    }

    public static string Format(Evaluation evaluation)
    {
        var report = evaluation.Report;
        var builder = new StringBuilder("# Match-Labor · E1\n\n");
        builder.AppendLine($"**Messstand für diesen Build · {Status(report.Passed)}**\n");
        builder.AppendLine(Metadata(evaluation));
        builder.AppendLine("\nDie oberste Schweizer Liga umfasst zwölf Mannschaften und 132 Partien je Saison. " +
            "Zusätzliche Stärkespiele fliessen ausschliesslich in die Stärkekurve ein. " +
            "Ein Strich bezeichnet einen fehlenden oder undefinierten Wert. Abweichungen geben den Abstand zur " +
            "nächsten verletzten Grenze an, bei Quoten in Prozentpunkten. Es gelten ungerundete Werte.\n");
        builder.AppendLine("| Prüfung | Einheit | Soll | Ist | Abweichung | Zustand | Details |");
        builder.AppendLine("|---|---|---:|---:|---:|---|---|");
        foreach (var c in report.Criteria)
            builder.AppendLine($"| {Cell(c.Name)} | {c.Unit} | {Goal(c)} | {Number(c.Actual)} | {Number(c.Deviation)} | {c.Status} | {Cell(c.Detail)} |");
        if (evaluation.Evidence is { } data && (data.Attributes?.Length > 0 || data.Instructions?.Length > 0))
        {
            builder.AppendLine("\n## Wirkungsmessungen\n");
            builder.AppendLine("Für jedes Merkmal muss die Änderung in die erwartete Richtung positiv sein. " +
                "Bei Attributen muss die sachfremde Kontrolle unverändert bleiben.\n");
            builder.AppendLine("| Gruppe | Merkmal | Messpaare | Gerichtete Änderung | Kontrollabweichung |");
            builder.AppendLine("|---|---|---:|---:|---:|");
            foreach (var (group, effects) in new[] { ("Attribut", data.Attributes), ("Anweisung", data.Instructions) })
                foreach (var effect in effects ?? Array.Empty<Effect>())
                    builder.AppendLine($"| {group} | {Cell(effect.Name)} | {effect.Trials} | {Number(effect.Change)} | {Number(effect.UnrelatedChange)} |");
        }
        builder.AppendLine("\nEine Freigabe nach ME-07 erfordert zusätzlich den dokumentierten Build- und Gerätevergleich.");
        return builder.ToString();
    }

    public static bool Write(string directory, Evaluation evaluation)
    {
        var report = evaluation.Report;
        RunFiles.Write(directory, "report.json", report);
        string path = Path.Combine(directory, "report.md");
        File.WriteAllText(path, Format(evaluation));
        Console.WriteLine($"{path} · {evaluation.Run.Games.Length} Partien je Modus · " +
            $"{report.Criteria.Count(x => x.Passed)}/{report.Criteria.Length} Kriterien erfüllt · {Status(report.Passed)}.");
        return report.Passed;
    }

    public static bool Compare(string directory, Evaluation baseline, Evaluation candidate)
    {
        var c = Comparison.Between(baseline, candidate);
        Directory.CreateDirectory(directory);
        RunFiles.Write(directory, "comparison.json", c);
        var builder = new StringBuilder("# Build-Vergleich · ME-83\n\n");
        builder.AppendLine($"**{Status(c.Passed)}**\n");
        builder.AppendLine($"## Basis · {Status(c.Baseline.Passed)}\n\n{Metadata(baseline)}\n");
        builder.AppendLine($"## Kandidat · {Status(c.Candidate.Passed)}\n\n{Metadata(candidate)}\n");
        if (!c.SameProtocol)
            builder.AppendLine("## Nur Diagnose · Wechsel der taktischen Erinnerung\n\n" +
                "Die Messreihen verwenden unterschiedliche Eingaben. Keine Freigabe nach ME-83 und kein Nachweis für QS-02.\n");
        else if (c.BaselineMemory)
            builder.AppendLine($"## Gleiche Saisonstarts\n\nAbweichende taktische Erinnerung vor {c.ChangedStarts} " +
                $"und nach {c.ChangedEnds} Partien.\n");
        else
            builder.AppendLine("## Gleiche Eingaben · QS-02\n");
        if (c.SameBuild) builder.AppendLine("Gleicher Build. Für ME-83 sind zwei unterschiedliche Builds erforderlich.\n");
        builder.AppendLine($"In {c.Games} Paaren unterscheiden sich {c.ChangedTraces} vollständige und " +
            $"{c.ChangedFastTraces} schnelle Verläufe. " +
            (c.FirstChangedSeed.HasValue ? $"Erster unterschiedlicher Vollverlauf bei Startwert {c.FirstChangedSeed}. " : "") +
            $"Abweichende Szenenverteilungen · {c.ChangedScenes}. Abweichende zusätzliche Stärkespiele · {c.ChangedStrengthProbes}.\n");
        builder.AppendLine("Für den Gerätenachweis denselben Build auf verschiedenen Geräten prüfen und die Geräte dokumentieren.\n");
        builder.AppendLine("## Differenz des Kandidaten zur Basis\n");
        builder.AppendLine("| Prüfung | Einheit | Basis | Kandidat | Änderung |");
        builder.AppendLine("|---|---|---:|---:|---:|");
        foreach (var d in c.Differences)
            builder.AppendLine($"| {Cell(d.Name)} | {(d.Unit == "%" ? "Prozentpunkte" : d.Unit)} | {Number(d.Baseline)} | {Number(d.Candidate)} | {Number(d.Change)} |");
        string path = Path.Combine(directory, "comparison.md");
        File.WriteAllText(path, builder.ToString());
        string status = c.SameProtocol ? Status(c.Passed) : "nur Diagnose wegen Moduswechsel · gesperrt";
        Console.WriteLine($"{path} · {c.ChangedTraces}/{c.Games} Vollverläufe abweichend · {status}.");
        return c.Passed;
    }
}
