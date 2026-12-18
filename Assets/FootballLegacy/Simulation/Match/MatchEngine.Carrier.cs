using System;

namespace FootballLegacy.Simulation.Match
{
    // Optionen am Ball (ME-12) und ihre Bewertung (ME-13): Gewinn an Torgefahr gegen Risiko des Ballverlusts.
    public sealed partial class MatchEngine
    {
        private int ownerSince;
        private int carrier = -1, carrySquad, carryTick, carryX, carryY;

        // Lauf mit Ball (DAT-01): vom ersten kontrollierten Kontakt bis zum Abspiel, Schuss oder Ballverlust.
        // Festgehalten werden Start, Ende, Dauer und Ergebnis, sobald der Spieler den Ball nicht mehr führt.
        private void TrackCarry(bool whistle)
        {
            if (carrier >= 0)
            {
                if (!whistle && (Owner == carrier || Owner < 0 && releasedBy == carrier && Phase == MatchPhase.Play)) return;
                var actor = Actors[carrier];
                if (actor != null && actor.SquadIndex == carrySquad && FixedMath.Length(actor.X - carryX, actor.Y - carryY) >= V(P.CarryFrom) * M)
                {
                    var outcome = whistle ? EventOutcome.Whistled
                        : kicker == carrier && kickTick == Tick ? EventOutcome.Completed
                        : Phase == MatchPhase.Restart && restartTeam == actor.Team ? EventOutcome.Won : EventOutcome.Lost;
                    Log.Add(new MatchEvent(Tick, MatchEventType.Carry, outcome, actor.Team, actor.SquadIndex, 255, 0,
                        carryX, carryY, actor.X, actor.Y, Tick - carryTick));
                }
                carrier = -1;
            }
            if (!whistle && Owner >= 0 && Actors[Owner] != null)
                (carrier, carrySquad, carryTick, carryX, carryY) = (Owner, Actors[Owner].SquadIndex, Tick, Actors[Owner].X, Actors[Owner].Y);
        }
        private int bestUtility, bestX, bestY, bestReceiver, bestFan;
        private PlanKind bestKind;
        private Actor considering;
        private PassKind bestPass;

        // Torgefahr eines Orts in Promille aus Sicht der angreifenden Mannschaft: Nähe und Winkel zum Tor
        // plus ein Anteil für den Raumgewinn. x zeigt zum gegnerischen Tor.
        internal int ShotThreat(int x, int y)
        {
            int dx = Math.Max(0, Pitch.HalfLength - x) / (M / 10), dy = Math.Abs(y) / (M / 10);
            int square = dx * dx + dy * dy;
            int value = (int)((long)V(P.ThreatPeak) * V(P.ThreatSpread) / (V(P.ThreatSpread) + square));
            int distance = FixedMath.Sqrt(square);
            return distance == 0 ? value : value * (V(P.ThreatAngle) + (1000 - V(P.ThreatAngle)) * dx / distance) / 1000;
        }

        // Wert des Ballbesitzes an einem Ort: ein Anteil der Abschlusschance plus der Raumgewinn.
        internal int Threat(int x, int y) => ShotThreat(x, y) * V(P.ThreatShare) / 1000 + (x + Pitch.HalfLength) / M * V(P.ThreatTerritory) / 10;

        private int Loss(int x, int y) => V(P.LossBase) + Threat(-x, y) * V(P.LossCounter) / 1000;

        private void Consider(int utility, PlanKind kind, int x, int y, int receiver, PassKind pass, int noise)
        {
            utility += Gauss(noise);
            if (Debug != null) Debug.Option(this, considering, kind, pass, receiver, x, y, utility);
            if (utility <= bestUtility) return;
            (bestUtility, bestKind, bestX, bestY, bestReceiver, bestPass) = (utility, kind, x, y, receiver, pass);
        }

        private void CarrierDecide(Actor actor, TeamState team)
        {
            actor.Intent = Intent.Carry;
            actor.SpeedCap = V(P.DribbleSpeed) + actor.Skill(PlayerAttribute.Dribbling) * V(P.DribbleSpeedPoint);
            bool kick = actor.Plan == PlanKind.Pass || actor.Plan == PlanKind.Shot || actor.Plan == PlanKind.Clear;
            if (!kick || Tick - actor.PlanTick > V(P.PlanKeep)) ChooseAction(actor, team, false);
            kick = actor.Plan == PlanKind.Pass || actor.Plan == PlanKind.Shot || actor.Plan == PlanKind.Clear;
            int pressure = NearestOpponent(actor);
            if (kick || actor.Plan == PlanKind.Hold)
            {
                actor.MoveTo(Ball.X + Ball.VX * 2, Ball.Y + Ball.VY * 2, kick ? Actor.Run : Actor.Jog);
                if (kick) actor.Watch(actor.PlanX, actor.PlanY); else actor.WatchRun();
            }
            else
            {
                // Dribbling: dem Ball in Richtung des Ziels folgen. Bei freiem Raum im Sprint. Liegt der Ball
                // nicht vor dem Fuss, holt ihn der Spieler zuerst.
                int length = Math.Max(1, FixedMath.Length(actor.PlanX - Ball.X, actor.PlanY - Ball.Y));
                long along = ((long)(Ball.X - actor.X) * (actor.PlanX - Ball.X) + (long)(Ball.Y - actor.Y) * (actor.PlanY - Ball.Y)) / length;
                int ahead = along >= 0 || ToBall(actor) < V(P.FootReach) * (M / 200) ? 2 * M : 0;
                actor.MoveTo(Ball.X + Ball.VX * 2 + (int)((long)(actor.PlanX - Ball.X) * ahead / length),
                    Ball.Y + Ball.VY * 2 + (int)((long)(actor.PlanY - Ball.Y) * ahead / length),
                    pressure > V(P.DribbleSprintSpace) * M ? Actor.Sprint : Actor.Run);
                actor.WatchRun();
            }
        }

        // Risikobereitschaft in Promille: Gewicht des möglichen Ballverlusts. Sie folgt Mentalität, Rolle,
        // Spielstand, Minute und Persönlichkeit (V6).
        internal int RiskWeight(Actor actor, TeamState team, int pressure)
        {
            int weight = 1000 + rules.MentalityRisk[team.Ins[Instruction.Mentality]] - actor.Role.Risk * V(P.RoleRisk)
                - (actor.Skill(PlayerAttribute.Flair) - 10) * V(P.FlairRisk);
            if (pressure < 3 * M) weight -= (actor.Skill(PlayerAttribute.Bravery) - 10) * V(P.BraveryRisk);
            int difference = team.Goals - Teams[1 - team.Index].Goals, minute = Minute;
            if (difference < 0 && minute >= 60)
                weight -= (V(P.TrailingRisk) + (actor.Skill(PlayerAttribute.Determination) - 10) * V(P.DeterminationRisk)) * Math.Min(30, minute - 60) / 30;
            else if (difference > 0 && minute >= 70) weight += V(P.LeadingRisk) * Math.Min(20, minute - 70) / 20;
            return Math.Clamp(weight, 300, 2000);
        }

        // Wahl der Aktion. Mit firstTime wird nur bewertet, was ohne Annahme möglich ist.
        private void ChooseAction(Actor actor, TeamState team, bool firstTime)
        {
            int dir = team.Dir, self = actor.Index;
            considering = actor;
            int sx = Ball.X * dir, sy = Ball.Y;
            int pressure = BelievedPressure(actor, actor.X, actor.Y, out int believedLine);
            int now = Threat(sx, sy), loss = Loss(sx, sy), risk = RiskWeight(actor, team, pressure);
            int tempo = team.Ins[Instruction.Tempo], length = team.Ins[Instruction.PassLength], buildUp = team.Ins[Instruction.BuildUp];
            int noise = (V(P.DecisionNoiseBase) + (20 - actor.Skill(PlayerAttribute.Decisions)) * V(P.DecisionNoise)) / 10 * actor.FatigueScatter(rules) / 1000 * 1000 / actor.Suitability;
            int flair = actor.Skill(PlayerAttribute.Flair) - 10, teamwork = actor.Skill(PlayerAttribute.Teamwork) - 10;
            bool pressed = pressure < V(P.PressedDistance) * (M / 10);
            bestUtility = int.MinValue;
            bestKind = PlanKind.Hold;
            (bestX, bestY, bestReceiver) = (Ball.X, Ball.Y, -1);

            if (!firstTime && !forcePass)
            {
                int hold = pressure < 15 * (M / 10) ? V(P.HoldRiskNear) : pressure < 35 * (M / 10) ? V(P.HoldRiskMid) : V(P.HoldRiskFar);
                // Je länger ein Spieler den Ball hält, desto eher spielt er ab.
                int utility = now * (1000 - hold) / 1000 - (int)((long)hold * loss * risk / 1_000_000) + rules.TempoHold[tempo]
                    - (Tick - ownerSince) * V(P.HoldImpatience) / Pitch.TicksPerSecond;
                if (team.Ins[Instruction.TimeWasting] == 1) utility += V(P.TimeWastingHold);
                Consider(utility, PlanKind.Hold, Ball.X, Ball.Y, -1, PassKind.Flat, noise);
            }

            // Abschluss
            int goalDistance = FixedMath.Length(Pitch.HalfLength - sx, sy);
            if (goalDistance < V(P.ShotRange) * M && !forcePass)
            {
                int estimate = ShotEstimate(actor, team, pressure);
                int utility = estimate * (1000 + actor.Role.Shoot * V(P.RoleShoot) + rules.MentalityShot[team.Ins[Instruction.Mentality]]) / 1000 - V(P.ShotCost);
                if (firstTime) utility = utility * V(P.FirstTimeShot) / 1000;
                Consider(utility, PlanKind.Shot, dir * Pitch.HalfLength, 0, -1, PassKind.Flat, noise);
            }

            // Pässe: in den Fuss, in den Lauf, Steilpass, hoher Ball (Verlagerung), Rückpass
            bool wait = !firstTime && !pressed && !forcePass && Tick - ownerSince < rules.TempoWait[tempo];
            for (int i = team.Index * Slots; i < team.Index * Slots + Slots; i++)
            {
                var mate = Actors[i];
                if (mate == null || i == self) continue;
                Believed(actor, i, out int mx, out int my);
                int distance = FixedMath.Length(mx - Ball.X, my - Ball.Y);
                if (distance < V(P.PassMinimum) * M || distance > V(P.PassMaximum) * M) continue;
                if (mate.Keeper && !(pressed && (mx - Ball.X) * dir < 0)) continue;
                int ticks = distance / V(P.PassPace);
                int tx = Math.Clamp(mx + actor.SeenVX[i] * ticks * V(P.LeadFactor) / 1000, -Pitch.HalfLength + M, Pitch.HalfLength - M);
                int ty = Math.Clamp(my + actor.SeenVY[i] * ticks * V(P.LeadFactor) / 1000, -Pitch.HalfWidth + M, Pitch.HalfWidth - M);
                int forward = (tx - Ball.X) * dir;
                bool believedOffside = mx * dir > believedLine && mx * dir > sx && mx * dir > 0;
                int bias = forward / M * V(P.ProgressValue) / 10;
                if (length == 0) bias -= Math.Max(0, distance - V(P.ShortLimit) * M) / M * V(P.ShortPenalty) / 10;
                if (length == 2) bias += Math.Max(0, forward - V(P.LongFrom) * M) / M * V(P.LongBonus) / 10
                    - Math.Max(0, V(P.ShortLimit) * M - distance) / M * V(P.LongShortPenalty) / 10;
                bool wide = Math.Abs(ty) > V(P.WideLane) * M;
                bias += wide ? rules.BuildUpWide[buildUp] : Math.Abs(ty) < V(P.CentreLane) * M ? -rules.BuildUpWide[buildUp] : 0;
                if (wait) bias -= V(P.TempoPenalty);
                if (team.Ins[Instruction.TimeWasting] == 1 && forward > 0) bias -= V(P.TimeWastingForward);

                int receive = BelievedPressure(actor, tx, ty, out _);
                int quality = receive < 2 * M ? V(P.ReceiveTight) : receive < 4 * M ? V(P.ReceiveClose) : 1000;
                int value = Threat(tx * dir, ty) * quality / 1000;
                int lossHere = Loss((Ball.X + tx) / 2 * dir, (Ball.Y + ty) / 2);

                int chance = LanePermille(actor, tx, ty, distance);
                if (believedOffside) chance = chance * V(P.OffsideBelief) / 1000;
                int utility = PassUtility(chance, value, now, lossHere, risk, teamwork) + bias;
                if (firstTime) utility = utility * V(P.FirstTimePass) / 1000;
                Consider(utility, PlanKind.Pass, tx, ty, i, forward < -2 * M ? PassKind.Back : firstTime ? PassKind.Direct : PassKind.Flat, noise);

                // Kein hoher Ball auf den eigenen Torhüter: Er dürfte ihn nicht aufnehmen (Rückpassregel).
                if (distance > V(P.HighFrom) * M && !firstTime && !mate.Keeper)
                {
                    int high = V(P.HighBase) + actor.Skill(PlayerAttribute.Passing) * V(P.HighPoint) - Math.Max(0, distance - 25 * M) / M * V(P.HighDistanceLoss);
                    if (receive < 5 * M) high = high * V(P.HighContested) / 1000;
                    high = high * NearBlock(actor, tx, ty) / 1000;
                    if (believedOffside) high = high * V(P.OffsideBelief) / 1000;
                    Consider(PassUtility(Math.Max(50, high), value, now, V(P.LossBase), risk, teamwork) + bias, PlanKind.Pass, tx, ty, i, PassKind.High, noise);
                }

                // Steilpass in den Raum hinter der Abwehr für einen Mitspieler im Tiefenlauf.
                if (!believedOffside && distance < V(P.ThroughRange) * M && mx * dir > believedLine - V(P.ThroughNear) * M &&
                    (mate.Intent == Intent.RunDepth || actor.SeenVX[i] * dir > V(P.ThroughRunSpeed)))
                {
                    int px = Math.Min(Pitch.HalfLength - 6 * M, Math.Max(mx * dir, believedLine) + V(P.ThroughLead) * M) * dir;
                    int py = my + (0 - my) / 5;
                    int gap = FixedMath.Length(px - Ball.X, py - Ball.Y);
                    int through = LanePermille(actor, px, py, gap) * V(P.ThroughBase) / 1000;
                    var keeper = Actors[(1 - team.Index) * Slots];
                    if (keeper != null && FixedMath.Length(keeper.X - px, keeper.Y - py) < FixedMath.Length(mx - px, my - py))
                        through = through * V(P.ThroughKeeper) / 1000;
                    int worth = Threat(px * dir, py);
                    Consider(PassUtility(through, worth, now, lossHere, risk, teamwork) + bias + flair * V(P.FlairBonus) / 10 + actor.Role.Risk * V(P.RoleThrough) / 10,
                        PlanKind.Pass, px, py, i, PassKind.Through, noise);
                }

                // Flanke von aussen in den Strafraum.
                if (Math.Abs(sy) > V(P.CrossWidth) * M && sx > Pitch.HalfLength - V(P.CrossDepth) * M && !firstTime &&
                    tx * dir > Pitch.HalfLength - V(P.CrossTargetDepth) * M && Math.Abs(ty) < V(P.CrossTargetWidth) * M)
                {
                    int cross = V(P.CrossBase) + actor.Skill(PlayerAttribute.Crossing) * V(P.CrossPoint);
                    if (receive < 3 * M) cross = cross * V(P.CrossContested) / 1000;
                    // Flanken werden auch gegen einen nahen Gegner geschlagen. Viele bleiben hängen und enden als Ecke.
                    if (NearBlock(actor, tx, ty) < 1000) cross = cross * V(P.CrossBlocked) / 1000;
                    int worth = ShotThreat(tx * dir, ty) * V(P.CrossFinish) / 1000;
                    Consider(cross * worth / 1000 - (1000 - cross) * V(P.CrossLoss) / 1000 + actor.Role.Cross * V(P.RoleCross) / 10 + rules.BuildUpWide[buildUp],
                        PlanKind.Pass, tx, ty, i, PassKind.Cross, noise);
                }
            }

            // Dribbling in drei Richtungen um die Linie zum Tor.
            if (!firstTime && !forcePass && !actor.Keeper)
            {
                int toGoal = FixedMath.Atan2(-Ball.Y, dir * Pitch.HalfLength - Ball.X);
                if (sx < Pitch.HalfLength - 30 * M) toGoal = dir > 0 ? 0 : 32768;
                int look = V(P.DribbleLook) * M, from = (1 - team.Index) * Slots;
                for (int k = -1; k <= 1; k++)
                {
                    int angle = toGoal + k * V(P.DribbleFan);
                    int tx = Ball.X + (int)((long)FixedMath.Cos(angle) * look >> 16), ty = Ball.Y + (int)((long)FixedMath.Sin(angle) * look >> 16);
                    if (Math.Abs(ty) > Pitch.HalfWidth - M || Math.Abs(tx) > Pitch.HalfLength - M) continue;
                    int chance = 1000;
                    for (int j = from; j < from + Slots; j++)
                    {
                        if (Actors[j] == null) continue;
                        Believed(actor, j, out int ox, out int oy);
                        int off = LaneDistance(Ball.X, Ball.Y, tx, ty, ox, oy);
                        if (off > V(P.DribbleCorridor) * (M / 10))
                        {
                            // Ein Gegner dicht neben oder hinter dem Ball stört auch, wenn der Weg nach vorn frei ist.
                            if (FixedMath.Length(ox - Ball.X, oy - Ball.Y) < V(P.DribbleDanger) * (M / 10)) chance = chance * V(P.DribblePressed) / 1000;
                            continue;
                        }
                        int odds = V(P.DribbleBase) + (actor.Skill(PlayerAttribute.Dribbling) - 12) * V(P.DribblePoint) + off / (M / 10) * V(P.DribbleSpace);
                        chance = chance * Math.Clamp(odds, 100, 960) / 1000;
                    }
                    int utility = chance * Threat(tx * dir, ty) / 1000 - (int)((long)(1000 - chance) * loss * risk / 1_000_000)
                        + actor.Role.Dribble * V(P.RoleDribble) / 10 + flair * V(P.FlairBonus) / 10 + rules.TempoDribble[tempo];
                    // Die eingeschlagene Richtung bleibt, solange nichts deutlich Besseres da ist.
                    if (actor.Plan == PlanKind.Dribble && actor.PlanFan == k) utility += V(P.DribbleKeep);
                    int before = bestUtility;
                    Consider(utility, PlanKind.Dribble, tx, ty, -1, PassKind.Flat, noise);
                    if (bestUtility != before && bestKind == PlanKind.Dribble) bestFan = k;
                }
            }

            // Klären: unter Druck im eigenen Drittel ohne bessere Lösung.
            if (sx < -Pitch.HalfLength + V(P.ClearZone) * M && pressure < V(P.ClearPressure) * (M / 10) && !forcePass)
            {
                ClearTarget(actor, team, pressure, out int cx, out int cy);
                Consider(-V(P.ClearCost), PlanKind.Clear, cx, cy, -1, PassKind.High, noise);
            }

            // Direkt gespielt wird nur der Abschluss, die Befreiung oder ein Pass, der die Lage klar verbessert.
            // Unter Druck genügt weniger.
            if (firstTime && bestKind != PlanKind.Clear && (bestKind == PlanKind.Shot ? bestUtility < V(P.FirstTimeShotNeed)
                : bestKind != PlanKind.Pass || bestUtility < now * (pressed ? V(P.FirstTimePressed) : V(P.FirstTimeNeed)) / 1000)) return;
            actor.Plan = bestKind;
            (actor.PlanX, actor.PlanY, actor.PlanReceiver, actor.PlanPass, actor.PlanTick, actor.FirstTime, actor.PlanFan) =
                (bestX, bestY, bestReceiver, bestPass, Tick, firstTime, bestFan);
            if (Debug != null) Debug.Chosen(this, actor, bestKind, bestX, bestY, bestUtility);
        }

        // Ziel eines Befreiungsschlags: nach vorn zur Seitenlinie. Wer nahe der eigenen Torlinie mit dem Gesicht
        // zum eigenen Tor unter Druck steht, klärt ins Toraus und nimmt die Ecke in Kauf.
        private void ClearTarget(Actor actor, TeamState team, int pressure, out int x, out int y)
        {
            int dir = team.Dir, side = Ball.Y > 0 ? 1 : -1;
            int depth = Pitch.HalfLength + Ball.X * dir;
            bool facingOwn = Math.Abs(FixedMath.Turn(actor.Facing, dir > 0 ? FixedMath.HalfTurn : 0)) < V(P.ConcedeFacing);
            // Über die eigene Torlinie wird nur seitlich des Torraums geklärt, nie quer vor dem eigenen Tor.
            bool tight = depth < V(P.ConcedeDepth) * M && pressure < V(P.ConcedePressure) * (M / 10) && Math.Abs(Ball.Y) > Pitch.SmallAreaHalfWidth;
            // Wer den Ball bedrängt aus der Luft oder im Lauf klären muss, kann die Richtung oft nicht wählen.
            if (tight && (facingOwn || Owner != actor.Index && Chance(V(P.ConcedeRush))))
            {
                x = -dir * (Pitch.HalfLength + 6 * M);
                y = side * Math.Max(Math.Abs(Ball.Y) + 6 * M, Pitch.GoalHalfWidth + 8 * M);
                return;
            }
            x = Ball.X + dir * 45 * M;
            y = side * (Pitch.HalfWidth - 6 * M);
        }

        private int PassUtility(int chance, int value, int now, int loss, int risk, int teamwork)
        {
            int utility = chance * value / 1000 - (int)((long)(1000 - chance) * loss * risk / 1_000_000);
            // Teamwork: mehr Gewicht für den besser postierten Mitspieler (V11).
            if (value > now && utility > 0) utility += utility * teamwork * V(P.TeamworkWeight) / 1000;
            return utility;
        }

        // Abstand des nächsten vermuteten Gegners zu einem Punkt, dazu die vermutete Abseitslinie.
        private int BelievedPressure(Actor actor, int x, int y, out int line)
        {
            var team = TeamOf(actor);
            int best = int.MaxValue, first = int.MinValue, second = int.MinValue, from = (1 - team.Index) * Slots;
            for (int j = from; j < from + Slots; j++)
            {
                if (Actors[j] == null) continue;
                Believed(actor, j, out int ox, out int oy);
                int dx = ox - x, dy = oy - y;
                if (dx < best && dx > -best && dy < best && dy > -best)
                {
                    int d = FixedMath.Length(dx, dy);
                    if (d < best) best = d;
                }
                int forward = ox * team.Dir;
                if (forward > first) { second = first; first = forward; }
                else if (forward > second) second = forward;
            }
            line = second;
            return best;
        }

        // Steht ein vermuteter Gegner unmittelbar in der Bahn eines hohen Balls, bleibt der Ball an ihm hängen.
        private int NearBlock(Actor actor, int tx, int ty)
        {
            long dx = tx - Ball.X, dy = ty - Ball.Y;
            int distance = Math.Max(1, FixedMath.Length((int)dx, (int)dy)), from = (1 - actor.Team) * Slots;
            for (int j = from; j < from + Slots; j++)
            {
                if (Actors[j] == null) continue;
                Believed(actor, j, out int ox, out int oy);
                long along = ((ox - Ball.X) * dx + (oy - Ball.Y) * dy) / distance;
                if (along <= 0 || along >= V(P.BodyBlockRange) * (M / 10)) continue;
                if (Math.Abs(((ox - Ball.X) * dy - (oy - Ball.Y) * dx) / distance) < V(P.BodyBlockWidth) * (M / 10)) return V(P.BodyBlocked);
            }
            return 1000;
        }

        // Einschätzung in Promille, dass ein flacher Pass ankommt. Jeder vermutete Gegner nahe der Linie senkt sie.
        private int LanePermille(Actor actor, int tx, int ty, int distance)
        {
            int chance = 1000, from = (1 - actor.Team) * Slots, ticks = Math.Max(1, distance / V(P.PassPace));
            long dx = tx - Ball.X, dy = ty - Ball.Y;
            int low = -V(P.LaneMargin) * (M / 10), high = V(P.LaneMargin) * (M / 10);
            for (int j = from; j < from + Slots; j++)
            {
                if (Actors[j] == null) continue;
                Believed(actor, j, out int ox, out int oy);
                long along = ((ox - Ball.X) * dx + (oy - Ball.Y) * dy) / Math.Max(1, distance);
                int off = (int)Math.Abs(((ox - Ball.X) * dy - (oy - Ball.Y) * dx) / Math.Max(1, distance));
                // Ein Gegner unmittelbar in der Schussbahn steht dem Ball mit dem Körper im Weg.
                if (along > 0 && along < V(P.BodyBlockRange) * (M / 10) && off < V(P.BodyBlockWidth) * (M / 10)) chance = chance * V(P.BodyBlocked) / 1000;
                if (along < M || along > distance + 2 * M) continue;
                int time = (int)(ticks * Math.Min(along, distance) / distance);
                int reach = V(P.InterceptReach) * (M / 10) + Math.Max(0, time - V(P.InterceptReact)) * V(P.InterceptSpeed);
                int margin = off - reach;
                if (margin >= high) continue;
                int odds = margin <= low ? V(P.LaneBlocked) : V(P.LaneBlocked) + (int)((long)(margin - low) * (1000 - V(P.LaneBlocked)) / (high - low));
                chance = chance * odds / 1000;
            }
            chance = chance * Math.Max(300, 1000 - Math.Max(0, distance - 12 * M) / M * V(P.PassDistanceLoss)) / 1000;
            int turn = Math.Abs(FixedMath.Turn(actor.Facing, FixedMath.Atan2(ty - actor.Y, tx - actor.X)));
            if (turn > 24576) chance = chance * V(P.PassBehind) / 1000;
            else if (turn > 16384) chance = chance * V(P.PassSideways) / 1000;
            return chance * Math.Min(1000, V(P.PassSkillBase) + actor.Skill(PlayerAttribute.Passing) * V(P.PassSkillPoint)) / 1000;
        }

        // Eigene Einschätzung der Torchance in Promille: Lage, Gegner in der Schussbahn, Druck und Können.
        private int ShotEstimate(Actor actor, TeamState team, int pressure)
        {
            int dir = team.Dir, goalX = dir * Pitch.HalfLength;
            int estimate = ShotThreat(Ball.X * dir, Ball.Y);
            int from = (1 - team.Index) * Slots;
            int distance = FixedMath.Length(goalX - Ball.X, Ball.Y);
            for (int j = from + 1; j < from + Slots; j++)
            {
                if (Actors[j] == null) continue;
                Believed(actor, j, out int ox, out int oy);
                int gap = FixedMath.Length(ox - Ball.X, oy - Ball.Y);
                if (gap > V(P.ShotBlockRange) * M || gap > distance) continue;
                if (LaneDistance(Ball.X, Ball.Y, goalX, 0, ox, oy) < V(P.ShotBlockWidth) * (M / 10)) estimate = estimate * V(P.ShotBlocked) / 1000;
            }
            if (pressure < 15 * (M / 10)) estimate = estimate * V(P.ShotPressed) / 1000;
            bool inside = Pitch.InArea(Ball.X, Ball.Y, dir);
            int skill = actor.Skill(inside ? PlayerAttribute.Finishing : PlayerAttribute.LongShots);
            return estimate * (V(P.ShotSkillBase) + skill * V(P.ShotSkillPoint)) / 1000;
        }
    }
}
