using FootballLegacy.Simulation;
using FootballLegacy.Simulation.Match;
using static FootballLegacy.Simulation.Match.MatchEventType;

namespace FootballLegacy.MatchLab;

// Mannschaften der Szenen: Referenzspieler nach V15 im 4-4-2. Abweichungen nur dort, wo V25 sie nennt.
internal sealed class SceneSides
{
    internal readonly MatchSide Home, Away, HomeShort, HomeLong, AwayDeep, AwayPress;
    internal readonly MatchSide HomeFast, HomeSlow, AwayFast, AwaySlow;

    internal SceneSides(Lab lab)
    {
        var balanced = TeamInstructions.Balanced;
        Home = lab.Reference(1);
        Away = lab.Reference(2);
        HomeShort = lab.Reference(1, instructions: balanced.With(Instruction.PassLength, 0));
        HomeLong = lab.Reference(1, instructions: balanced.With(Instruction.PassLength, 2));
        AwayDeep = lab.Reference(2, instructions: balanced.With(Instruction.DefensiveLine, 0).With(Instruction.PressHeight, 0).With(Instruction.Mentality, 1));
        AwayPress = lab.Reference(2, instructions: balanced.With(Instruction.PressHeight, 2).With(Instruction.PressIntensity, 2));
        HomeFast = lab.Reference(1, change: Runner(15));
        HomeSlow = lab.Reference(1, change: Runner(10));
        AwayFast = lab.Reference(2, change: Runner(15));
        AwaySlow = lab.Reference(2, change: Runner(10));
    }

    // Szene 30: Antritt und Schnelligkeit des Stürmers auf Platz 9.
    private static Func<int, PlayerProfile, PlayerProfile> Runner(int value) => (slot, profile) =>
        slot == 9 ? profile.With(PlayerAttribute.Acceleration, value).With(PlayerAttribute.Pace, value) : profile;
}

// Ein Lauf einer Szene mit seinem Startwert. Die Szene öffnet ihre Bühne und zählt ihre Ausgänge.
internal sealed class SceneRun
{
    internal readonly Lab Lab;
    internal readonly SceneSides Sides;
    internal readonly ulong Seed;
    internal readonly Dictionary<string, (long Hits, long Trials)> Counts;
    internal Stage? Stage;
    // Zeichnet den Lauf für den 2D-Debugger auf.
    internal Recording? Recording;

    internal SceneRun(Lab lab, SceneSides sides, ulong seed, Dictionary<string, (long, long)> counts) =>
        (Lab, Sides, Seed, Counts) = (lab, sides, seed, counts);

    // Leeres Feld, oder mit «full» alle 22 Spieler in der Anstossaufstellung.
    internal Stage Open(bool full = false, MatchSide? home = null, MatchSide? away = null)
    {
        Stage = new Stage(Lab, Seed, home ?? Sides.Home, away ?? Sides.Away, full, Counts);
        if (Recording != null)
        {
            Recording.Attach(Stage.E);
            Stage.Tap = Recording.Capture;
        }
        return Stage;
    }
}

// Die 30 Szenen nach ME-81 und V25. Mannschaft 0 ist die beobachtete Mannschaft und spielt in Richtung +x.
// Vorgegeben wird nur, was V25 nennt. Alles Weitere entscheidet die Engine wie in einer Partie.
internal static class Catalogue
{
    internal const int Count = 30;
    private const int Keeper1 = Stage.Slots;

    internal static readonly Action<SceneRun>[] Scenes =
    {
        Penalty, OneOnOne, FreeShot, LongShot, TightAngle, Header, FreeKick, Rebound, CounterTwo, CounterThree,
        Cross, Overlap, ThroughBall, PositionalAttack, TakeOn, Switch, PressingTrap, ShortGoalKick, HighLine, LastMan,
        AerialDuel, Cutback, Corner, WideFreeKick, ThrowIn, LongGoalKick, KickOff, Shootout, BackPass, FootRace
    };

    private static int Wing(Stage s) => s.Dice.NextInt(0, 2) == 0 ? 1 : -1;
    private static bool Field(int actor, int side) => actor >= 0 && Stage.Side(actor) == side && actor % Stage.Slots != 0;
    private static bool Kind(MatchEvent e, PassKind kind) => (e.Detail & 7) == (int)kind;
    // Langer Ball: hohes Zuspiel über mindestens 30 m oder Befreiungsschlag.
    private static bool Long(MatchEvent e, int side) =>
        e.Side == side && (e.Type == Clearance || e.Type == Pass && Kind(e, PassKind.High) && e.Value >= 300);

    // Der Passgeber erhält den Ball als kurzes flaches Zuspiel und spielt ihn mit der ersten Gelegenheit weiter.
    // So bestimmen Annahme und Laufweg der Engine, wo der Stürmer im Moment des Passes steht.
    private static Func<bool> LayOff(Stage s, Actor passer, int fromX, int fromY, Action force)
    {
        int dx = passer.X / (Pitch.Metre / 10) - fromX, dy = passer.Y / (Pitch.Metre / 10) - fromY;
        int length = Math.Max(1, FixedMath.Length(dx, dy));
        s.Ball(fromX, fromY, 0, 9000 * dx / length, 9000 * dy / length, 0, 0);
        s.Kicker(passer);
        bool forced = false;
        return () =>
        {
            if (!forced && s.E.Owner == passer.Index) { forced = true; force(); }
            return false;
        };
    }

    // 1 · Strafstoss. Die Engine stellt beide Mannschaften nach ihren Regeln auf.
    private static void Penalty(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.Penalty, 0, 415, 0, s.V(P.PenaltyDelay));
        s.Run(6, Stop.Shot);
        var o = s.First(Shot, 0)?.Outcome ?? EventOutcome.None;
        s.Count("Tor", o == EventOutcome.Scored);
        s.Count("Torhueter", Stage.Saved(o));
        s.Count("Daneben", Stage.Wide(o));
    }

    // 2 · Eins-gegen-eins: Stürmer mit Ball zentral 30 m vor dem Tor, Verteidiger 4 m dahinter.
    private static void OneOnOne(SceneRun c)
    {
        var s = c.Open();
        s.Put(0, 9, 220, 0);
        s.Put(1, 2, 180, 0, 525, 0);
        s.KeeperInPosition(225, 0);
        s.Give(0, 9);
        s.Run(15, Stop.Turnover | Stop.Shot);
        var shot = s.First(Shot, 0);
        var o = shot?.Outcome ?? EventOutcome.None;
        bool secured = shot == null && (s.E.Holder == Keeper1 || s.Has(KeeperClaim, EventOutcome.Held, 1));
        s.Count("Tor", o == EventOutcome.Scored);
        s.Count("Torhueter", Stage.Saved(o) || secured);
        s.Count("Daneben", Stage.Wide(o));
        s.Count("Gestellt", o == EventOutcome.Blocked || shot == null && !secured && !s.Has(Foul, 1));
    }

    private static void ShotScene(Stage s, bool blocked)
    {
        s.Run(4, Stop.Shot);
        var o = s.First(Shot, 0)?.Outcome ?? EventOutcome.None;
        s.Count("Tor", o == EventOutcome.Scored);
        s.Count("Parade", Stage.Saved(o));
        if (blocked) s.Count("Geblockt", o == EventOutcome.Blocked);
        s.Count("Daneben", Stage.Wide(o));
    }

    // 3 · Freier Schuss aus 11 m zentral aus dem Lauf, Torhüter in Position.
    private static void FreeShot(SceneRun c)
    {
        var s = c.Open();
        var shooter = s.Put(0, 9, 410, 0);
        Stage.Moving(shooter, 50, 0);
        s.KeeperInPosition(415, 0);
        s.Give(0, 9);
        s.Force(shooter, PlanKind.Shot, 525, 0);
        ShotScene(s, false);
    }

    // 4 · Schuss aus 20 m zentral, ein Verteidiger 2 m vor dem Ball.
    private static void LongShot(SceneRun c)
    {
        var s = c.Open();
        var shooter = s.Put(0, 9, 320, 0);
        s.Put(1, 2, 345, 0);
        s.KeeperInPosition(325, 0);
        s.Give(0, 9);
        s.Force(shooter, PlanKind.Shot, 525, 0);
        ShotScene(s, true);
    }

    // 5 · Spitzer Winkel: Ball 6 m vor der Torlinie und 10 m neben der Tormitte.
    private static void TightAngle(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        var shooter = s.Put(0, 9, 460, 100 * wing, 525, 0);
        s.KeeperInPosition(465, 100 * wing);
        s.Give(0, 9);
        s.Force(shooter, PlanKind.Shot, 525, 0);
        ShotScene(s, false);
    }

    // 6 · Kopfball nach Flanke: Der Ball fällt 8 m zentral vor dem Tor, ein Gegenspieler geht mit ins Luftduell.
    private static void Header(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        s.Put(0, 9, 435, 0, 490, 300 * wing);
        s.Put(1, 2, 453, -5 * wing, 490, 300 * wing);
        s.KeeperInPosition(490, 300 * wing);
        s.Lob(490, 300 * wing, 445, 0, 22, 30, 0);
        s.Run(6, Stop.Turnover);
        var duel = s.First(MatchEventType.AerialDuel);
        s.Count("Luftduell", duel != null && duel.Value.Side == 0);
        s.Count("AufsTor", s.Any(e => e.Type == Shot && e.Side == 0 && (e.Detail & 7) == (int)ShotKind.Header && Stage.OnTarget(e.Outcome)));
        s.Count("Tor", s.Goal());
    }

    // 7 · Direkter Freistoss aus 22 m zentral. Die Engine stellt die Mauer mit vier Spielern.
    private static void FreeKick(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.DirectFreeKick, 0, 305, 0, s.V(P.FreeKickDelay));
        s.Run(5, Stop.Shot);
        var o = s.First(Shot, 0, 1)?.Outcome ?? EventOutcome.None;
        s.Count("Tor", o == EventOutcome.Scored);
        s.Count("Parade", Stage.Saved(o));
        s.Count("Mauer", o == EventOutcome.Blocked);
        s.Count("Daneben", Stage.Wide(o));
    }

    // 8 · Abpraller: freier Ball 7 m vor dem Tor, Stürmer und Verteidiger je 4 m entfernt.
    private static void Rebound(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        s.Put(0, 9, 415, 0);
        s.Put(1, 2, 455, 40 * wing, 455, 0);
        s.KeeperInPosition(455, 0);
        s.Ball(455, 0);
        s.Run(3);
        s.Count("Stuermer", s.FirstTouch == 9);
        s.Count("Tor", s.Goal(0, 3));
    }

    private static void CounterScene(Stage s)
    {
        s.Run(15, Stop.Turnover);
        bool shot = s.Has(Shot, 0), offside = s.Has(Offside, 0);
        s.Count("Abschluss", shot);
        s.Count("Tor", s.Goal());
        s.Count("Ballgewinn", !shot && !offside && s.Any(e => e.Side == 1 && e.Player != 0
            && (e.Type == Recovery || e.Type == Tackle && e.Outcome == EventOutcome.Clean)));
        s.Count("Abseits", offside);
    }

    // 9 · Konter 2 gegen 1 ab der Mittellinie, alle im Lauf.
    private static void CounterTwo(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        Stage.Moving(s.Put(0, 9, 0, 0), 55, 0);
        Stage.Moving(s.Put(0, 10, -5, 160 * wing), 60, 0);
        Stage.Moving(s.Put(1, 2, 150, 40 * wing), 35, 0);
        s.KeeperInPosition(5, 0);
        s.Give(0, 9);
        CounterScene(s);
    }

    // 10 · Konter 3 gegen 2 ab der Mittellinie, alle im Lauf.
    private static void CounterThree(SceneRun c)
    {
        var s = c.Open();
        Stage.Moving(s.Put(0, 9, 0, 0), 55, 0);
        Stage.Moving(s.Put(0, 10, -5, 170), 60, 0);
        Stage.Moving(s.Put(0, 8, -5, -170), 60, 0);
        Stage.Moving(s.Put(1, 2, 150, -55), 35, 0);
        Stage.Moving(s.Put(1, 3, 150, 55), 35, 0);
        s.KeeperInPosition(5, 0);
        s.Give(0, 9);
        CounterScene(s);
    }

    // 11 · Flanke vom rechten Flügel, zwei Stürmer gegen drei Verteidiger im Strafraum.
    private static void Cross(SceneRun c)
    {
        var s = c.Open();
        var crosser = s.Put(0, 8, 450, 280);
        Stage.Moving(s.Put(0, 9, 425, -30), 40, 0);
        Stage.Moving(s.Put(0, 10, 435, 50), 40, 0);
        s.Put(1, 2, 455, -40);
        s.Put(1, 3, 460, 20);
        s.Put(1, 4, 465, 90);
        s.KeeperInPosition(455, 280);
        s.Give(0, 8);
        s.Force(crosser, PlanKind.Pass, 455, 10, PassKind.Cross);
        s.Run(8, Stop.Turnover);
        int first = s.FirstTouch;
        s.Count("Mitspieler", first >= 0 && Stage.Side(first) == 0);
        s.Count("Abschluss", s.Has(Shot, 0));
        s.Count("Tor", s.Goal());
        s.Count("Torhueter", first == Keeper1);
        s.Count("Klaerung", Field(first, 1));
    }

    // 12 · Hinterlaufen: Flügelspieler mit Ball vor seinem Gegenspieler, der Aussenverteidiger sprintet aussen vorbei.
    private static void Overlap(SceneRun c)
    {
        var s = c.Open();
        s.Put(0, 8, 250, 200);
        Stage.Moving(s.Put(0, 4, 215, 285), 70, 0);
        s.Put(1, 4, 290, 200);
        s.Put(1, 3, 400, 80);
        s.KeeperInPosition(255, 200);
        s.Give(0, 8);
        bool entered = false;
        s.Run(8, Stop.Turnover, watch: () =>
        {
            entered |= s.E.Owner >= 0 && Stage.Side(s.E.Owner) == 0 && Pitch.InArea(s.E.Ball.X, s.E.Ball.Y, 1);
            return false;
        });
        s.Count("Angespielt", s.Any(e => e.Type == Pass && e.Side == 0 && e.Outcome == EventOutcome.Completed && e.Other == 4));
        s.Count("Flanke", entered || s.Any(e => e.Type == Pass && e.Side == 0 && Kind(e, PassKind.Cross)));
        s.Count("Ballverlust", s.Has(Recovery, 1) || s.RestartFor(1) || s.E.Holder == Keeper1);
    }

    // 13 · Steilpass: Spielmacher 35 m zentral vor dem Tor, Stürmer auf Höhe der Viererkette.
    private static void ThroughBall(SceneRun c)
    {
        var s = c.Open();
        var maker = s.Put(0, 6, 175, 0);
        var striker = s.Put(0, 9, 340, 60);
        s.Put(1, 1, 335, -190);
        s.Put(1, 2, 340, -50);
        s.Put(1, 3, 340, 90);
        s.Put(1, 4, 335, 210);
        s.KeeperInPosition(175, 0);
        var watch = LayOff(s, maker, 115, -40, () => s.Force(maker, PlanKind.Pass, 420, 20, PassKind.Through, striker.Index));
        s.Run(8, Stop.Touch | Stop.Turnover, watch: watch);
        int first = s.FirstTouch;
        bool offside = s.Has(Offside, 0);
        s.Count("Stuermer", !offside && first == 9);
        s.Count("Abseits", offside);
        s.Count("Abgefangen", !offside && Field(first, 1));
        s.Count("Torhueter", !offside && first == Keeper1);
        s.Count("Aus", !offside && first < 0 && s.Has(OutOfPlay));
    }

    // 14 · Positionsangriff 10 gegen 10 gegen einen tiefen Block, 30 Sekunden.
    private static void PositionalAttack(SceneRun c)
    {
        var s = c.Open(full: true, away: c.Sides.AwayDeep);
        int[] home = { -350, 0, 100, -250, 40, -80, 40, 80, 100, 250, 260, -230, 180, -60, 180, 60, 260, 230, 360, -50, 360, 50 };
        int[] away = { 515, 0, 400, -190, 410, -60, 410, 60, 400, 190, 310, -200, 320, -65, 320, 65, 310, 200, 220, -50, 220, 50 };
        for (int slot = 0; slot < Stage.Slots; slot++)
        {
            s.Put(0, slot, home[2 * slot], home[2 * slot + 1]);
            s.Put(1, slot, away[2 * slot], away[2 * slot + 1]);
        }
        s.Give(0, 6);
        s.Run(30, Stop.Turnover | Stop.Shot);
        bool shot = s.Has(Shot, 0);
        bool lost = !shot && (s.Has(Recovery, 1) || s.RestartFor(1) || s.E.Holder == Keeper1);
        s.Count("Abschluss", shot);
        s.Count("Ballverlust", lost);
        s.Count("Gehalten", !shot && !lost);
    }

    // 15 · Dribbling 1 gegen 1 am Flügel: Der Flügelspieler geht auf seinen Gegenspieler zu.
    private static void TakeOn(SceneRun c)
    {
        var s = c.Open();
        var winger = s.Put(0, 8, 300, 250);
        var back = s.Put(1, 4, 340, 245);
        s.Give(0, 8);
        s.Force(winger, PlanKind.Dribble, 480, 250);
        string result = "";
        int scanned = -1;
        s.Run(8, Stop.Dead, watch: () =>
        {
            int index = 0;
            foreach (var e in s.Events())
            {
                if (index++ <= scanned) continue;
                scanned = index - 1;
                if (e.Type == Foul) result = e.Side == 1 ? "Foul" : "Rest";
                else if (e.Type == MatchEventType.TakeOn && e.Side == 0) result = "Vorbei";
                else if (e.Type == Tackle && e.Side == 1 && e.Outcome == EventOutcome.Clean || e.Type == Recovery && e.Side == 1) result = "Ballgewinn";
                else if (e.Type == Tackle && e.Side == 1 && e.Outcome == EventOutcome.Deflected || e.Type == OutOfPlay
                    || e.Type == Clearance && e.Side == 1) result = "Frei";
                if (result.Length > 0) return true;
            }
            // Ohne Zweikampf vorbei: Der Flügelspieler führt den Ball zwei Meter hinter dem Verteidiger.
            if (s.E.Owner == winger.Index && winger.X > back.X + 2 * Pitch.Metre) { result = "Vorbei"; return true; }
            return false;
        });
        s.Count("Vorbei", result == "Vorbei");
        s.Count("Ballgewinn", result == "Ballgewinn");
        s.Count("Foul", result == "Foul");
        s.Count("Frei", result == "Frei");
    }

    // 16 · Verlagerung: hoher Ball über 45 m auf den Flügelspieler, ein Gegenspieler 6 m entfernt.
    private static void Switch(SceneRun c)
    {
        var s = c.Open();
        var passer = s.Put(0, 6, -5, -220);
        var target = s.Put(0, 8, 150, 205);
        s.Put(1, 4, 190, 160);
        s.Put(1, 2, 290, 40);
        s.KeeperInPosition(0, -220);
        s.Give(0, 6);
        s.Force(passer, PlanKind.Pass, 150, 205, PassKind.High, target.Index);
        s.Run(8, Stop.Turnover, watch: () => s.Touches.Count > 0 && (s.E.Owner >= 0 || s.Has(Reception)));
        int first = s.FirstTouch;
        s.Count("Annahme", first == 8 && s.Has(Reception, EventOutcome.Clean, 0));
        s.Count("Abgefangen", first >= 0 && Stage.Side(first) == 1);
        s.Count("Aus", first < 0 && s.Has(OutOfPlay));
    }

    // 17 · Pressingfalle an der Seitenlinie: Der Aussenverteidiger am Ball, drei Gegner schliessen ihn ein.
    private static void PressingTrap(SceneRun c)
    {
        var s = c.Open(away: c.Sides.AwayPress);
        s.Put(0, 0, -495, 0);
        s.Put(0, 1, -150, -318);
        s.Put(0, 2, -290, -140);
        s.Put(0, 5, -60, -305);
        s.Put(0, 6, -110, -170);
        s.Put(1, 9, -112, -300, -150, -318);
        s.Put(1, 10, -150, -272, -150, -318);
        s.Put(1, 7, -190, -296, -150, -318);
        s.Put(1, 5, -72, -290);
        s.Put(1, 6, -122, -182);
        s.Give(0, 1);
        s.Run(6, Stop.Turnover);
        string result = "";
        foreach (var e in s.Events())
        {
            if (e.Side == 1 && (e.Type == Recovery || e.Type == Tackle && e.Outcome == EventOutcome.Clean)) result = "Ballgewinn";
            else if (Long(e, 0)) result = "Befreiung";
            else if (e.Type == Foul || e.Type == OutOfPlay) result = "FoulEinwurf";
            if (result.Length > 0) break;
        }
        if (result.Length == 0 && s.Keeps(0)) result = "Loesung";
        s.Count("Ballgewinn", result == "Ballgewinn");
        s.Count("Befreiung", result == "Befreiung");
        s.Count("Loesung", result == "Loesung");
        s.Count("FoulEinwurf", result == "FoulEinwurf");
    }

    // 18 · Kurzer Abstoss gegen hohes Pressing mit vollen Mannschaften. Die Engine stellt beide nach ihren Abstossregeln
    // auf. Die Mannschaft am Ball spielt kurze Pässe, der Gegner presst hoch.
    private static void ShortGoalKick(SceneRun c)
    {
        var s = c.Open(full: true, home: c.Sides.HomeShort, away: c.Sides.AwayPress);
        s.E.SceneRestart(RestartKind.GoalKick, 0, -470, 60 * Wing(s), s.V(P.GoalKickDelay));
        bool built = false;
        s.Run(15, Stop.Turnover, watch: () => built = s.E.Owner >= 0 && Stage.Side(s.E.Owner) == 0 && s.E.Ball.X > 0);
        string result = "";
        foreach (var e in s.Events())
        {
            if (e.Type == Recovery && e.Side == 1) result = e.X / 2 < -175 && e.Tick - s.Start <= Stage.Ticks(10) ? "Ballgewinn" : "Rest";
            else if (Long(e, 0)) result = "LangerBall";
            if (result.Length > 0) break;
        }
        if (result.Length == 0 && built) result = "Aufbau";
        s.Count("Ballgewinn", result == "Ballgewinn");
        s.Count("Aufbau", result == "Aufbau");
        s.Count("LangerBall", result == "LangerBall");
    }

    // 19 · Hohe Abwehrlinie gegen einen langen Ball hinter die Kette, Stürmer an der Schulter des Verteidigers.
    private static void HighLine(SceneRun c)
    {
        var s = c.Open();
        var passer = s.Put(0, 6, -150, 0);
        var striker = s.Put(0, 9, 90, 40);
        s.Put(1, 1, 100, -200);
        s.Put(1, 2, 100, -60);
        s.Put(1, 3, 100, 70);
        s.Put(1, 4, 100, 200);
        s.KeeperInPosition(-150, 0);
        var watch = LayOff(s, passer, -210, -40, () => s.Force(passer, PlanKind.Pass, 270, 40, PassKind.High, striker.Index));
        s.Run(10, Stop.Touch | Stop.Turnover, watch: watch);
        int first = s.FirstTouch;
        bool offside = s.Has(Offside, 0);
        s.Count("Abseits", offside);
        s.Count("Verteidiger", !offside && first >= 0 && Stage.Side(first) == 1);
        s.Count("Stuermer", !offside && first == 9);
    }

    // 20 · Letzter Mann: Stürmer im Lauf allein vor dem Tor, der letzte Verteidiger 1,5 m seitlich dahinter.
    private static void LastMan(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        Stage.Moving(s.Put(0, 9, 295, 0), 60, 0);
        Stage.Moving(s.Put(1, 2, 288, 13 * wing, 525, 0), 60, 0);
        s.KeeperInPosition(300, 0);
        s.Give(0, 9);
        s.Run(12, Stop.Turnover, watch: () => s.Has(Shot, 0));
        string result = "";
        foreach (var e in s.Events())
        {
            if (e.Type == Foul) result = e.Side == 1 ? "Foul" : "Rest";
            else if (e.Side == 1 && e.Player != 0 && (e.Type == Recovery || e.Type == Tackle && e.Outcome == EventOutcome.Clean)) result = "Ballgewinn";
            else if (e.Type == Shot && e.Side == 0) result = "Abschluss";
            if (result.Length > 0) break;
        }
        bool red = false;
        if (result == "Foul")
        {
            // Die Karte folgt in der Unterbrechung nach dem Pfiff.
            s.Settle();
            red = s.Any(e => e.Type == Card && e.Side == 1 && e.Detail == (int)CardKind.Red);
        }
        s.Count("Ballgewinn", result == "Ballgewinn");
        s.Count("FoulRot", red);
        s.Count("Abschluss", result == "Abschluss");
    }

    // 21 · Luftduell nach einem Abschlag: zwei gleichwertige Spieler unter dem Ball, Mitspieler punktsymmetrisch verteilt.
    private static void AerialDuel(SceneRun c)
    {
        var s = c.Open();
        int from = Wing(s);
        s.Put(0, 6, -8, 0);
        s.Put(1, 6, 8, 0);
        s.Put(0, 7, -110, 60);
        s.Put(0, 5, -90, -140);
        s.Put(0, 9, 110, -70);
        s.Put(1, 7, 110, -60);
        s.Put(1, 5, 90, 140);
        s.Put(1, 9, -110, 70);
        s.Lob(-420 * from, 0, 0, 0, 22, 64, from > 0 ? 0 : 1);
        int winner = -1, second = -1;
        s.Run(10, Stop.Dead, watch: () =>
        {
            if (winner < 0)
            {
                var duel = s.First(MatchEventType.AerialDuel);
                if (duel != null) winner = duel.Value.Side;
                return false;
            }
            if (s.E.Owner >= 0) second = Stage.Side(s.E.Owner);
            return second >= 0;
        });
        if (winner >= 0) s.Count("Sieg", winner == 0);
        s.Count("Foul", s.Has(Foul));
        if (winner >= 0 && second >= 0) s.Count("ZweiterBall", second == winner);
    }

    // 22 · Rücklage in den Rückraum: Ball an der Grundlinie im Strafraum, zwei Angreifer gegen zwei Verteidiger.
    private static void Cutback(SceneRun c)
    {
        var s = c.Open();
        int wing = Wing(s);
        var wide = s.Put(0, 8, 495, 150 * wing);
        var target = s.Put(0, 9, 400, 15 * wing);
        Stage.Moving(target, 40, 0);
        s.Put(0, 10, 470, -45 * wing);
        s.Put(1, 2, 478, 20 * wing);
        s.Put(1, 3, 455, 75 * wing);
        s.KeeperInPosition(500, 150 * wing);
        s.Give(0, 8);
        s.Force(wide, PlanKind.Pass, 415, 15 * wing, PassKind.Back, target.Index);
        s.Run(6, Stop.Turnover);
        var shot = s.First(Shot, 0);
        s.Count("Abschluss", shot != null);
        s.Count("Tor", s.Goal());
        s.Count("Geblockt", shot != null ? shot.Value.Outcome == EventOutcome.Blocked
            : Field(s.FirstTouch, 1) || s.Has(Clearance, 1) || s.Has(Interception, 1));
    }

    private static void Delivery(Stage s, int seconds, bool counter)
    {
        bool away = false;
        s.Run(seconds, counter ? Stop.Dead : Stop.Turnover,
            watch: () => { away |= s.E.Owner >= 0 && Stage.Side(s.E.Owner) == 1 && s.E.Ball.X < 0; return false; });
        int first = s.FirstTouch;
        s.Count("Angreifer", first >= 0 && Stage.Side(first) == 0);
        s.Count("Abschluss", s.Has(Shot, 0));
        s.Count("Tor", s.Goal());
        if (!counter) return;
        s.Count("Torhueter", first == Keeper1);
        s.Count("Konter", away);
    }

    // 23 · Ecke mit vollen Mannschaften. Die Engine stellt nach ihren Eckballregeln auf: sechs Angreifer im Strafraum.
    private static void Corner(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.Corner, 0, 525, 340 * Wing(s), s.V(P.CornerDelay));
        Delivery(s, 15, true);
    }

    // 24 · Freistoss aus dem Halbfeld, 30 m vor dem Tor, als Hereingabe.
    private static void WideFreeKick(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.DirectFreeKick, 0, 285, 190 * Wing(s), s.V(P.FreeKickDelay));
        Delivery(s, 8, false);
    }

    // 25 · Einwurf im Angriffsdrittel.
    private static void ThrowIn(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.ThrowIn, 0, 400, 340 * Wing(s), s.V(P.ThrowInDelay));
        s.Run(5);
        s.Count("Gehalten", s.Goal() || s.Keeps(0));
    }

    // 26 · Langer Abstoss: Die Mannschaft spielt lange Bälle.
    private static void LongGoalKick(SceneRun c)
    {
        var s = c.Open(full: true, home: c.Sides.HomeLong);
        s.E.SceneRestart(RestartKind.GoalKick, 0, -470, 60 * Wing(s), s.V(P.GoalKickDelay));
        s.Run(12, Stop.Dead, watch: () => s.Touches.Count > 0 && s.E.Owner >= 0);
        s.Count("ZweiterBall", s.Keeps(0));
    }

    // 27 · Anstoss.
    private static void KickOff(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneRestart(RestartKind.KickOff, 0, 0, 0, s.V(P.KickOffDelay));
        bool played = s.Execute(), breach = !played;
        // Bei der Ausführung steht jeder in der eigenen Hälfte, der Gegner mindestens 9,15 m vom Ball entfernt.
        for (int i = 0; i < 2 * Stage.Slots && played; i++)
        {
            var actor = s.E.Actors[i];
            if (actor == null) continue;
            if (i < Stage.Slots) breach |= actor.X > Pitch.Metre;
            else breach |= actor.X < 0 || FixedMath.Length(actor.X, actor.Y) < Pitch.CircleRadius - Pitch.Metre / 5;
        }
        s.Run(10);
        s.Count("Gehalten", s.Goal() || s.Keeps(0));
        s.Count("Regelverstoss", breach);
    }

    // 28 · Elfmeterschiessen mit vollen Mannschaften. Reihenfolge und Abbruch prüft das Labor selbst nach.
    private static void Shootout(SceneRun c)
    {
        var s = c.Open(full: true);
        s.E.SceneShootout();
        s.Execute();
        for (int guard = 0; guard < 200_000 && !s.E.Finished; guard++) s.Step();
        var kicks = new List<MatchEvent>();
        foreach (var e in s.Events())
            if (e.Type == ShootoutKick) kicks.Add(e);
        long scored = 0;
        foreach (var kick in kicks) if (kick.Outcome == EventOutcome.Scored) scored++;
        s.Count("Verwandelt", scored, kicks.Count);
        s.Count("Sieger", s.E.Finished && s.E.ShootoutHome != s.E.ShootoutAway);
        s.Count("Regelgerecht", s.E.Finished && ShootoutByTheRules(kicks));
    }

    // Abwechselnd, jeder Spieler höchstens einmal je Durchgang der Mannschaft, Ende genau mit der Entscheidung.
    internal static bool ShootoutByTheRules(IReadOnlyList<MatchEvent> kicks)
    {
        var goals = new int[2];
        var taken = new int[2];
        var used = new[] { new HashSet<int>(), new HashSet<int>() };
        for (int i = 0; i < kicks.Count; i++)
        {
            int side = kicks[i].Side;
            if (side > 1 || i > 0 && side == kicks[i - 1].Side) return false;
            if (!used[side].Add(kicks[i].Player)) return false;
            if (used[side].Count == Stage.Slots) used[side].Clear();
            taken[side]++;
            if (kicks[i].Outcome == EventOutcome.Scored) goals[side]++;
            if (ShootoutDecided(goals, taken) != (i == kicks.Count - 1)) return false;
        }
        return kicks.Count > 0;
    }

    internal static bool ShootoutDecided(int[] goals, int[] taken)
    {
        if (taken[0] > 5 || taken[1] > 5 || taken[0] == 5 && taken[1] == 5) return taken[0] == taken[1] && goals[0] != goals[1];
        return goals[0] > goals[1] + 5 - taken[1] || goals[1] > goals[0] + 5 - taken[0];
    }

    // 29 · Rückpass zum Torhüter unter Druck im eigenen Drittel.
    private static void BackPass(SceneRun c)
    {
        var s = c.Open(away: c.Sides.AwayPress);
        var back = s.Put(0, 2, -325, 60);
        var keeper = s.Put(0, 0, -495, 0);
        s.Put(0, 3, -400, -190);
        s.Put(0, 1, -330, -290);
        s.Put(0, 4, -330, 300);
        s.Put(0, 6, -190, -20);
        s.Put(1, 9, -292, 62);
        s.Put(1, 10, -370, -90);
        s.Put(1, 7, -180, -10);
        s.Give(0, 2);
        s.Force(back, PlanKind.Pass, -495, 0, PassKind.Back, keeper.Index);
        bool hand = false, safe = false;
        int third = -Pitch.HalfLength / 3;
        s.Run(10, Stop.Turnover, watch: () =>
        {
            hand |= s.E.Holder == keeper.Index && BackPassLocked(s.Events(), 0);
            safe = s.E.Ball.X > third && s.E.LastTouch >= 0 && Stage.Side(s.E.LastTouch) == 0;
            return safe;
        });
        s.Count("Hand", hand);
        s.Count("Sicher", safe);
        s.Count("Ballverlust", !safe && (s.Goal(1) || s.Any(e => e.Type == Recovery && e.Side == 1 && e.X * 1000 < third)));
    }

    // Unabhängige Prüfung der Rückpassregel aus den Ereignissen: Zuletzt hat ein Mitspieler den Ball absichtlich mit dem Fuss
    // gepasst oder eingeworfen, und seither hat ihn nur der eigene Torhüter berührt. Jede Berührung eines anderen Spielers,
    // auch der Abpraller vom Mitspieler, gibt den Ball frei. Nach dem Abspiel aus der Hand ist er ebenfalls frei.
    internal static bool BackPassLocked(IEnumerable<MatchEvent> events, int side)
    {
        bool locked = false;
        foreach (var e in events)
        {
            if (e.Side == side && e.Player == 0)
            {
                if (e.Type == KeeperRelease) locked = false;
                continue;
            }
            switch (e.Type)
            {
                case Pass: locked = e.Side == side && (e.Detail & 16) == 0; break;
                case MatchEventType.ThrowIn: locked = e.Side == side; break;
                case Reception: case Shot: case Clearance: case Touch: case Block: case Interception: case Recovery: case Carry:
                    locked = false;
                    break;
                case Tackle: case MatchEventType.AerialDuel:
                    if (e.Outcome == EventOutcome.Won) locked = false;
                    break;
            }
        }
        return locked;
    }

    // 30 · Laufduell über 40 m um einen freien Ball, Antritt und Schnelligkeit 15 gegen 10. Seiten und Mannschaft wechseln.
    private static void FootRace(SceneRun c)
    {
        bool swap = (c.Seed & 1) == 1;
        var s = c.Open(home: swap ? c.Sides.HomeSlow : c.Sides.HomeFast, away: swap ? c.Sides.AwayFast : c.Sides.AwaySlow);
        int wing = Wing(s);
        s.Put(0, 9, -200, 15 * wing);
        s.Put(1, 9, -200, -15 * wing, 200, 0);
        s.Ball(200, 0);
        s.Run(12, Stop.Touch);
        s.Count("Schneller", s.FirstTouch == (swap ? Stage.Slots + 9 : 9));
    }
}
