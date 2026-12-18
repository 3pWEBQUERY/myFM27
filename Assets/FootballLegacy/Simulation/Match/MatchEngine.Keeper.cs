using System;

namespace FootballLegacy.Simulation.Match
{
    // Torhüter (ME-40 bis ME-42): Stellungsspiel, Paraden aus Reaktionszeit und Reichweite, Fangen,
    // Fausten und Abwehren, Flanken, Herauslaufen, Eins-gegen-eins, Abwurf und Abschlag.
    public sealed partial class MatchEngine
    {
        private int saveKeeper = -1, savePlane, saveStretch, saveNeed, releaseAt;
        private bool shotTipped;

        // Rückpassregel (V7): Nach dem absichtlichen Fusspass oder dem Einwurf eines Mitspielers bleibt der Ball für die Hände gesperrt.
        private bool MayHandle(Actor keeper) => !(backPass && lastTeam == keeper.Team) && Pitch.InArea(Ball.X, Ball.Y, -TeamOf(keeper).Dir);
        private int KeeperReach(Actor keeper) => keeper.Profile.HeightCm * V(P.ArmReach) / 100 * (M / 100);

        private void KeeperDecide(Actor keeper, TeamState team)
        {
            keeper.Intent = Intent.Keeper;
            if (Holder == keeper.Index || savePlane != 0 && saveKeeper == keeper.Index) return;
            if (keeper.Index == Owner) { CarrierDecide(keeper, team); return; }
            int dir = team.Dir, goalX = -dir * Pitch.HalfLength;
            // Einen Rückpass aufs eigene Tor muss er mit dem Fuss abfangen.
            bool ownPass = backPass && lastTeam == team.Index && pathContact == (int)BallContact.Goal && pathX[pathEnd] * dir < 0;
            if (Owner < 0 && Holder < 0 && (keeper.Index == kickReceiver || ownPass || ComesOut(keeper, team, goalX)))
            {
                Chase(keeper, team);
                return;
            }
            // Stellungsspiel (ME-40): auf der Linie zwischen Ball und Tormitte, bei fernem Ball weiter vor dem Tor.
            int bx = Ball.X - goalX, by = Ball.Y, d = Math.Max(M, FixedMath.Length(bx, by));
            int depth = Math.Clamp(V(P.KeeperDepth) * (M / 10) + (int)((long)(d - 20 * M) * V(P.KeeperDepthSlope) / 1000),
                V(P.KeeperDepthMin) * (M / 10), V(P.KeeperDepthMax) * (M / 10));
            var carrier = Owner >= 0 ? Actors[Owner] : null;
            // Eins-gegen-eins (ME-42): den Winkel verkürzen, sobald der Angreifer frei durch ist.
            if (carrier != null && carrier.Team != team.Index && LastMan(keeper, carrier)
                && d < (V(P.OneOnOneRange) + keeper.Skill(PlayerAttribute.OneOnOnes) * V(P.OneOnOnePoint)) * (M / 10))
                depth = Math.Max(depth, Math.Min(d - V(P.OneOnOneStand) * (M / 10), V(P.OneOnOneMax) * (M / 10)));
            depth = Math.Max(M / 2, Math.Min(depth, d - M));
            // Fehlstellung aus dem Stellungsspiel im Tor: eine seitliche Abweichung, die einige Sekunden bleibt.
            if (Tick - keeper.SetSince > V(P.KeeperBiasTicks))
            {
                keeper.SetSince = Tick;
                keeper.DiveX = Gauss((21 - keeper.Skill(PlayerAttribute.GoalPositioning)) * V(P.KeeperBias));
            }
            int x = goalX + (int)((long)bx * depth / d);
            int y = Math.Clamp((int)((long)by * depth / d) + keeper.DiveX * (M / 100), -Pitch.GoalHalfWidth - M, Pitch.GoalHalfWidth + M);
            Go(keeper, x, y, d < 35 * M);
        }

        // Kommt der Torhüter zum freien Ball heraus? Strafraumbeherrschung entscheidet bei hohen Bällen,
        // Herauslaufen bei Bällen in die Tiefe. Schwächere Torhüter verschätzen sich häufiger.
        private bool ComesOut(Actor keeper, TeamState team, int goalX)
        {
            if (keeper.Mark == pathBase) return true;
            if (etaTick < 0 || pathContact == (int)BallContact.Goal) return false;
            int ticks = eta[keeper.Index];
            if (ticks > 200) return false;
            int x = etaX[keeper.Index], y = etaY[keeper.Index];
            bool inArea = Pitch.InArea(x, y, -team.Dir);
            if (!inArea && FixedMath.Length(x - goalX, y) > Pitch.AreaDepth + V(P.SweepRange) * M) return false;
            int rival = int.MaxValue;
            for (int i = (1 - team.Index) * Slots; i < (1 - team.Index) * Slots + Slots; i++)
                if (Actors[i] != null && eta[i] < rival) rival = eta[i];
            bool high = Ball.Z > 2 * M || Ball.VZ > 2000;
            int skill = keeper.Skill(high ? PlayerAttribute.CommandOfArea : PlayerAttribute.RushingOut);
            int margin = V(P.ComeMargin) - skill * V(P.ComeMarginPoint) / 10 + Gauss((21 - skill) * V(P.ComeNoise) / 10);
            if (ticks + margin >= rival) return false;
            keeper.Mark = pathBase;
            return true;
        }

        // Nach jedem Schuss und jedem Abpraller: Kann der Torhüter den Ball auf seiner Höhe erreichen?
        private void WatchShot()
        {
            (savePlane, saveKeeper, shotTipped) = (0, -1, false);
            bool blind = overWall;
            overWall = false;
            if (Holder >= 0 || pathContact != (int)BallContact.Goal) return;
            int side = pathX[pathEnd] > 0 ? 1 : -1;
            var team = Teams[0].Dir == -side ? Teams[0] : Teams[1];
            var keeper = Actors[team.Index * Slots];
            if (keeper == null || keeper.DownUntil > Tick || (keeper.X - Ball.X) * side <= 0) return;
            // Rückpass oder Einwurf des Mitspielers: keine Parade mit den Händen.
            if (backPass && lastTeam == team.Index) return;
            int start = Math.Max(0, Tick - pathBase), cross = -1;
            for (int i = start; i <= pathEnd; i++)
                if ((pathX[i] - keeper.X) * side >= 0) { cross = i; break; }
            if (cross < 0) return;
            int ticks = cross - start, cy = pathY[cross], cz = pathZ[cross];
            // Reaktionszeit aus den Reflexen. Wer noch in Bewegung ist, reagiert später.
            int tenths = V(P.ReflexBase) - keeper.Skill(PlayerAttribute.Reflexes) * V(P.ReflexPoint) + rng.NextInt(0, 10);
            if (keeper.Speed > V(P.SetSpeed)) tenths += V(P.MovingReact) * (25 - keeper.Skill(PlayerAttribute.OneOnOnes)) / 10;
            if (kicker >= 0 && Tick == kickTick && ToBallOf(keeper) < V(P.PointBlank) * M) tenths += V(P.PointBlankReact);
            if (penaltyDirect)
            {
                // Strafstoss: Der Torhüter liest den Schützen oder entscheidet sich vorab für eine Seite.
                // Nur der Sprung entscheidet, der Ball wird nicht im Vorbeigehen aufgenommen.
                bool read = Chance(V(P.PenaltyRead) + keeper.Skill(PlayerAttribute.SavingPenalties) * V(P.PenaltyReadPoint));
                (keeper.NextTouch, keeper.NextDecision) = (Tick + ticks + 2, Tick + ticks + 4);
                if (!read && Chance(500))
                {
                    // Falsche Ecke: Er springt vom Ball weg und ist geschlagen.
                    keeper.VY = (cy > keeper.Y ? -1 : 1) * V(P.DiveSpeed);
                    keeper.DownUntil = Tick + ticks + V(P.DiveDown);
                    return;
                }
                tenths = V(P.PenaltyReact);
            }
            // Freistoss: Die Mauer verdeckt den Ball, der Torhüter sieht ihn später.
            if (blind) tenths += V(P.WallBlind);
            int move = ticks - Math.Max(0, tenths) / 10;
            int arm = keeper.Profile.HeightCm * V(P.ArmReach) / 100 * (M / 100);
            int need = FixedMath.Length(cy - keeper.Y, cz + Pitch.BallRadius - V(P.HandsHeight) * (M / 100)) - arm;
            int diveSpeed = V(P.DiveSpeed) + keeper.Skill(PlayerAttribute.Agility) * V(P.DiveSpeedPoint);
            int range = keeper.Profile.HeightCm * V(P.DiveRange) / 100 * (M / 100);
            keeper.MoveTo(keeper.X, Math.Clamp(cy, -Pitch.GoalHalfWidth, Pitch.GoalHalfWidth), Actor.Sprint);
            keeper.NextDecision = Tick + ticks + 4;
            if (cz > rules.KeeperReachHigh(keeper)) return;
            if (need > 0 && (move <= 0 || need > move * diveSpeed || need > range)) return;
            (saveKeeper, savePlane, saveNeed) = (keeper.Index, keeper.X == 0 ? side : keeper.X, Math.Max(0, need));
            saveStretch = need <= 0 ? 0 : (int)Math.Min(1000, (long)need * 1000 / Math.Max(1, Math.Min(move * diveSpeed, range)));
            keeper.NextTouch = Tick + ticks + 2;
        }

        private int ToBallOf(Actor actor) => FixedMath.Length(actor.X - Ball.X, actor.Y - Ball.Y);

        // Der Ball erreicht die Höhe des Torhüters: fangen, zur Seite abwehren oder nur mit den Fingerspitzen berühren (ME-41).
        private bool SaveStep(int fromX, int fromY)
        {
            if (savePlane == 0) return false;
            var keeper = saveKeeper >= 0 ? Actors[saveKeeper] : null;
            if (keeper == null) { savePlane = 0; return false; }
            if ((long)(fromX - savePlane) * (Ball.X - savePlane) > 0) return false;
            int plane = savePlane, side = TeamOf(keeper).Dir < 0 ? 1 : -1;
            savePlane = 0;
            int speed = Ball.Speed, handling = keeper.Skill(PlayerAttribute.Handling);
            (keeper.DiveY, keeper.DiveZ, keeper.DiveUntil) = (Ball.Y, Ball.Z, Tick + 12);
            if (saveNeed > V(P.DiveDownFrom) * (M / 100)) keeper.DownUntil = Tick + V(P.DiveDown);
            (LastTouch, lastTeam, touchTick, headed, backPass, penaltyDirect, kickReceiver) = (keeper.Index, keeper.Team, Tick, false, false, false, -1);
            ClearFlags();
            FailPass();
            Ball.X = plane - side * Pitch.BallRadius;
            if (saveStretch > V(P.TipFrom) && Chance((saveStretch - V(P.TipFrom)) * V(P.TipChance) / (1000 - V(P.TipFrom))))
            {
                // Fingerspitzen: Der Ball wird langsamer und ändert die Richtung nur leicht.
                Emit(MatchEventType.Save, EventOutcome.Deflected, keeper, 255, 0, 0, 0, speed);
                shotTipped = true;
                Ball.VX = Ball.VX * V(P.TipKeep) / 1000;
                Ball.VY = Ball.VY * V(P.TipKeep) / 1000 + (Ball.Y > keeper.Y ? 1 : -1) * speed * V(P.TipTurn) / 1000;
                Ball.VZ += speed * V(P.TipLift) / 1000;
                Ball.X = plane + side * Pitch.BallRadius;
                Predict();
                Alert(2);
                return true;
            }
            int hold = V(P.HoldBase) + handling * V(P.HoldPoint) - speed / 1000 * V(P.HoldSpeed) - saveStretch * V(P.HoldStretch) / 1000
                - (pitch == PitchState.Wet ? V(P.HoldWet) : 0);
            if (Chance(hold))
            {
                Emit(MatchEventType.Save, EventOutcome.Held, keeper, 255, 0, 0, 0, speed);
                FinishShot(EventOutcome.Held);
                TakeInHands(keeper);
                return true;
            }
            // Abwehr zur Seite: Gute Fangsicherheit lenkt den Ball weiter aus der Gefahrenzone.
            Emit(MatchEventType.Save, EventOutcome.Parried, keeper, 255, 0, 0, 0, speed);
            FinishShot(EventOutcome.Parried);
            int wing = Ball.Y >= keeper.Y ? 1 : -1;
            int outward = side > 0 ? 32768 : 0;
            int deflect = V(P.ParryAngle) + handling * V(P.ParryAnglePoint) + Gauss(V(P.ParrySigma));
            // Nach hinten geht der Ball nur am Pfosten vorbei ins Toraus, nicht ins eigene Tor.
            int toLine = Math.Abs(side * Pitch.HalfLength - Ball.X), postGap = Math.Max(M / 2, Pitch.GoalHalfWidth + M - wing * Ball.Y);
            deflect = Math.Clamp(deflect, 1500, FixedMath.QuarterTurn + FixedMath.Atan2(toLine, postGap) - 300);
            int angle = outward - side * wing * deflect;
            int pace = speed * V(P.ParryKeep) / 1000;
            Ball.Kick((int)((long)pace * FixedMath.Cos(angle) >> 16), (int)((long)pace * FixedMath.Sin(angle) >> 16), pace * V(P.ParryLift) / 1000);
            (kicker, kickTick) = (keeper.Index, Tick);
            keeper.NextTouch = Tick + V(P.FumbleRecover);
            Predict();
            Alert(2);
            return true;
        }

        // Freier Ball in Reichweite der Hände: fangen, fausten oder fallen lassen.
        private void KeeperClaim(Actor keeper)
        {
            var team = TeamOf(keeper);
            int speed = Ball.Speed, goalX = -team.Dir * Pitch.HalfLength;
            bool high = Ball.Z > V(P.HeaderHeight) * (M / 100);
            int rival = int.MaxValue;
            for (int i = (1 - team.Index) * Slots; i < (1 - team.Index) * Slots + Slots; i++)
                if (Actors[i] != null) rival = Math.Min(rival, ToBall(Actors[i]));
            bool crowded = rival < V(P.PunchCrowd) * (M / 100);
            // Ein Schuss aufs Tor gilt nur als gehalten, wenn der Torhüter den Ball festhält. Sonst ist er abgewehrt.
            bool saving = shotLive && shotOnTarget;
            if (high && crowded && !Chance(V(P.ClaimBase) + keeper.Skill(PlayerAttribute.ClaimingCrosses) * V(P.ClaimPoint)))
            {
                if (shotLive) FinishShot(saving ? EventOutcome.Parried : EventOutcome.OffTarget);
                // Fausten: Weite und Richtung aus dem Attribut.
                int punching = keeper.Skill(PlayerAttribute.Punching);
                int direction = FixedMath.Atan2(Ball.Y, Ball.X - goalX) + Gauss((21 - punching) * V(P.PunchSigma));
                int pace = V(P.PunchSpeed) + punching * V(P.PunchSpeedPoint);
                Arrive(keeper, false);
                Emit(MatchEventType.KeeperPunch, EventOutcome.None, keeper, 255, 0, 0, 0, pace);
                Ball.Kick((int)((long)pace * FixedMath.Cos(direction) >> 16), (int)((long)pace * FixedMath.Sin(direction) >> 16), pace / 2);
                (Owner, kicker, kickTick, backPass) = (-1, keeper.Index, Tick, false);
                keeper.NextTouch = Tick + V(P.FumbleRecover);
                Predict();
                Alert(2);
                return;
            }
            int hold = V(P.CatchBase) + keeper.Skill(high ? PlayerAttribute.ClaimingCrosses : PlayerAttribute.Handling) * V(P.CatchPoint)
                - speed / 1000 * V(P.CatchSpeed) - (crowded ? V(P.CatchCrowd) : 0) - (pitch == PitchState.Wet ? V(P.HoldWet) : 0);
            if (Chance(hold))
            {
                if (shotLive) FinishShot(saving ? EventOutcome.Held : EventOutcome.OffTarget);
                Emit(MatchEventType.KeeperClaim, EventOutcome.Held, keeper, 255, high ? 1 : 0);
                TakeInHands(keeper);
                return;
            }
            // Fallen gelassen: Geht der Schuss danach doch noch hinein, bleibt es das Tor des Schützen.
            if (saving) (deflectedEvent, deflectedTaker, deflectedTick) = (shotEvent, shotTaker, Tick);
            if (shotLive) FinishShot(saving ? EventOutcome.Parried : EventOutcome.OffTarget);
            Arrive(keeper, false);
            Emit(MatchEventType.KeeperClaim, EventOutcome.Failed, keeper, 255, high ? 1 : 0);
            Ball.Kick(Gauss(V(P.FumbleSpeed)), Gauss(V(P.FumbleSpeed)), 0);
            (Owner, kicker, kickTick, backPass) = (-1, keeper.Index, Tick, false);
            keeper.NextTouch = Tick + V(P.FumbleRecover);
            Predict();
            Alert(2);
        }

        private void TakeInHands(Actor keeper)
        {
            var team = TeamOf(keeper);
            Arrive(keeper, true);
            (Holder, HolderSince, Owner, savePlane) = (keeper.Index, Tick, -1, 0);
            Ball.Kick(0, 0, 0);
            keeper.Plan = PlanKind.None;
            int wait = team.Ins[Instruction.Tempo] == 2 ? V(P.HoldQuick) : V(P.HoldTicks);
            if (team.Ins[Instruction.TimeWasting] == 1) wait = V(P.HoldSlow);
            releaseAt = Tick + wait;
            Alert(0, keeper.Index);
        }

        // Der Ball in den Händen: kurz halten, dann Abwurf zum freien Mitspieler oder Abschlag.
        private void HolderStep()
        {
            var keeper = Actors[Holder];
            if (keeper == null) { Holder = -1; return; }
            var team = TeamOf(keeper);
            int dir = team.Dir;
            (Ball.X, Ball.Y, Ball.Z, Ball.VX, Ball.VY, Ball.VZ) = (keeper.X + dir * (M / 4), keeper.Y, V(P.HandsHeight) * (M / 100), 0, 0, 0);
            keeper.MoveTo(-dir * (Pitch.HalfLength - 9 * M), keeper.Y / 2, Actor.Walk);
            keeper.WatchRun();
            if (Tick < releaseAt) return;
            int range = (V(P.ThrowRange) + keeper.Skill(PlayerAttribute.Throwing) * V(P.ThrowRangePoint)) * (M / 10);
            int best = -1, bestX = int.MinValue, far = -1, farX = int.MinValue;
            for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
            {
                var mate = Actors[i];
                if (mate == null) continue;
                int forward = mate.X * dir;
                if (forward > farX) (far, farX) = (i, forward);
                if (Distance(mate, keeper) > range || NearestOpponent(mate) < V(P.ThrowFree) * M) continue;
                if (forward > bestX) (best, bestX) = (i, forward);
            }
            bool kick = best < 0 || team.Ins[Instruction.PassLength] == 2;
            int target = kick ? far : best;
            if (target < 0) { releaseAt = Tick + 20; return; }
            var receiver = Actors[target];
            keeper.Plan = PlanKind.Pass;
            keeper.PlanReceiver = target;
            if (kick)
            {
                int reach = (V(P.KeeperKickRange) + keeper.Skill(PlayerAttribute.Kicking) * V(P.KeeperKickRangePoint)) * (M / 10);
                int gap = Math.Max(M, Distance(receiver, keeper));
                int length = Math.Min(gap, reach);
                (keeper.PlanX, keeper.PlanY, keeper.PlanPass) = (keeper.X + (int)((long)(receiver.X - keeper.X) * length / gap),
                    keeper.Y + (int)((long)(receiver.Y - keeper.Y) * length / gap), PassKind.High);
                Ball.Z = 0;
            }
            else (keeper.PlanX, keeper.PlanY, keeper.PlanPass) = (receiver.X + receiver.VX * 10, receiver.Y + receiver.VY * 10, PassKind.Throw);
            Emit(MatchEventType.KeeperRelease, EventOutcome.None, keeper, receiver.SquadIndex, kick ? 1 : 0, keeper.PlanX, keeper.PlanY, Tick - HolderSince);
            Holder = -1;
            Strike(keeper, false);
            backPass = false;
        }

        // Der Torhüter wirft sich dem Ballführenden vor die Füsse.
        private bool KeeperSmother(Actor keeper, Actor owner, int gap)
        {
            if (backPass && lastTeam == keeper.Team || !Pitch.InArea(Ball.X, Ball.Y, -TeamOf(keeper).Dir)) return false;
            if (gap > KeeperReach(keeper) + V(P.SmotherExtra) * (M / 100)) return false;
            keeper.NextTackle = Tick + V(P.TackleCooldown);
            int chance = V(P.SmotherBase) + keeper.Skill(PlayerAttribute.OneOnOnes) * V(P.SmotherPoint)
                - owner.Skill(PlayerAttribute.Dribbling) * V(P.SmotherDribble) + ToBall(owner) / (M / 10) * V(P.SmotherLoose);
            if (Chance(chance))
            {
                Emit(MatchEventType.KeeperClaim, EventOutcome.Held, keeper, owner.SquadIndex, 2);
                owner.Plan = PlanKind.None;
                backPass = false;
                TakeInHands(keeper);
                return true;
            }
            keeper.DownUntil = Tick + V(P.DiveDown);
            if (Chance(V(P.SmotherFoul)))
            {
                Foul(keeper, owner, 0, false, true);
                return true;
            }
            Emit(MatchEventType.TakeOn, EventOutcome.Won, owner, keeper.SquadIndex);
            return false;
        }
    }
}
