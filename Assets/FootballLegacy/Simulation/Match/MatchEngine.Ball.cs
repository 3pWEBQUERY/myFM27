using System;

namespace FootballLegacy.Simulation.Match
{
    // Einblick in die Entscheidungen für Labor und Debugger (ME-82): jede bewertete Option und die Wahl.
    internal interface IMatchProbe
    {
        void Option(MatchEngine engine, Actor actor, PlanKind kind, PassKind pass, int receiver, int x, int y, int utility);
        void Chosen(MatchEngine engine, Actor actor, PlanKind kind, int x, int y, int utility);
    }

    // Ballkontakte: Annahme, Ballführung in einzelnen Berührungen, Pass, Schuss und Kopfball mit
    // Streuung, dazu Abpraller von Körpern (ME-14, ME-21, ME-22, ME-31 bis ME-33).
    public sealed partial class MatchEngine
    {
        internal IMatchProbe Debug;
        private int kickReceiver = -1, kicker = -1, kickTick = -1000, touchTick, lastTeam = -1;
        private int passEvent = -1, shotEvent = -1, shotTaker = -1, assistBy = -1, pathContact;
        private bool shotLive, shotOnTarget, shotWood, backPass, headed, forcePass, penaltyDirect, overWall;
        private int deflectedEvent = -1, deflectedTaker = -1, deflectedTick, glancedOff = -1, glanceTick, blockKick = -1, blockTried;
        private RestartKind strikeRestart;
        // Mannschaft, die den Ball zuletzt unter Kontrolle hatte, und der Spieler, der ihn eben vom Fuss verlor.
        private int control = -1, releasedBy = -1;
        private int setPieceTick = -100_000, setPieceTeam = -1;
        private RestartKind setPieceKind;
        private readonly int[] candidates = new int[Actor.Players];
        private readonly System.Collections.Generic.Dictionary<long, int> solved = new System.Collections.Generic.Dictionary<long, int>();

        private void BallActions()
        {
            if (Holder >= 0) { HolderStep(); return; }
            int foot = V(P.FootReach) * (M / 100);
            if (Owner >= 0)
            {
                var owner = Actors[Owner];
                if (owner == null) { Release(); return; }
                int from = (1 - owner.Team) * Slots;
                for (int n = 0; n < Slots; n++)
                {
                    var foe = Actors[from + (n + Tick) % Slots];
                    if (foe == null || foe.DownUntil > Tick || foe.NextTackle > Tick) continue;
                    int gap = ToBall(foe);
                    if (foe.Keeper)
                    {
                        if (KeeperSmother(foe, owner, gap)) return;
                        continue;
                    }
                    if (gap > TackleReach(foe, owner) || Ball.Z > foot / 2 || !WantsTackle(foe, owner, gap)) continue;
                    Tackle(foe, owner, gap);
                    if (Owner != owner.Index || Phase != MatchPhase.Play) return;
                    break;
                }
                int distance = ToBall(owner);
                if (owner.NextTouch <= Tick && distance <= foot && Ball.Z <= V(P.FootHeight) * (M / 100)) OwnerTouch(owner);
                else if (distance > V(P.ControlLost) * (M / 100) || Tick - touchTick > V(P.ControlTicks)) Release();
                return;
            }

            if (Tick - pathBase >= 40) Predict();
            int count = 0, first = Tick & 1;
            for (int n = 0; n < Actor.Players; n++)
            {
                int i = (n + first * Slots) % Actor.Players;
                var actor = Actors[i];
                if (actor == null || actor.DownUntil > Tick || actor.NextTouch > Tick) continue;
                bool hands = actor.Keeper && MayHandle(actor);
                int reach = hands ? KeeperReach(actor) : foot;
                // Wer nicht gemeint ist, lässt den Pass eines Mitspielers laufen, solange er ihn nicht am Körper trifft.
                if (kickReceiver >= 0 && i != kickReceiver && actor.Team == lastTeam && Ball.GroundSpeed > V(P.LetRun)) reach = foot / 2;
                int dx = Ball.X - actor.X, dy = Ball.Y - actor.Y;
                if (dx > reach || dx < -reach || dy > reach || dy < -reach || FixedMath.Length(dx, dy) > reach) continue;
                if (Ball.Z > (hands ? rules.KeeperReachHigh(actor) : rules.HeadReach(actor))) continue;
                if (!Ready(actor)) continue;
                if (actor.Offside) { OffsideCall(actor); return; }
                candidates[count++] = i;
            }
            if (count == 0) return;
            int winner = count == 1 ? candidates[0] : Contest(count);
            if (winner >= 0 && Phase == MatchPhase.Play) LooseTouch(Actors[winner]);
        }

        // Ein Spieler, der nicht zum Ball unterwegs ist, braucht nach einem Abspiel Zeit, um den Ball zu spielen.
        // Antizipation verkürzt sie (V11: abgefangene Pässe).
        private bool Ready(Actor actor)
        {
            if (actor.Intent == Intent.Chase || actor.Intent == Intent.Receive || actor.Keeper) return true;
            return Tick - kickTick >= V(P.CutReact) - actor.Skill(PlayerAttribute.Anticipation) * V(P.CutAnticipation) / 10;
        }

        // Der Ballführende hat den Ball nicht mehr am Fuss. Nimmt er ihn selbst wieder auf, bleibt es dieselbe Ballführung.
        private void Release()
        {
            releasedBy = Owner;
            Owner = -1;
            Predict();
        }

        private void ClearFlags()
        {
            for (int i = 0; i < Actor.Players; i++)
                if (Actors[i] != null) Actors[i].Offside = false;
        }

        private void FailPass()
        {
            if (passEvent < 0) return;
            var pass = Log[passEvent];
            Log[passEvent] = pass.With(EventOutcome.Failed, Ball.X, Ball.Y, pass.Other);
            passEvent = -1;
        }

        private void FinishShot(EventOutcome outcome)
        {
            shotLive = false;
            if (shotEvent < 0) return;
            if (outcome == EventOutcome.OffTarget && shotWood) outcome = EventOutcome.Woodwork;
            var shot = Log[shotEvent];
            Log[shotEvent] = shot.WithValue(outcome, shot.Value);
            if (outcome == EventOutcome.Scored || outcome == EventOutcome.Held || outcome == EventOutcome.Parried || outcome == EventOutcome.OnTarget)
            {
                Teams[shot.Side].OnTarget++;
                var taker = shotTaker >= 0 ? Actors[shotTaker] : null;
                if (taker != null && taker.Team == shot.Side && taker.SquadIndex == shot.Player) taker.ShotsOnTarget++;
            }
            shotEvent = -1;
        }

        // Buchführung, sobald ein Spieler den Ball bewusst spielt oder kontrolliert.
        private void Arrive(Actor actor, bool controlled)
        {
            bool received = false;
            if (passEvent >= 0)
            {
                var pass = Log[passEvent];
                bool mate = pass.Side == actor.Team && kicker != actor.Index;
                Log[passEvent] = pass.With(mate ? EventOutcome.Completed : EventOutcome.Failed, Ball.X, Ball.Y, mate ? actor.SquadIndex : pass.Other);
                passEvent = -1;
                if (mate)
                {
                    Teams[actor.Team].PassesMade++;
                    var passer = kicker >= 0 ? Actors[kicker] : null;
                    if (passer != null && passer.Team == actor.Team) passer.PassesMade++;
                    assistBy = kicker;
                    received = true;
                }
                else if (pass.Side != actor.Team) Emit(MatchEventType.Interception, EventOutcome.Won, actor);
            }
            // Ballgewinn (DAT-01): Die Mannschaft bringt einen Ball unter Kontrolle, den zuletzt der Gegner kontrolliert hat.
            if (controlled)
            {
                if (control >= 0 && control != actor.Team) Emit(MatchEventType.Recovery, EventOutcome.Won, actor);
                control = actor.Team;
            }
            // Ein Lauf ohne Ball gilt als angespielt, wenn das Zuspiel den Läufer erreicht.
            if (received && actor.RunEvent >= 0 && Tick - Log[actor.RunEvent].Tick <= V(P.RunServed))
            {
                var run = Log[actor.RunEvent];
                Log[actor.RunEvent] = run.With(EventOutcome.Completed, run.EndX * 1000, run.EndY * 1000, run.Other);
            }
            if (received) actor.RunEvent = -1;
            releasedBy = -1;
            if (shotLive)
                FinishShot(actor.Team == Log[shotEvent].Side ? EventOutcome.OffTarget : OnLine(actor) && shotOnTarget ? EventOutcome.OnTarget : EventOutcome.Blocked);
            if (!received && (Possession != actor.Team || controlled)) assistBy = -1;
            if (controlled && setPieceTeam != actor.Team) setPieceTick = -100_000;
            penaltyDirect = false;
            ClearFlags();
            (Possession, LastTouch, lastTeam, touchTick, kickReceiver) = (actor.Team, actor.Index, actor.Team, Tick, -1);
        }

        private static bool OnLine(Actor actor) =>
            Math.Abs(actor.X) > Pitch.HalfLength - 2 * M && Math.Abs(actor.Y) < Pitch.GoalHalfWidth;

        // Ein freier Ball in Reichweite: fangen, direkt spielen, köpfen oder annehmen.
        private void LooseTouch(Actor actor)
        {
            var team = TeamOf(actor);
            if (actor.Keeper && MayHandle(actor)) { KeeperClaim(actor); return; }
            bool high = Ball.Z > V(P.HeaderHeight) * (M / 100);
            bool planned = actor.Plan == PlanKind.Pass || actor.Plan == PlanKind.Shot || actor.Plan == PlanKind.Clear;
            if (!planned && (high || Ball.Z > V(P.VolleyHeight) * (M / 100) || NearestOpponent(actor) < V(P.PressedDistance) * (M / 10)))
            {
                ChooseAction(actor, team, true);
                planned = actor.Plan == PlanKind.Pass || actor.Plan == PlanKind.Shot || actor.Plan == PlanKind.Clear;
            }
            if (!planned && high)
            {
                // Ein hoher Ball lässt sich nicht annehmen: klären oder zum nächsten Mitspieler köpfen.
                int mate = NearestMateIndex(actor);
                bool clear = mate < 0 || Ball.X * team.Dir < -Pitch.HalfLength + V(P.ClearZone) * M;
                actor.Plan = clear ? PlanKind.Clear : PlanKind.Pass;
                if (clear)
                {
                    ClearTarget(actor, team, NearestOpponent(actor), out int cx, out int cy);
                    (actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass) = (cx, cy, -1, PassKind.High);
                }
                else (actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass) = (Actors[mate].X, Actors[mate].Y, mate, PassKind.Direct);
                planned = true;
            }
            if (planned) Strike(actor, true);
            else Receive(actor);
        }

        private int NearestMateIndex(Actor actor)
        {
            int best = -1, bestDistance = 30 * M, from = actor.Team * Slots;
            for (int j = from; j < from + Slots; j++)
            {
                var mate = Actors[j];
                if (mate == null || mate == actor) continue;
                int d = Distance(mate, actor);
                if (d < bestDistance) (best, bestDistance) = (j, d);
            }
            return best;
        }

        // Erster Kontakt (ME-21, ME-22): Ballannahme bestimmt, wie weit der Ball abspringt und ob der
        // Spieler ihn in die offene Stellung mitnimmt.
        private void Receive(Actor actor)
        {
            var team = TeamOf(actor);
            int incoming = FixedMath.Length(Ball.VX - actor.VX, Ball.VY - actor.VY) + Math.Abs(Ball.VZ);
            int touch = actor.Skill(PlayerAttribute.FirstTouch), pressure = NearestOpponent(actor);
            int sigma = V(P.TouchSigma) + (20 - touch) * V(P.TouchSigmaPoint) + incoming / 1000 * (V(P.TouchPace) - touch * V(P.TouchPacePoint)) / 10;
            if (Ball.Z > V(P.VolleyHeight) * (M / 100)) sigma += V(P.TouchAir) * (30 - actor.Skill(PlayerAttribute.Technique)) / 20;
            if (pressure < 2 * M) sigma += V(P.TouchPressure) * (30 - actor.Skill(PlayerAttribute.Composure)) / 20;
            sigma += pitch == PitchState.Wet ? V(P.WetScatter) : pitch == PitchState.Poor ? V(P.PoorPitchScatter) : 0;
            // Platzgewöhnung (ME-63): Die Gäste kennen den Rasen weniger gut.
            if (actor.Team == 1) sigma += V(P.AwayPitchScatter) * (pitch == PitchState.Dry ? 1 : 2);
            sigma = (int)((long)sigma * actor.FatigueScatter(rules) / actor.Suitability);
            int ex = Gauss(sigma), ey = Gauss(sigma), error = FixedMath.Length(ex, ey);
            // Annahme in die offene Stellung: Der gute erste Kontakt legt den Ball in die Spielrichtung vor.
            int open = pressure > V(P.OpenTouchSpace) * (M / 10) && Chance(V(P.OpenTouchBase) + touch * V(P.OpenTouchPoint)) ? V(P.OpenTouchPush) : 0;
            int away = FixedMath.Atan2(-actor.Y / 8, team.Dir * M);
            // Wer den eigenen, zu weit vorgelegten Ball wieder aufnimmt, nimmt keinen neuen Ball an.
            bool again = releasedBy == actor.Index;
            Arrive(actor, true);
            Ball.Kick(actor.VX + ex + (int)((long)FixedMath.Cos(away) * open >> 16), actor.VY + ey + (int)((long)FixedMath.Sin(away) * open >> 16),
                Ball.Z > 0 || Ball.VZ != 0 ? Math.Max(0, -Ball.VZ / 4) : 0);
            bool close = error <= V(P.TouchClose);
            if (!again)
            {
                actor.Receptions++;
                if (close) actor.ReceptionsClose++;
                Emit(MatchEventType.Reception, close ? EventOutcome.Clean : EventOutcome.Deflected, actor, 255, open > 0 ? 1 : 0, 0, 0, error);
            }
            (Owner, ownerSince) = (actor.Index, Tick);
            // Hat ein Feldspieler den Pass angenommen, ist der Ball für den Torhüter wieder frei.
            if (!actor.Keeper) backPass = false;
            actor.Plan = PlanKind.None;
            actor.NextTouch = Tick + V(P.TouchGap) + error / V(P.TouchGapError);
            actor.NextDecision = Math.Min(actor.NextDecision, Tick + 2);
            if (open > 0) actor.Facing = (actor.Facing + FixedMath.Turn(actor.Facing, away) / 2) & 0xffff;
            Predict();
        }

        // Ballführung (ME-22): Jede Berührung löst den Ball vom Fuss. Abstand und Streuung folgen aus Tempo und Dribbling.
        private void OwnerTouch(Actor actor)
        {
            bool kick = actor.Plan == PlanKind.Pass || actor.Plan == PlanKind.Shot || actor.Plan == PlanKind.Clear;
            if (kick)
            {
                // Körperstellung (ME-21): Wer verkehrt zum Ziel steht, dreht erst auf.
                int turn = Math.Abs(FixedMath.Turn(actor.Facing, FixedMath.Atan2(actor.PlanY - Ball.Y, actor.PlanX - Ball.X)));
                if (turn <= V(P.StrikeTurn) || Tick - actor.PlanTick > V(P.StrikeWait)) { Strike(actor, false); return; }
            }
            int dribbling = actor.Skill(PlayerAttribute.Dribbling), speed = actor.Speed;
            int vx, vy;
            if (actor.Plan == PlanKind.Dribble)
            {
                int direction = FixedMath.Atan2(actor.PlanY - Ball.Y, actor.PlanX - Ball.X);
                int sigma = (V(P.DribbleSigma) + (20 - dribbling) * V(P.DribbleSigmaPoint)) * (1000 + speed / 10) / 1000 * actor.FatigueScatter(rules) / 1000;
                direction += Gauss(sigma);
                int pace = V(P.DribblePush) + speed * (V(P.DribbleCarry) - dribbling * V(P.DribbleCarryPoint)) / 1000;
                pace = pace * (1000 + Gauss(V(P.DribblePaceSigma) + (20 - dribbling) * 8)) / 1000;
                vx = (int)((long)FixedMath.Cos(direction) * pace >> 16);
                vy = (int)((long)FixedMath.Sin(direction) * pace >> 16);
            }
            else
            {
                // Ball halten: Der Ball bleibt am Fuss, der Körper dreht zum Ziel.
                (vx, vy) = (actor.VX, actor.VY);
            }
            Ball.Kick(vx, vy, 0);
            (LastTouch, lastTeam, touchTick) = (actor.Index, actor.Team, Tick);
            actor.NextTouch = Tick + V(P.DribbleGap) + speed / V(P.DribbleGapSpeed);
            Predict();
        }

        // Streuung einer Ausführung in Promille (ME-14): Gegnerdruck, Körperstellung, Lauftempo, schwacher Fuss,
        // Platz, Müdigkeit und Eignung für die Position.
        internal int Scatter(Actor actor, int direction, bool firstTime, bool air, bool head)
        {
            int s = 1000, range = V(P.PressureRange) * (M / 10), pressure = NearestOpponent(actor);
            if (pressure < range)
                s += (range - pressure) / (M / 10) * V(P.PressureScatter) / 10 * (30 - actor.Skill(PlayerAttribute.Composure)) / 20;
            s += Math.Abs(FixedMath.Turn(actor.Facing, direction)) / 182 * V(P.BodyScatter) / 10;
            s += actor.Speed / 100 * V(P.SpeedScatter) / 10;
            int technique = actor.Skill(PlayerAttribute.Technique);
            if (!head)
            {
                long side = -(long)FixedMath.Sin(actor.Facing) * (Ball.X - actor.X) + (long)FixedMath.Cos(actor.Facing) * (Ball.Y - actor.Y);
                bool left = side < -(long)(M / 10) << 16, right = side > (long)(M / 10) << 16;
                if (actor.Profile.StrongFoot == Foot.Right ? left : right)
                    s += (20 - actor.Profile.WeakFootSkill) * V(P.WeakFootScatter) * (30 - technique) / 20;
                if (firstTime) s += V(P.FirstTimeScatter) * (30 - technique) / 20;
                if (air) s += V(P.VolleyScatter) * (30 - technique) / 20;
            }
            s += pitch == PitchState.Wet ? V(P.WetKick) : pitch == PitchState.Poor ? V(P.PoorKick) : 0;
            if (actor.Team == 1 && pitch != PitchState.Dry) s += V(P.AwayPitchScatter);
            return (int)((long)s * actor.FatigueScatter(rules) / actor.Suitability);
        }

        // Nötiges Tempo für eine Distanz: flach mit dem Resttempo arrive, hoch bis zum ersten Aufsprung.
        internal int SolveSpeed(int distance, int elevation, int arrive)
        {
            // Gleiche Aufgaben werden nur einmal gerechnet: Distanz in Schritten von 25 cm.
            distance = Math.Min(distance, 2 * Pitch.HalfLength - 8 * M) / (M / 4) * (M / 4);
            long key = ((long)distance << 32) | ((long)(elevation & 0xffff) << 16) | (long)(arrive / 100 & 0xffff);
            if (solved.TryGetValue(key, out int known)) return known;
            int low = 3000, high = V(P.KickSpeedMax), start = -Pitch.HalfLength + 3 * M;
            int cos = FixedMath.Cos(elevation), sin = FixedMath.Sin(elevation);
            for (int i = 0; i < 9; i++)
            {
                int speed = (low + high) / 2;
                probe.Place(start, 20 * M);
                probe.Kick((int)((long)speed * cos >> 16), 0, (int)((long)speed * sin >> 16));
                bool reached = false;
                for (int t = 0; t < 240; t++)
                {
                    probe.Step(rules, pitch, null);
                    if (probe.X - start >= distance) { reached = elevation != 0 || probe.GroundSpeed >= arrive; break; }
                    if (elevation != 0 ? probe.Z == 0 : probe.GroundSpeed == 0) break;
                }
                if (reached) high = speed; else low = speed;
            }
            solved[key] = high;
            return high;
        }

        // Ausführung der geplanten Aktion: Pass, Schuss oder Befreiungsschlag.
        private void Strike(Actor actor, bool firstTime)
        {
            var team = TeamOf(actor);
            bool air = Ball.Z > V(P.VolleyHeight) * (M / 100), head = Ball.Z > V(P.HeaderHeight) * (M / 100);
            var plan = actor.Plan;
            var restart = strikeRestart;
            strikeRestart = RestartKind.None;
            Arrive(actor, false);
            int dx = actor.PlanX - Ball.X, dy = actor.PlanY - Ball.Y, distance = Math.Max(M, FixedMath.Length(dx, dy));
            int direction = FixedMath.Atan2(dy, dx);
            int scatter = restart != RestartKind.None ? V(P.RestartScatter) * actor.FatigueScatter(rules) / 1000 : Scatter(actor, direction, firstTime, air, head);
            int speed, elevation = 0, spin = 0;
            if (plan == PlanKind.Shot)
            {
                Shoot(actor, team, restart, scatter, air, head);
                return;
            }
            var kind = actor.PlanPass;
            if (plan == PlanKind.Clear)
            {
                elevation = V(P.ClearAngle);
                speed = head ? V(P.HeaderSpeed) + actor.Skill(PlayerAttribute.Heading) * V(P.HeaderSpeedPoint) : V(P.ClearSpeed);
                direction += Gauss(V(P.ClearSigma) * scatter / 1000);
                Emit(MatchEventType.Clearance, EventOutcome.None, actor, 255, head ? 1 : 0, actor.PlanX, actor.PlanY);
            }
            else
            {
                bool keeperKick = actor.Keeper && kind != PassKind.Throw;
                var skill = kind == PassKind.Throw ? (actor.Keeper ? PlayerAttribute.Throwing : PlayerAttribute.LongThrows)
                    : head ? PlayerAttribute.Heading
                    : restart == RestartKind.Corner ? PlayerAttribute.Corners
                    : restart == RestartKind.DirectFreeKick || restart == RestartKind.IndirectFreeKick ? PlayerAttribute.FreeKicks
                    : keeperKick ? (distance > V(P.KeeperLong) * M ? PlayerAttribute.Kicking : PlayerAttribute.Footwork)
                    : kind == PassKind.Cross ? PlayerAttribute.Crossing : PlayerAttribute.Passing;
                bool lofted = kind == PassKind.High || kind == PassKind.Cross || kind == PassKind.Throw;
                int sigma = (V(P.PassSigma) + (20 - actor.Skill(skill)) * V(P.PassSigmaPoint)) * scatter / 1000;
                if (lofted) sigma = sigma * V(P.LoftSigma) / 1000;
                direction += Gauss(sigma);
                if (head)
                {
                    speed = Math.Min(SolveSpeed(distance, 0, V(P.PassArrive)), V(P.HeaderSpeed) + actor.Skill(PlayerAttribute.Heading) * V(P.HeaderSpeedPoint));
                    elevation = V(P.HeaderAngle);
                }
                else if (lofted)
                {
                    elevation = kind == PassKind.Cross ? V(P.CrossAngle) : kind == PassKind.Throw ? V(P.ThrowAngle) : V(P.LoftAngle);
                    speed = SolveSpeed(distance, elevation, 0);
                    if (kind == PassKind.Throw)
                        speed = Math.Min(speed, actor.Keeper ? V(P.ThrowSpeed) + actor.Skill(PlayerAttribute.Throwing) * V(P.ThrowSpeedPoint)
                            : V(P.ThrowInSpeed) + actor.Skill(PlayerAttribute.LongThrows) * V(P.ThrowInSpeedPoint));
                    else if (keeperKick) speed = Math.Min(speed, V(P.KeeperKick) + actor.Skill(PlayerAttribute.Kicking) * V(P.KeeperKickPoint));
                    if (kind == PassKind.Cross) spin = (actor.Y > 0 ? -1 : 1) * team.Dir * V(P.CrossSpin);
                }
                else speed = SolveSpeed(distance, 0, kind == PassKind.Through ? V(P.ThroughArrive) : V(P.PassArrive));
                speed = speed * (1000 + Gauss(V(P.PowerSigma) * scatter / 1000)) / 1000;
                var receiver = actor.PlanReceiver >= 0 ? Actors[actor.PlanReceiver] : null;
                var type = kind == PassKind.Throw && !actor.Keeper ? MatchEventType.ThrowIn : MatchEventType.Pass;
                Emit(type, EventOutcome.None, actor, receiver?.SquadIndex ?? 255, (int)kind | (head ? 16 : 0) | ((int)restart << 5),
                    actor.PlanX, actor.PlanY, distance / (M / 10));
                if (type == MatchEventType.Pass)
                {
                    passEvent = Log.Count - 1;
                    team.PassesTried++;
                    actor.Passes++;
                }
                kickReceiver = receiver != null ? receiver.Index : -1;
                if (receiver != null) receiver.NextDecision = Math.Min(receiver.NextDecision, Tick + 2);
                if (restart != RestartKind.GoalKick && restart != RestartKind.ThrowIn && restart != RestartKind.Corner) MarkOffside(actor, team);
            }
            int ground = (int)((long)speed * FixedMath.Cos(elevation) >> 16);
            if (kind == PassKind.Throw && plan == PlanKind.Pass) Ball.Z = Math.Max(Ball.Z, V(P.ThrowHeight) * (M / 100));
            Ball.Kick((int)((long)ground * FixedMath.Cos(direction) >> 16), (int)((long)ground * FixedMath.Sin(direction) >> 16),
                (int)((long)speed * FixedMath.Sin(elevation) >> 16), spin, 0);
            AfterStrike(actor, head, plan == PlanKind.Pass && !head && !actor.Keeper, 1);
        }

        private void AfterStrike(Actor actor, bool head, bool deliberatePass, int surprise)
        {
            (actor.Plan, actor.FirstTime, Owner, kicker, kickTick, headed) = (PlanKind.None, false, -1, actor.Index, Tick, head);
            // Rückpassregel: Den absichtlichen Pass eines Mitspielers mit dem Fuss und seinen Einwurf darf der Torhüter nicht aufnehmen.
            // Spielt der Torhüter den gesperrten Ball selbst weiter, bleibt die Sperre, bis ein anderer Spieler ihn berührt.
            backPass = deliberatePass || backPass && actor.Keeper && lastTeam == actor.Team;
            actor.NextTouch = Tick + V(P.KickRecovery);
            Predict();
            int keep = kickReceiver;
            Alert(surprise, keep);
            WatchShot();
        }

        // Abseitsstellung im Moment des Abspiels (V7): gegnerische Hälfte, vor dem Ball und vor dem vorletzten Gegner.
        private void MarkOffside(Actor passer, TeamState team)
        {
            int dir = team.Dir, first = int.MinValue, second = int.MinValue, from = (1 - team.Index) * Slots;
            for (int i = from; i < from + Slots; i++)
            {
                if (Actors[i] == null) continue;
                int x = Actors[i].X * dir;
                if (x > first) { second = first; first = x; }
                else if (x > second) second = x;
            }
            int line = Math.Max(Math.Max(second, Ball.X * dir), 0) + V(P.OffsideTolerance) * (M / 100);
            for (int i = team.Index * Slots; i < team.Index * Slots + Slots; i++)
                if (Actors[i] != null && Actors[i] != passer) Actors[i].Offside = Actors[i].X * dir > line;
        }

        // Flugbahn eines Freistosses über die Mauer: das höchste Tempo, bei dem der Ball die Mauer nach 9,15 m
        // überfliegt und in Zielhöhe am Tor ankommt. Gerechnet wird mit der Ballphysik selbst.
        private void FreeKickFlight(int distance, int aimZ, out int speed, out int lift)
        {
            int clear = V(P.WallClear) * (M / 100), spin = -V(P.FreeKickSpin);
            (speed, lift) = (V(P.FreeKickSpeedMin), 0);
            for (int pace = V(P.FreeKickSpeedMax); pace >= V(P.FreeKickSpeedMin); pace -= V(P.FreeKickSpeedStep))
            {
                int low = 0, high = pace, wall = 0;
                for (int i = 0; i < 10; i++)
                {
                    int vz = (low + high) / 2;
                    if (FlightHeight(pace, vz, spin, distance, out int over) < aimZ) low = vz; else (high, wall) = (vz, over);
                }
                (speed, lift) = (pace, high);
                if (wall >= clear) return;
            }
        }

        // Höhe des Probeballs nach der genannten Strecke, -1 wenn er vorher aufkommt. over ist die Höhe nach 9,15 m.
        private int FlightHeight(int pace, int vz, int spin, int distance, out int over)
        {
            int start = -Pitch.HalfLength + 3 * M;
            bool passed = false;
            over = 0;
            probe.Place(start, 20 * M);
            probe.Kick(pace, 0, vz, 0, spin);
            for (int t = 0; t < 100; t++)
            {
                probe.Step(rules, pitch, null);
                int gone = probe.X - start;
                if (!passed && gone >= Pitch.CircleRadius) (over, passed) = (probe.Z, true);
                if (gone >= distance) return probe.Z;
                if (probe.Z == 0) return -1;
            }
            return -1;
        }

        // Schuss (ME-32): Vollspann, Innenseite, Kopfball oder Volley nach Lage und Können.
        private void Shoot(Actor actor, TeamState team, RestartKind restart, int scatter, bool air, bool head)
        {
            int dir = team.Dir, goalX = dir * Pitch.HalfLength;
            int distance = FixedMath.Length(goalX - Ball.X, Ball.Y);
            bool inside = Pitch.InArea(Ball.X, Ball.Y, dir), penalty = restart == RestartKind.Penalty, freeKick = restart == RestartKind.DirectFreeKick;
            var kind = head ? ShotKind.Header : air ? ShotKind.Volley
                : penalty || distance < (V(P.SideFootRange) + (actor.Skill(PlayerAttribute.Composure) - 10) / 2) * M ? ShotKind.SideFoot : ShotKind.Instep;
            var skill = penalty ? PlayerAttribute.Penalties : freeKick ? PlayerAttribute.FreeKicks : head ? PlayerAttribute.Heading
                : inside ? PlayerAttribute.Finishing : PlayerAttribute.LongShots;
            int value = actor.Skill(skill);
            // Zielpunkt: die Ecke, die der Torhüter nach der Wahrnehmung des Schützen weniger abdeckt.
            int keeperIndex = (1 - team.Index) * Slots, keeperY = 0;
            if (Actors[keeperIndex] != null) { Believed(actor, keeperIndex, out _, out keeperY); }
            int margin = (V(P.AimMargin) + (20 - value) * V(P.AimMarginPoint)) * (M / 100);
            int side = keeperY > Ball.Y / 4 ? -1 : 1;
            if (penalty) side = Chance(500) ? 1 : -1;
            int aimY = side * (Pitch.GoalHalfWidth - margin);
            int aimZ = (kind == ShotKind.Instep ? V(P.AimHeightInstep) : head ? V(P.AimHeightHeader) : V(P.AimHeightLow)) * (M / 100);
            int speed = kind == ShotKind.SideFoot ? V(P.SideFootSpeed) + value * V(P.SideFootSpeedPoint)
                : kind == ShotKind.Header ? V(P.HeaderSpeed) + actor.Skill(PlayerAttribute.Heading) * V(P.HeaderSpeedPoint) + Ball.GroundSpeed * V(P.HeaderCarry) / 1000
                : kind == ShotKind.Volley ? V(P.VolleySpeed)
                : V(P.InstepSpeed) + (inside ? actor.Skill(PlayerAttribute.Strength) : actor.Skill(PlayerAttribute.LongShots)) * V(P.InstepSpeedPoint);
            if (penalty) speed = V(P.PenaltySpeed);
            int baseSigma = penalty ? V(P.PenaltySigma) : freeKick ? V(P.FreeKickSigma)
                : kind == ShotKind.SideFoot ? V(P.SideFootSigma) : kind == ShotKind.Header ? V(P.HeaderSigma)
                : kind == ShotKind.Volley ? V(P.VolleySigma) : V(P.InstepSigma);
            int sigma = baseSigma * (V(P.ShotSigmaBase) + (20 - value) * V(P.ShotSigmaPoint)) / 1000 * scatter / 1000;
            int direction = FixedMath.Atan2(aimY - Ball.Y, goalX - Ball.X) + Gauss(sigma);
            int rise = 0, dip = 0;
            if (freeKick)
            {
                // Über die Mauer: Der Ball steigt über die Köpfe und senkt sich mit Vorwärtsdrall unter die Latte.
                FreeKickFlight(FixedMath.Length(goalX - Ball.X, aimY - Ball.Y), V(P.FreeKickAim) * (M / 100), out speed, out rise);
                dip = -V(P.FreeKickSpin);
            }
            speed = speed * (1000 + Gauss(V(P.PowerSigma))) / 1000;
            if (!freeKick)
            {
                // Höhe: Abschusswinkel so, dass der Ball das Ziel auf der Torlinie in der gewünschten Höhe erreicht.
                int ticks = Math.Max(1, distance / Math.Max(1, speed));
                rise = (aimZ - Ball.Z) / ticks + rules.Gravity * ticks / 2 + speed * ticks / 60 * ticks / 1000;
            }
            int lift = rise + (int)((long)Gauss(sigma * V(P.LiftSigma) / 1000) * speed / 10430);
            int xg = ExpectedGoals(Ball.X * dir, Ball.Y, head, penalty, freeKick);
            if (inShootout)
            {
                // Schüsse im Elfmeterschiessen zählen nicht zu den Schüssen der Partie (V17).
                Emit(MatchEventType.ShootoutKick, EventOutcome.None, actor, 255, (int)kind, goalX, aimY, 0);
                (shootEvent, shotEvent, shotLive, shotWood, penaltyDirect, shootSaved) = (Log.Count - 1, -1, false, false, true, false);
            }
            else
            {
                team.Shots++;
                actor.Shots++;
                team.XgMillis += xg;
                if (inside) team.ShotsInBox++;
                Emit(MatchEventType.Shot, EventOutcome.None, actor, 255, (int)kind | (inside ? 8 : 0) | ((int)restart << 5), goalX, aimY, xg);
                (shotEvent, shotTaker, shotLive, shotWood, penaltyDirect) = (Log.Count - 1, actor.Index, true, false, penalty);
            }
            Ball.Kick((int)((long)speed * FixedMath.Cos(direction) >> 16), (int)((long)speed * FixedMath.Sin(direction) >> 16), Math.Max(0, lift), 0, dip);
            kickReceiver = -1;
            overWall = freeKick;
            AfterStrike(actor, head, false, 2);
            shotOnTarget = pathContact == (int)BallContact.Goal;
        }

        // Erwartete Tore in Promille aus der festen Bezugstabelle (V18). x zeigt zum gegnerischen Tor.
        internal int ExpectedGoals(int x, int y, bool header, bool penalty, bool freeKick)
        {
            if (penalty) return rules.Xg[8];
            int depth = Pitch.HalfLength - x, wide = Math.Abs(y);
            if (freeKick && FixedMath.Length(depth, wide) <= 30 * M) return rules.Xg[7];
            int zone = wide <= Pitch.SmallAreaHalfWidth && depth <= Pitch.SmallAreaDepth ? 0
                : wide <= Pitch.SmallAreaHalfWidth && depth <= Pitch.SpotDistance ? 1
                : wide <= Pitch.SmallAreaHalfWidth && depth <= Pitch.AreaDepth ? 2
                : wide <= Pitch.AreaHalfWidth && depth <= Pitch.AreaDepth ? 3
                : wide <= Pitch.AreaHalfWidth && depth <= 25 * M ? 4 : 5;
            return header ? rules.Xg[zone] * rules.Xg[6] / 1000 : rules.Xg[zone];
        }

        private void BallStep()
        {
            if (Holder >= 0) return;
            int fromX = Ball.X, fromY = Ball.Y;
            var contact = Ball.Step(rules, pitch, rng);
            if (SaveStep(fromX, fromY)) return;
            if (BodyHit(fromX, fromY)) return;
            if ((contact & (BallContact.Post | BallContact.Bar)) != 0)
            {
                if (shotLive) shotWood = true;
                Predict();
                Alert(2);
                WatchShot();
            }
            if ((contact & BallContact.Goal) != 0) GoalScored();
            else if ((contact & BallContact.OverGoalLine) != 0) OverGoalLine();
            else if ((contact & BallContact.OverTouchLine) != 0) OverTouchLine();
            else if ((contact & BallContact.Bounce) != 0 && pitch == PitchState.Poor) Predict();
        }

        // Der Ball trifft einen Körper und prallt ab (ME-31). Mut bestimmt, wer sich in einen Schuss stellt.
        private bool BodyHit(int fromX, int fromY)
        {
            int speed = Ball.Speed;
            if (speed < V(P.BlockMinSpeed)) return false;
            int radius = rules.BodyRadius * (M / 1000) + Pitch.BallRadius;
            bool crossing = passEvent >= 0 && (Log[passEvent].Detail & 7) == (int)PassKind.Cross;
            if (blockKick != kickTick) (blockKick, blockTried) = (kickTick, 0);
            int wide = crossing ? radius * V(P.BlockStretch) / 1000 : radius;
            int minX = Math.Min(fromX, Ball.X) - wide, maxX = Math.Max(fromX, Ball.X) + wide;
            int minY = Math.Min(fromY, Ball.Y) - wide, maxY = Math.Max(fromY, Ball.Y) + wide;
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null || i == Owner || actor.X < minX || actor.X > maxX || actor.Y < minY || actor.Y > maxY) continue;
                if (i == kicker && Tick - kickTick < V(P.KickRecovery) || i == saveKeeper && savePlane != 0) continue;
                if (i == glancedOff && Tick - glanceTick < V(P.BlockRecover) + 3) continue;
                if (Ball.Z > (actor.DownUntil > Tick ? 50 : actor.Profile.HeightCm) * (M / 100)) continue;
                int r = radius;
                if (speed > V(P.BraveSpeed)) r = r * (V(P.BraveBase) + actor.Skill(PlayerAttribute.Bravery) * V(P.BravePoint)) / 1000;
                int lane = LaneDistance(fromX, fromY, Ball.X, Ball.Y, actor.X, actor.Y);
                bool stretched = false;
                if (lane >= r)
                {
                    // Der Verteidiger stellt bei einer Flanke kurz nach dem Abspiel das Bein in den Weg. Je Flanke ein Versuch.
                    if (!crossing || actor.Team == lastTeam || actor.Keeper || Tick - kickTick > V(P.BlockStretchTicks) || (blockTried & 1 << i) != 0
                        || lane >= radius * V(P.BlockStretch) / 1000 || Ball.Z > V(P.BlockStretchHeight) * (M / 100)) continue;
                    blockTried |= 1 << i;
                    if (!Chance(V(P.BlockStretchChance))) continue;
                    stretched = true;
                }
                // Ein Ball, der sich vom Körper entfernt, trifft ihn nicht noch einmal.
                if ((long)(actor.X - fromX) * Ball.VX + (long)(actor.Y - fromY) * Ball.VY <= 0) continue;
                // Treffpunkt am Körper: Ein Ball, der nur streift, wird abgelenkt und fliegt weiter.
                long wx = Ball.X - fromX, wy = Ball.Y - fromY;
                int way = Math.Max(1, FixedMath.Length((int)wx, (int)wy));
                long along = ((actor.X - fromX) * wx + (actor.Y - fromY) * wy) / way;
                long bx = fromX + wx * along / way - actor.X, by = fromY + wy * along / way - actor.Y;
                int back = FixedMath.Sqrt(Math.Max(0, (long)radius * radius - bx * bx - by * by));
                int nx = (int)(bx - wx * back / way), ny = (int)(by - wy * back / way), length = FixedMath.Length(nx, ny);
                if (length == 0) { (nx, ny) = (-Ball.VX, -Ball.VY); length = Math.Max(1, FixedMath.Length(nx, ny)); }
                Ball.X = actor.X + (int)((long)nx * radius / length);
                Ball.Y = actor.Y + (int)((long)ny * radius / length);
                if (stretched || actor.Team != lastTeam && (shotLive || passEvent >= 0) && Chance(V(P.BlockGlance)))
                {
                    // Ein ausgestrecktes Bein fälscht den Ball ab: Er fliegt gebremst in veränderter Richtung weiter.
                    int heading = FixedMath.Atan2(Ball.VY, Ball.VX) + Gauss(V(P.BlockGlanceSigma));
                    int pace = Ball.GroundSpeed * V(P.BlockGlanceKeep) / 1000;
                    Ball.Kick((int)((long)FixedMath.Cos(heading) * pace >> 16), (int)((long)FixedMath.Sin(heading) * pace >> 16),
                        Math.Abs(Ball.VZ) / 2 + rng.NextInt(0, V(P.BlockGlanceLift) + 1));
                    (glancedOff, glanceTick) = (i, Tick);
                }
                else
                {
                    Ball.Deflect(nx, ny, rules.BodyRestitution);
                    Ball.VX = Ball.VX * V(P.BlockKeep) / 1000 + actor.VX / 2;
                    Ball.VY = Ball.VY * V(P.BlockKeep) / 1000 + actor.VY / 2;
                }
                if (shotLive)
                {
                    bool own = actor.Team == Log[shotEvent].Side;
                    if (!own) Emit(MatchEventType.Block, EventOutcome.Blocked, actor);
                    // Geht ein Schuss aufs Tor abgefälscht hinein, bleibt er das Tor des Schützen.
                    if (!own && shotOnTarget) (deflectedEvent, deflectedTaker, deflectedTick) = (shotEvent, shotTaker, Tick);
                    FinishShot(!own && OnLine(actor) && shotOnTarget ? EventOutcome.OnTarget : EventOutcome.Blocked);
                }
                if (passEvent >= 0 && actor.Team != Log[passEvent].Side) FailPass();
                (LastTouch, lastTeam, touchTick, headed, backPass, penaltyDirect) = (i, actor.Team, Tick, false, false, false);
                actor.NextTouch = Math.Max(actor.NextTouch, Tick + V(P.BlockRecover));
                Emit(MatchEventType.Touch, EventOutcome.Deflected, actor);
                Predict();
                Alert(2);
                WatchShot();
                return true;
            }
            return false;
        }

        private void GoalScored()
        {
            // Aus indirektem Freistoss und Einwurf zählt kein direktes Tor: Abstoss, beim eigenen Tor Eckball.
            if (indirectTick >= 0 && touchTick == indirectTick && LastTouch == indirectTaker)
            {
                indirectTick = -1;
                OverGoalLine();
                return;
            }
            int side = Ball.Side;
            var conceding = Teams[0].Dir == -side ? Teams[0] : Teams[1];
            var scoring = Teams[1 - conceding.Index];
            scoring.Goals++;
            var scorer = LastTouch >= 0 ? Actors[LastTouch] : null;
            bool own = scorer == null || scorer.Team == conceding.Index;
            // Der Schuss, dem das Tor gutgeschrieben wird. Er entscheidet auch, ob ein Strafstoss verwandelt wurde.
            int credited = shotEvent >= 0 && Log[shotEvent].Side == scoring.Index ? shotEvent : -1;
            // Ein abgefälschter Schuss aufs Tor zählt für den Schützen.
            if (own && shotEvent >= 0 && Log[shotEvent].Side == scoring.Index && shotOnTarget && Actors[shotTaker] != null)
                (scorer, own) = (Actors[shotTaker], false);
            else if (own && deflectedEvent >= 0 && Tick - deflectedTick <= 2 * Pitch.TicksPerSecond && Log[deflectedEvent].Side == scoring.Index
                     && Actors[deflectedTaker] != null && Actors[deflectedTaker].Team == scoring.Index)
            {
                (scorer, own, credited) = (Actors[deflectedTaker], false, deflectedEvent);
                // Ein abgewehrter oder auf der Linie geklärter Schuss zählt bereits als Schuss aufs Tor, ein geblockter noch nicht.
                if (Log[deflectedEvent].Outcome != EventOutcome.Parried && Log[deflectedEvent].Outcome != EventOutcome.OnTarget)
                {
                    scoring.OnTarget++;
                    scorer.ShotsOnTarget++;
                }
                Log[deflectedEvent] = Log[deflectedEvent].WithValue(EventOutcome.Scored, Log[deflectedEvent].Value);
            }
            deflectedEvent = -1;
            // Geht ein Zuspiel oder eine Flanke direkt ins Tor, zählt der Ball als Schuss aufs Tor (V17).
            if (!own && credited < 0)
            {
                bool struck = passEvent >= 0 && Log[passEvent].Side == scoring.Index && Log[passEvent].Player == scorer.SquadIndex;
                int fromX = struck ? Log[passEvent].X * 1000 : scorer.X, fromY = struck ? Log[passEvent].Y * 1000 : scorer.Y;
                bool byHead = headed && scorer.Index == LastTouch, inside = Pitch.InArea(fromX, fromY, scoring.Dir);
                int value = ExpectedGoals(fromX * scoring.Dir, fromY, byHead, false, false);
                scoring.Shots++;
                scorer.Shots++;
                scoring.OnTarget++;
                scorer.ShotsOnTarget++;
                scoring.XgMillis += value;
                if (inside) scoring.ShotsInBox++;
                Log.Add(new MatchEvent(Tick, MatchEventType.Shot, EventOutcome.Scored, scoring.Index, scorer.SquadIndex, 255,
                    (int)(byHead ? ShotKind.Header : ShotKind.Instep) | (inside ? 8 : 0), fromX, fromY, Ball.X, Ball.Y, value));
            }
            int detail = 0;
            if (!own && headed && scorer.Index == LastTouch) { detail |= 1; scoring.HeadedGoals++; }
            if (Tick - setPieceTick <= V(P.SetPieceWindow) && setPieceTeam == scoring.Index) { detail |= 2; scoring.SetPieceGoals++; }
            // Auch ein Strafstoss, den der Torhüter noch berührt, ist verwandelt.
            if (!own && credited >= 0 && Log[credited].Detail >> 5 == (int)RestartKind.Penalty) { detail |= 4; scoring.PenaltiesScored++; }
            if (own) detail |= 8;
            detail |= Period << 4;
            int assist = 255;
            if (!own)
            {
                scorer.Goals++;
                var helper = assistBy >= 0 ? Actors[assistBy] : null;
                if (helper != null && helper.Team == scoring.Index && helper != scorer) { helper.Assists++; assist = helper.SquadIndex; }
            }
            if (shotEvent >= 0 && Log[shotEvent].Side == scoring.Index) FinishShot(EventOutcome.Scored); else FinishShot(EventOutcome.Blocked);
            FailPass();
            Log.Add(new MatchEvent(Tick, MatchEventType.Goal, EventOutcome.Scored, scoring.Index, own ? 255 : scorer.SquadIndex, assist, detail,
                Ball.X, Ball.Y, 0, 0, Minute));
            kickOffTeam = conceding.Index;
            SetRestart(RestartKind.KickOff, conceding.Index, 0, 0, V(P.GoalDelay), true);
        }

        private void OverGoalLine()
        {
            int side = Ball.Side;
            var defending = Teams[0].Dir == -side ? Teams[0] : Teams[1];
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            int wing = Ball.Y > 0 ? 1 : -1;
            EmitTeam(MatchEventType.OutOfPlay, lastTeam < 0 ? 0 : lastTeam, 1);
            if (lastTeam == defending.Index)
            {
                Teams[1 - defending.Index].Corners++;
                SetRestart(RestartKind.Corner, 1 - defending.Index, side * (Pitch.HalfLength - M / 2), wing * (Pitch.HalfWidth - M / 2), V(P.CornerDelay), false);
            }
            else SetRestart(RestartKind.GoalKick, defending.Index, side * (Pitch.HalfLength - Pitch.SmallAreaDepth), wing * Pitch.SmallAreaHalfWidth / 2,
                V(P.GoalKickDelay), false);
        }

        private void OverTouchLine()
        {
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            EmitTeam(MatchEventType.OutOfPlay, lastTeam < 0 ? 0 : lastTeam, 0);
            SetRestart(RestartKind.ThrowIn, lastTeam < 0 ? 0 : 1 - lastTeam, Math.Clamp(Ball.X, -Pitch.HalfLength + M, Pitch.HalfLength - M),
                (Ball.Y > 0 ? 1 : -1) * Pitch.HalfWidth, V(P.ThrowInDelay), false);
        }
    }
}
