using System;

namespace FootballLegacy.Simulation.Match
{
    // Spielfortsetzungen (ME-50): Anstoss, Abstoss, Einwurf, Ecke, Freistösse, Strafstoss und Schiedsrichterball
    // werden aufgestellt und physikalisch ausgeführt.
    public sealed partial class MatchEngine
    {
        private RestartKind restart;
        private int restartTeam, restartX, restartY, restartAt, restartSince, restartTaker = -1, kickOffTeam, firstKick;
        private bool shapeOverride, longGoalKick, wallUp, delivery;
        // Indirekter Freistoss und Einwurf: Rechenschritt und Ausführender, solange niemand sonst den Ball berührt hat.
        private int indirectTick = -1, indirectTaker = -1;
        private int shapeX, shapeY;
        private readonly int[] rankA = new int[Slots], rankD = new int[Slots];

        // Laufende Spielfortsetzung für Tests und Labor.
        internal RestartKind RestartNow => Phase == MatchPhase.Restart ? restart : RestartKind.None;
        internal int RestartSide => restartTeam;
        internal int RestartTaker => restartTaker;
        internal int RestartX => restartX;
        internal int RestartY => restartY;

        private void SetRestart(RestartKind kind, int team, int x, int y, int seconds, bool lost)
        {
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            ClearFlags();
            if (pendingCard != null)
            {
                var booked = Actors[pendingCard.Value.Index];
                if (booked != null) Book(booked, pendingCard.Value.Kind);
                pendingCard = null;
            }
            (Phase, restart, restartTeam, restartX, restartY, restartSince) = (MatchPhase.Restart, kind, team, x, y, Tick);
            (Owner, Holder, kickReceiver, savePlane, advantageUntil, backPass, penaltyDirect) = (-1, -1, -1, 0, -1, false, false);
            Possession = team;
            Ball.Place(x, y);
            int ticks = seconds * Pitch.TicksPerSecond, limit = V(P.RestartMax) * Pitch.TicksPerSecond;
            if (lost) LostTicks += ticks;
            // Die KI-Trainer entscheiden zuerst: Ihre Umstellung gilt wie der Eingriff eines Menschen schon für diese Spielfortsetzung (ME-73).
            for (int side = 0; side < 2; side++) Coach(Teams[side], Minute);
            // Zeitspiel verlängert die eigene Spielfortsetzung und damit die Nachspielzeit (V7).
            if (Teams[team].Ins[Instruction.TimeWasting] == 1 && kind != RestartKind.KickOff)
            {
                int extra = Math.Min(ticks * V(P.TimeWastingDelay) / 1000, Math.Max(0, limit - ticks));
                ticks += extra;
                LostTicks += extra;
            }
            for (int side = 0; side < 2; side++)
            {
                if (Substitute(Teams[side], true))
                {
                    int sub = V(P.SubDelay) * Pitch.TicksPerSecond;
                    LostTicks += sub;
                    ticks = Math.Max(ticks, sub);
                }
            }
            restartAt = Tick + Math.Min(ticks, limit);
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                (actor.Plan, actor.Intent, actor.Mark, actor.NextTouch) = (PlanKind.None, Intent.Restart, -1, Math.Min(actor.NextTouch, Tick));
            }
            var attack = Teams[team];
            int depth = Pitch.HalfLength - x * attack.Dir, goal = FixedMath.Length(depth, y);
            bool free = kind == RestartKind.DirectFreeKick;
            wallUp = free && goal <= V(P.FreeKickShotRange) * M && Math.Abs(y) < V(P.FreeKickShotWidth) * M;
            delivery = kind == RestartKind.Corner || (free || kind == RestartKind.IndirectFreeKick) && !wallUp && goal <= V(P.FreeKickCrossRange) * M && depth > 8 * M;
            longGoalKick = kind == RestartKind.GoalKick && (attack.Ins[Instruction.PassLength] == 2
                || attack.Ins[Instruction.PassLength] == 1 && Teams[1 - team].Ins[Instruction.PressHeight] == 2);
            restartTaker = ChooseTaker();
            RestartTargets();
        }

        private int ChooseTaker()
        {
            var team = Teams[restartTeam];
            int from = restartTeam * Slots, best = -1, bestScore = int.MinValue;
            if (restart == RestartKind.GoalKick && Actors[from] != null) return from;
            for (int i = from; i < from + Slots; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                int near = -FixedMath.Length(actor.X - restartX, actor.Y - restartY) / (M / 10);
                int score;
                switch (restart)
                {
                    case RestartKind.KickOff: score = actor.Keeper ? -1000 : team.Formation.Depth(actor.Slot); break;
                    case RestartKind.Penalty: score = actor.Keeper ? -1000 : actor.Skill(PlayerAttribute.Penalties) * 100 + actor.Skill(PlayerAttribute.Composure); break;
                    case RestartKind.Corner: score = actor.Keeper ? -1000 : actor.Skill(PlayerAttribute.Corners) * 100 - actor.Skill(PlayerAttribute.Heading) * 10; break;
                    case RestartKind.ThrowIn: score = actor.Keeper ? -100_000 : near + (Math.Abs(team.Formation.Side(actor.Slot)) > 60 ? 150 : 0); break;
                    default:
                        score = wallUp || delivery ? (actor.Keeper ? -1000 : actor.Skill(PlayerAttribute.FreeKicks) * 100 + actor.Skill(PlayerAttribute.Technique))
                            : near - (actor.Keeper && !Pitch.InArea(restartX, restartY, -team.Dir) ? 400 : 0);
                        break;
                }
                if (score > bestScore) (best, bestScore) = (i, score);
            }
            return best;
        }

        // Feldspieler einer Mannschaft nach Kopfballstärke geordnet, ohne den Ausführenden.
        private int Rank(TeamState team, int[] buffer)
        {
            int count = 0;
            for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
                if (Actors[i] != null && i != restartTaker) buffer[count++] = i;
            for (int a = 1; a < count; a++)
            {
                int item = buffer[a], key = Aerial(Actors[item]), b = a - 1;
                while (b >= 0 && Aerial(Actors[buffer[b]]) < key) { buffer[b + 1] = buffer[b]; b--; }
                buffer[b + 1] = item;
            }
            return count;
        }

        private static int Aerial(Actor actor) =>
            actor.Skill(PlayerAttribute.Heading) * 3 + actor.Skill(PlayerAttribute.Jumping) * 2 + actor.Profile.HeightCm / 4;

        private void Spot(TeamState team, int slot, out int x, out int y)
        {
            if (slot == 0) { (x, y) = (-team.Dir * (Pitch.HalfLength - 3 * M), 0); return; }
            x = -team.Dir * (Pitch.HalfLength - 6 * M - (team.Formation.Depth(slot) - 16) * (M * 4 / 5));
            y = team.Formation.Side(slot) * (Pitch.HalfWidth / 100) * 85 / 100;
        }

        private void RestartTargets()
        {
            var kind = restart;
            var attack = Teams[restartTeam];
            var defend = Teams[1 - restartTeam];
            int dir = attack.Dir, goalX = dir * Pitch.HalfLength;
            (shapeOverride, shapeX, shapeY) = (longGoalKick, restartX + dir * V(P.GoalKickPush) * M, 0);
            Possession = restartTeam;
            UpdateShape(attack);
            UpdateShape(defend);
            shapeOverride = false;
            int away = kind == RestartKind.ThrowIn ? 2 * M : kind == RestartKind.DropBall ? 4 * M : Pitch.CircleRadius + M / 4;
            int countA = Rank(attack, rankA), countD = Rank(defend, rankD);
            int near = restartY > 0 ? 1 : -1;
            // Hereingaben: Tiefe der Abwehrlinie vor dem Tor.
            int line = kind == RestartKind.Corner ? 0 : Math.Clamp(Pitch.HalfLength - restartX * dir - 10 * M, 12 * M, 20 * M);
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                var team = TeamOf(actor);
                bool own = team == attack;
                int x, y;
                if (kind == RestartKind.KickOff) Spot(team, actor.Slot, out x, out y);
                else if (actor.Keeper) (x, y) = (-team.Dir * (Pitch.HalfLength - (own && kind != RestartKind.Penalty ? 8 * M : M / 2)), 0);
                else (x, y) = (team.AnchorX[actor.Slot], team.AnchorY[actor.Slot]);

                if (kind == RestartKind.Penalty && !actor.Keeper)
                {
                    x = goalX - dir * (Pitch.SpotDistance + 11 * M + (own ? 0 : M));
                    y = team.Formation.Side(actor.Slot) * (M / 5) + (own ? M : -M);
                }
                else if (delivery && !actor.Keeper)
                {
                    int rank = Array.IndexOf(own ? rankA : rankD, i, 0, own ? countA : countD);
                    if (own && rank >= 0 && rank < 6)
                    {
                        // Sechs Angreifer besetzen die Zonen vor dem Tor.
                        int deep = kind == RestartKind.Corner ? rules.CornerDepth[rank] * (M / 10) : line + M;
                        int wide = (kind == RestartKind.Corner ? rules.CornerSide[rank] : rules.CornerSide[rank] * 2) * (M / 10) * near;
                        (x, y) = (goalX - dir * deep, wide);
                    }
                    else if (own && rank == 6) (x, y) = (goalX - dir * 20 * M, -near * 4 * M);
                    else if (own) x = Math.Min(x * dir, -2 * M) * dir;
                    else if (rank >= 0 && rank < 6 && rank < countA)
                    {
                        // Manndeckung der Zielspieler, torseitig.
                        var mark = Actors[rankA[rank]];
                        int deep = kind == RestartKind.Corner ? rules.CornerDepth[rank] * (M / 10) - M : line;
                        int wide = (kind == RestartKind.Corner ? rules.CornerSide[rank] : rules.CornerSide[rank] * 2) * (M / 10) * near;
                        (x, y) = (goalX - dir * Math.Max(M, deep), wide - (wide > 0 ? M / 2 : -M / 2));
                        actor.Mark = mark.Index;
                    }
                    else if (rank == 6) (x, y) = (goalX - dir * (kind == RestartKind.Corner ? M : line), near * (Pitch.GoalHalfWidth - M / 2));
                    else if (rank == 7) (x, y) = (goalX - dir * (kind == RestartKind.Corner ? 5 * M : line), 0);
                    else if (rank == 8) (x, y) = (goalX - dir * 17 * M, near * 3 * M);
                    else x = Math.Max(x * dir, 0) * dir;
                }
                else if (kind == RestartKind.GoalKick && !actor.Keeper)
                {
                    if (own && !longGoalKick && team.Formation.Depth(actor.Slot) <= 18)
                        (x, y) = (restartX + dir * 8 * M, (actor.Y >= 0 ? 1 : -1) * 16 * M);
                    else if (!own && Pitch.InArea(x, y, -dir)) x = -dir * (Pitch.HalfLength - Pitch.AreaDepth - M);
                }
                else if (kind == RestartKind.ThrowIn && own && i != restartTaker)
                {
                    int gap = FixedMath.Length(actor.X - restartX, actor.Y - restartY);
                    if (gap < V(P.ThrowSupport) * M)
                    {
                        // Die nächsten Mitspieler bieten sich an.
                        int length = Math.Max(1, gap), keep = Math.Clamp(gap, 6 * M, 14 * M);
                        (x, y) = (restartX + (int)((long)(actor.X - restartX) * keep / length), restartY - near * Math.Max(4 * M, Math.Abs(actor.Y - restartY) * keep / length));
                    }
                }

                if (wallUp && !own && !actor.Keeper)
                {
                    int rank = Array.IndexOf(rankD, i, 0, countD);
                    if (rank >= 0 && rank < V(P.WallSize))
                    {
                        // Mauer: 9,15 m vor dem Ball auf der Linie zum Tor, zur nahen Ecke versetzt.
                        int gx = goalX - restartX, gy = -restartY, length = Math.Max(1, FixedMath.Length(gx, gy));
                        int wx = restartX + (int)((long)gx * Pitch.CircleRadius / length), wy = restartY + (int)((long)gy * Pitch.CircleRadius / length);
                        int offset = (rank * 2 - V(P.WallSize) + 1) * V(P.WallSpacing) * (M / 100) / 2 + near * V(P.WallShift) * (M / 100);
                        (x, y) = (wx - (int)((long)gy * offset / length), wy + (int)((long)gx * offset / length));
                    }
                }
                if (kind == RestartKind.KickOff)
                {
                    if (i == restartTaker) (x, y) = (-dir * (M / 3), 0);
                    else if (!own && FixedMath.Length(x, y) < Pitch.CircleRadius + M) x = -team.Dir * (Pitch.CircleRadius + M);
                }
                else if (i == restartTaker)
                {
                    (x, y) = kind == RestartKind.ThrowIn ? (restartX, restartY + near * (M / 4))
                        : kind == RestartKind.Penalty ? (restartX - dir * 2 * M, 0) : (restartX - dir * (M / 2), restartY - near * (M / 4));
                }
                else if (!own || kind == RestartKind.DropBall)
                {
                    int gx = x - restartX, gy = y - restartY, gap = FixedMath.Length(gx, gy);
                    if (gap < away && !(wallUp && Array.IndexOf(rankD, i, 0, countD) < V(P.WallSize) && !actor.Keeper))
                    {
                        if (gap == 0) (gx, gy, gap) = (-team.Dir, 0, 1);
                        (x, y) = (restartX + (int)((long)gx * away / gap), restartY + (int)((long)gy * away / gap));
                    }
                }
                x = Math.Clamp(x, -Pitch.HalfLength + M / 4, Pitch.HalfLength - M / 4);
                y = Math.Clamp(y, -Pitch.HalfWidth - M / 2, Pitch.HalfWidth + M / 2);
                int far = FixedMath.Length(x - actor.X, y - actor.Y);
                actor.MoveTo(x, y, far > 25 * M || i == restartTaker ? Actor.Run : far > 2 * M ? Actor.Jog : Actor.Walk);
                actor.Watch(restartX, restartY);
            }
        }

        private void RestartStep()
        {
            if ((Tick - restartSince) % 10 == 5) RestartTargets();
            MoveAll();
            var taker = restartTaker >= 0 ? Actors[restartTaker] : null;
            if (taker == null) { restartTaker = ChooseTaker(); return; }
            if (Tick < restartAt) return;
            bool ready = FixedMath.Length(taker.X - taker.TargetX, taker.Y - taker.TargetY) < M;
            if (!ready)
            {
                // Ist der Ausführende zu weit weg, übernimmt der nächste Spieler.
                if ((Tick - restartAt) % 40 == 20 && restart != RestartKind.GoalKick && restart != RestartKind.Penalty)
                {
                    int best = -1, bestGap = int.MaxValue;
                    for (int i = restartTeam * Slots + 1; i < restartTeam * Slots + Slots; i++)
                    {
                        if (Actors[i] == null) continue;
                        int gap = FixedMath.Length(Actors[i].X - restartX, Actors[i].Y - restartY);
                        if (gap < bestGap) (best, bestGap) = (i, gap);
                    }
                    if (best >= 0) restartTaker = best;
                }
                return;
            }
            Execute(taker);
        }

        // Ausführung: Der Ball wird gespielt, die Partie läuft wieder.
        private void Execute(Actor taker)
        {
            var kind = restart;
            var team = Teams[restartTeam];
            int dir = team.Dir, goalX = dir * Pitch.HalfLength, duration = Tick - restartSince;
            (Phase, breakOpen) = (MatchPhase.Play, false);
            touchTick = Tick;
            // Wer die Spielfortsetzung ausführt, hat den Ball ohne Ballgewinn. Der Schiedsrichterball gehört niemandem.
            (control, releasedBy) = (kind == RestartKind.DropBall ? -1 : restartTeam, -1);
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                (actor.NextScan, actor.NextDecision, actor.Intent) = (Tick, Tick + 1 + (i & 3), Intent.Shape);
                Perceive(actor);
            }
            var type = kind == RestartKind.KickOff ? MatchEventType.KickOff : kind == RestartKind.GoalKick ? MatchEventType.GoalKick
                : kind == RestartKind.Corner ? MatchEventType.Corner : kind == RestartKind.Penalty ? MatchEventType.Penalty
                : kind == RestartKind.DropBall ? MatchEventType.DropBall : MatchEventType.FreeKick;
            if (kind != RestartKind.ThrowIn)
                Emit(type, EventOutcome.None, taker, 255, kind == RestartKind.IndirectFreeKick ? 1 : wallUp ? 2 : delivery ? 3 : 0, 0, 0, duration);
            restart = RestartKind.None;
            if (kind == RestartKind.DropBall) { Predict(); return; }
            taker.Plan = PlanKind.Pass;
            taker.PlanPass = PassKind.Flat;
            taker.PlanReceiver = -1;
            if (kind == RestartKind.Penalty || wallUp)
            {
                taker.Plan = PlanKind.Shot;
                (taker.PlanX, taker.PlanY) = (goalX, 0);
            }
            else if (delivery && Rank(team, rankA) > 0)
            {
                // Hereingabe auf einen der Zielspieler vor dem Tor.
                int count = Rank(team, rankA), pick = rankA[rng.NextInt(0, Math.Min(4, count))];
                var target = Actors[pick];
                (taker.PlanX, taker.PlanY, taker.PlanReceiver, taker.PlanPass) =
                    (target.TargetX + dir * (kind == RestartKind.Corner ? 0 : 6 * M), target.TargetY, pick, PassKind.Cross);
                taker.PlanX = Math.Clamp(taker.PlanX * dir, 0, Pitch.HalfLength - 3 * M) * dir;
            }
            else if (kind == RestartKind.GoalKick && longGoalKick || kind == RestartKind.DirectFreeKick && taker.Keeper)
            {
                int best = -1, bestX = int.MinValue;
                for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
                    if (Actors[i] != null && Actors[i].X * dir > bestX) (best, bestX) = (i, Actors[i].X * dir);
                int reach = (V(P.KeeperKickRange) + taker.Skill(PlayerAttribute.Kicking) * V(P.KeeperKickRangePoint)) * (M / 10);
                var target = best >= 0 ? Actors[best] : taker;
                int gap = Math.Max(M, Distance(target, taker)), length = Math.Min(gap, reach);
                (taker.PlanX, taker.PlanY, taker.PlanReceiver, taker.PlanPass) = (taker.X + (int)((long)(target.X - taker.X) * length / gap),
                    taker.Y + (int)((long)(target.Y - taker.Y) * length / gap), best, PassKind.High);
            }
            else
            {
                forcePass = true;
                ChooseAction(taker, team, false);
                forcePass = false;
                int limit = kind == RestartKind.ThrowIn ? (V(P.ThrowInRange) + taker.Skill(PlayerAttribute.LongThrows) * V(P.ThrowInRangePoint)) * (M / 10) : int.MaxValue;
                bool usable = taker.Plan == PlanKind.Pass && taker.PlanReceiver >= 0 && Actors[taker.PlanReceiver] != null
                    && FixedMath.Length(taker.PlanX - restartX, taker.PlanY - restartY) <= limit
                    && (kind != RestartKind.KickOff || (taker.PlanX - restartX) * dir < 0);
                if (!usable)
                {
                    // Keine gute Lösung: zum nächsten Mitspieler, beim Anstoss nach hinten.
                    int best = -1, bestGap = int.MaxValue;
                    for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
                    {
                        var mate = Actors[i];
                        if (mate == null || mate == taker || kind == RestartKind.KickOff && (mate.X - restartX) * dir > -3 * M) continue;
                        int gap = Distance(mate, taker);
                        if (gap < bestGap) (best, bestGap) = (i, gap);
                    }
                    if (best < 0) { taker.Plan = PlanKind.None; Predict(); return; }
                    (taker.Plan, taker.PlanX, taker.PlanY, taker.PlanReceiver) = (PlanKind.Pass, Actors[best].X, Actors[best].Y, best);
                }
                if (kind == RestartKind.ThrowIn) taker.PlanPass = PassKind.Throw;
                else if (taker.PlanPass == PassKind.Through || taker.PlanPass == PassKind.Direct) taker.PlanPass = PassKind.Flat;
            }
            strikeRestart = kind;
            Strike(taker, false);
            (indirectTick, indirectTaker) = kind == RestartKind.IndirectFreeKick || kind == RestartKind.ThrowIn ? (touchTick, taker.Index) : (-1, -1);
            taker.NextTouch = Tick + V(P.RestartRetouch);
            if (kind == RestartKind.Corner || kind == RestartKind.DirectFreeKick || kind == RestartKind.IndirectFreeKick
                || kind == RestartKind.ThrowIn || kind == RestartKind.Penalty)
                (setPieceTick, setPieceTeam, setPieceKind) = (Tick, restartTeam, kind);
        }

        private void OffsideCall(Actor actor)
        {
            var team = TeamOf(actor);
            team.Offsides++;
            Emit(MatchEventType.Offside, EventOutcome.Whistled, actor);
            SetRestart(RestartKind.IndirectFreeKick, 1 - team.Index, Math.Clamp(actor.X, -Pitch.HalfLength + M, Pitch.HalfLength - M),
                Math.Clamp(actor.Y, -Pitch.HalfWidth + M, Pitch.HalfWidth - M), V(P.OffsideDelay), false);
        }

        // Bleibt der Ball zu lange unberührt liegen, gibt es einen Schiedsrichterball.
        private void Watchdog()
        {
            if (Phase != MatchPhase.Play || Holder >= 0 || Tick - touchTick <= V(P.WatchdogTicks)) return;
            SetRestart(RestartKind.DropBall, Possession < 0 ? 0 : Possession, Math.Clamp(Ball.X, -Pitch.HalfLength + 2 * M, Pitch.HalfLength - 2 * M),
                Math.Clamp(Ball.Y, -Pitch.HalfWidth + 2 * M, Pitch.HalfWidth - 2 * M), V(P.DropBallDelay), false);
        }
    }
}
