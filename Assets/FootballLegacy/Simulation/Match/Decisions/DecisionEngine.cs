using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal sealed partial class DecisionEngine
    {
        private readonly DecisionRole[] roles;
        private const int Centre = 34000, Halfway = 52500, Length = 105000;
        private readonly PitchSurface surface;
        private readonly MatchBall forecast = new();

        internal DecisionEngine(string rolesData, PitchSurface surface = PitchSurface.Dry)
        {
            roles = DecisionRole.Read(rolesData);
            this.surface = surface;
        }

        internal void Think(MatchPlayer p, MatchPlayer[] players, MatchBall ball, int owner,
            int attackingSide, TeamPlan plan, int tick, int scoreDifference, SimulationRandom rng, int tacticalTick = -1,
            bool inFreeKickWall = false, bool release = false, int preparation = 0, bool caught = false)
        {
            p.Vision.Observe(p, players, ball, owner, attackingSide, tick, caught);
            int previousMark = p.Mark;
            p.Mark = p.Receiver = -1;
            p.Action = MatchAction.Hold;
            Array.Fill(p.Options, -1000);
            if (owner == p.Index)
            {
                DecideOnBall(p, roles[p.Role], plan, tick, scoreDifference, rng, tacticalTick < 0 ? tick : tacticalTick,
                    release, preparation);
                return;
            }

            var seen = p.Vision;
            if (!seen.Ball.Known)
            {
                Move(p, p.BaseX, p.BaseY, 60);
                return;
            }
            // Der Einwerfer darf den eigenen Wurf nicht abfangen. Er bietet
            // sich kurz im Feld an, bis er eine weitere Berührung erkennt.
            if (seen.OwnThrow is { } start)
            {
                if (tick - start.Tick <= MatchMath.Hertz && seen.OwnFlight(p.Side, start.Tick, MatchAction.Foot))
                {
                    Move(p, start.X, start.Y < Centre ? 3000 : 2 * Centre - 3000, 155);
                    return;
                }
                seen.OwnThrow = null;
            }
            // Nach der eigenen Ecke früh von der Grundlinie lösen. Breit auf
            // Höhe des Elfmeterpunkts für den zweiten Ball anbieten. Die
            // tatsächliche Abseitslinie kennt der Schütze dabei nicht.
            if (seen.OwnCorner is { } corner)
            {
                if (tick - corner.Tick <= 3 * MatchMath.Hertz && seen.OwnFlight(p.Side, corner.Tick, corner.Action))
                {
                    SupportCorner(p, corner.Y, corner.Action);
                    return;
                }
                seen.OwnCorner = null;
            }
            // Der freie Ball und der Ballführer werden aus derselben Beobachtung verfolgt.
            int dx = seen.Ball.X - p.X, dy = seen.Ball.Y - p.Y;
            int distance = MatchMath.Length(dx, dy);
            bool free = seen.Owner < 0;
            // Bei einem erkennbar anfliegenden Freistoss die Lücke zum
            // Nebenmann geschlossen halten. Nach dem Vorbeiflug wieder lösen.
            if (inFreeKickWall && free && seen.BallAction == MatchAction.Shoot &&
                (long)dx * seen.Ball.VX + (long)dy * seen.Ball.VY < 0)
            {
                Move(p, p.X, p.Y, 0);
                return;
            }
            int lead = Math.Min(5, distance / 600);
            int tx = seen.Ball.X + seen.Ball.VX * lead;
            int ty = seen.Ball.Y + seen.Ball.VY * lead;
            bool attacking = seen.AttackingSide == p.Side;
            var role = roles[attacking ? p.Role : p.DefRole];

            // Bei einer Hereingabe bleiben Verteidiger im Strafraum bei
            // ihrem Gegenspieler, bis ein Abfangen der Flanke möglich ist.
            bool covering = free && !attacking && seen.BallAction == MatchAction.Cross &&
                Depth(p, p.X) <= 16500 && Math.Abs(p.Y - Centre) <= 20160;
            // Bei erkennbar sicherem Fang in die Deckung zurückkehren.
            // Erst ein sichtbarer freier Ball oder Fusskontakt erlaubt
            // wieder das Anlaufen. Den Bremsweg bestimmt weiter die Bewegung.
            if (free || !attacking && !seen.InHands)
            {
                // Die Erreichbarkeit einer Flanke hängt von der Bewegung
                // und der letzten Sichtung ab, unabhängig vom Ballbesitz.
                bool cross = seen.BallAction == MatchAction.Cross;
                bool reachable = !covering || distance < 26000;
                int arrival = 0, contactHeight = 0;
                // Bei langen Hereingaben kann der Abnehmer im Strafraum
                // die Flugbahn schon vom Flügel aus lesen. Den Lauf zum
                // ersten erreichbaren Punkt planen, nicht zur Eckfahne.
                bool delivery = cross && attacking && Depth(p, p.X) >= Length - 16500 &&
                    Math.Abs(p.Y - Centre) <= 20160 && (long)dx * seen.Ball.VX + (long)dy * seen.Ball.VY < 0;
                if (free && (distance < 26000 || delivery))
                {
                    if (cross)
                    {
                        reachable = FindCross(p, tick, out tx, out ty, out arrival);
                        if (reachable) contactHeight = forecast.Z;
                    }
                    else
                        Intercept(p, seen, out tx, out ty);
                    // Die Unsicherheit der Flanke nimmt mit der verbleibenden
                    // Flugzeit ab, auch wenn der Ball noch hoch in der Luft ist.
                    int error = 24 - p.Skill(Anticipation);
                    int radius = seen.Height > 1700
                        ? Math.Min(2950, (seen.Height - 1700) * error / 6)
                        : Math.Abs(seen.Ball.VX) + Math.Abs(seen.Ball.VY) > 180
                            ? Math.Min(2200, Math.Max(0, MatchMath.Length(tx - p.X, ty - p.Y) - 3000) * error / 115)
                            : 0;
                    if (cross)
                    {
                        // Bei absteigenden Flanken begrenzt der bis zum
                        // Kontakt verbleibende Weg die Schätzunsicherheit.
                        int speed = MatchMath.Length(seen.Ball.VX, seen.Ball.VY);
                        if (seen.VerticalSpeed < 0)
                            radius = Math.Min(radius, error * arrival * speed / 115);
                        if (!reachable) radius = 0;
                    }
                    if (radius > 0)
                    {
                        tx += rng.NextInt(-radius, radius + 1);
                        ty += rng.NextInt(-radius, radius + 1);
                    }
                }
                int pressRadius = role.Press + (plan.Press - 50) * 140;
                bool closest = reachable && ClosestTo(p, players, tx, ty, arrival, contactHeight, tick);
                bool intercept = reachable && (distance < 1450 || closest);
                if (free ? intercept : distance < 1800 || closest && distance < Math.Max(5500, pressRadius))
                {
                    p.Mark = seen.Owner;
                    int remaining = MatchMath.Length(tx - p.X, ty - p.Y);
                    int pace = 4 * p.Skill(WorkRate);
                    // Nur erreichbare Bälle rechtfertigen einen vollen Sprint.
                    // Bei grossem Abstand schliesst der nächste Spieler ruhig auf.
                    int sprint = free
                        ? distance < 10000 ? 425 : remaining > 20000 ? 93 : remaining > 13000 ? 158 + pace : 355 + pace
                        : 141 + plan.Press + pace;
                    Move(p, tx, ty, sprint);
                    return;
                }
            }

            if (attacking)
                Attack(p, role, plan, tick, Depth(p, p.BaseX), Depth(p, seen.Ball.X), seen.Ball.Y);
            else
            {
                // Nach einem weitergeleiteten Kopfball bleibt der zweite
                // Angreifer für einen Abpraller gefährlich. Erst auf den
                // erreichbaren Ball gehen, sonst die lokale Deckung halten.
                if (free && seen.BallAction == MatchAction.Shoot && previousMark >= 0 &&
                    Depth(p, p.X) <= 16500 && Math.Abs(p.Y - Centre) <= 20160)
                {
                    ref var runner = ref seen.Contacts[previousMark];
                    covering = runner.Known && Depth(p, runner.X) <= 16500 &&
                        Math.Abs(runner.Y - Centre) <= 20160 &&
                        MatchMath.Distance(runner.X, runner.Y, p) < role.Mark;
                }
                if (!free && ScreenBreak(p, previousMark, tick)) return;
                Defend(p, role, plan, previousMark, tick, covering);
            }
        }

        // Eine Flanke kann über einen Spieler hinwegfliegen und vor dem
        // nächsten Kontakt aufspringen. Nur die letzte gesichtete Flugbahn
        // auf einer eigenen Kugel fortsetzen. Die Vorausschau kennt weder
        // den vorgesehenen Empfänger noch verdeckte Richtungswechsel.
        internal bool FindCross(MatchPlayer p, int tick, out int x, out int y, out int arrival)
        {
            var view = p.Vision;
            int age = tick - view.Ball.SeenAt;
            x = p.X; y = p.Y; arrival = 0;
            if (age > 3 + p.Skill(Anticipation)) return false;
            var (rx, ry) = view.Ball.RelativeTo(p, 0);
            forecast.X = p.X + rx; forecast.Y = p.Y + ry;
            forecast.Z = view.Height;
            forecast.VX = view.Ball.VX; forecast.VY = view.Ball.VY;
            forecast.VZ = view.VerticalSpeed;
            forecast.Spin = 0;
            for (int step = 1 - age; step <= 46; step++)
            {
                if (BallPhysics.Step(forecast, surface) != BallExit.None) return false;
                if (step <= 0) continue;
                int height = Duels.HeaderReach(p, view.BallAge + age + step, out _);
                if (forecast.Z > height) continue;
                int dx = forecast.X - p.X, dy = forecast.Y - p.Y;
                if (!CanMeetCross(p, dx, dy, p.VX, p.VY, forecast.Z, step)) continue;
                x = forecast.X; y = forecast.Y; arrival = step;
                return true;
            }
            return false;
        }

        // Für den eigenen Lauf und die Übergabe gilt dieselbe Reichweite.
        // Beim Mitspieler stammen Ort und Bewegung aus der letzten Sichtung.
        private static bool CanMeetCross(MatchPlayer player, int dx, int dy, int vx, int vy, int height, int steps)
            => CanReach(player, dx, dy, vx, vy, height >= 1100 ? Duels.FirstHeaderRange : 950, steps);

        private static bool CanReach(MatchPlayer player, int dx, int dy, int vx, int vy, int contact, int steps)
        {
            int radius = Motion.SpeedLimit(player) * steps + contact;
            if ((long)dx * dx + (long)dy * dy > (long)radius * radius) return false;
            dx -= steps * vx; dy -= steps * vy;
            int change = dx * vx + dy * vy < 0
                ? Motion.BrakingLimit(player) : Motion.AccelerationLimit(player);
            int reach = contact + change * steps * (steps + 1) / 2;
            return (long)dx * dx + (long)dy * dy <= (long)reach * reach;
        }

        // Der erste erreichbare Punkt der beobachteten Flugbahn. Die Zeit bis
        // zum Kontakt berücksichtigt Laufgeschwindigkeit und die Ballhöhe.
        // Mitbewegte Empfänger laufen in den Passweg statt dem Ball hinterher.
        private static void Intercept(MatchPlayer p, PitchVision view, out int x, out int y)
        {
            ref var ball = ref view.Ball;
            x = ball.X;
            y = ball.Y;
            int speed = MatchMath.Length(ball.VX, ball.VY);
            if (speed < 40) return;
            int pace = 290 + 9 * p.Skill(Pace);
            int acceleration = 8 + p.Skill(Acceleration);
            int braking = Motion.BrakingLimit(p);
            bool air = view.Height > 280 || view.VerticalSpeed > 50;
            int travel = 0, paceOfBall = speed;
            for (int step = 2; step <= 46 && paceOfBall > 0; step += 2)
            {
                int loss = paceOfBall * paceOfBall / 70000 + (air ? 0 : 5);
                travel += 2 * paceOfBall - loss;
                paceOfBall -= 2 * loss;
                x = Math.Clamp(ball.X + ball.VX * travel / speed, 0, Length);
                y = Math.Clamp(ball.Y + ball.VY * travel / speed, 0, 2 * Centre);
                if (air && view.Height + view.VerticalSpeed * step - 25 * step * step / 2 > 2100)
                    continue;
                int range = 520 + pace * step;
                int dx = x - p.X, dy = y - p.Y;
                if ((long)dx * dx + (long)dy * dy > (long)range * range) continue;
                if (air) break;
                // Der Spieler kann seine bisherige Laufrichtung nicht sofort
                // ändern. Für kurze Wege begrenzt die Beschleunigung den
                // Abstand vom fortgeschriebenen Lauf.
                int rx = dx - step * p.VX, ry = dy - step * p.VY;
                int change = (long)rx * p.VX + (long)ry * p.VY < 0 ? braking : acceleration;
                int reach = 990 + change * step * (step + 1) / 2;
                if ((long)rx * rx + (long)ry * ry <= (long)reach * reach) break;
            }
        }

        // Alle Tiefenangaben laufen vom eigenen zum fremden Tor. Die Transformation
        // ist ihre eigene Umkehrung und gilt auch nach einem Seitenwechsel.
        private static int Depth(MatchPlayer p, int x) => p.Direction > 0 ? x : Length - x;

        // Der Schütze plant den Anschlusslauf schon vor der Ausführung.
        // Nach einer kurzen Ecke bietet er sich aussen zum Rückpass an.
        internal static void SupportCorner(MatchPlayer p, int edge, MatchAction action)
        {
            int width = action == MatchAction.Foot ? 1700 : 5500;
            Move(p, Depth(p, Length - 11000), edge < Centre ? width : 2 * Centre - width,
                355 + 4 * p.Skill(WorkRate));
        }

        private static void Move(MatchPlayer p, int x, int y, int speed)
        {
            p.TargetX = Math.Clamp(x, 200, Length - 200);
            p.TargetY = Math.Clamp(y, 200, 2 * Centre - 200);
            int remaining = MatchMath.Length(p.TargetX - p.X, p.TargetY - p.Y);
            p.Speed = Math.Min(speed, remaining / 6);
        }

        private static bool ClosestTo(MatchPlayer p, MatchPlayer[] players, int x, int y, int arrival, int contactHeight, int tick)
        {
            long squared = (long)(p.X - x) * (p.X - x) + (long)(p.Y - y) * (p.Y - y);
            int first = p.Side * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var mate = ref p.Vision.Contacts[i];
                // Der Torhüter sichert die Torlinie nach eigener Positionslogik.
                // Auch wenn er näher steht, verfolgt ein Feldspieler den Ball.
                if (!mate.Known || players[i].Keeper) continue;
                int dx = mate.X - x, dy = mate.Y - y;
                if ((long)dx * dx + (long)dy * dy >= squared) continue;
                if (arrival > 0)
                {
                    // Ein Mitspieler, der am Ziel vorbeiläuft, kann die
                    // Hereingabe trotz kürzerem Weg nicht übernehmen.
                    // Nur die beobachtete Bewegung und eine mögliche
                    // Bremsung ansetzen, nie das fremde Laufziel.
                    if (tick - mate.SeenAt > p.Reaction) continue;
                    // Nur an einen Mitspieler übergeben, der zum selben
                    // Zeitpunkt auch die beobachtete Ballhöhe erreichen kann.
                    int age = p.Vision.BallAge + tick - p.Vision.Ball.SeenAt + arrival;
                    if (contactHeight >= 1100 && contactHeight > Duels.HeaderReach(players[i], age, out _))
                        continue;
                    if (!CanMeetCross(players[i], -dx, -dy, mate.VX, mate.VY, contactHeight, arrival))
                        continue;
                }
                return false;
            }
            return true;
        }

        // Nur die bekannte Abwehrlinie zählt. Ein zweiter Verteidiger ausserhalb
        // des Blickfelds kann deshalb eine gute oder schlechte Entscheidung erklären.
        private static int ObservedLine(MatchPlayer p)
        {
            int first = (1 - p.Side) * 11;
            int last = -1, second = -1;
            for (int i = first; i < first + 11; i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known) continue;
                int x = Depth(p, opponent.X);
                if (x > last)
                {
                    second = last;
                    last = x;
                }
                else if (x > second) second = x;
            }
            return second < 0 ? Length : Math.Max(Halfway, Math.Max(Depth(p, p.Vision.Ball.X), second));
        }

        // Im Aufbau vor dem eigenen Tor muss der absichernde Innenverteidiger
        // schon vor einem möglichen Ballverlust einrücken. Nur ein sichtbarer
        // Zweikampf vor der nächsten Reaktion löst die Absicherung aus.
        private static bool ScreenBuildUp(MatchPlayer p, int tick, int bx, int by)
        {
            var view = p.Vision;
            int first = 11 * p.Side;
            if (p.DefRole != 11 || bx < 4200 + Duels.ChallengeReach || bx > 32000 ||
                Math.Abs(by - Centre) > 13500 || Depth(p, p.X) >= bx ||
                view.Owner <= first || view.Owner >= first + 11 || view.Ball.SeenAt != tick)
                return false;

            ref var carrier = ref view.Contacts[view.Owner];
            if (!carrier.Known || carrier.SeenAt != tick) return false;
            int steps = Math.Min(p.Reaction, 3 + p.Skill(Anticipation));
            int other = 11 - first;
            for (int i = other; i < other + 11; i++)
            {
                ref var opponent = ref view.Contacts[i];
                if (!opponent.Known || opponent.SeenAt != tick) continue;
                int dx = opponent.X - carrier.X, dy = opponent.Y - carrier.Y;
                if (!CanChallenge(dx, dy, opponent.VX - carrier.VX, opponent.VY - carrier.VY, steps))
                    continue;

                // Ein Feldspieler zwischen Ball und Tor hält die Mitte bereits
                // besetzt. Den Torhüter als letzte Sicherung nicht mitzählen.
                for (int j = first + 1; j < first + 11; j++)
                {
                    if (j == view.Owner) continue;
                    ref var mate = ref view.Contacts[j];
                    if (!mate.Known || mate.SeenAt != tick) continue;
                    int depth = Depth(p, mate.X);
                    if (depth < bx && Math.Abs(mate.Y - Centre - (by - Centre) * depth / bx) <= Duels.ChallengeReach)
                        return false;
                }
                return true;
            }
            return false;
        }

        private static bool CanChallenge(int dx, int dy, int vx, int vy, int steps)
        {
            for (int t = 0; t <= steps; t++)
            {
                if ((long)dx * dx + (long)dy * dy <= Duels.ChallengeReach * Duels.ChallengeReach) return true;
                dx += vx;
                dy += vy;
            }
            return false;
        }

        // Ist der kurze Pfosten gedeckt, kann ein nachrückender
        // Spielmacher den Rückraum für die flache Ablage freihalten.
        private static bool OfferCutback(MatchPlayer p, int tick, int bx, int by)
        {
            var view = p.Vision;
            if (p.Role is not (5 or 7) || bx < Length - 11000 || Math.Abs(by - Centre) < 14000 ||
                view.Ball.SeenAt != tick || view.Owner < 0 || view.Owner / 11 != p.Side) return false;

            // Am Strafraumrand bereits gut positionierte Spieler bleiben
            // anspielbar, statt zur Grundposition zurückzulaufen.
            int depth = Depth(p, p.X);
            int x = Depth(p, Math.Max(Length - 16500, depth));
            int y = Centre + (by - Centre) / 6;
            int distance = MatchMath.Distance(x, y, p);
            if (depth > Length - 14000 || distance > 9000 || !PitchVision.Visible(p, x, y)) return false;

            // Bei ruhender Projektion entspricht ein Wert über 22 einem
            // Gegner innerhalb einer Zweikampfweite der möglichen Ablage.
            if (LaneRisk(p, x, y, fromBall: true) > 22) return false;
            int opponents = 11 * (1 - p.Side);
            bool marked = false;
            for (int i = 0; i < view.Contacts.Length; i++)
            {
                ref var q = ref view.Contacts[i];
                if (!q.Known) continue;
                int gap = MatchMath.Length(q.X - x, q.Y - y);
                if (gap <= 4500) return false;
                if (i / 11 != p.Side || i == view.Owner) continue;
                if (gap < distance) return false;
                if (q.SeenAt != tick || Depth(p, q.X) < Length - 11000 ||
                    Math.Abs(q.Y - Centre) > 9500 || (by - Centre) * (q.Y - Centre) <= 0) continue;
                for (int j = opponents; j < opponents + 11; j++)
                {
                    ref var rival = ref view.Contacts[j];
                    if (rival.Known && rival.SeenAt == tick &&
                        MatchMath.Length(q.X - rival.X, q.Y - rival.Y) <= 3000) marked = true;
                }
            }
            if (!marked) return false;
            Move(p, x, y, 150 + 3 * p.Skill(OffTheBall));
            return true;
        }

        private static void Attack(MatchPlayer p, DecisionRole role, TeamPlan plan, int tick,
            int home, int bx, int by)
        {
            int width = (p.BaseY - Centre) * role.Width / 100 * (50 + plan.Width) / 100;
            int x = home + (bx - Halfway) * 7 / 10 + role.Depth + 70 * (plan.Mentality - 50);
            int y = Centre + width + (by - Centre) / 6;
            int skill = p.Skill(OffTheBall);
            int supportDepth = bx - 6300 - skill * 60;
            if (ScreenBuildUp(p, tick, bx, by))
            {
                // Leicht versetzt als Rückpassoption anbieten und dabei
                // höchstens eine Zweikampfweite vom direkten Torweg bleiben.
                x = Math.Max(4200, supportDepth);
                y = Centre + (by - Centre) * x / bx + Math.Sign(p.BaseY - Centre) * Duels.ChallengeReach;
                Move(p, Depth(p, x), y, 198 + 4 * p.Skill(WorkRate));
                return;
            }
            if (OfferCutback(p, tick, bx, by)) return;
            if (FollowPass(p, role, plan, tick)) return;
            // Laufstart zeitlich staffeln, damit nicht alle Anspielstationen zugleich
            // nach vorne verschwinden. Ein tiefer Mitspieler bietet sich kurz an.
            int phase = (tick / 10 * 7 + p.Index % 11 * 13) % 100;
            bool run = phase < role.Runs && bx > 29000;
            if (run)
            {
                x += 2300 + 270 * skill;
                if (p.Role == 3 && Math.Abs(by - p.BaseY) < 14000)
                {
                    // Hinterlaufen des Flügels auf der ballnahen Seite.
                    x = Math.Max(x, bx + 5200);
                    y = p.BaseY < Centre ? 3600 : 64400;
                }
            }
            else if (Math.Abs(x - bx) < 16000 && Math.Abs(y - by) < 13000)
            {
                x = supportDepth;
                y += y < by ? -5100 : 5100;
            }

            // Vor dem eigenen Strafraum den Ballführenden mit
            // diagonalen Anspielstationen vor dem Ball unterstützen.
            if ((p.Role == 4 || p.Role == 5) && bx < 34000 && Math.Abs(p.BaseY - by) < 21500)
            {
                int side = Math.Sign(p.BaseY - Centre);
                // Im Dreiermittelfeld sichert der zentrale Sechser die
                // beiden etwas höher stehenden Mitspieler ab.
                x = bx + (side == 0 ? 3400 : 6600) + 140 * skill;
                y = by + side * (6200 + plan.Width * 32);
            }

            if (p.Role == 8 && bx > 73500)
            {
                x = Math.Max(x, 91300 + 170 * skill);
                y = Centre + (p.BaseY < Centre ? -5100 : 5100);
            }
            // Einrücken an der Strafraumgrenze. Den ballfernen Flügel nicht
            // gleichzeitig mit dem ballnahen Aussenverteidiger breit halten.
            if (p.Role == 6 && bx > 78000 && Math.Abs(by - p.BaseY) > 30000)
                y = Centre + (p.BaseY < Centre ? -8200 : 8200);

            // Die Innenverteidiger staffeln sich bei eigenem Angriff hinter
            // dem Ball. Der tiefere sichert den zentralen Konterweg ab.
            if ((p.DefRole == 10 || p.DefRole == 11) && bx > Halfway)
            {
                int cover = p.DefRole == 11 ? 39700 : 46400;
                x = Math.Min(x, cover + 80 * (plan.Line - 50));
                y = Centre + (y - Centre) * 3 / 4;
                int first = 11 * (1 - p.Side);
                for (int i = first; i < first + 11; i++)
                {
                    ref var opponent = ref p.Vision.Contacts[i];
                    if (!opponent.Known || Math.Abs(opponent.Y - p.BaseY) > 12000) continue;
                    int depth = Depth(p, opponent.X);
                    if (depth < 16000 || depth > x + 2000) continue;
                    x = depth - 2000;
                    y = (y + opponent.Y) / 2;
                }
            }

            // Wenn ein Gegenspieler die kurze Anspielstation deckt,
            // seitlich aus dem Deckungsschatten lösen.
            if (!run && p.Role >= 3 && p.Role <= 7 && Math.Abs(p.X - p.Vision.Ball.X) < 20000 &&
                Math.Abs(p.Y - by) < 17000)
            {
                int first = 11 * (1 - p.Side), nearest = 5500;
                int away = 0;
                for (int i = first; i < first + 11; i++)
                {
                    ref var marker = ref p.Vision.Contacts[i];
                    if (!marker.Known) continue;
                    int gap = MatchMath.Distance(marker.X, marker.Y, p);
                    if (gap >= nearest) continue;
                    nearest = gap;
                    // Ein bereits freies Ziel auf der anderen Seite des
                    // Gegners darf nicht wieder in seine Deckung zurückrücken.
                    away = y == marker.Y ? Math.Sign(p.Y - marker.Y) : Math.Sign(y - marker.Y);
                }
                y += away * (5500 - nearest);
            }
            int limit = ObservedLine(p);
            int runnerDepth = Depth(p, p.X);
            // Ein bereits gestarteter Tiefenlauf soll die Abwehrlinie
            // durchbrechen können. Ein zu spätes Zuspiel riskiert Abseits.
            int speed = p.VX * p.Direction;
            int headStart = 3600 + 12 * Math.Max(0, speed);
            bool breakAway = run && limit < Length && bx > Halfway && bx < runnerDepth &&
                runnerDepth >= limit - headStart && runnerDepth <= limit + 1850 && speed > 55;
            if (limit < Length && x > limit - 1400)
                x = breakAway ? limit + 4500 : limit - 1300 + 60 * skill;
            x = Math.Clamp(x, 4200, 100500);
            int range = MatchMath.Length(bx - Depth(p, p.X), by - p.Y);
            // Wer sich als kurze Anspielstation anbietet, muss noch zum Ball
            // aufdrehen können. Abseits des Balls zügig in die Ordnung rücken.
            int pace = breakAway ? 255 + 4 * skill : run && range < 20000 ? 150 + 3 * skill :
                range < 16000 ? 82 + plan.Tempo / 2 : 104 + plan.Tempo / 3;
            Move(p, Depth(p, x), Math.Clamp(y, 2300, 65700), pace);
        }

        // Ein sichtbarer Mitspieler auf der Torseite kann die Deckung
        // übernehmen. Der Torhüter sichert unabhängig davon die Torlinie.
        private static bool CoveredByTeammate(MatchPlayer p, in PitchVision.Contact runner, int distance, int tick)
        {
            int first = p.Side * 11;
            for (int i = first + 1; i < first + 11; i++)
            {
                ref var mate = ref p.Vision.Contacts[i];
                if (!mate.Known || mate.SeenAt != tick || Depth(p, mate.X) > Depth(p, runner.X)) continue;
                int dx = mate.X - runner.X, dy = mate.Y - runner.Y;
                int gap = MatchMath.Length(dx, dy);
                if (gap >= distance || gap > 2500) continue;
                // Die Läufe können sich nur kurz kreuzen. Wie beim Laufziel
                // zählt auch hier der erwartete Abstand nach vier Schritten.
                dx += 4 * (mate.VX - runner.VX);
                dy += 4 * (mate.VY - runner.VY);
                if (dx * p.Direction <= 0 && MatchMath.Length(dx, dy) <= 2500) return true;
            }
            return false;
        }

        // Beim zentralen Durchbruch kann der nächste Mitspieler bereits
        // überspielt sein. Von der Torseite aus den Schussweg schliessen,
        // statt dem Verfolger die ganze Strecke bis zum Tor zu überlassen.
        private static bool ScreenBreak(MatchPlayer p, int previousMark, int tick)
        {
            var view = p.Vision;
            if (view.BallAction != MatchAction.Dribble || view.Ball.SeenAt != tick) return false;
            ref var runner = ref view.Contacts[view.Owner];
            int depth = Depth(p, runner.X);
            int lead = depth - Depth(p, p.X);
            if (runner.SeenAt != tick || !PitchVision.CentralBreak(p, runner.X, runner.Y, runner.VX))
                return false;

            // Eine eng bewachte zweite Spitze näher am Tor nicht freigeben.
            if (previousMark >= 0 && previousMark != view.Owner)
            {
                ref var second = ref view.Contacts[previousMark];
                if (second.Known && Depth(p, second.X) < depth &&
                    MatchMath.Distance(second.X, second.Y, p) <= 2500) return false;
            }
            int gap = Math.Clamp(lead, 2000, 6000);
            int x = Depth(p, depth - gap);
            int y = runner.Y + (Centre - runner.Y) * gap / depth;
            // Die Absicherung muss vor dem durchlaufenden Angreifer in
            // Zweikampfweite sein. Auch für die Umkehr gilt der Bremsweg.
            int steps = gap / (-p.Direction * runner.VX);
            if (!CanReach(p, x - p.X, y - p.Y, p.VX, p.VY, Duels.ChallengeReach, steps)) return false;
            int distance = MatchMath.Distance(x, y, p);
            int first = p.Side * 11;
            for (int i = first + 1; i < first + 11; i++)
            {
                ref var mate = ref view.Contacts[i];
                if (!mate.Known || mate.SeenAt != tick) continue;
                // Der erste Verfolger kann den Läufer noch bis zur
                // nächsten Vorlage stellen. Nur frische Sichtungen verwenden.
                int dx = mate.X - runner.X, dy = mate.Y - runner.Y;
                int window = Math.Min(steps, Math.Max(0, Kicking.DribbleTicks - view.BallAge));
                if (CanChallenge(dx, dy, mate.VX - runner.VX, mate.VY - runner.VY, window)) return false;
                if (Depth(p, mate.X) >= depth) continue;
                int other = MatchMath.Length(mate.X - x, mate.Y - y);
                if (other < distance || other == distance && i < p.Index) return false;
            }
            p.Mark = view.Owner;
            Move(p, x, y, 240 + 4 * p.Skill(WorkRate));
            return true;
        }

        // Erst die normale Zonenwahl treffen. Nur eine tatsächlich
        // gesicherte Doppelbesetzung gibt den Weg zum zweiten Läufer frei.
        private static void HandOverMark(MatchPlayer p, int tick, int x, int y, int best, int radius)
        {
            var view = p.Vision;
            if (view.Owner < 0 || view.InHands || view.Ball.SeenAt != tick ||
                view.Contacts[view.Owner].SeenAt != tick) return;
            int current = p.Mark;
            ref var runner = ref view.Contacts[current];
            if (runner.SeenAt != tick) return;

            int first = p.Side * 11, allowance = 0;
            int own = MatchMath.Distance(runner.X, runner.Y, p);
            int later = MatchMath.Length(runner.X - p.X + 4 * (runner.VX - p.VX),
                runner.Y - p.Y + 4 * (runner.VY - p.VY));
            for (int i = first + 1; i < first + 11; i++)
            {
                int familiarity = p.CoordinationWith(i);
                if (familiarity == 0) continue;
                ref var mate = ref view.Contacts[i];
                if (!mate.Known || mate.SeenAt != tick) continue;
                int dx = mate.X - runner.X, dy = mate.Y - runner.Y;
                if (dx * p.Direction > 0) continue;
                int gap = MatchMath.Length(dx, dy);
                if (gap > Duels.ChallengeReach || gap >= own) continue;
                // Beim Kreuzen der Laufwege genügt die momentane Nähe
                // nicht. Auch nach vier Schritten muss der Partner näher
                // und zwischen Angreifer und Tor sein.
                dx += 4 * (mate.VX - runner.VX);
                dy += 4 * (mate.VY - runner.VY);
                if (dx * p.Direction > 0) continue;
                int future = MatchMath.Length(dx, dy);
                if (future > Duels.ChallengeReach || future >= later) continue;
                int advantage = Math.Min(own - gap, later - future);
                allowance = Math.Max(allowance, 2 * advantage * familiarity / 20);
            }
            if (allowance == 0) return;

            // Der Deckungsradius bleibt verbindlich. Ohne frische Sicht
            // auf einen näheren, ungedeckten Läufer bleibt die Zuordnung.
            int limit = Math.Min(radius, best + allowance);
            int rivals = 11 - first;
            for (int i = rivals + 1; i < rivals + 11; i++)
            {
                ref var other = ref view.Contacts[i];
                if (i == current || i == view.Owner || !other.Known || other.SeenAt != tick) continue;
                int zone = MatchMath.Length(Depth(p, other.X) - x, other.Y - y);
                if (zone >= limit) continue;
                int distance = MatchMath.Distance(other.X, other.Y, p);
                if (distance >= own || CoveredByTeammate(p, in other, distance, tick)) continue;
                p.Mark = i;
                limit = zone;
            }
        }

        private static void Defend(MatchPlayer p, DecisionRole role, TeamPlan plan, int previousMark,
            int tick, bool covering)
        {
            int home = Depth(p, p.BaseX);
            int bx = Depth(p, p.Vision.Ball.X), by = p.Vision.Ball.Y;
            // Beim Anlaufen rückt der Block mit dem ersten Verteidiger auf.
            // Nahe am eigenen Tor gibt es dafür weniger Platz.
            int support = (plan.Press - 50) * Math.Clamp((bx - 9000) / 240, 0, 155);
            int line = Math.Clamp(bx * 68 / 100 - 5500 + 130 * (plan.Line - 50) + support, 6400, 49800);
            int x = line + (home - 27000) * 58 / 100 + role.Depth;
            int y = Centre + (p.BaseY - Centre) * role.Width / 125 + (by - Centre) / 3;
            // Bei enger Deckung ist der Bezugspunkt der bereits bezogene
            // Raum am Tor. Sonst zieht die breite Grundformation den
            // Aussenverteidiger zurück zum Eckschützen.
            if (covering)
            {
                x = Depth(p, p.X);
                y = p.Y;
            }
            // Die Deckung wird an der eigenen Zone ausgerichtet. Der aktuelle
            // Gegenspieler behält bei ähnlichem Abstand den Vorrang.
            int best = role.Mark;
            int first = (1 - p.Side) * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var opponent = ref p.Vision.Contacts[i];
                if (!opponent.Known || i == p.Vision.Owner) continue;
                int distance = MatchMath.Length(Depth(p, opponent.X) - x, opponent.Y - y);
                if (covering && (Depth(p, opponent.X) > 16500 || Math.Abs(opponent.Y - Centre) > 20160 ||
                    CoveredByTeammate(p, in opponent, distance, tick))) continue;
                if (i == previousMark) distance -= 1800;
                if (distance >= best) continue;
                best = distance;
                p.Mark = i;
            }

            if (!covering && p.Mark >= 0) HandOverMark(p, tick, x, y, best, role.Mark);

            bool tracking = false;
            int runnerPace = 0;
            if (p.Mark >= 0)
            {
                ref var runner = ref p.Vision.Contacts[p.Mark];
                // Bei der Hereingabe torseitig an die Schulter auf der
                // Ballseite rücken. Am kurzen Pfosten würde ein Schritt
                // zur Mitte dem Angreifer den Weg zur Flanke öffnen.
                int gap = covering ? 1450 - 40 * p.Skill(Marking) : 2500 - 90 * p.Skill(Marking);
                int offset = covering ? 850 - 25 * p.Skill(Positioning) : 1800 - 75 * p.Skill(Positioning);
                // Während der Flanke soll der Zielpunkt innerhalb der
                // Kopfballreichweite liegen, ohne die Körper zu überlagern.
                bool cross = covering && p.Vision.BallAction == MatchAction.Cross;
                if (cross)
                {
                    gap = 850 - 12 * p.Skill(Marking);
                    offset = 510 - 10 * p.Skill(Positioning);
                }
                int steps = 4;
                if (cross && runner.SeenAt == tick &&
                    MatchMath.Distance(runner.X, runner.Y, p) <= Duels.FirstHeaderRange)
                {
                    // Wer schon Schulter an Schulter mitläuft, soll vor dem
                    // nächsten Blick nicht am alten Schulterpunkt anhalten.
                    int along = p.VX * runner.VX + p.VY * runner.VY;
                    int across = p.VX * runner.VY - p.VY * runner.VX;
                    if (along > 0 && along >= Math.Abs(across))
                    {
                        runnerPace = Math.Min(Motion.SpeedLimit(p), MatchMath.Length(runner.VX, runner.VY));
                        // Der Bremsweg v²/(2a) entspricht bei gleichem Tempo
                        // v/(2a) Schritten. Nur so weit vorausschauen wie
                        // bei der Fortschreibung einer Sichtung.
                        int brakeSteps = runnerPace / (2 * Motion.BrakingLimit(p));
                        steps = Math.Min(3 + p.Skill(Anticipation), p.Reaction + brakeSteps);
                    }
                }
                x = Depth(p, runner.X + steps * runner.VX) - gap;
                y = runner.Y + steps * runner.VY + Math.Sign((covering ? by : Centre) - runner.Y) * offset;
                // Ein startender Stürmer kann die Abwehrlinie durchbrechen,
                // während der andere Innenverteidiger den Passgeber anläuft.
                if (p.DefRole == 10 || p.DefRole == 11)
                {
                    int closing = Math.Max(0, -p.Direction * runner.VX);
                    // Beim direkten Decken der Flanke ist der Lauf bereits
                    // berücksichtigt. Kein zweites Zurückfallen zur Linie.
                    if (!cross) x -= 6 * closing;
                    tracking = closing > 90 || x < Depth(p, p.X) - 2500;
                    if (!cross && x > line + 3100) x = line + 3100 + (x - line - 3100) / 3;
                }
            }
            else if (p.DefRole == 11)
            {
                // Wer die Abwehr organisiert, schliesst den Raum hinter dem vom
                // Ball angezogenen Mitspieler. Kein Blick auf dessen Laufziel.
                int firstMate = p.Side * 11;
                for (int i = firstMate; i < firstMate + 11; i++)
                {
                    ref var mate = ref p.Vision.Contacts[i];
                    if (!mate.Known || Depth(p, mate.X) < line + 2000 ||
                        MatchMath.Length(mate.X - p.Vision.Ball.X, mate.Y - by) > 8000) continue;
                    y += Math.Clamp(mate.Y - y, -9000, 9000) * p.Skill(Leadership) / 40;
                    break;
                }
            }
            else if (p.DefRole == 13)
            {
                // Abschirmer stellt sich in den Passweg vom Ball ins Zentrum.
                y = Centre + (int)((long)(by - Centre) * Math.Min(x, bx) / Math.Max(1000, bx));
            }
            int range = MatchMath.Length(bx - Depth(p, p.X), by - p.Y);
            int pace = range > 19000 ? 105 + plan.Press / 3 :
                p.Mark >= 0 ? 120 + plan.Press / 2 : 88 + plan.Press / 2;
            if (tracking) pace = 198 + 4 * p.Skill(WorkRate);
            pace = Math.Max(pace, runnerPace);
            Move(p, Depth(p, Math.Clamp(x, 1500, 92500)), Math.Clamp(y, 2000, 66000), pace);
        }
    }
}
