using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal static class Keeping
    {
        private const int Centre = MatchMath.WidthMm / 2;

        internal static int ReactionTime(MatchPlayer keeper) =>
            Math.Max(1, 6 + keeper.Reaction / 3 + keeper.Fatigue / 25 - keeper.Skill(Reflexes) / 4);

        internal static void Position(MatchPlayer keeper, MatchBall ball)
        {
            int goal = keeper.Direction > 0 ? 0 : MatchMath.LengthMm;
            int forward = Math.Max(0, (ball.X - goal) * keeper.Direction);
            int lateral = ball.Y - Centre;
            int skill = keeper.Skill(GoalPositioning);
            int depth = 950 + forward / 8;
            // Mit wachsendem Winkel wird der kurze Pfosten wichtiger. Fehler
            // der Winkelschätzung lassen auf der kurzen Seite mehr Platz.
            int cover = lateral * Math.Min(depth, forward) / Math.Max(forward, 1);
            int y = Centre + Math.Clamp(cover * (80 + skill) / 100, -3100, 3100);
            keeper.Speed = 170 + skill * 4;

            // Eine hohe Flanke von der Grundlinie läuft vom Tor weg.
            // Bis der Bogen erkennbar ist, die Ausgangstiefe halten, statt
            // dem noch tiefen Ball rückwärts zum kurzen Pfosten zu folgen.
            if (ball.Action == MatchAction.Cross && forward < 5500 && Math.Abs(lateral) > 20160 &&
                keeper.Direction * ball.VX > 0 && lateral * ball.VY < 0 && ball.Z <= 2050 &&
                ball.VZ > 0 && ball.Z + 6 * ball.VZ - 12 * 36 > 2050)
            {
                keeper.TargetX = goal + keeper.Direction * Math.Clamp((keeper.X - goal) * keeper.Direction, 950, 2200);
                keeper.TargetY = Math.Clamp(keeper.Y, Centre - 3100, Centre + 3100);
                return;
            }
            if (ball.Action == MatchAction.Cross && forward < 16500 && ball.Z > 2050 &&
                ClaimHighCross(keeper, ball, goal)) return;

            if (ball.Action == MatchAction.Shoot && ball.Age >= 4 && keeper.Direction * ball.VX < -200)
            {
                int flight = Math.Clamp((keeper.X - ball.X) / ball.VX, 0, 20);
                y = Math.Clamp(ball.Y + ball.VY * flight, Centre - 3550, Centre + 3550);
                depth = Math.Max(300, (keeper.X - goal) * keeper.Direction);
                keeper.Speed = 280 + 6 * skill;
            }
            else if (ball.Z < 1100 && forward < 18000 && Math.Abs(lateral) < 12000 &&
                     ball.Action is MatchAction.Lead or MatchAction.Foot or MatchAction.Through)
            {
                int rush = keeper.Skill(RushingOut);
                int speed = 290 + 6 * rush;
                int closing = speed + Math.Max(0, -ball.VX * keeper.Direction);
                int lead = Math.Clamp(forward / closing, 1, 24);
                // Schnittpunkt mit Pass oder Rückpass. Im Fünfmeterraum
                // sichern die Füsse die Linie auch bei verbotener Handaufnahme.
                int step = forward + lead * ball.VX * keeper.Direction;
                int intercept = ball.Y + ball.VY * lead;
                // Ein unerreichbares Querzuspiel nicht bis neben den Pfosten
                // verfolgen. Die Winkelposition bleibt der Ausgangspunkt.
                if (step >= 0 && step <= 6000 + 220 * rush &&
                    MatchMath.Distance(goal + keeper.Direction * step, intercept, keeper) <= 1200 + lead * speed)
                {
                    depth = Math.Max(300, step);
                    y = intercept;
                    keeper.Speed = speed;
                }
            }
            else if (ball.Action == MatchAction.Cross && forward < 16500 && Math.Abs(lateral) < 20500)
            {
                // Schnittpunkt mit dem herabsinkenden Ball über dem Strafraum.
                int flight = 0;
                int step = forward, intercept = ball.Y;
                const int horizon = 14;
                if (ball.Z > 2050)
                {
                    // Bei langen Hereingaben liegt der Ball nach 14 Schritten
                    // oft noch über Kopfhöhe. Bis zum Sinkflug verfolgt der
                    // Keeper nur den Winkel zum erwarteten Kontaktpunkt.
                    var projected = new MatchBall
                    {
                        X = ball.X, Y = ball.Y, Z = ball.Z, Spin = ball.Spin,
                        VX = ball.VX, VY = ball.VY, VZ = ball.VZ
                    };
                    while (projected.Z > 2050 &&
                           BallPhysics.Step(projected, PitchSurface.Dry) == BallExit.None)
                        flight++;
                    step = (projected.X - goal) * keeper.Direction;
                    intercept = projected.Y;
                }
                // Eine bereits tiefe Flanke fliegt weiter. Droht sie zwischen
                // die Pfosten zu laufen, die eigene Ebene sichern, statt
                // den momentanen Ballort für den Fangpunkt zu halten.
                int closing = -keeper.Direction * ball.VX;
                int distance = (ball.X - keeper.X) * keeper.Direction;
                // Bei flachen Hereingaben entscheidet die Ankunft am
                // Torwart über den Reaktionsweg. Die Torlinie liegt
                // weiter hinten und bestimmt nur, ob der Ball aufs Tor läuft.
                int approach = ball.Z < 1100 ? distance : forward;
                if (flight == 0 && distance > 0 && closing > 0 && approach <= horizon * closing &&
                    Math.Abs(lateral + ball.VY * forward / closing) <= 3550)
                {
                    int arrival = (distance + closing - 1) / closing;
                    if (ball.Z + ball.VZ * arrival - 12 * arrival * arrival <= 2050)
                    {
                        flight = arrival;
                        step = forward - distance;
                        intercept = ball.Y + ball.VY * distance / closing;
                    }
                }
                int command = keeper.Skill(CommandOfArea);
                if (step >= 0 && step < 7500 + 275 * command && Math.Abs(intercept - Centre) < 12500)
                {
                    int path = MatchMath.Distance(goal + keeper.Direction * step, intercept, keeper);
                    keeper.Speed = 260 + command * 10;
                    // Ein Start gegen die Laufrichtung kostet Zeit. Auch bei
                    // idealem Antritt begrenzt die Beschleunigung den Weg
                    // relativ zur gleichförmig fortgesetzten Bewegung.
                    int change = Math.Max(Motion.AccelerationLimit(keeper), 14 + keeper.Skill(Agility) / 2);
                    int gap = MatchMath.Length(goal + keeper.Direction * step - keeper.X - flight * keeper.VX,
                        intercept - keeper.Y - flight * keeper.VY);
                    if (flight <= horizon && path <= 1600 + flight * keeper.Speed &&
                        (ball.Z <= 2050 || gap <= 1600 + change * flight * (flight + 1) / 2))
                    {
                        depth = Math.Max(250, step);
                        y = intercept;
                    }
                    else
                    {
                        // Bei einer unerreichbaren Flanke den Winkel verkürzen
                        // und den nächsten Abschluss absichern.
                        depth = Math.Max(950, Math.Min(3000, step / 3));
                        y = Centre + Math.Clamp((intercept - Centre) / 5, -1900, 1900);
                    }
                }
            }
            else if ((ball.Action == MatchAction.Dribble || ball.Action == MatchAction.Hold) &&
                forward < 15500 && Math.Abs(lateral) < 9200)
            {
                int rush = keeper.Skill(RushingOut);
                depth = Math.Max(250, forward * (45 + 2 * rush) / 100);
                y = Centre + Math.Clamp(lateral * (45 + 2 * rush) / 100, -3550, 3550);
                if (forward > 10500 || Math.Abs(lateral) > 6500)
                {
                    depth = Math.Min(depth, 3200 + 60 * rush);
                    y = Centre + Math.Clamp(lateral * depth / Math.Max(forward, depth), -3550, 3550);
                }
                keeper.Speed = 255 + rush * 10;
            }
            keeper.TargetX = goal + keeper.Direction * depth;
            keeper.TargetY = y;
        }

        // Bei einer hohen Hereingabe in den Torraum muss der Anlauf oft
        // vor dem Sinkflug beginnen. Nur den beobachteten Flug fortsetzen.
        private static bool ClaimHighCross(MatchPlayer keeper, MatchBall ball, int goal)
        {
            var flight = new MatchBall
            {
                X = ball.X, Y = ball.Y, Z = ball.Z, VX = ball.VX, VY = ball.VY, VZ = ball.VZ,
                Spin = ball.Spin, Age = ball.Age, Action = MatchAction.Cross
            };
            int speed = 260 + keeper.Skill(CommandOfArea) * 10;
            int highest = keeper.Profile.JumpReachCm * 10 + 365;
            for (int steps = 1; steps <= 46 && flight.Z > 2050; steps++)
            {
                flight.Age++;
                if (BallPhysics.Step(flight, PitchSurface.Dry) != BallExit.None) return false;
                if (flight.VZ >= 0 || flight.Z > highest) continue;
                int depth = (flight.X - goal) * keeper.Direction;
                if (depth < 0 || depth > 5500 || Math.Abs(flight.Y - Centre) > 9160) continue;

                // Derselbe Antritt, Richtungswechsel und Bremsweg wie im Spiel.
                // Die Reichweite an diesem Punkt entscheidet nur über das Laufziel.
                int x = goal + keeper.Direction * Math.Max(250, depth);
                var runner = keeper.ProjectRun(x, flight.Y, speed, steps);
                if (!CanReach(runner, flight, false, 0, 0, out _)) continue;
                keeper.TargetX = x;
                keeper.TargetY = flight.Y;
                keeper.Speed = speed;
                return true;
            }
            return false;
        }

        // Direkte Laborprobe mit einem einzelnen, vollständig durchlaufenen Abschnitt.
        internal static SaveResult TrySave(MatchPlayer keeper, MatchBall ball, bool penalty, SimulationRandom rng) =>
            TrySegment(keeper, ball, penalty, rng, BallPhysics.Tick, 0);

        internal static SaveResult TrySave(MatchPlayer keeper, MatchBall ball, bool penalty, SimulationRandom rng,
            ReadOnlySpan<BallPhysics.Segment> path)
        {
            // Die Geschwindigkeit nach dem Abprall gilt erst ab dem Kontakt.
            // Eine erfolgreiche Parade beendet den Flug sofort. Ohne Parade
            // bleibt das Ergebnis der Ballphysik einschliesslich Reibung erhalten.
            var end = new BallPhysics.Segment(ball, 0, 0);
            foreach (var segment in path)
            {
                segment.Apply(ball);
                var save = TrySegment(keeper, ball, penalty, rng, segment.Duration, segment.Remaining);
                if (save != SaveResult.Miss) return save;
            }
            end.Apply(ball);
            return SaveResult.Miss;
        }

        internal static bool CanReach(MatchPlayer keeper, MatchBall ball, bool penalty,
            int duration, int remaining, out (int X, int Y, int Height, int Reach, long Projection, int SupportWidth) contact)
        {
            var nearest = BallPhysics.ClosestPoint(ball, keeper, duration);
            if (ReachAt(keeper, ball, penalty, remaining, nearest, out contact)) return true;

            // Bei schrägen Schüssen kann der nächste Punkt ausserhalb der
            // Reichweitenellipse liegen. Auf Höhe des Keepers steht die
            // volle seitliche Streckung zur Verfügung. Nur denselben
            // Flugabschnitt prüfen, nie über einen Abpraller hinaus.
            if (ball.Action != MatchAction.Shoot || ball.VX == 0 || ball.VY == 0) return false;
            int past = (ball.X - keeper.X) * Math.Sign(ball.VX);
            int speed = Math.Abs(ball.VX);
            if (past < 0 || (long)past * BallPhysics.Tick > (long)speed * duration) return false;
            int lateral = ball.Y - keeper.Y - (int)((long)ball.VY * past / speed);
            int height = Math.Max(BallPhysics.Radius, ball.Z - (int)((long)ball.VZ * past / speed));
            return ReachAt(keeper, ball, penalty, remaining, (0, lateral, height, past, speed), out contact);
        }

        private static bool ReachAt(MatchPlayer keeper, MatchBall ball, bool penalty, int remaining,
            (int DX, int DY, int Height, long Projection, int Divisor) point,
            out (int X, int Y, int Height, int Reach, long Projection, int SupportWidth) contact)
        {
            contact = default;
            var (dx, dy, height, projection, divisor) = point;
            int speed2 = ball.VX * ball.VX + ball.VY * ball.VY;
            bool cross = ball.Action == MatchAction.Cross;
            bool oneOnOne = ball.Action == MatchAction.Dribble || ball.Action == MatchAction.Hold;
            int reflex = keeper.Skill(Reflexes);
            int reaction = ReactionTime(keeper);
            // Beim erkennbaren Ausholen kann der Keeper die Körperstellung
            // vorwegnehmen. Bei einem Elfmeter bleibt die kurze Reaktionszeit.
            int preparation = !penalty && ball.Action == MatchAction.Shoot && ball.Age > 2
                ? 2 + keeper.Skill(Anticipation) / 4 + keeper.Skill(GoalPositioning) / 5 : 0;
            // Bei einem nahen freien Durchbruch vor dem Strafraum kann der
            // Keeper vor dem Schuss nur einen Teil der Ecke antizipieren.
            int line = keeper.Direction > 0 ? keeper.X : MatchMath.LengthMm - keeper.X;
            if (line > 3800 && ball.Age <= 10) preparation = Math.Max(0, preparation - 4);
            // Auch auf der Linie muss der Keeper vor einem Sprung
            // gegen seine Laufrichtung erst das Gewicht verlagern.
            // Ermüdung erschwert den Abdruck nach dem Abbremsen.
            if (keeper.VY * dy < 0 && !penalty && ball.Action == MatchAction.Shoot)
            {
                int movement = Math.Abs(keeper.VY);
                int braking = Math.Max(22, 65 - keeper.Fatigue);
                reaction += Math.Min(5, (movement + braking / 2) / braking);
            }
            // Beim Rückwärtslaufen muss ein Fuss zuerst bremsen, damit
            // sich der Keeper seitlich vom Boden abstossen kann.
            if (ball.Action == MatchAction.Shoot && !penalty)
                reaction += Math.Max(0, -keeper.Direction * keeper.VX) / (14 + keeper.Skill(Agility) / 2);
            // Der Sprung endet beim Kontakt. Nach einem Linienübertritt
            // fehlt zusätzlich der nicht mehr gespielte Rest des Schritts.
            long afterContact = remaining + projection * BallPhysics.Tick / divisor;
            int diveSpeed = 158 + 4 * reflex;
            int dive = Math.Max(0, (ball.Age + preparation - reaction) * diveSpeed
                - (int)(afterContact * diveSpeed / BallPhysics.Tick));
            int stature = keeper.Profile.HeightCm;
            // Für einen flachen Schuss müssen die Hände erst unter
            // Kniehöhe sinken. Dafür steht etwa die halbe seitliche
            // Sprunggeschwindigkeit zur Verfügung. Bei langer Flugzeit
            // bleibt genug Zeit für die volle Streckung.
            if (ball.Action == MatchAction.Shoot)
                dive = Math.Max(0, dive - 2 * Math.Max(0, stature * 3 - height));
            // Die Reaktionszeit bestimmt den Beginn des Sprungs. Auch
            // bei langem Anflug begrenzt die verbleibende Sprungkraft die Weite.
            int extensionLimit = (600 + keeper.Profile.JumpReachCm * 5) * (250 - Math.Max(0, keeper.Fatigue - 16)) / 250;
            int reach = 210 + stature + Math.Min(dive, extensionLimit);
            if (!penalty && ball.Action == MatchAction.Shoot && ball.Age > 2)
            {
                // Beim Ausholen des Schützen kann sich der Keeper mit
                // frischen Beinen durch einen kurzen Auftaktschritt lösen.
                int pushOff = 12 * Math.Clamp(36 - keeper.Fatigue, 0, 20);
                reach += 190 + pushOff + keeper.Skill(Reflexes) * 10 + Math.Min(500, Math.Max(0, ball.Age - 9) * 70);
            }
            if (penalty) reach += keeper.Skill(SavingPenalties) * 26;
            if (oneOnOne) reach += keeper.Skill(OneOnOnes) * 24;
            int vertical = stature * 10 + 365 + Math.Min(dive / 2, 10 * (keeper.Profile.JumpReachCm - stature));
            int depth = cross ? 960 : 540;
            // Beim langsamen Dribbling kann der Keeper nach der Reaktion
            // vor den Füssen zupacken. Seitlich bleibt die Reichweite begrenzt.
            if (oneOnOne && dx * keeper.Direction > 0 && ball.Age >= reaction &&
                height <= stature * 3 && speed2 <= 230 * 230)
                depth += Math.Min(stature, 65 + 6 * keeper.Skill(OneOnOnes));
            if (Math.Abs(dx) > depth || height > vertical) return false;
            // Über Schulterhöhe teilen sich Höhe, Tiefe und Breite die
            // Streckung. Ein voller seitlicher Sprung kann nicht zugleich
            // die maximale Höhe erreichen. Darunter gilt die Bodenellipse.
            int shoulder = stature * 8;
            int lift = Math.Max(0, height - shoulder);
            int overhead = vertical - shoulder;
            long forward = (long)dx * dx * 1000 / (depth * depth);
            long horizontal = forward + (long)dy * dy * 1000 / (reach * reach);
            if (horizontal > 1000 || (long)lift * lift * 1000 > (1000 - horizontal) * overhead * overhead)
                return false;

            // Der zweite Handschuh muss bei derselben Tiefe und Höhe
            // neben den Ball passen. Die volle Sprungweite bleibt für die
            // Körperhaltung und die Richtung des Abprallers massgebend.
            int supportWidth = reach;
            if (ball.Action == MatchAction.Shoot)
            {
                // Die Kontaktprüfung rundet den seitlichen Anteil ab.
                // Die nächste volle Stufe muss also strikt verfehlt werden.
                long heightScale = (long)overhead * overhead;
                long up = ((long)lift * lift * 1000 + heightScale - 1) / heightScale;
                long square = ((1001 - forward - up) * reach * reach - 1) / 1000;
                supportWidth = (int)Math.Sqrt(square);
            }

            // Beide Kontaktzeiten in den Einheiten von ClosestPoint zurückgeben.
            contact = (dx, dy, height, reach, projection * speed2 / divisor, supportWidth);
            return true;
        }

        private static SaveResult TrySegment(MatchPlayer keeper, MatchBall ball, bool penalty,
            SimulationRandom rng, int duration, int remaining)
        {
            if (!CanReach(keeper, ball, penalty, duration, remaining, out var contact)) return SaveResult.Miss;
            var (dx, dy, height, reach, _, supportWidth) = contact;
            int stature = keeper.Profile.HeightCm;
            int shoulder = stature * 8;
            int line = keeper.Direction > 0 ? keeper.X : MatchMath.LengthMm - keeper.X;
            bool cross = ball.Action == MatchAction.Cross;
            ball.X = keeper.X + dx;
            ball.Y = keeper.Y + dy;
            ball.Z = height;
            ball.Age = 0;
            ball.Spin = 0;
            int speed = MatchMath.Length(ball.VX, ball.VY);
            int grip = 825 + 22 * keeper.Skill(Handling) - speed / 2 -
                Math.Abs(dy) * 560 / reach - keeper.Fatigue;
            // Über Schulterhöhe kann der Oberkörper die Hände nicht
            // hinter dem Ball abstützen. Das erschwert vor allem das
            // Festhalten harter Schüsse mit gestreckten Armen.
            bool highShot = ball.Action == MatchAction.Shoot && height > shoulder;
            if (highShot)
                grip -= (height - shoulder) * Math.Max(0, speed - 320) / 800;
            // Bei tiefen seitlichen Schüssen muss der Keeper in die
            // Flugbahn abtauchen. Gerade Bälle kann er am Körper sichern.
            int knee = stature * 3;
            if (ball.Action == MatchAction.Shoot && height < knee && Math.Abs(dy) > stature * 2)
                grip -= (knee - height) * Math.Max(0, speed - 320) / 600;
            // An der äusseren Hand fehlt die zweite Hand zum Sichern.
            // Für einen harten Schuss braucht es hinter dem Ballrand
            // noch Platz für die Schulterbreite. Bei langsamen Bällen
            // genügt eine Hand. Ein Abpraller bleibt physisch im Spiel.
            if (grip > 0 && ball.Action == MatchAction.Shoot && Math.Abs(dy) > stature * 2)
            {
                int margin = supportWidth - Math.Abs(dy) - BallPhysics.Radius;
                int support = Math.Clamp(margin * 1000 / (stature * 2), 0, 1000);
                int impact = Math.Clamp((speed - 400) * 2, 0, 1000);
                grip -= grip * (1000 - support) * impact / 1000000;
            }
            if (cross) grip += 25 * keeper.Skill(ClaimingCrosses) - 300;
            if (rng.NextInt(0, 1000) < grip)
            {
                ball.VX = ball.VY = ball.VZ = 0;
                return SaveResult.Caught;
            }

            int side = dy == 0 ? (ball.VY < 0 ? -1 : 1) : Math.Sign(dy);
            if (cross && height >= 1500)
            {
                int punch = keeper.Skill(Punching);
                ball.VX = keeper.Direction * (290 + 22 * punch);
                ball.VY = side * (180 + speed / 6);
                ball.VZ = 140 + 10 * punch;
                return SaveResult.Punched;
            }
            if (highShot && line > 1200 && keeper.Direction * ball.VX < -390)
            {
                // Handfläche von unten an den Ball. Die Ablenkung wirkt
                // hier in der vertikalen Ebene, der seitliche Anteil bleibt.
                // Bei einem bereits steigenden Ball die Hand aufrichten,
                // damit der Ball die Handfläche von vorne trifft.
                int slope = ball.VZ <= 0 ? 1380 : Math.Min(1380, -750 * keeper.Direction * ball.VX / ball.VZ);
                (ball.VY, ball.VZ) = (ball.VZ, ball.VY);
                BallPhysics.Deflect(ball, 1000 * keeper.Direction, slope, 50);
                (ball.VY, ball.VZ) = (ball.VZ, ball.VY);
                return SaveResult.Parried;
            }
            // Je weiter der Keeper sich strecken muss, desto schräger
            // trifft der Ball die Handfläche. An den Fingerspitzen kann
            // der Ball seine Tiefe behalten und ins Toraus abprallen.
            int tilt = 570;
            if (ball.Action == MatchAction.Shoot)
            {
                // Die halbe Armspannweite trennt eine körpernahe Abwehr
                // von der einhändigen Parade. Die Sprungweite kommt dazu.
                int halfSpan = stature * 5;
                int extension = Math.Min(halfSpan, Math.Abs(dy));
                tilt = 515 + 425 * extension / halfSpan + 625 * Math.Abs(dy) / reach;
                // Auf der Linie fehlt der Raum, einen Schuss am Pfosten
                // vorbeizulenken. Die Handflächen zeigen dort nach vorn.
                tilt = Math.Min(tilt, 230 + line * 4 / 5);
            }
            BallPhysics.Deflect(ball, 1000 * keeper.Direction, tilt * side, 50);
            if (ball.Action != MatchAction.Shoot) ball.VY += side * (90 + 4 * keeper.Skill(Handling));
            ball.VZ = Math.Max(45, Math.Abs(ball.VZ) / 2);
            return SaveResult.Parried;
        }
    }
}
