using System;

namespace FootballLegacy.Simulation.Match
{
    // Szenen (ME-81): Eine festgelegte Ausgangslage ersetzt den laufenden Zustand. Orte in Dezimetern ab Feldmitte,
    // x in Angriffsrichtung der Heimelf. Danach rechnet die Engine unverändert weiter.
    public sealed partial class MatchEngine
    {
        private readonly Actor[] bench = new Actor[Actor.Players];

        // Hält das Spiel an und setzt die Spielminute der ersten Halbzeit. Ohne keepPlayers verlassen alle
        // Spieler das Feld und kommen einzeln mit ScenePlayer zurück.
        public void SceneClear(int minute, bool keepPlayers)
        {
            if (Period != 1 || minute < 0 || minute >= Pitch.HalfMinutes) throw new ArgumentOutOfRangeException(nameof(minute));
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            ClearFlags();
            pendingCard = null;
            (Phase, Owner, Holder, kickReceiver, savePlane, advantageUntil, backPass, penaltyDirect) = (MatchPhase.Play, -1, -1, -1, 0, -1, false, false);
            (Possession, LastTouch, lastTeam, kicker, assistBy) = (-1, -1, -1, -1, -1);
            (control, releasedBy, carrier) = (-1, -1, -1);
            Tick = PeriodStart + minute * Pitch.TicksOfMinutes(1);
            (touchTick, kickTick, ownerSince, setPieceTick) = (Tick, Tick - 1000, Tick, -100_000);
            Ball.Place(0, 0);
            for (int side = 0; side < 2; side++)
                (Teams[side].Presser, Teams[side].Second, Teams[side].Chaser, Teams[side].Chaser2) = (-1, -1, -1, -1);
            for (int i = 0; i < Actor.Players; i++)
            {
                if (Actors[i] != null) bench[i] = Actors[i];
                if (!keepPlayers) Actors[i] = null;
                else if (Actors[i] != null) Reset(Actors[i]);
            }
            Predict();
        }

        private void Reset(Actor actor)
        {
            (actor.DownUntil, actor.NextDecision, actor.NextTouch, actor.NextTackle, actor.Airborne) = (0, Tick, Tick, Tick, 0);
            (actor.Plan, actor.Intent, actor.Mark, actor.Offside, actor.CommitUntil) = (PlanKind.None, Intent.Shape, -1, false, 0);
            for (int j = 0; j < Actor.Players; j++) actor.SeenTick[j] = -100_000;
            // Kein Blickpunkt aus der Lage davor: Der Körper bleibt, wie er gestellt wurde, bis der Spieler entscheidet.
            actor.WatchRun();
        }

        // Stellt einen Spieler der Startelf auf das Feld. Der Körper zeigt zum gegnerischen Tor.
        public void ScenePlayer(int side, int slot, int x, int y)
        {
            if (side < 0 || side > 1) throw new ArgumentOutOfRangeException(nameof(side));
            if (slot < 0 || slot >= Slots) throw new ArgumentOutOfRangeException(nameof(slot));
            int index = side * Slots + slot;
            var actor = Actors[index] ?? bench[index] ?? throw new InvalidOperationException("Der Platz ist nicht besetzt.");
            Actors[index] = actor;
            // Rolle und Position folgen dem aktuellen Stand der Mannschaft, auch nach einem Eingriff bei leerem Feld.
            Assign(Teams[side], actor);
            actor.Place(Math.Clamp(x, -Pitch.HalfLength / (M / 10), Pitch.HalfLength / (M / 10)) * (M / 10),
                Math.Clamp(y, -Pitch.HalfWidth / (M / 10), Pitch.HalfWidth / (M / 10)) * (M / 10), Teams[side].Dir > 0 ? 0 : 32768);
            Reset(actor);
        }

        // Gibt einem Spieler den Ball an den Fuss.
        public void SceneOwner(int side, int slot)
        {
            var actor = Actors[side * Slots + slot] ?? throw new InvalidOperationException("Der Spieler steht nicht auf dem Feld.");
            Ball.Place(actor.X + Teams[side].Dir * (M / 2), actor.Y);
            (Owner, Holder, ownerSince) = (actor.Index, -1, Tick);
            (Possession, LastTouch, lastTeam, touchTick, control) = (side, actor.Index, side, Tick, side);
            Predict();
        }

        // Legt einen freien Ball an einen Ort und gibt ihm eine Geschwindigkeit in Millimetern je Sekunde.
        public void SceneBall(int x, int y, int z, int vx, int vy, int vz, int lastSide = -1)
        {
            Ball.Place(x * (M / 10), y * (M / 10));
            Ball.Z = Math.Max(0, z) * (M / 10);
            Ball.Kick(vx, vy, vz);
            (Owner, Holder, Possession, LastTouch, lastTeam, touchTick, control) = (-1, -1, lastSide, -1, lastSide, Tick, lastSide);
            Predict();
        }

        // Setzt eine Spielfortsetzung an. Sie wird nach der genannten Zeit regulär ausgeführt.
        public void SceneRestart(RestartKind kind, int side, int x, int y, int seconds = 2)
        {
            if (kind == RestartKind.None) throw new ArgumentOutOfRangeException(nameof(kind));
            SetRestart(kind, side, x * (M / 10), y * (M / 10), seconds, false);
        }

        // Beginnt mit den Spielern auf dem Feld sofort ein Elfmeterschiessen. Danach ist die Partie beendet.
        public void SceneShootout()
        {
            if (Phase == MatchPhase.Finished || Phase == MatchPhase.Shootout) throw new InvalidOperationException("Die Partie läuft nicht mehr.");
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            StartShootout();
        }

        // Rechnet weiter, bis das Spiel unterbrochen ist oder die Zeit abläuft. Gibt die Zahl der Schritte zurück.
        public int SceneRun(int seconds)
        {
            int start = Tick, end = Tick + seconds * Pitch.TicksPerSecond;
            bool waiting = Phase == MatchPhase.Restart;
            while (Tick < end && Phase != MatchPhase.Finished)
            {
                Step();
                // Die angesetzte Spielfortsetzung läuft ab. Jede weitere Unterbrechung beendet die Szene.
                if (waiting) { if (Phase == MatchPhase.Play) waiting = false; }
                else if (Phase != MatchPhase.Play) break;
            }
            return Tick - start;
        }
    }
}
