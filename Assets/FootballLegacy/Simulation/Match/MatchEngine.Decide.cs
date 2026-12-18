using System;

namespace FootballLegacy.Simulation.Match
{
    // Wahrnehmung, Reaktionszeit und Entscheidungen ohne Ball (ME-10, ME-11, ME-15, ME-16).
    public sealed partial class MatchEngine
    {
        // Ein Spieler kennt nur, was er gesehen hat: das Halbfeld vor dem Körper, die nächste Umgebung
        // und alles beim Umblicken. Übersicht und Antizipation bestimmen, wie oft er sich umsieht.
        private void Perceive(Actor actor)
        {
            bool scan = Tick >= actor.NextScan;
            if (scan)
            {
                actor.NextScan = Tick + Math.Max(6, (V(P.ScanBase) - actor.Skill(PlayerAttribute.Vision) * V(P.ScanVision)
                    - actor.Skill(PlayerAttribute.Anticipation) * V(P.ScanAnticipation)) / 10);
                actor.Scans++;
            }
            int cos = FixedMath.Cos(actor.Facing), sin = FixedMath.Sin(actor.Facing), near = V(P.SenseRadius) * (M / 10);
            for (int j = 0; j < Actor.Players; j++)
            {
                var other = Actors[j];
                if (other == null || j == actor.Index) continue;
                int dx = other.X - actor.X, dy = other.Y - actor.Y;
                bool ahead = (long)dx * cos + (long)dy * sin >= 0;
                if (!scan && !ahead && (dx > near || dx < -near || dy > near || dy < -near)) continue;
                if (scan && !ahead) actor.LooksSeen++;
                (actor.SeenX[j], actor.SeenY[j], actor.SeenVX[j], actor.SeenVY[j], actor.SeenTick[j]) = (other.X, other.Y, other.VX, other.VY, Tick);
            }
        }

        // Vermuteter Ort eines anderen Spielers. Antizipation bestimmt, wie weit die Bewegung weitergedacht wird.
        internal void Believed(Actor actor, int j, out int x, out int y)
        {
            int age = Math.Min(Tick - actor.SeenTick[j], actor.Skill(PlayerAttribute.Anticipation) * V(P.AnticipationHorizon) / 10);
            if (age < 0) age = 0;
            x = actor.SeenX[j] + actor.SeenVX[j] * age;
            y = actor.SeenY[j] + actor.SeenVY[j] * age;
        }

        // Reaktionszeit in Rechenschritten aus Konzentration, Antizipation, Müdigkeit und Überraschung (ME-11).
        internal int Reaction(Actor actor, int surprise)
        {
            int concentration = actor.Skill(PlayerAttribute.Concentration), anticipation = actor.Skill(PlayerAttribute.Anticipation);
            int tenths = V(P.ReactBase) - concentration * V(P.ReactConcentration) - anticipation * V(P.ReactAnticipation)
                + actor.Tired * V(P.ReactTired) / 1000
                + (20 - concentration) * Math.Min(Minute, 120) * V(P.ReactLate) / 900
                + surprise * (25 - anticipation) * V(P.ReactSurprise) / 100;
            // Das Publikum hält die Heimelf wach (ME-63).
            if (actor.Team == 0) tenths -= V(P.CrowdReact) * Input.CrowdPermille / 1000;
            int ticks = Math.Max(2, (tenths + rng.NextInt(0, 10)) / 10);
            actor.Decisions++;
            actor.ReactionSum += ticks;
            return ticks;
        }

        // Alle Spieler nehmen ein unerwartetes Ereignis wahr und reagieren nach ihrer Reaktionszeit.
        private void Alert(int surprise, int except = -1)
        {
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null || i == except || actor.DownUntil > Tick) continue;
                actor.NextDecision = Tick + Reaction(actor, surprise);
            }
        }

        private void Decide(Actor actor)
        {
            if (actor.DownUntil > Tick) { actor.NextDecision = actor.DownUntil; return; }
            Perceive(actor);
            var team = TeamOf(actor);
            actor.SpeedCap = 1000;
            if (actor.Keeper) KeeperDecide(actor, team);
            else if (actor.Index == Owner) CarrierDecide(actor, team);
            else if (Owner < 0 && Holder < 0 && (team.Chaser == actor.Index || actor.Index == kickReceiver ||
                     (team.Chaser2 == actor.Index && Possession != team.Index))) Chase(actor, team);
            else if (Possession == team.Index) Support(actor, team);
            else Defend(actor, team);
            actor.NextDecision = Tick + Reaction(actor, 0);
        }

        // Zum freien Ball: zum frühesten erreichbaren Punkt der Bahn.
        private void Chase(Actor actor, TeamState team)
        {
            int ticks = Intercept(actor, out int x, out int y);
            actor.Intent = actor.Index == kickReceiver ? Intent.Receive : Intent.Chase;
            actor.MoveTo(x, y, Actor.Sprint);
            actor.Watch(Ball.X, Ball.Y);
            // Kurz vor der Ankunft entscheidet der Spieler, ob er direkt spielt (Direktpass, Direktabschluss).
            if (ticks <= V(P.FirstTimeWindow) && actor.Plan == PlanKind.None && !actor.Keeper && actor.FirstLook != touchTick)
            {
                actor.FirstLook = touchTick;
                ChooseAction(actor, team, true);
            }
        }

        private int Effort(Actor actor, int distance, bool urgent)
        {
            int workRate = actor.Skill(PlayerAttribute.WorkRate);
            int need = distance / (M / 10) * (V(P.EffortBase) + workRate * V(P.EffortWorkRate)) / 1000;
            // Entschlossenheit: mehr Intensität bei Rückstand (V11).
            if (TeamOf(actor).Goals < Teams[1 - actor.Team].Goals)
                need = need * (1000 + (actor.Skill(PlayerAttribute.Determination) - 10) * V(P.EffortDetermination)) / 1000;
            if (urgent) need = need * 3 / 2;
            return need > V(P.EffortSprint) ? Actor.Sprint : need > V(P.EffortRun) ? Actor.Run : need > V(P.EffortJog) ? Actor.Jog : Actor.Walk;
        }

        private void Go(Actor actor, int x, int y, bool urgent)
        {
            x = Math.Clamp(x, -Pitch.HalfLength + M / 2, Pitch.HalfLength - M / 2);
            y = Math.Clamp(y, -Pitch.HalfWidth + M / 2, Pitch.HalfWidth - M / 2);
            actor.MoveTo(x, y, Effort(actor, FixedMath.Length(x - actor.X, y - actor.Y), urgent));
            actor.Watch(Ball.X, Ball.Y);
        }

        // Verteidigen ohne Ball (ME-16, V5): Herausrücken, Absichern, Verschieben, Verfolgen von Läufen,
        // Abseitslinie halten und einfacher Deckungsschatten.
        private void Defend(Actor actor, TeamState team)
        {
            int dir = team.Dir, slot = actor.Slot;
            int goalX = -dir * Pitch.HalfLength;
            var carrier = Owner >= 0 ? Actors[Owner] : null;
            int ballX = Ball.X * dir;
            if (carrier != null && carrier.Team != team.Index)
            {
                int intensity = team.Ins[Instruction.PressIntensity];
                bool zone = ballX <= rules.PressLine[team.Ins[Instruction.PressHeight]] * M;
                int gap = Distance(actor, carrier);
                bool engage = zone || gap < V(P.EngageRadius) * M || ballX < -Pitch.HalfLength + V(P.EngageDepth) * M;
                if (team.Presser == actor.Index && engage)
                {
                    // Aus der Distanz wird im Sprint angelaufen, in der Nähe gebremst und gestellt.
                    Press(actor, carrier, team, intensity == 2 || intensity == 1 && gap > V(P.PressSprintFrom) * M);
                    return;
                }
                if (team.Second == actor.Index && engage && (intensity == 2 || (intensity == 1 && gap < V(P.SecondPressRadius) * M)))
                {
                    if (intensity == 2) Press(actor, carrier, team, true);
                    else
                    {
                        // Absichern: hinter dem Anlaufenden auf der Linie zum eigenen Tor.
                        int length = Math.Max(1, FixedMath.Length(goalX - carrier.X, -carrier.Y));
                        int cover = V(P.CoverDistance) * M;
                        actor.Intent = Intent.Cover;
                        Go(actor, carrier.X + (int)((long)(goalX - carrier.X) * cover / length), carrier.Y + (int)((long)-carrier.Y * cover / length), true);
                    }
                    return;
                }
            }

            int anchorX = team.AnchorX[slot], anchorY = team.AnchorY[slot];
            int targetX = anchorX, targetY = anchorY, chase = 0;
            bool tracking = false;
            // Gegenspieler in der eigenen Zone suchen. Der bisherige bleibt, solange er in der Nähe ist.
            int radius = V(P.MarkRadius) * M, best = -1, bestDistance = int.MaxValue;
            int from = (1 - team.Index) * Slots;
            for (int j = from + 1; j < from + Slots; j++)
            {
                if (Actors[j] == null) continue;
                Believed(actor, j, out int ox, out int oy);
                int distance = FixedMath.Length(ox - anchorX, oy - anchorY);
                if (j == actor.Mark) distance = distance * 2 / 3;
                if (distance < radius && distance < bestDistance) (best, bestDistance) = (j, distance);
            }
            actor.Mark = best;
            if (best >= 0)
            {
                Believed(actor, best, out int ox, out int oy);
                int space = Math.Max(M / 2, (V(P.MarkDistance) - actor.Skill(PlayerAttribute.Marking) * V(P.MarkPerPoint)) * (M / 1000));
                int mx, my;
                bool shadow = actor.Guard.Tightness < V(P.ShadowTightness) && (ox - actor.X) * dir < 0;
                if (shadow)
                {
                    // Deckungsschatten: auf der Passlinie zwischen Ball und dem Gegner im Rücken.
                    int length = Math.Max(1, FixedMath.Length(Ball.X - ox, Ball.Y - oy));
                    mx = ox + (int)((long)(Ball.X - ox) * space * 2 / length);
                    my = oy + (int)((long)(Ball.Y - oy) * space * 2 / length);
                }
                else
                {
                    int length = Math.Max(1, FixedMath.Length(goalX - ox, -oy));
                    mx = ox + (int)((long)(goalX - ox) * space / length);
                    my = oy + (int)((long)-oy * space / length);
                }
                // Läufe verfolgen: Läuft der Gegner Richtung Tor, bleibt der Verteidiger bei ihm. Sein Ziel liegt dort,
                // wo der Gegner gleich sein wird.
                int pace = actor.SeenVX[best] * -dir;
                tracking = pace > V(P.TrackSpeed) && actor.Guard.TrackBack >= 50;
                if (tracking)
                {
                    mx += actor.SeenVX[best] * V(P.TrackLead);
                    my += actor.SeenVY[best] * V(P.TrackLead);
                    chase = pace > V(P.TrackSprint) ? Actor.Sprint : Actor.Run;
                }
                // Im Deckungsschatten zählt die Passlinie, nicht die Enge der Manndeckung.
                int weight = tracking ? 100 : shadow ? V(P.ShadowWeight) : actor.Guard.Tightness;
                targetX = anchorX + (mx - anchorX) * weight / 100;
                targetY = anchorY + (my - anchorY) * weight / 100;
            }
            // Stellungsspiel: Abweichung von der Sollposition.
            int error = (21 - actor.Skill(PlayerAttribute.Positioning)) * V(P.PositionError) * (M / 1000) * 1000 / actor.Suitability;
            targetX += Gauss(error);
            targetY += Gauss(error);
            // Abseitslinie halten: Die letzte Linie fällt nicht hinter die gemeinsame Höhe, ausser beim Verfolgen.
            if (actor.Guard.TrackBack == 100 && !tracking && targetX * dir < team.Back) targetX = team.Back * dir;
            actor.Intent = best >= 0 ? Intent.Mark : Intent.Shape;
            if (tracking)
            {
                // Beim Verfolgen hält der Verteidiger das Tempo des Läufers, statt nach Wegstrecke zu dosieren.
                actor.MoveTo(Math.Clamp(targetX, -Pitch.HalfLength + M / 2, Pitch.HalfLength - M / 2),
                    Math.Clamp(targetY, -Pitch.HalfWidth + M / 2, Pitch.HalfWidth - M / 2), chase);
                actor.Watch(Ball.X, Ball.Y);
                return;
            }
            Go(actor, targetX, targetY, (targetX - actor.X) * dir < -8 * M);
        }

        // Herausrücken auf den Ballführenden. Der Laufweg stellt die Passlinie zum gefährlichsten Mitspieler zu.
        private void Press(Actor actor, Actor carrier, TeamState team, bool sprint)
        {
            int goalX = -team.Dir * Pitch.HalfLength;
            int gx = goalX - carrier.X, gy = -carrier.Y;
            int length = Math.Max(1, FixedMath.Length(gx, gy));
            // Der Entschluss zum Angriff: Sonst hält der Verteidiger Abstand und stellt den Weg zu.
            if (actor.CommitUntil <= Tick && actor.NextTackle <= Tick && Distance(actor, carrier) < V(P.CommitRange) * (M / 10) &&
                Chance(V(P.CommitChance) + rules.PressCommit[team.Ins[Instruction.PressIntensity]]
                    + (actor.Skill(PlayerAttribute.Aggression) - 10) * V(P.CommitAggression)
                    + (ToBall(carrier) > V(P.FootReach) * (M / 100) ? V(P.CommitLoose) : 0)))
                actor.CommitUntil = Tick + V(P.CommitTicks);
            if (actor.CommitUntil > Tick)
            {
                actor.Intent = Intent.Press;
                actor.MoveTo(Ball.X + Ball.VX * 2, Ball.Y + Ball.VY * 2, Actor.Sprint);
                actor.Watch(Ball.X, Ball.Y);
                return;
            }
            int stand = V(P.PressStand) * (M / 10);
            int x = carrier.X + (int)((long)gx * stand / length), y = carrier.Y + (int)((long)gy * stand / length);
            int receiver = DangerousMate(carrier);
            if (receiver >= 0)
            {
                var mate = Actors[receiver];
                int rl = Math.Max(1, Distance(mate, carrier));
                x += (int)((long)(mate.X - carrier.X) * stand / 2 / rl);
                y += (int)((long)(mate.Y - carrier.Y) * stand / 2 / rl);
            }
            // Der Laufweg führt dorthin, wo der Ballführende beim Eintreffen sein wird.
            int lead = Math.Min(V(P.PressLead), TicksTo(actor, x, y));
            actor.Intent = Intent.Press;
            actor.MoveTo(x + carrier.VX * lead, y + carrier.VY * lead, sprint ? Actor.Sprint : Actor.Run);
            actor.Watch(carrier.X, carrier.Y);
        }

        // Nächster Mitspieler des Ballführenden, der näher am Tor steht.
        private int DangerousMate(Actor carrier)
        {
            var team = TeamOf(carrier);
            int best = -1, bestDistance = 25 * M;
            for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
            {
                var mate = Actors[i];
                if (mate == null || mate == carrier || (mate.X - carrier.X) * team.Dir <= 0) continue;
                int distance = Distance(mate, carrier);
                if (distance < bestDistance) (best, bestDistance) = (i, distance);
            }
            return best;
        }

        // Bewegung ohne Ball im Angriff (ME-15, V5): Strafraumzonen besetzen, Hinterlaufen, Tiefenlauf,
        // Entgegenkommen, Einrücken (über den Anker) und Freilaufen.
        private void Support(Actor actor, TeamState team)
        {
            int dir = team.Dir, slot = actor.Slot;
            var role = actor.Role;
            int anchorX = team.AnchorX[slot], anchorY = team.AnchorY[slot];
            int ballX = Ball.X * dir, selfX = actor.X * dir;
            var carrier = Owner >= 0 ? Actors[Owner] : kickReceiver >= 0 ? Actors[kickReceiver] : null;
            if (carrier == null || carrier.Team != team.Index || carrier == actor)
            {
                actor.Intent = Intent.Shape;
                Go(actor, anchorX, anchorY, false);
                return;
            }
            int toCarrier = Distance(actor, carrier);
            bool wideBall = Math.Abs(Ball.Y) > V(P.CrossWidth) * M && ballX > Pitch.HalfLength - V(P.CrossDepth) * M;

            // Strafraumzonen besetzen, wenn der Ball im letzten Drittel aussen ist.
            if (wideBall && role.Box >= V(P.BoxRoleMinimum) && selfX > Pitch.HalfLength - 45 * M)
            {
                int near = Ball.Y > 0 ? 1 : -1;
                bool sameSide = actor.Y * near > 0;
                int depth, lateral;
                if (role.Box >= 80) { depth = V(P.BoxNearDepth); lateral = (sameSide ? near : -near) * V(P.BoxPostWidth); }
                else if (role.Box >= 50) { depth = V(P.BoxSpotDepth); lateral = (slot & 1) == 0 ? -V(P.BoxSpotWidth) : V(P.BoxSpotWidth); }
                else { depth = V(P.BoxEdgeDepth); lateral = -near * V(P.BoxPostWidth); }
                int tx = Pitch.HalfLength - depth * (M / 10);
                int limit = OffsideLine(team) * dir;
                if (tx > limit && limit > ballX) tx = limit - M / 2;
                actor.Intent = Intent.BoxRun;
                Run(actor, RunKind.Box, tx * dir, lateral * (M / 10), true);
                return;
            }

            // Hinterlaufen: aussen am ballführenden Flügelspieler vorbei.
            // Die Seite wird über die Vorzeichen verglichen: Das Produkt zweier Feldkoordinaten sprengt 32 Bit.
            if (role.Overlap >= 50 && Math.Abs(carrier.Y) > 14 * M && actor.Y != 0 && (carrier.Y > 0) == (actor.Y > 0) && toCarrier < V(P.OverlapRadius) * M &&
                selfX < carrier.X * dir + 6 * M && ballX > -20 * M && carrier.Role.Overlap < 50)
            {
                int side = carrier.Y > 0 ? 1 : -1;
                int ty = Math.Min(Pitch.HalfWidth - M, Math.Abs(carrier.Y) + V(P.OverlapWidth) * M) * side;
                actor.Intent = Intent.Overlap;
                Run(actor, RunKind.Overlap, (carrier.X * dir + V(P.OverlapAhead) * M) * dir, ty, true);
                return;
            }

            // Tiefenlauf hinter die Abwehr. Ohne-Ball-Bewegung bestimmt den Zeitpunkt (V11).
            int line = OffsideLine(team) * dir;
            if (role.RunBehind >= 25 && line - selfX < V(P.DepthStart) * M && toCarrier < V(P.DepthRange) * M && ballX < line - 2 * M)
            {
                int offBall = actor.Skill(PlayerAttribute.OffTheBall);
                bool ready = carrier.Plan == PlanKind.Pass || (Owner >= 0 && Tick - ownerSince > 6 && NearestOpponent(carrier) > 3 * M);
                // Gute Spieler starten, wenn der Pass möglich ist. Schwächere starten häufiger zur falschen Zeit.
                bool go = ready ? Chance(role.RunBehind * (400 + offBall * 30) / 100) : Chance((21 - offBall) * V(P.DepthEarly) * role.RunBehind / 100);
                // Ein Lauf dauert eine begrenzte Zeit. Kommt kein Zuspiel, kehrt der Spieler zurück und wartet,
                // bevor er aus einer Position ohne Abseits neu startet.
                bool depth = actor.RunKindNow == (int)RunKind.Depth + 1;
                bool running = actor.Intent == Intent.RunDepth && depth && Tick - actor.RunSince < V(P.DepthHold);
                bool rested = !depth || Tick - actor.RunSince > V(P.DepthHold) + V(P.DepthPause);
                if (running || go && rested && selfX <= line)
                {
                    if (!running) actor.RunKindNow = 0;
                    int ty = actor.Y + (0 - actor.Y) / 6;
                    actor.Intent = Intent.RunDepth;
                    Run(actor, RunKind.Depth, Math.Min(Pitch.HalfLength - 8 * M, line + V(P.DepthBeyond) * M) * dir, ty, true);
                    return;
                }
                // Sonst auf Höhe der Linie lauern, mit einem Abstand, der vom Können abhängt.
                int margin = (V(P.DepthMargin) + offBall * V(P.DepthMarginSkill)) * (M / 100) + Gauss((21 - offBall) * V(P.DepthNoise) * (M / 1000));
                actor.Intent = Intent.Shape;
                Go(actor, (line - margin) * dir, anchorY + (actor.Y - anchorY) / 3, false);
                return;
            }

            // Entgegenkommen: Der Ballführende ist unter Druck oder hat keine nahe Anspielstation.
            if (role.ComeShort >= 20 && toCarrier > V(P.ShortFrom) * M && toCarrier < V(P.ShortRange) * M &&
                (NearestOpponent(carrier) < 3 * M || NearestMate(carrier) > V(P.ShortNeed) * M) &&
                (actor.Intent == Intent.ComeShort || Chance(role.ComeShort * V(P.ShortChance) / 10)))
            {
                int keep = V(P.ShortDistance) * M;
                int tx = carrier.X + (int)((long)(actor.X - carrier.X) * keep / toCarrier);
                int ty = carrier.Y + (int)((long)(actor.Y - carrier.Y) * keep / toCarrier);
                actor.Intent = Intent.ComeShort;
                Run(actor, RunKind.ComeShort, tx, ty, false);
                return;
            }

            // Freilaufen: rund um den Anker den Punkt mit offener Passlinie und Abstand zum Gegner suchen.
            if (toCarrier < V(P.FreeRange) * M)
            {
                int step = V(P.FreeStep) * (M / 10), bestScore = int.MinValue, bx = anchorX, by = anchorY;
                for (int k = 0; k < 5; k++)
                {
                    int cx = anchorX + (k == 3 ? step : k == 4 ? -step : 0) * dir, cy = anchorY + (k == 1 ? step : k == 2 ? -step : 0);
                    if (Math.Abs(cy) > Pitch.HalfWidth - M || cx * dir > line - M / 2 && line > ballX) continue;
                    int open = int.MaxValue;
                    int from = (1 - team.Index) * Slots;
                    for (int j = from; j < from + Slots; j++)
                    {
                        var foe = Actors[j];
                        if (foe == null) continue;
                        // Nur Gegner nahe am Punkt oder an der Passlinie zählen. Der Rest entfällt ohne Wurzel.
                        int near = 8 * M;
                        if ((foe.X < Math.Min(carrier.X, cx) - near || foe.X > Math.Max(carrier.X, cx) + near ||
                             foe.Y < Math.Min(carrier.Y, cy) - near || foe.Y > Math.Max(carrier.Y, cy) + near)) continue;
                        int d = Math.Min(FixedMath.Length(foe.X - cx, foe.Y - cy), LaneDistance(carrier.X, carrier.Y, cx, cy, foe.X, foe.Y) * 2);
                        if (d < open) open = d;
                    }
                    int score = Math.Min(open, 8 * M) - (k == 0 ? 0 : step / 3) + (k == 3 ? step / 4 : 0);
                    if (score > bestScore) (bestScore, bx, by) = (score, cx, cy);
                }
                actor.Intent = bx == anchorX && by == anchorY ? Intent.Shape : Intent.GetFree;
                Go(actor, bx, by, false);
                return;
            }
            actor.Intent = Intent.Shape;
            Go(actor, anchorX, anchorY, false);
        }

        // Ein Lauf ohne Ball. Der Beginn wird als Ereignis festgehalten (DAT-01).
        private void Run(Actor actor, RunKind kind, int x, int y, bool sprint)
        {
            x = Math.Clamp(x, -Pitch.HalfLength + M, Pitch.HalfLength - M);
            y = Math.Clamp(y, -Pitch.HalfWidth + M, Pitch.HalfWidth - M);
            if (actor.RunKindNow != (int)kind + 1 || Tick - actor.RunSince > 200)
            {
                actor.RunKindNow = (int)kind + 1;
                actor.RunSince = Tick;
                // Das Ergebnis lautet «nicht angespielt», bis ein Zuspiel den Läufer erreicht.
                Emit(MatchEventType.Run, EventOutcome.Failed, actor, 255, (int)kind, x, y);
                actor.RunEvent = Log.Count - 1;
            }
            actor.MoveTo(x, y, sprint ? Actor.Sprint : Actor.Run);
            actor.Watch(Ball.X, Ball.Y);
        }

        // Abstand eines Punkts zur Strecke von A nach B.
        internal static int LaneDistance(int ax, int ay, int bx, int by, int px, int py)
        {
            long dx = bx - ax, dy = by - ay, length = (long)FixedMath.Length((int)dx, (int)dy);
            if (length == 0) return FixedMath.Length(px - ax, py - ay);
            long along = ((px - ax) * dx + (py - ay) * dy) / length;
            if (along <= 0) return FixedMath.Length(px - ax, py - ay);
            if (along >= length) return FixedMath.Length(px - bx, py - by);
            return (int)Math.Abs(((px - ax) * dy - (py - ay) * dx) / length);
        }

        internal int NearestOpponent(Actor actor)
        {
            int best = int.MaxValue, from = (1 - actor.Team) * Slots;
            for (int j = from; j < from + Slots; j++)
            {
                var foe = Actors[j];
                if (foe == null) continue;
                int dx = foe.X - actor.X, dy = foe.Y - actor.Y;
                if (dx > best || dx < -best || dy > best || dy < -best) continue;
                int d = FixedMath.Length(dx, dy);
                if (d < best) best = d;
            }
            return best;
        }

        private int NearestMate(Actor actor)
        {
            int best = int.MaxValue, from = actor.Team * Slots;
            for (int j = from + 1; j < from + Slots; j++)
            {
                var mate = Actors[j];
                if (mate == null || mate == actor) continue;
                int d = Distance(mate, actor);
                if (d < best) best = d;
            }
            return best;
        }
    }
}
