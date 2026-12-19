using System;
using static FootballLegacy.Simulation.PlayerAttribute;
using static FootballLegacy.Simulation.MatchAction;

namespace FootballLegacy.Simulation
{
    internal sealed partial class DecisionEngine
    {
        private const int WalkingSpeed = 45;

        internal static int EvaluationNoise(MatchPlayer p) => 3 + (20 - p.Skill(Decisions)) / 2 + p.Fatigue / 14;

        internal static int Urgency(int scoreDifference, int tacticalTick) =>
            scoreDifference < 0 ? Math.Clamp((tacticalTick - 84000) / 4200, 0, 5) : 0;

        // Alle Optionen verwenden dieselbe Skala. Pro Passart bleibt der beste
        // sichtbare Adressat stehen, auch wenn am Ende ein Dribbling gewinnt.
        private void DecideOnBall(MatchPlayer p, DecisionRole role, TeamPlan plan,
            int tick, int scoreDifference, SimulationRandom rng, int tacticalTick, bool release, int preparation)
        {
            int depth = Depth(p, p.X), wide = Math.Abs(p.Y - Centre);
            int ownThreat = Threat(depth, wide);
            int noise = EvaluationNoise(p);
            int best = int.MinValue;
            void Offer(MatchAction action, int utility, int x, int y, int receiver = -1)
            {
                x = Math.Clamp(x, 0, Length);
                y = Math.Clamp(y, 0, 2 * Centre);
                if (receiver >= 0)
                {
                    // Die Torgefahr entsteht am vorgesehenen Annahmeort.
                    // Die Abseitsgefahr zählt weiterhin beim Abspiel.
                    int gain = Threat(Depth(p, x), Math.Abs(y - Centre)) - ownThreat;
                    utility += Math.Clamp(gain, -12, 16);
                }
                int score = utility + rng.NextInt(-noise, noise + 1);
                // Die anderen Optionen behalten dieselben Zufallswerte.
                if (release && action == Hold) return;
                if (score <= p.Options[(int)action]) return;
                p.Options[(int)action] = score;
                if (score <= best) return;
                best = score;
                p.Action = action;
                p.AimX = x;
                p.AimY = y;
                p.Receiver = receiver;
            }

            int distanceToGoal = MatchMath.Length(Length - depth, p.Y - Centre);
            var (pressure, runPressure) = Pressure(p, tick);
            // Die Mannschaft gibt das Risiko vor. Erst in der Schlussphase
            // nimmt ein Spieler bei Rückstand zusätzlich einen schwierigeren
            // Abschluss in Kauf. Ein freier Abschluss aus kurzer Distanz
            // bietet bei jeder Spielstandslage dieselbe Chance.
            int instruction = (plan.Risk + plan.Mentality - 100) / 8;
            int urgency = Urgency(scoreDifference, tacticalTick);
            int risk = instruction + (distanceToGoal < 11500 ? 0 : Math.Min(urgency, 12 - instruction));
            int resolve = scoreDifference < 0 ? p.Skill(Determination) / 2 : 0;
            int goal = Depth(p, Length);
            int corner = rng.NextInt(0, 2) == 0 ? -2600 : 2600;
            // Ausserhalb des nahen Pfostens wird der sichtbare Torwinkel
            // zur Grundlinie hin kleiner. Ein Rückpass öffnet den Winkel.
            int angleCost = AngleCost(depth, wide);
            int lane = LaneRisk(p, goal, Centre + corner);
            // Bei einem erkennbaren Block die andere Torecke prüfen.
            // Ein kleiner Unterschied geht in der Unsicherheit der
            // Entscheidung unter. Die Ausführung streut weiterhin separat.
            if (lane > 26 && PitchVision.Visible(p, goal, Centre - corner))
            {
                int alternate = LaneRisk(p, goal, Centre - corner);
                if (alternate + noise < lane)
                {
                    corner = -corner;
                    lane = alternate;
                }
            }
            // Bei einer engen Schussbahn beginnt der Weg am vorgelegten
            // Ball. Eine seitliche Vorlage kann einen Block umgehen. Beide
            // Ecken vom selben Ort mit derselben Querbewegung beurteilen.
            bool fromBall = lane > 25 && !p.Keeper && depth > 73000 &&
                p.Vision.BallAction == Dribble && p.Vision.Ball.SeenAt == tick &&
                (p.Vision.Ball.X - p.X) * p.Direction >= 0 &&
                MatchMath.Distance(p.Vision.Ball.X, p.Vision.Ball.Y, p) <= 1250 &&
                PitchVision.Visible(p, goal, Centre + corner) && PitchVision.Visible(p, goal, Centre - corner);
            if (fromBall)
            {
                lane = LaneRisk(p, goal, Centre + corner, shotTick: tick, fromBall: true);
                int other = LaneRisk(p, goal, Centre - corner, shotTick: tick, fromBall: true);
                if (other + noise < lane)
                {
                    corner = -corner;
                    lane = other;
                }
            }
            // Nur zwischen vergleichbar freien Schussbahnen variieren.
            // Die Korrektur für die tatsächliche Torwartposition folgt
            // wie bisher, sobald die Entscheidung auf den Schuss fällt.
            if (!p.Keeper && distanceToGoal <= 18000 && wide < 7500 && lane <= 24 &&
                p.Attack.SameCorner(p, tick, Centre + corner) &&
                PitchVision.Visible(p, goal, Centre + corner) && PitchVision.Visible(p, goal, Centre - corner))
            {
                int alternative = LaneRisk(p, goal, Centre - corner,
                    shotTick: fromBall ? tick : -1, fromBall: fromBall);
                if (alternative <= lane)
                {
                    corner = -corner;
                    lane = alternative;
                }
            }
            // Für den Abschluss zählt wie bei Motion.OpenForShot die
            // Drehung zur Tormitte, auch seitlich der Pfosten.
            int facingGoal = (p.FacingX * (goal - p.X) + p.FacingY * (Centre - p.Y))
                / Math.Max(1, distanceToGoal);
            int shotTurn = TurnCost(facingGoal);
            int shooting = 90 - ShotDistanceCost(distanceToGoal)
                - wide / 760 + role.Shoot - angleCost
                + (p.Skill(Bravery) - 10) / 2 + risk - pressure * (24 - p.Skill(Composure)) / 42
                - lane / 2 - Math.Max(0, lane - 26) * 3 - shotTurn;
            // Das eigene Können aus der Distanz beeinflusst schon die
            // Auswahl der Aktion. Im Nahbereich bleibt es ohne Bedeutung.
            if (distanceToGoal > 18000 && !p.Keeper)
            {
                shooting += Math.Clamp(p.Skill(LongShots) - 8, -5, 7) - Math.Min(4, wide / 3200);
                // Beim Schulterblick kennt der Spieler die Position des Tors,
                // kann aber keinen der beiden Schusswege neu überprüfen.
                // Bei spätem Rückstand nimmt er dieses Risiko in Kauf.
                if (urgency == 0 && !PitchVision.Visible(p, goal, Centre + corner) &&
                    !PitchVision.Visible(p, goal, Centre - corner))
                    shooting -= noise;
            }
            Offer(Shoot, shooting, goal, Centre + corner);

            // Der Zielkorridor des Dribblings wird vom Tor und dem nächsten
            // Gegenspieler bestimmt. Im Stand kostet naher Druck mehr.
            int cut = Math.Clamp((Centre - p.Y) / 3, -4500, 4500);
            int carryY = p.Y + cut + rng.NextInt(-1900, 1901);
            int carryX = Depth(p, Math.Min(Length - 1300, depth + 6400));
            int control = p.Skill(p.Keeper ? Footwork : Dribbling);
            int obstruction = LaneRisk(p, carryX, carryY);
            int gainOnRun = 0;
            // Auch eine Ballannahme im Lauf kann die Schussposition verbessern.
            // Wie beim Pass in den Lauf muss der Empfänger bereits in Bewegung sein.
            if (!p.Keeper && depth > 73000 && (depth < Length - 16500 || distanceToGoal > 18000) &&
                p.Direction * p.VX > 0 &&
                (p.Vision.BallAction == Dribble || p.Vision.BallAction == Hold &&
                 MatchMath.Length(p.VX, p.VY) > WalkingSpeed))
                gainOnRun = ApproachGain(p, tick, distanceToGoal, ownThreat, ref obstruction);
            int space = p.Keeper || depth < Halfway || depth > 89500 ? 0 : Math.Max(0, 12 - obstruction - pressure);
            int incoming = PressureAtControl(p, tick, preparation);
            int carryPressure = preparation == 0
                ? GoalAreaPressure(p, tick, carryX, carryY, 150 + plan.Tempo) : 0;
            runPressure = Math.Max(runPressure, Math.Max(incoming, carryPressure));
            int carry = 44 + (p.Skill(Flair) + control) / 2 + role.Carry + risk / 2 + space
                - runPressure - (plan.Tempo - 50) / 5 - obstruction / 2 + gainOnRun;
            Offer(Dribble, carry, carryX, carryY);
            int delay = 36 + (plan.TimeWasting - plan.Tempo) / 4 - pressure * 2 - urgency;
            // Zum Abschirmen zählt weiterhin die Stellung zur Spielrichtung.
            // Ein spitzerer Torwinkel allein schützt den Ball nicht besser.
            int face = p.Direction * p.FacingX;
            if (depth > 70000 && (TurnCost(face) > 10 || lane > 25))
                delay += pressure * 2 + p.Skill(Balance);
            Offer(Hold, delay, p.X, p.Y);
            int clear = 16 + Math.Max(pressure, incoming) * 2 - depth / 750 - risk + (p.Keeper ? 10 : 0);
            bool behind = depth < 16700 && wide > 3900 && wide < 22500 && face < 600 && pressure > 6;
            if (behind) clear += pressure;
            int clearX = Depth(p, behind ? 0 : Math.Min(Length, depth + 47000));
            int clearY = p.Y < Centre ? 4400 : 63600;
            Offer(Clear, clear, clearX, clearY);

            int line = ObservedLine(p);
            var group = LocalNumbers(p, tick, line);
            int start = 11 * p.Side;
            for (int i = start; i < start + 11; i++)
            {
                ref var mate = ref p.Vision.Contacts[i];
                if (!mate.Known) continue;
                int receiverDepth = Depth(p, mate.X);
                int forward = receiverDepth - depth;
                int side = Math.Abs(mate.Y - p.Y);
                int distance = MatchMath.Length(forward, side);
                if (distance < 1800 || distance > 58000) continue;
                // Rückpässe neben das eigene Tor spielen. Ein zentraler
                // Empfänger im Torraum lässt bei einem Fehler keine Reserve.
                if (forward < 0 && receiverDepth < 12000 && Math.Abs(mate.Y - Centre) < 5500) continue;
                // Bei Ballverlust im Zentrum wäre der gegnerische Weg zum
                // eigenen Tor sehr kurz. Seitliche Auswege bevorzugen.
                int danger = receiverDepth < 27500 && Math.Abs(mate.Y - Centre) < 15000
                    ? Math.Min(36, (27500 - receiverDepth) / 455) : 0;
                // Knapp gestaffelte Läufe sind schwer zu beurteilen. Die
                // Entscheidung kennt nur die geschätzte Linie, die Regel
                // prüft die wirkliche Stellung erst bei der Ballabgabe.
                // Die erkannte Laufgeschwindigkeit ist während des Ausholens
                // wichtig. Vorausschauende Passgeber berücksichtigen den
                // Vorsprung früher, ohne die tatsächliche Linie zu kennen.
                int sprint = Math.Max(0, mate.VX * p.Direction);
                int leadRisk = Math.Min(800, sprint * p.Skill(Anticipation) / 8);
                int uncertainty = 210 - 6 * p.Skill(Anticipation);
                int offside = Math.Clamp((receiverDepth - line + leadRisk) / uncertainty, 0, 65);
                int alignment = (p.FacingX * (mate.X - p.X) + p.FacingY * (mate.Y - p.Y)) / distance;
                int turnCost = Math.Max(0, pressure - 10) * Math.Max(0, 800 - alignment) / 1800;
                int lengthPreference = (plan.Passing - 50) * Math.Clamp(distance / 1000 - 18, -15, 25) / 100;
                int teamwork = (p.Skill(Teamwork) - 10) / 2;
                // Die Wahrscheinlichkeit einer sauberen Annahme sinkt mit der
                // Passlänge. Ein weiter Ball braucht einen echten Raumgewinn.
                int shortSupport = Math.Clamp((18000 - distance) / 410, -38, 17);
                // Eng benachbarte Mitspieler gewinnen durch einen Querpass
                // kaum Raum und haben wenig Zeit für die Ballannahme.
                shortSupport -= Math.Max(0, 5000 - distance) / 65;
                // Ein Querpass bei freiem Weg zum Tor verschenkt Raum.
                int sideways = forward < 2000 ? space : 0;
                int service = 68 - sideways + role.Pass + teamwork
                    + pressure / 3 + lengthPreference + shortSupport - distance / 3500 - offside - turnCost - danger
                    - Math.Min(33, 2 * (tick - mate.SeenAt)) + (plan.Tempo - 50) / 5;
                // Der Empfänger setzt seine Bewegung bis zur Reaktion fort.
                // Danach braucht er einen Bremsweg von ungefähr v² / (2a).
                int movement = MatchMath.Length(mate.VX, mate.VY);
                int steps = Math.Clamp(distance / (400 + distance / 52), 3, 27);
                int reactionAndBraking = 9 + movement / 40;
                int braking = Math.Min(steps, reactionAndBraking);
                // Das Passrisiko bezieht sich auf dasselbe erreichbare Ziel wie die Ausführung.
                int fx = Math.Clamp(mate.X + mate.VX * braking, 0, Length);
                int fy = Math.Clamp(mate.Y + mate.VY * braking, 0, 2 * Centre);
                int block = (fx - p.X) * p.Direction < 0
                    ? ReturnRisk(p, fx, fy, MatchAction.Foot, surface, preparation)
                    : LaneRisk(p, fx, fy, steps);
                // Eine frische, freie Passlinie kann einen ähnlich guten
                // Wiederholungsweg übertreffen. Ein verdeckter oder gedeckter
                // Empfänger erhält diesen Vorteil nicht.
                int variety = depth >= 42000 && forward >= 1800 && offside == 0 &&
                    mate.SeenAt == tick && pressure < 16 && alignment > 0
                    ? 2 + (p.Skill(Flair) + p.Skill(Decisions)) / 5 : 0;
                int change = variety > 0 && block <= 8 && p.Attack.NewLane(p, tick, fx, fy) ? variety : 0;
                int extra = group.Seen > 0 && group.Own > group.Rivals && mate.SeenAt == tick &&
                    i != start && forward >= 2300 && offside == 0 && receiverDepth <= line &&
                    Nearby(p, mate.X, mate.Y) ? 3 + p.Skill(Teamwork) / 3 : 0;
                if (extra > 0 && OpenOutlet(p, fx, fy, block)) change += extra;
                Offer(MatchAction.Foot, service + change - block, fx, fy, i);

                int lx = Math.Clamp(mate.X + Math.Clamp(mate.VX * steps, -4800, 4800), 0, Length);
                int ly = Math.Clamp(mate.Y + Math.Clamp(mate.VY * steps, -4800, 4800), 0, 2 * Centre);
                if (movement > WalkingSpeed)
                {
                    // Der Torhüter koordiniert den Abwurf in den Lauf mit einem Zuruf.
                    int call = p.Keeper ? (p.Skill(Communication) - 10) / 2 : 0;
                    int laneToRunner = !p.Keeper && (lx - p.X) * p.Direction < 0
                        ? ReturnRisk(p, lx, ly, Lead, surface, preparation)
                        : LaneRisk(p, lx, ly, steps);
                    int route = variety > 0 && laneToRunner <= 8 && p.Attack.NewLane(p, tick, lx, ly) ? variety : 0;
                    if (extra > 0 && OpenOutlet(p, lx, ly, laneToRunner)) route += extra;
                    if (offside == 0 && receiverDepth <= line)
                        route += ReturnBenefit(p, i, tick, plan, lx, ly, laneToRunner);
                    Offer(Lead, service + movement / 36 + call + route - laneToRunner, lx, ly, i);
                }

                if (forward > 2300 && receiverDepth < 99000)
                {
                    // Ein entgegenkommender Spieler muss zuerst abbremsen und
                    // drehen, bevor er einen Steilpass erlaufen kann.
                    int run = mate.VX * p.Direction;
                    int ax = Depth(p, Math.Min(101500, receiverDepth + 2800 + Math.Max(0, run) * 12));
                    int value = service - 23 + Math.Min(9, forward / 2200) + risk + resolve
                        + Math.Clamp(run / 14, -15, 15) - LaneRisk(p, ax, ly, steps);
                    Offer(Through, value, ax, ly, i);
                }
                if (side > 21000 && (p.Y - Centre) * (mate.Y - Centre) <= 0)
                {
                    int landing = LaneRisk(p, lx, ly, AerialFlight(p, lx, ly, false), 110);
                    // Ein hoher Seitenwechsel bindet den Empfänger länger
                    // als ein flacher Pass, besonders bei schwieriger Annahme.
                    int settle = 3 + (20 - p.Skill(Passing)) / 3;
                    int relief = group.Seen >= 2 && group.Seen >= group.Own &&
                        mate.SeenAt == tick && i != start && offside == 0 && receiverDepth <= line
                        ? SwitchBenefit(p, lx, ly, landing, shortSupport) : 0;
                    Offer(Switch, service + side / 3500 + 1 + relief - settle - landing / 2, lx, ly, i);
                }
                if (depth > 67500 && wide > 14000 && receiverDepth > 78000 && Math.Abs(mate.Y - Centre) < 15000)
                {
                    int target = Depth(p, Math.Clamp(receiverDepth + 1700, 87800, 100000));
                    int flight = AerialFlight(p, target, ly, true);
                    // Den beobachteten Lauf bis zur Reaktion und zum Abbremsen
                    // fortschreiben. Danach mit 5 m/s zum Kopfball rechnen.
                    // Der Passgeber kennt die Sprintreserve des Läufers nicht.
                    int drift = Math.Min(flight, reactionAndBraking);
                    int remaining = MatchMath.Length(target - mate.X - mate.VX * drift,
                        ly - mate.Y - mate.VY * drift);
                    int reach = Duels.FirstHeaderRange + 250 * (flight - drift);
                    int late = Math.Clamp((remaining - reach) / 205, 0, 38);
                    int value = service + role.Cross + (wide - 14000) / 1300 + risk / 2
                        - LaneRisk(p, target, ly, flight, 1680) / 3 - late
                        + Math.Max(0, -shortSupport);
                    Offer(Cross, value, target, ly, i);
                }
            }

            // Die Gefahr entsteht erst beim Loslaufen. Wenn der Spieler
            // den Ball sofort abgibt, erreicht ihn der Anläufer zu spät.
            // Nur ohne besseres Abspiel die Klärung neu gewichten.
            if (carryPressure > pressure && p.Action is Dribble or Hold or Clear)
            {
                int escape = p.Options[(int)Clear] + 2 * (carryPressure - pressure);
                p.Options[(int)Clear] = escape;
                if (escape > best)
                {
                    p.Action = Clear;
                    p.AimX = clearX;
                    p.AimY = clearY;
                    p.Receiver = -1;
                }
            }

            // Erst beim Zielen die kurze Querbewegung fortschreiben.
            // Ein Spieler, der nur eine Torecke zuläuft, versperrt dem
            // Schützen noch nicht die gesamte Abschlussmöglichkeit.
            if (p.Action == Shoot && !fromBall && PitchVision.Visible(p, goal, Centre - corner))
            {
                int projected = LaneRisk(p, goal, Centre + corner, shotTick: tick);
                if (projected > 26 && LaneRisk(p, goal, Centre - corner) <= 26 &&
                    LaneRisk(p, goal, Centre - corner, shotTick: tick) + noise < projected)
                    p.AimY = Centre - corner;
            }

            if (p.Action == Shoot && !p.Keeper && depth >= Length - 16500 && wide <= 20160)
                AimPastKeeper(p, tick, noise, fromBall);

            // Vor dem eigenen Tor die freie Seite wählen, wenn ein sichtbarer
            // Gegner die Klärung noch auf den ersten Metern abblocken könnte.
            if (p.Action == Clear && !behind && depth < 16700 &&
                ClearanceBlocked(p, p.AimX, p.AimY) && !ClearanceBlocked(p, p.AimX, 2 * Centre - p.AimY))
                p.AimY = 2 * Centre - p.AimY;
            if (p.Action == Dribble) Move(p, p.AimX, p.AimY, 150 + plan.Tempo);
            else if (p.Action == Hold) Move(p, p.X, p.Y, 0);
            else Move(p, p.AimX, p.AimY, p.Keeper ? 0 : 75);
        }

        internal static bool EarlyRun(MatchPlayer p, int tick, TeamPlan plan)
        {
            if (p.Receiver < 0 || plan.TimeWasting > plan.Tempo || Depth(p, p.X) < 42000 ||
                !p.Attack.PreparedPass(p, tick)) return false;
            ref var runner = ref p.Vision.Contacts[p.Receiver];
            int age = tick - runner.SeenAt;
            if (!runner.Known || age < 0 || age > MatchMath.Hertz ||
                runner.VX * p.Direction <= WalkingSpeed || (runner.X - p.X) * p.Direction < 1800 ||
                Depth(p, runner.X) > ObservedLine(p)) return false;
            int distance = MatchMath.Length(p.AimX - p.X, p.AimY - p.Y);
            int flight = Math.Clamp(distance / (400 + distance / 52), 3, 27);
            return LaneRisk(p, p.AimX, p.AimY, flight) <= 8;
        }

        // Im Strafraum kann der Torhüter die nähere Ecke mit einem Sprung
        // erreichen, obwohl keine der beiden Schussbahnen direkt verstellt ist.
        private static void AimPastKeeper(MatchPlayer p, int tick, int noise, bool fromBall)
        {
            ref var keeper = ref p.Vision.Contacts[11 * (1 - p.Side)];
            int other = 2 * Centre - p.AimY;
            if (!keeper.Known || keeper.SeenAt != tick || !PitchVision.Visible(p, p.AimX, p.AimY) ||
                !PitchVision.Visible(p, p.AimX, other)) return;

            int x = fromBall ? p.Vision.Ball.X : p.X;
            int y = fromBall ? p.Vision.Ball.Y : p.Y;
            int distance = (p.AimX - x) * p.Direction;
            int along = (keeper.X - x) * p.Direction;
            if (along <= 0 || along > distance) return;
            // Beide Wege auf Höhe des Keepers vergleichen. Wie beim Block
            // nur die ersten Schritte der beobachteten Querbewegung ansetzen.
            int steps = Math.Min(4, Math.Max(0, along - MatchEngine.GroundBlockRadius) / 1250);
            int offset = keeper.Y + keeper.VY * steps - y;
            int currentGap = Math.Abs(offset - (p.AimY - y) * along / distance);
            int otherGap = Math.Abs(offset - (other - y) * along / distance);
            if (otherGap <= currentGap + 120 * noise) return;
            int alternative = LaneRisk(p, p.AimX, other, shotTick: tick, fromBall: fromBall);
            if (alternative <= 26 && alternative < LaneRisk(p, p.AimX, p.AimY, shotTick: tick, fromBall: fromBall))
                p.AimY = other;
        }

        private static bool ClearanceBlocked(MatchPlayer p, int x, int y)
        {
            int dx = x - p.X, dy = y - p.Y;
            int length = MatchMath.Length(dx, dy);
            int first = (1 - p.Side) * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var marker = ref p.Vision.Contacts[i];
                if (!marker.Known) continue;
                int rx = marker.X - p.X, ry = marker.Y - p.Y;
                if (Math.Abs(rx) >= 3200 || Math.Abs(ry) >= 3200) continue;
                if (rx * dx + ry * dy > 0 && Math.Abs(rx * dy - ry * dx) < 390 * length)
                    return true;
            }
            return false;
        }

        private static int AngleCost(int depth, int wide) =>
            Math.Min(64, 14 * Math.Max(0, wide - 3660) / Math.Max(750, Length - depth));

        private static int Threat(int depth, int wide) =>
            depth / 1250 + Math.Max(0, depth - 73000) / 1900 - wide / 2250 - AngleCost(depth, wide) / 3;

        // Die Ablage muss bereits beim Absprung vorbereitet sein. Nur
        // bekannte Laufwege, nie die aktuellen Koordinaten hinter dem Rücken.
        internal static bool HeaderLayoff(MatchPlayer p, MatchPlayer[] players, int tick,
            out int receiver, out int targetX, out int targetY)
        {
            receiver = -1;
            targetX = targetY = 0;
            int horizon = 3 + p.Skill(Anticipation);
            ref var ball = ref p.Vision.Ball;
            if (!ball.Known || tick - ball.SeenAt > horizon) return false;
            int line = ObservedLine(p);
            int best = int.MinValue;
            int first = 11 * p.Side;
            for (int i = first + 1; i < first + 11; i++)
            {
                ref var mate = ref p.Vision.Contacts[i];
                int age = tick - mate.SeenAt;
                if (i == p.Index || !players[i].Active || !mate.Known || age < 0 || age > horizon) continue;
                var (dx, dy) = mate.RelativeTo(p, age);
                if (Depth(p, p.X + dx) > line) continue;
                int distance = MatchMath.Length(dx, dy);
                if (distance < 2000 || distance > 14000) continue;
                int speed = Kicking.HeaderPassSpeed(distance, p.Skill(Heading));
                int flight = Kicking.FlightSteps(distance, speed);
                (dx, dy) = mate.RelativeTo(p, Math.Min(horizon, age + flight));
                int x = p.X + dx, y = p.Y + dy;
                if (x < 1000 || x > Length - 1000 || y < 1000 || y > 2 * Centre - 1000) continue;
                int range = MatchMath.Length(dx, dy);
                if (range < 2000 || range > 14000 || p.FacingX * dx + p.FacingY * dy < 0) continue;
                int risk = LaneRisk(p, x, y, flight);
                if (risk >= 28) continue;
                int value = Threat(Depth(p, x), Math.Abs(y - Centre)) - risk - range / 1000;
                if (value <= best) continue;
                best = value;
                receiver = i;
                targetX = x;
                targetY = y;
            }
            return receiver >= 0;
        }

        // Ein direkter Eckpass kennt kein Abseits. Er muss vor dem
        // ersten Ballkontakt frei sein und am Boden ankommen können.
        internal bool OpenCornerPass(MatchPlayer p, int slot, int tick)
        {
            ref var mate = ref p.Vision.Contacts[slot];
            ref var ball = ref p.Vision.Ball;
            if (!mate.Known || mate.SeenAt != tick || !ball.Known || ball.SeenAt != tick) return false;
            int distance = MatchMath.Length(mate.X - ball.X, mate.Y - ball.Y);
            if (distance < 2000 || distance > 13500) return false;
            int speed = Kicking.GroundSpeed(distance, MatchAction.Foot, surface);
            return LaneRisk(p, mate.X, mate.Y, Kicking.FlightSteps(distance, speed), fromBall: true) == 0;
        }

        // Ohne sichtbare Anspielstation klärt der Schütze aus dem
        // eigenen Strafraum nach aussen. Vor dem gegnerischen Tor
        // bleibt ihm eine Flanke in den Raum ohne festen Empfänger.
        internal (int Receiver, MatchAction Action, int X, int Y) FreeKickOutlet(
            MatchPlayer p, SimulationRandom rng, bool quick, bool attacking)
        {
            ref var ball = ref p.Vision.Ball;
            int line = ObservedLine(p);
            if (line == Length)
            {
                int seen = 0;
                for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
                    if (p.Vision.Contacts[i].Known) seen++;
                if (seen < 2) line = Math.Max(Halfway, Depth(p, ball.X));
            }
            int edge = ball.Y < Centre ? 4500 : 2 * Centre - 4500;
            var choice = attacking
                ? (-1, Cross, Depth(p, Length - 10000), Centre)
                : (-1, Clear, ball.X + p.Direction * 40000, edge);
            int best = int.MinValue, noise = EvaluationNoise(p);
            for (int i = p.Side * 11 + 1; i < p.Side * 11 + 11; i++)
            {
                if (i == p.Index) continue;
                ref var mate = ref p.Vision.Contacts[i];
                int error = rng.NextInt(-noise, noise + 1) / 2;
                if (!mate.Known || Depth(p, mate.X) > line) continue;
                int distance = MatchMath.Length(mate.X - ball.X, mate.Y - ball.Y);
                if (distance < 2000 || distance > (quick ? 22000 : 56000)) continue;
                bool high = distance > 22000;
                int speed = high ? Kicking.AerialSpeed(distance, false)
                    : Kicking.GroundSpeed(distance, MatchAction.Foot, surface);
                int flight = Kicking.FlightSteps(distance, speed);
                int risk = LaneRisk(p, mate.X, mate.Y, flight, high ? 110 : 0, fromBall: true);
                int gain = attacking ? Threat(Depth(p, mate.X), Math.Abs(mate.Y - Centre)) : 0;
                int value = gain + error - risk - Math.Abs(distance - 11000) / 1000;
                if (value <= best) continue;
                choice = (i, high ? Switch : MatchAction.Foot, mate.X, mate.Y);
                best = value;
            }
            return choice;
        }

        // Ein direkter Freistoss bietet einen unbedrängten Schuss. Nur eine
        // bessere beobachtete Abschlussposition rechtfertigt das Passrisiko.
        internal static int FreeKickReceiver(MatchPlayer p, SimulationRandom rng)
        {
            ref var ball = ref p.Vision.Ball;
            int depth = Depth(p, ball.X), wide = Math.Abs(ball.Y - Centre);
            int range = MatchMath.Length(Length - depth, wide);
            int shotCost = FinishCost(depth, wide) + Kicking.FreeKickWallRisk(p, range);
            int line = ObservedLine(p);
            int best = 2 + p.Skill(FreeKicks) / 2, receiver = -1;
            int noise = EvaluationNoise(p);
            for (int i = p.Side * 11 + 1; i < p.Side * 11 + 11; i++)
            {
                if (i == p.Index) continue;
                ref var mate = ref p.Vision.Contacts[i];
                int uncertainty = rng.NextInt(-noise, noise + 1) / 2;
                if (!mate.Known) continue;
                int targetDepth = Depth(p, mate.X);
                if (targetDepth > line) continue;
                int distance = MatchMath.Length(mate.X - ball.X, mate.Y - ball.Y);
                if (distance < 2000 || distance > 18000) continue;
                int steps = Kicking.FlightSteps(distance, 410 + distance / 52);
                int risk = LaneRisk(p, mate.X, mate.Y, steps, fromBall: true);
                if (risk >= 28) continue;
                int targetWide = Math.Abs(mate.Y - Centre);
                int gain = shotCost - FinishCost(targetDepth, targetWide);
                if (gain <= 0) continue;
                // Ein weiterer Distanzschuss aus dem Lauf verliert den
                // ungestörten Anlauf und die Zeit zum Zielen.
                int rangeAfterPass = MatchMath.Length(Length - targetDepth, targetWide);
                int openPlay = Math.Max(0, ShotDistanceCost(rangeAfterPass) - ShotDistanceCost(16000));
                int pressure = PressureAfterFreeKick(p, mate.X, mate.Y, steps);
                // Das Anlaufen des Ziels steckt bereits im Passrisiko.
                // Der gefährlichere Zugriff bestimmt den Abzug.
                int challenge = Math.Max(pressure, (risk - 12) / 2);
                int value = gain - 2 * openPlay - challenge + uncertainty;
                if (value <= best) continue;
                best = value;
                receiver = i;
            }
            return receiver;
        }

        private static int FinishCost(int depth, int wide) =>
            ShotDistanceCost(MatchMath.Length(Length - depth, wide)) + wide / 760 + AngleCost(depth, wide);

        // Der Empfänger erreicht den Ball etwas vor dem Passziel. Bis zum
        // Schuss braucht er noch einen ersten Kontakt. Für fremde Spieler
        // gelten typische Reaktions- und Antrittswerte, keine Profilabfrage.
        private static int PressureAfterFreeKick(MatchPlayer p, int x, int y, int flight)
        {
            const int reaction = 9, control = 12, earlyContact = 2;
            const int acceleration = 15, topSpeed = 340;
            int steps = flight - earlyContact + control - reaction;
            int nearest = Duels.ChallengeReach + 950;
            int start = (1 - p.Side) * 11;
            for (int i = start + 1; i < start + 11; i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known) continue;
                int dx = x - opponent.X - reaction * opponent.VX;
                int dy = y - opponent.Y - reaction * opponent.VY;
                int gap = MatchMath.Length(dx, dy);
                int closing = (dx * opponent.VX + dy * opponent.VY) / Math.Max(1, gap);
                // Wer in der Mauer auf den Schuss wartet, muss sich
                // beim seitlichen Zuspiel erst lösen und neu ausrichten.
                int turn = MatchEngine.ObservedWallGap(p, opponent) > 0 && closing <= WalkingSpeed
                    ? 5 : 0;
                for (int step = turn; step < steps && gap > 0; step++)
                {
                    closing = Math.Min(topSpeed, closing + acceleration);
                    gap -= closing;
                }
                nearest = Math.Min(nearest, Math.Max(0, gap));
            }
            return (Duels.ChallengeReach + 950 - nearest) / 180;
        }

        private static int TurnCost(int alignment) => Math.Max(0, 770 - alignment) / 64;

        private static int ShotDistanceCost(int distance) =>
            distance / 590 + Math.Max(0, distance - 17000) / 900;

        // Vor einem Distanzschuss auch den Raumgewinn im eigenen Lauf
        // prüfen. Wie beim Zuspiel zählt die Änderung der Torgefahr.
        private static int ApproachGain(MatchPlayer p, int tick, int distance, int currentThreat, ref int obstruction)
        {
            int horizon = 3 + p.Skill(Anticipation);
            int steps = Math.Min(p.Reaction, horizon);
            int x = p.X + steps * p.VX, y = p.Y + steps * p.VY;
            int depth = Depth(p, x), wide = Math.Abs(y - Centre);
            int nextDistance = MatchMath.Length(Length - depth, wide);
            if (depth > Length || wide > Centre || !PitchVision.Visible(p, x, y) ||
                nextDistance >= distance) return 0;
            // Vom neuen Ort aus kann der Spieler schiessen oder weiterspielen.
            // Dieselbe Verkürzung des Wegs zum Tor nur einmal werten.
            int shotGain = ShotDistanceCost(distance) - ShotDistanceCost(nextDistance)
                + Math.Abs(p.Y - Centre) / 760 - wide / 760
                + AngleCost(Depth(p, p.X), Math.Abs(p.Y - Centre)) - AngleCost(depth, wide);
            int gain = Threat(depth, wide) - currentThreat;
            // Ohne bessere Aussicht gilt für die erste Vorlage weiterhin
            // das Risiko auf dem gesamten Weg zum gewählten Dribbelziel.
            bool firstTouch = p.Vision.BallAction == Hold;
            const int touchReach = 1250, tackleReach = 1750;
            if (firstTouch)
            {
                ref var ball = ref p.Vision.Ball;
                int dx = ball.X + ball.VX - p.X - p.VX;
                int dy = ball.Y + ball.VY - p.Y - p.VY;
                if (gain <= 0 || MatchMath.Length(dx, dy) > touchReach) return 0;
            }
            // Beim weiteren Lauf ist nur der Abschnitt bis zur nächsten
            // Entscheidung verbindlich. Den Abstand zum Gegenspieler am
            // selben Zeitpunkt messen, auch wenn er vor uns zurückweicht.
            long nearest = 4500L * 4500;
            bool contested = false;

            // Eine kreuzende Bewegung kann den Lauf schon vor der nächsten
            // Entscheidung stoppen. Alte Sichtungen nur bis zum Ende der
            // bekannten Vorausschau fortschreiben.
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known) continue;
                int remaining = Math.Max(0, horizon - (tick - opponent.SeenAt));
                int dx = opponent.X - p.X, dy = opponent.Y - p.Y;
                // Bei der Annahme muss die erste Vorlage gesichert sein.
                // Könnte der Gegner sie noch erreichen, zählt seine bisherige
                // Position, auch wenn er sich gerade vom Spieler entfernt.
                const int contact = touchReach + tackleReach;
                if (firstTouch && (long)dx * dx + (long)dy * dy <= contact * contact) return 0;
                bool aheadOrLevel = dx * p.VX + dy * p.VY >= 0;
                for (int t = 0; t <= steps; t++)
                {
                    int lead = Math.Min(remaining, t);
                    int rx = dx + lead * opponent.VX - t * p.VX;
                    int ry = dy + lead * opponent.VY - t * p.VY;
                    long gap = (long)rx * rx + (long)ry * ry;
                    if (gap <= tackleReach * tackleReach) contested = true;
                    // Verfolger im Rücken sind bereits im Laufdruck enthalten.
                    if (aheadOrLevel && gap < nearest) nearest = gap;
                }
            }
            int risk = (4500 - (int)Math.Sqrt(nearest)) / 120;
            obstruction = contested ? Math.Max(obstruction, risk) : risk;
            return contested ? 0 : Math.Max(0, Math.Max(shotGain, gain));
        }

        // Vor dem eigenen Tor genügt ein freier erster Kontakt nicht.
        // Beim geplanten Dribbling bis zum nächsten Entscheid können
        // Ball und Spieler gemeinsam in Zweikampfreichweite geraten.
        private static int GoalAreaPressure(MatchPlayer p, int tick, int x, int y, int speed)
        {
            var view = p.Vision;
            if (p.Keeper || view.BallAction is not (Hold or Dribble) || view.Height != BallPhysics.Radius ||
                !view.Ball.Known || view.Ball.SeenAt != tick || Depth(p, p.X) > 5500 ||
                Depth(p, view.Ball.X) > 5500 || Math.Abs(p.Y - Centre) > 9160 ||
                Math.Abs(view.Ball.Y - Centre) > 9160 || MatchMath.Distance(view.Ball.X, view.Ball.Y, p) > 1250)
                return 0;

            // Für den fremden Antritt nur die gesehene Laufrichtung und
            // dieselben Richtwerte wie bei der Freistossablage verwenden.
            const int acceleration = 15, topSpeed = 340;
            int first = (1 - p.Side) * 11;
            int horizon = 3 + p.Skill(Anticipation);
            int lead = 560 + 10 * p.Skill(FirstTouch);
            for (int i = first + 1; i < first + 11; i++)
            {
                ref var rival = ref view.Contacts[i];
                if (!rival.Known || rival.SeenAt != tick) continue;
                int rx = rival.X, ry = rival.Y, vx = rival.VX, vy = rival.VY;
                int dx = p.X - rx, dy = p.Y - ry;
                int gap = MatchMath.Length(dx, dy);
                if (gap <= Duels.SlideReach || gap > Duels.SlideReach + p.Reaction * (topSpeed + speed) ||
                    dx * vx + dy * vy <= WalkingSpeed * gap) continue;

                var runner = p.ProjectRun(x, y, speed, 0);
                for (int step = 1; step <= p.Reaction; step++)
                {
                    Motion.Step(runner);
                    dx = runner.X - rx; dy = runner.Y - ry;
                    // Nach dem Vorausschauzeitraum nur geradlinig fortsetzen.
                    if (step <= horizon)
                    {
                        int range = Math.Max(1, MatchMath.Length(dx, dy));
                        int ax = topSpeed * dx / range - vx, ay = topSpeed * dy / range - vy;
                        int change = Math.Max(acceleration, MatchMath.Length(ax, ay));
                        vx += ax * acceleration / change;
                        vy += ay * acceleration / change;
                    }
                    rx += vx; ry += vy;
                    int distance = MatchMath.Distance(rx, ry, runner);
                    if (distance >= Duels.SlideReach) continue;
                    // Wie bei der Vorbereitung den Ball kurz vorlegen.
                    // Wer nur den Rücken erreicht, kommt nicht zum Ball.
                    int length = Math.Max(1, MatchMath.Length(x - runner.X, y - runner.Y));
                    int bx = runner.X + lead * (x - runner.X) / length;
                    int by = runner.Y + lead * (y - runner.Y) / length;
                    if (MatchMath.Length(bx - rx, by - ry) <= distance)
                        return (7000 - distance) / 250;
                }
            }
            return 0;
        }

        // Zwischen der Annahme und der nächsten möglichen Ballberührung
        // kann ein Gegner bis zum Ball gelangen. Für die kurze Vorschau
        // zählt die Relativbewegung zum Ball, auch bei einem Rückwärtslauf.
        private int PressureAtControl(MatchPlayer p, int tick, int preparation)
        {
            ref var ball = ref p.Vision.Ball;
            if (preparation <= 0 || p.Keeper || p.Vision.BallAction != Hold ||
                !ball.Known || ball.SeenAt != tick || p.Vision.Height > BallPhysics.Radius ||
                Depth(p, ball.X) > 16500 || Math.Abs(ball.Y - Centre) > 20160) return 0;
            int horizon = Math.Min(preparation, 3 + p.Skill(Anticipation));
            int first = 11 * (1 - p.Side);
            // Ein früherer erneuter Blick kann den Plan ändern. Der zweite
            // Kontakt bleibt bis zur Ballkontrolle gesperrt. Die Reibung
            // auf dem Platz kann den Rollweg bis dahin deutlich verkürzen.
            forecast.X = ball.X; forecast.Y = ball.Y; forecast.Z = p.Vision.Height;
            forecast.VX = ball.VX; forecast.VY = ball.VY;
            forecast.VZ = p.Vision.VerticalSpeed; forecast.Spin = 0;
            int danger = 0;
            for (int step = 1; step <= horizon; step++)
            {
                if (BallPhysics.Step(forecast, surface) != BallExit.None) break;
                for (int i = first; i < first + 11; i++)
                {
                    ref var rival = ref p.Vision.Contacts[i];
                    if (!rival.Known || rival.SeenAt != tick) continue;
                    int dx = rival.X + step * rival.VX - forecast.X;
                    int dy = rival.Y + step * rival.VY - forecast.Y;
                    if (Math.Abs(dx) >= 3200 || Math.Abs(dy) >= 3200) continue;
                    int distance = MatchMath.Length(dx, dy);
                    if (distance < 3200 && distance < MatchMath.Length(rival.X - ball.X, rival.Y - ball.Y))
                        danger = Math.Max(danger, (7000 - distance) / 250);
                }
            }
            return danger;
        }

        private static (int Now, int Running) Pressure(MatchPlayer p, int tick)
        {
            int first = (1 - p.Side) * 11;
            int closest = 7000, running = 7000;
            bool forward = p.Vision.BallAction == Dribble && p.Direction * p.VX > 0;
            int foresight = 3 + p.Skill(Anticipation);
            for (int i = first; i < first + 11; i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known) continue;
                int dx = opponent.X - p.X, dy = opponent.Y - p.Y;
                int gap = MatchMath.Length(dx, dy);
                closest = Math.Min(closest, gap);
                // Nur beim Weiterlaufen kann der Spieler einen bereits
                // zurückfallenden Verfolger bis zum nächsten Blick abschütteln.
                // In Zweikampfreichweite zählt immer der aktuelle Abstand.
                int steps = Math.Min(p.Reaction, foresight - (tick - opponent.SeenAt));
                if (forward && steps > 0 && gap > 1750 && dx * p.VX + dy * p.VY < 0)
                {
                    int vx = opponent.VX - p.VX, vy = opponent.VY - p.VY;
                    if (dx * vx + dy * vy > 0)
                        gap = MatchMath.Length(dx + steps * vx, dy + steps * vy);
                }
                running = Math.Min(running, gap);
            }
            return ((7000 - closest) / 250, (7000 - running) / 250);
        }

        private static int AerialFlight(MatchPlayer p, int x, int y, bool cross)
        {
            int distance = MatchMath.Length(x - p.X, y - p.Y);
            return Kicking.FlightSteps(distance, Kicking.AerialSpeed(distance, cross));
        }

        // Beim Rückpass kann sich der Weg hinter dem Ballführenden noch
        // während der Annahme öffnen oder schliessen. Der Spieler kennt
        // seinen frühesten Abspielzeitpunkt und den Ball am eigenen Fuss.
        private static int ReturnRisk(MatchPlayer p, int x, int y, MatchAction action,
            PitchSurface surface, int preparation)
        {
            ref var ball = ref p.Vision.Ball;
            int distance = MatchMath.Length(x - ball.X, y - ball.Y);
            int flight = Kicking.FlightSteps(distance, Kicking.GroundSpeed(distance, action, surface));
            return ProjectedLaneRisk(p, x, y, flight, 0, -1, true, Math.Min(14, preparation));
        }

        // Abstand zum nächsten Punkt des Passsegments. Gegner können den
        // Empfänger decken oder vor ihm in der Flugbahn stehen.
        private static int LaneRisk(MatchPlayer p, int x, int y, int flight = 0, int landingHeight = 0,
            int shotTick = -1, bool fromBall = false) =>
            ProjectedLaneRisk(p, x, y, flight, landingHeight, shotTick, fromBall, 0);

        private static int ProjectedLaneRisk(MatchPlayer p, int x, int y, int flight,
            int landingHeight, int shotTick, bool fromBall, int preparation)
        {
            int originX = fromBall ? p.Vision.Ball.X : p.X, originY = fromBall ? p.Vision.Ball.Y : p.Y;
            int dx = x - originX, dy = y - originY;
            long lengthSquared = (long)dx * dx + (long)dy * dy;
            if (lengthSquared == 0) return 40;
            // Vor der Wahl der Schussart mit 25 m/s rechnen.
            int shotDistance = shotTick < 0 ? 0 : Math.Max(1, MatchMath.Length(dx, dy));
            // Bei längerer Flugzeit kann ein Gegenspieler den Empfänger
            // noch vor dessen erstem Kontakt anlaufen.
            int closeDown = Math.Min(8600, 4500 + flight * 155);
            int closest = closeDown;
            int first = (1 - p.Side) * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known) continue;
                // Annahme und Ballflug teilen sich den bisherigen Horizont
                // von 14 Schritten für die beobachtete Gegnerbewegung.
                int ox = opponent.X - originX + opponent.VX * preparation;
                int oy = opponent.Y - originY + opponent.VY * preparation;
                long along = (long)ox * dx + (long)oy * dy;
                if (along <= 0) continue;
                along = Math.Min(along, lengthSquared);
                // Beim Schuss zählt für die Wahl der Torecke die eben
                // beobachtete Querbewegung bis zur ersten möglichen Reaktion.
                // Die Tiefe bleibt am sichtbaren Blockort. Bei einem Pass
                // bewegt sich der Gegner auch in Richtung des Empfängers.
                bool crossing = shotDistance > 0 && opponent.VY != 0 && opponent.SeenAt == shotTick;
                if (flight > 0 || crossing)
                {
                    // Sobald der Ball in Blockreichweite ist, bleibt keine
                    // Zeit mehr für einen zusätzlichen Schritt.
                    int lead = crossing
                        ? Math.Min(4, ((int)(along / shotDistance) - MatchEngine.GroundBlockRadius) / 1250)
                        : Math.Min(14 - preparation, (int)(flight * along / lengthSquared));
                    if (!crossing) ox += opponent.VX * lead;
                    oy += opponent.VY * lead;
                    along = Math.Clamp((long)ox * dx + (long)oy * dy, 0, lengthSquared);
                }
                // Bei einem hohen Zuspiel kann ein Gegner im Mittelfeld
                // unter der Flugbahn stehen. Dann bleibt zu prüfen, ob er
                // beim Abspiel oder an der Landestelle eingreifen kann.
                if (landingHeight > 0)
                {
                    int at = (int)(flight * along / lengthSquared);
                    int height = 110 + (landingHeight - 110) * at / flight + 13 * at * (flight - at);
                    if (height > 2600)
                        along = along * 2 < lengthSquared ? 0 : lengthSquared;
                }
                int rx = ox - (int)(along * dx / lengthSquared);
                int ry = oy - (int)(along * dy / lengthSquared);
                if (Math.Abs(rx) < closest && Math.Abs(ry) < closest)
                    closest = Math.Min(closest, MatchMath.Length(rx, ry));
            }
            if (flight == 0) return (4500 - closest) / 120;
            return (closeDown - closest) / 205 +
                Math.Max(0, (4500 - closest) / 240) +
                Math.Max(0, (1700 - closest) / 50);
        }
    }
}
