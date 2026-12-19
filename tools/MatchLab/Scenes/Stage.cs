using FootballLegacy.Simulation;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Wann ein Szenenlauf vor Ablauf der Zeit endet. Tor, Ball im Aus und Pfiff beenden ihn immer.
[Flags]
internal enum Stop
{
    Dead = 0,
    // Die andere Mannschaft kontrolliert den Ball, oder ihr Torhüter hält ihn fest.
    Turnover = 1,
    // Der erste Abschluss der beobachteten Mannschaft ist entschieden.
    Shot = 2,
    // Nach dem Anstoss der Szene berührt ein anderer Spieler den Ball.
    Touch = 4
}

// Ein Lauf einer Szene: gestellte Ausgangslage, Ablauf in der unveränderten Engine und Auswertung der Ereignisse.
// Orte in Dezimetern ab Feldmitte. Mannschaft 0 greift in Richtung +x an, Mannschaft 1 verteidigt das Tor bei +525.
internal sealed class Stage
{
    internal const int Slots = FormationShape.Slots;
    private const int Dm = Pitch.Metre / 10;

    internal readonly MatchEngine E;
    internal readonly MatchRules Rules;
    // Eigener Zufall für Varianten der Aufstellung. Der Zufall der Partie bleibt unberührt.
    internal readonly SimulationRandom Dice;
    internal readonly List<(int Tick, int Actor)> Touches = new();
    private readonly Dictionary<string, (long Hits, long Trials)> counts;
    private int from, start, kick, lastTouch;
    private bool begun, kickSet;

    internal Stage(Lab lab, ulong seed, MatchSide home, MatchSide away, bool keepPlayers, Dictionary<string, (long, long)> counts)
    {
        Rules = lab.Rules;
        this.counts = counts;
        Dice = new SimulationRandom(seed ^ 0x535A454E45UL);
        E = new MatchEngine(lab.Rules, new MatchInput(seed, home, away, PitchState.Dry, false, 0, 0));
        E.SceneClear(20, keepPlayers);
        Begin();
    }

    // Tick des Szenenbeginns. Bei einer Spielfortsetzung ist es der Moment der Ausführung.
    internal int Start => start;
    internal int Elapsed => E.Tick - start;
    internal static int Ticks(int seconds) => seconds * Pitch.TicksPerSecond;
    internal int V(P parameter) => Rules.V[(int)parameter];

    internal Actor Of(int side, int slot) => E.Actors[side * Slots + slot];
    internal static int Side(int actor) => actor / Slots;
    internal int BallX => E.Ball.X / Dm;
    internal int BallY => E.Ball.Y / Dm;

    // ---- Aufbau ----

    internal Actor Put(int side, int slot, int x, int y)
    {
        E.ScenePlayer(side, slot, x, y);
        return Of(side, slot);
    }

    // Stellt den Spieler und dreht den Körper zu einem Punkt.
    internal Actor Put(int side, int slot, int x, int y, int lookX, int lookY)
    {
        var actor = Put(side, slot, x, y);
        actor.Facing = FixedMath.Atan2((long)(lookY - y) * Dm, (long)(lookX - x) * Dm) & 0xffff;
        return actor;
    }

    // Anfangstempo in Metern je Sekunde mal zehn, zum Beispiel 60 für 6 m/s.
    internal static void Moving(Actor actor, int vx, int vy) => (actor.VX, actor.VY) = (vx * 100, vy * 100);

    internal void Give(int side, int slot)
    {
        E.SceneOwner(side, slot);
        lastTouch = E.LastTouch;
    }

    // Freier Ball. Geschwindigkeit in Millimetern je Sekunde.
    internal void Ball(int x, int y, int z = 0, int vx = 0, int vy = 0, int vz = 0, int lastSide = -1)
    {
        E.SceneBall(x, y, z, vx, vy, vz, lastSide);
        lastTouch = E.LastTouch;
    }

    // Gibt dem Spieler eine Aktion vor. Er entscheidet in dieser Szene nicht neu.
    internal void Force(Actor actor, PlanKind plan, int x, int y, PassKind pass = PassKind.Flat, int receiver = -1)
    {
        (actor.Plan, actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass, actor.PlanTick) = (plan, x * Dm, y * Dm, receiver, pass, E.Tick);
        actor.NextDecision = E.Tick + 400;
        actor.Watch(x * Dm, y * Dm);
    }

    // Torhüter der Mannschaft 1 in der Stellung, die die Engine für diesen Ballort vorsieht.
    internal Actor KeeperInPosition(int ballX, int ballY)
    {
        int gx = Pitch.HalfLength, dx = ballX * Dm - gx, dy = ballY * Dm;
        int d = Math.Max(1, FixedMath.Length(dx, dy));
        int depth = Math.Clamp(V(P.KeeperDepth) * Dm + (int)((long)(d - 20 * Pitch.Metre) * V(P.KeeperDepthSlope) / 1000),
            V(P.KeeperDepthMin) * Dm, V(P.KeeperDepthMax) * Dm);
        int x = gx + (int)((long)dx * depth / d), y = (int)((long)dy * depth / d);
        return Put(1, 0, x / Dm, y / Dm, ballX, ballY);
    }

    // Hoher Ball von einem Ort zu einem Ziel: Er ist nach der genannten Zeit in der genannten Höhe über dem Ziel.
    // Die Anfangsgeschwindigkeit folgt aus der Ballphysik der Engine.
    internal void Lob(int fromX, int fromY, int toX, int toY, int heightDm, int ticks, int lastSide)
    {
        int dx = (toX - fromX) * Dm, dy = (toY - fromY) * Dm, distance = Math.Max(1, FixedMath.Length(dx, dy));
        double speed = (double)distance / ticks, lift = 245.0 * ticks + (double)heightDm * Dm / ticks;
        var ball = new Ball();
        var none = new SimulationRandom(1);
        for (int round = 0; round < 24; round++)
        {
            ball.Place(fromX * Dm, fromY * Dm);
            ball.Kick((int)(speed * dx / distance), (int)(speed * dy / distance), (int)lift);
            for (int t = 0; t < ticks; t++) ball.Step(Rules, PitchState.Dry, none);
            double reached = ((double)(ball.X - fromX * Dm) * dx + (double)(ball.Y - fromY * Dm) * dy) / distance;
            speed *= distance / Math.Max(1.0, reached);
            lift += (double)(heightDm * Dm - ball.Z) / ticks;
        }
        Ball(fromX, fromY, 0, (int)(speed * dx / distance), (int)(speed * dy / distance), (int)lift, lastSide);
    }

    // ---- Ablauf ----

    private void Begin()
    {
        (from, start, kick, lastTouch, begun) = (E.Events.Count, E.Tick, -1, E.LastTouch, false);
        Touches.Clear();
    }

    // Rechnet die Szene. Eine angesetzte Spielfortsetzung läuft zuerst ab, die Zeit zählt ab ihrer Ausführung.
    // «watch» sieht jeden Rechenschritt und beendet den Lauf mit true.
    internal void Run(int seconds, Stop stop = Stop.Dead, int side = 0, Func<bool>? watch = null)
    {
        if (!begun && !Execute()) return;
        int scanned = from, shot = -1;
        int end = start + Ticks(seconds);
        while (E.Tick < end && E.Phase == MatchPhase.Play)
        {
            Step();
            if (E.LastTouch != lastTouch)
            {
                lastTouch = E.LastTouch;
                if (lastTouch >= 0) Touches.Add((E.Tick, lastTouch));
            }
            if (watch != null && watch()) return;
            if ((stop & Stop.Touch) != 0 && FirstTouch >= 0) return;
            if ((stop & Stop.Turnover) != 0)
            {
                if (E.Holder >= 0 && Side(E.Holder) != side) return;
                for (; scanned < E.Events.Count; scanned++)
                {
                    var e = E.Events[scanned];
                    if (e.Type == MatchEventType.Recovery && e.Side != side) return;
                }
            }
            if ((stop & Stop.Shot) != 0)
            {
                if (shot < 0)
                    for (int i = from; i < E.Events.Count; i++)
                        if (E.Events[i].Type == MatchEventType.Shot && E.Events[i].Side == side) { shot = i; break; }
                if (shot >= 0 && E.Events[shot].Outcome != EventOutcome.None) return;
            }
        }
    }

    // Ein Rechenschritt der Engine. Der Debugger hört über «Tap» mit.
    internal Action? Tap;

    internal void Step()
    {
        E.Step();
        Tap?.Invoke();
    }

    // Führt eine angesetzte Spielfortsetzung aus und legt den Beginn der Szene fest. Ohne Fortsetzung beginnt sie sofort.
    internal bool Execute()
    {
        (begun, from) = (true, E.Events.Count);
        while (E.Phase == MatchPhase.Restart) Step();
        (start, lastTouch) = (E.Tick, E.LastTouch);
        if (!kickSet) kick = lastTouch;
        return E.Phase == MatchPhase.Play;
    }

    // Legt den Ausführenden fest, dessen eigene Berührungen nicht als erste Berührung zählen.
    internal void Kicker(Actor actor) => (kick, kickSet) = (actor.Index, true);

    // Lässt eine Unterbrechung ablaufen, bis wieder gespielt wird, zum Beispiel für die Karte nach einem Foul.
    internal void Settle(int seconds = 120)
    {
        int end = E.Tick + Ticks(seconds);
        while (E.Phase == MatchPhase.Restart && E.Tick < end) Step();
    }

    // ---- Auswertung ----

    internal IEnumerable<MatchEvent> Events(int withinSeconds = int.MaxValue)
    {
        long limit = withinSeconds == int.MaxValue ? long.MaxValue : start + (long)Ticks(withinSeconds);
        for (int i = from; i < E.Events.Count; i++)
            if (E.Events[i].Tick <= limit) yield return E.Events[i];
    }

    internal MatchEvent? First(MatchEventType type, int side = -1, int withinSeconds = int.MaxValue)
    {
        foreach (var e in Events(withinSeconds))
            if (e.Type == type && (side < 0 || e.Side == side)) return e;
        return null;
    }

    internal bool Has(MatchEventType type, int side = -1, int withinSeconds = int.MaxValue) => First(type, side, withinSeconds) != null;

    internal bool Has(MatchEventType type, EventOutcome outcome, int side = -1)
    {
        foreach (var e in Events())
            if (e.Type == type && e.Outcome == outcome && (side < 0 || e.Side == side)) return true;
        return false;
    }

    internal bool Any(Func<MatchEvent, bool> test)
    {
        foreach (var e in Events())
            if (test(e)) return true;
        return false;
    }

    internal bool Goal(int side = 0, int withinSeconds = int.MaxValue) => Has(MatchEventType.Goal, side, withinSeconds);

    // Erster Spieler, der den Ball nach dem Beginn berührt, ohne den Ausführenden selbst. -1 ohne Berührung.
    internal int FirstTouch
    {
        get
        {
            foreach (var touch in Touches)
                if (touch.Actor != kick) return touch.Actor;
            return -1;
        }
    }

    // Das Spiel ist unterbrochen und wird von der genannten Mannschaft fortgesetzt.
    internal bool RestartFor(int side) => E.Phase == MatchPhase.Restart && E.RestartSide == side;

    // Die Mannschaft hat den Ball am Ende des Laufs: im Spiel kontrolliert sie ihn, sonst setzt sie fort.
    internal bool Keeps(int side) =>
        E.Phase == MatchPhase.Restart ? E.RestartSide == side : E.Owner >= 0 ? Side(E.Owner) == side : E.Holder >= 0 ? Side(E.Holder) == side : E.Possession == side;

    internal static bool OnTarget(EventOutcome outcome) =>
        outcome == EventOutcome.Scored || outcome == EventOutcome.Held || outcome == EventOutcome.Parried || outcome == EventOutcome.OnTarget;

    internal static bool Saved(EventOutcome outcome) =>
        outcome == EventOutcome.Held || outcome == EventOutcome.Parried || outcome == EventOutcome.OnTarget;

    internal static bool Wide(EventOutcome outcome) => outcome == EventOutcome.OffTarget || outcome == EventOutcome.Woodwork;

    // ---- Zählung ----

    // Zählt einen Versuch des Ausgangs und einen Treffer, wenn die Bedingung gilt.
    internal void Count(string outcome, bool hit) => Count(outcome, hit ? 1 : 0, 1);

    internal void Count(string outcome, long hits, long trials)
    {
        counts.TryGetValue(outcome, out var now);
        counts[outcome] = (now.Hits + hits, now.Trials + trials);
    }

    // Lesbare Spur des Laufs für die Fehlersuche an einer Szene.
    internal string Trace()
    {
        var text = new System.Text.StringBuilder();
        foreach (var e in Events())
            text.Append(string.Create(System.Globalization.CultureInfo.InvariantCulture,
                $"  {(e.Tick - start) / 20.0,6:0.00} s  {e.Type,-13} {e.Outcome,-9} M{e.Side} Sp{e.Player,-3} De{e.Detail,-3} ({e.X / 2,4},{e.Y / 2,4}) → ({e.EndX / 2,4},{e.EndY / 2,4}) W{e.Value}\n"));
        text.Append("  Berührungen:");
        foreach (var touch in Touches) text.Append(' ').Append((touch.Tick - start) / 20.0).Append("s:").Append(touch.Actor);
        text.Append($"\n  Ende nach {Elapsed / 20.0} s · Phase {E.Phase} · Ball ({BallX},{BallY}) · Besitzer {E.Owner} · Halter {E.Holder} · Ballbesitz {E.Possession}\n");
        return text.ToString();
    }
}
