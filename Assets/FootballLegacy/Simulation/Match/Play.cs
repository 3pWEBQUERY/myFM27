using System;
using static FootballLegacy.Simulation.MatchAction;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        // Körpernaher Fusskontakt ohne zusätzlichen Ausfallschritt, in mm.
        private const int CloseContact = 320;
        private bool caught;
        private int clearanceTick = -1;
        private int offsideMask;
        private readonly int[] nextTouch = new int[22];
        private Restart lastRestart;
        private int lastRelease = -1;
        // Eine Abwehr ist noch kein kontrollierter Besitzwechsel.
        private int attempt = -1, shooter = -1, keeperContact = -1;

        internal int OffsideLine(int side)
        {
            int furthest = 0, second = 0;
            for (int i = (1 - side) * 11; i < (2 - side) * 11; i++)
            {
                var p = Players[i]; if (!p.Active) continue;
                int x = Depth(side, p.X);
                if (x > furthest) { second = furthest; furthest = x; }
                else if (x > second) second = x;
            }
            return Depth(side, Math.Max(52500, Math.Max(second, Depth(side, Ball.X))));
        }

        internal void MarkOffside(MatchPlayer sender, Restart restart)
        {
            offsideMask = 0;
            if (restart == Restart.ThrowIn || restart == Restart.Corner || restart == Restart.GoalKick) return;
            int line = OffsideLine(sender.Side);
            for (int i = sender.Side * 11; i < (sender.Side + 1) * 11; i++)
                if (i != sender.Index && Players[i].Active && (Players[i].X - line) * sender.Direction > 0)
                    offsideMask |= 1 << i;
        }

        internal int Pressure(MatchPlayer p)
        {
            int nearest = 6000;
            for (int i = (1 - p.Side) * 11; i < (2 - p.Side) * 11; i++)
            {
                var q = Players[i];
                if (q.Active && Math.Abs(q.X - p.X) < nearest && Math.Abs(q.Y - p.Y) < nearest)
                    nearest = Math.Min(nearest, MatchMath.Distance(p.X, p.Y, q));
            }
            // Das fremde Publikum stört konzentrierte und nervenstarke
            // Spieler weniger. Auf neutralem Platz fehlt dieser Einfluss.
            int environment = 0;
            if (!setup.Neutral && p.Side == 1)
            {
                int composure = p.Skill(p.Keeper ? PlayerAttribute.Concentration : PlayerAttribute.Composure);
                int noise = pressureFromCrowd * (27 - composure) / 8;
                // In den letzten 20 Metern nimmt der Lärm der Tribüne
                // hinter dem Tor bis zur Grundlinie um höchstens 40 % zu.
                int distance = Math.Min(p.X, MatchMath.LengthMm - p.X);
                noise += noise * Math.Clamp(20000 - distance, 0, 20000) / 50000;
                environment = noise + (setup.Surface == PitchSurface.Dry ? 0 : 6);
            }
            return Math.Clamp((6000 - nearest) / 60 + environment, 0, 100);
        }

        private bool Settle(MatchPlayer p, int gap)
        {
            if (p.Action is Shoot or Clear or Cross || Depth(p.Side, p.X) > 73000) return false;
            var plan = plans[p.Side];
            int time = 65 - plan.Tempo / 2 + (plan.TimeWasting - 50) / 2;
            time += DecisionEngine.TempoAdjustment(p, Tick, plan);
            if (Tick - controlSince >= time || ObservedPressure(p)) return false;
            // Nach einer langen Vorbereitung den nächsten offenen Lauf
            // früher bedienen. Annahme, Abseits und Passsperre gelten weiter.
            if (p.Action is Lead or Through && Tick - controlSince < MatchMath.Hertz &&
                DecisionEngine.EarlyRun(p, Tick, plan)) return false;
            if (p.Layoff.HasValue && DecisionEngine.ReadyForReturn(p, Tick, plan)) return false;
            // Ohne direkten Gegner den Ball im eigenen Lauf halten. Ein
            // nahender Gegner beendet die Vorbereitung beim nächsten Kontakt.
            int dx = p.AimX - p.X, dy = p.AimY - p.Y;
            int distance = Math.Max(1, MatchMath.Length(dx, dy));
            int pace = Math.Min(105, distance / 8);
            p.Speed = pace;
            if (gap > 250 || MatchMath.Length(Ball.VX, Ball.VY) < pace)
            {
                int step = 560 + 10 * p.Skill(PlayerAttribute.FirstTouch);
                int targetX = p.X + dx * step / distance, targetY = p.Y + dy * step / distance;
                Ball.VX = (targetX - Ball.X) / 5;
                Ball.VY = (targetY - Ball.Y) / 5;
                Ball.Age = 0;
                Ball.Action = Hold;
                Log(p, EventKind.Touch, true);
            }
            ready = Tick + 5;
            return true;
        }

        // Bei der Vorbereitung zählt nur die eigene Beobachtung. Bei der
        // Ausführung wirken weiterhin der tatsächliche Druck und die Kulisse.
        private bool ObservedPressure(MatchPlayer p)
        {
            bool anticipate = Depth(p.Side, p.X) < 35000 && p.Receiver >= 0 &&
                p.Action is MatchAction.Foot or Lead;
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
            {
                // Beim letzten Kontrollkontakt sieht der Spieler einen
                // nahen Gegner vor sich auch zwischen zwei Rundblicken.
                var rival = Players[i];
                if (!rival.Active) continue;
                int xNow = rival.X - p.X, yNow = rival.Y - p.Y;
                bool visible = PitchVision.Visible(p, rival.X, rival.Y);
                if (visible && Math.Abs(xNow) < 4021 && Math.Abs(yNow) < 4021 &&
                    xNow * xNow + yNow * yNow < 4021 * 4021) return true;

                ref var q = ref p.Vision.Contacts[i];
                int age = Tick - q.SeenAt;
                if (!q.Known || age < 0 || age > 14) continue;
                var (dx, dy) = q.RelativeTo(p, age);
                if (Math.Abs(dx) > 10000 || Math.Abs(dy) > 10000) continue;
                if (!visible)
                {
                    // Am Blickfeldrand kann die erwartete Körpermitte
                    // bereits sichtbar sein, der hintere Rand aber noch
                    // verdeckt. Erst eine freie Körperbreite gibt Entwarnung.
                    int backX = p.X + dx - p.LookX * Motion.BodyRadius / 1000;
                    int backY = p.Y + dy - p.LookY * Motion.BodyRadius / 1000;
                    if (PitchVision.Visible(p, backX, backY)) continue;
                    if (dx * dx + dy * dy < 4021 * 4021) return true;
                }
                if (!anticipate) continue;

                // Zwei gegeneinander sprintende Spieler können am Ende
                // der Vorausschau bereits wieder weit auseinander liegen.
                // Den nächsten gemeinsamen Schritt im Zeitfenster prüfen.
                int vx = q.VX - p.VX, vy = q.VY - p.VY;
                int closing = -(dx * vx + dy * vy);
                if (closing <= 0) continue;
                int speed2 = vx * vx + vy * vy;
                int step = Math.Clamp((closing + speed2 / 2) / speed2, 1, 14);
                int x = dx + step * vx, y = dy + step * vy;
                if (x * x + y * y < 4200 * 4200) return true;
            }
            return false;
        }

        private void Play(MatchPlayer p)
        {
            int gap = MatchMath.Distance(Ball.X, Ball.Y, p);
            if (!caught && gap > 1250) { owner = -1; return; }
            if (!caught && !p.Keeper && Settle(p, gap)) return;
            if (!caught && p.Action is MatchAction.Foot or Lead or Switch && Tick - controlSince < 16)
            {
                int dx = p.AimX - p.X, dy = p.AimY - p.Y;
                int alignment = (p.FacingX * dx + p.FacingY * dy) / Math.Max(1, MatchMath.Length(dx, dy));
                // Die Drehung und der Schritt auf das Standbein kosten Zeit,
                // besonders wenn ein Gegner den Passgeber direkt bedrängt.
                if (alignment < 810 && Pressure(p) > 60)
                {
                    int skill = p.Skill(p.Keeper ? PlayerAttribute.Footwork : PlayerAttribute.Technique);
                    ready = Tick + Math.Clamp((1000 - alignment) / 170 + (20 - skill) / 4, 6, 10);
                    return;
                }
            }
            if (p.Action == Shoot && !Motion.OpenForShot(p))
            {
                p.TargetX = Depth(p.Side, 105000); p.TargetY = 34000;
                p.Speed = 40;
                return;
            }
            if (!caught && p.Action == Shoot)
            {
                if (PrepareShootingLeg(p)) return;
                if (CheckShotAfterDribble(p))
                {
                    // Der nächste Blick geschieht zum normalen Entscheidungszeitpunkt.
                    // Die Vorlage kann der Gegner bereits vorher abfangen.
                    p.Vision.CheckLaneAtNextLook(p);
                    Send(p, Dribble, p.AimX, p.AimY, Restart.None);
                    return;
                }
            }
            if (caught)
            {
                if (p.Action == Dribble || p.Action == Hold)
                {
                    p.Action = Clear;
                    p.AimX = Depth(p.Side, 57500);
                    p.AimY = p.Y < 34000 ? 12000 : 56000;
                }
                Ball.X = p.X; Ball.Y = p.Y;
                if (p.Action == Lead) Ball.Z = p.Profile.HeightCm * 10 - 200;
                else Ball.Z = 110;
            }
            if (p.Receiver >= 0 && p.Action is MatchAction.Foot or Lead or Through or Switch)
            {
                TrackReceiver(p, Players[p.Receiver]);
                // Bei einem direkten Zuspiel den Fuss zurückziehen und
                // neu entscheiden, wenn der Passweg gerade zugelaufen ist.
                // Hohe Verlagerungen können die Linie überspielen.
                // Steilpässe hinter die Abwehr riskieren bewusst eine Lücke.
                int patience = Depth(p.Side, p.X) < 30000 ? 16 : 48;
                if (p.Action is MatchAction.Foot or Lead && !caught && Tick - controlSince < patience &&
                    Tick < p.NextThink && BlockedPass(p, out bool checkBehind))
                {
                    // Der Spieler darf erst beim nächsten regulären Blick
                    // prüfen, ob der verdeckte Gegner noch im Weg steht.
                    if (checkBehind) p.Vision.CheckLaneAtNextLook(p);
                    ready = p.NextThink;
                    blockedPassUntil = Math.Min(ready, controlSince + patience);
                    return;
                }
            }
            Send(p, p.Action, p.AimX, p.AimY, Restart.None);
        }

        // Nach einem Schulterblick im Lauf erst das Ziel neu prüfen,
        // sofern dafür Zeit bleibt. Bei einer Direktabnahme oder einem
        // Abschluss aus kurzer Distanz kann die Gelegenheit sofort vergehen.
        private bool CheckShotAfterDribble(MatchPlayer p)
        {
            if (p.Keeper || p.NextThink <= Tick || p.Vision.Owner != p.Index ||
                Ball.Action != Dribble || Ball.LastTouch != p.Index || Ball.Z >= Kicking.LowShotLimit ||
                p.VX * p.Direction <= 45 || PitchVision.Visible(p, p.AimX, p.AimY) ||
                PitchVision.Visible(p, p.AimX, MatchMath.WidthMm - p.AimY) ||
                MatchMath.Distance(p.AimX, MatchMath.WidthMm / 2, p) <= 13500 ||
                DecisionEngine.Urgency(score(p.Side), TacticalTick) > 0)
                return false;

            // Die zuletzt erkannten Gegenspieler können die Vorlage
            // bis zum nächsten Blick erreichen. Keine neuen Sichtdaten.
            int horizon = 3 + p.Skill(PlayerAttribute.Anticipation);
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
            {
                ref var q = ref p.Vision.Contacts[i];
                if (!q.Known) continue;
                int wait = Math.Min(MatchMath.Hertz, p.NextThink - Tick);
                for (int t = 0; t <= wait; t++)
                {
                    var (x, y) = q.RelativeTo(p, Math.Min(horizon, Tick + t - q.SeenAt));
                    int rx = x - p.VX * t, ry = y - p.VY * t;
                    if ((long)rx * rx + (long)ry * ry <= Duels.ChallengeReach * Duels.ChallengeReach)
                        return false;
                }
            }
            return true;
        }

        // Ein flacher Schuss von hinter dem Standbein würde durch den
        // eigenen Körper laufen. Den Ball seitlich vorlegen und die Lage
        // beim nächsten Kontakt neu prüfen. Der Ball bleibt angreifbar.
        private bool PrepareShootingLeg(MatchPlayer p)
        {
            int dx = p.AimX - Ball.X, dy = p.AimY - Ball.Y;
            int length = MatchMath.Length(dx, dy);
            if (length == 0 || Ball.Z >= Kicking.LowShotLimit) return false;
            int x = Ball.X - p.X, y = Ball.Y - p.Y;
            // Innerhalb der eigenen Standfläche genügt das Umsetzen
            // des Standbeins. Es gibt keine vorgelagerte Flugstrecke.
            if (x * x + y * y < GroundBlockRadius * GroundBlockRadius) return false;
            var (behind, across) = Kicking.Stance(p, Ball, dx, dy, length);
            if (behind <= Kicking.StandTolerance || Math.Abs(across) >= GroundBlockRadius) return false;

            int side = across == 0
                ? (p.Profile.StrongFoot == FootballLegacy.Simulation.Foot.Left ? -1 : 1)
                : Math.Sign(across);
            int steps = 7 - p.Skill(PlayerAttribute.FirstTouch) / 6;
            int roll = side * ((510 - Math.Abs(across)) / steps + 10);
            // Die seitliche Bewegung allein liesse einen weit hinter
            // dem Schützen rollenden Ball auch beim nächsten Schritt zurück.
            int forward = (behind - Kicking.StandTolerance) / steps;
            Ball.VX = p.VX + (dx * forward - dy * roll) / length;
            Ball.VY = p.VY + (dy * forward + dx * roll) / length;
            Ball.Spin = Ball.Age = 0;
            Ball.Action = Hold;
            ready = Tick + steps;
            Log(p, EventKind.Touch, true);
            return true;
        }

        internal bool BlockedPass(MatchPlayer p) => BlockedPass(p, out _);

        internal bool BlockedPass(MatchPlayer p, out bool checkBehind)
        {
            checkBehind = false;
            int dx = p.AimX - Ball.X, dy = p.AimY - Ball.Y;
            int length = MatchMath.Length(dx, dy);
            if (length < 2500) return false;
            bool blind = !PitchVision.Visible(p, p.AimX, p.AimY);
            bool visibleBlock = false;
            int flight = Kicking.FlightSteps(length, Kicking.PassSpeed(p, length, p.Action, setup.Surface));
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
            {
                var q = Players[i];
                if (!q.Active) continue;
                if (!PitchVision.Visible(p, q.X, q.Y))
                {
                    if (blind && RememberedPressure(p, i, dx, dy, length))
                    {
                        checkBehind = true;
                        return true;
                    }
                    continue;
                }
                int x = q.X - Ball.X, y = q.Y - Ball.Y;
                int along = (int)(((long)x * dx + (long)y * dy) / length);
                if (along < 100) continue;
                // Auch ein Gegner hinter dem Ziel kann dem Pass entgegenlaufen.
                // Nur bis zur Ankunft des Balls vorausblicken und erst dann
                // entscheiden, ob der Gegner zu weit hinter dem Empfänger ist.
                int time = Math.Min(12, Math.Min(along, length) * flight / length);
                x += time * q.VX;
                y += time * q.VY;
                long projected = (long)x * dx + (long)y * dy;
                if (projected < 0 || projected > (long)(length + 1550) * length) continue;
                if (Math.Abs((long)x * dy - (long)y * dx) >= (1450L + time * 120) * length) continue;
                if (!blind) return true;
                // Auch bei sichtbarer Blockade kann eine weitere Gefahr
                // ausser Sicht einen Kontrollblick erfordern.
                visibleBlock = true;
            }
            return visibleBlock;
        }

        // Ausser Sicht reicht die Erinnerung nur für einen möglichen
        // Zugriff unmittelbar am Ball, nicht für den ganzen Passweg.
        private bool RememberedPressure(MatchPlayer p, int index, int dx, int dy, int length)
        {
            ref var contact = ref p.Vision.Contacts[index];
            int age = Tick - contact.SeenAt;
            if (!contact.Known || age < 0 || age > 14) return false;
            int steps = Math.Min(age, 3 + p.Skill(PlayerAttribute.Anticipation));
            var (rx, ry) = contact.RelativeTo(p, steps);
            // Ist die vermutete Stelle sichtbar und leer, gilt der neue Blick.
            if (PitchVision.Visible(p, p.X + rx, p.Y + ry)) return false;
            int x = p.X + rx - Ball.X, y = p.Y + ry - Ball.Y;
            long along = (long)x * dx + (long)y * dy;
            return along > 0 && along <= 2500L * length &&
                Math.Abs((long)x * dy - (long)y * dx) < 1120L * length;
        }

        // Beim letzten Schritt bleibt die Passentscheidung bestehen. Nur die
        // Bewegung des noch sichtbaren Adressaten kann die Richtung korrigieren.
        private static void TrackReceiver(MatchPlayer passer, MatchPlayer runner)
        {
            if (!runner.Active || !passer.Vision.Contacts[runner.Index].Known ||
                !PitchVision.Visible(passer, runner.X, runner.Y)) return;
            int distance = MatchMath.Distance(passer.X, passer.Y, runner);
            int steps = Math.Clamp(distance / (460 + distance / 52), 2, 17);
            // Wie bei der Entscheidung zuerst die Reaktionszeit, danach
            // den Bremsweg bis zur Ballannahme berücksichtigen.
            if (passer.Action == MatchAction.Foot)
                steps = Math.Min(9 + MatchMath.Length(runner.VX, runner.VY) / 40, steps);
            int x = runner.X + runner.VX * steps, y = runner.Y + runner.VY * steps;
            if (passer.Action == Through)
                x += passer.Direction * 3800;
            // Mit gesetztem Standbein ist keine beliebige Richtungsänderung möglich.
            int limit = Math.Min(4200, distance / 3);
            passer.AimX = Math.Clamp(passer.AimX + Math.Clamp(x - passer.AimX, -limit, limit), 0, 105000);
            passer.AimY = Math.Clamp(passer.AimY + Math.Clamp(y - passer.AimY, -limit, limit), 0, 68000);
        }

        private void Send(MatchPlayer p, MatchAction action, int tx, int ty, Restart restart)
        {
            p.Action = action; p.AimX = tx; p.AimY = ty;
            var shot = Kicking.Kick(Ball, p, action, tx, ty, Pressure(p), setup.Surface, setup.Rain, restart, random);
            p.Attack.Record(p, Tick, controlSince, restart, shot);
            Ball.Age = 0; Ball.LastTouch = p.Index; Ball.Action = action;
            caught = false;
            if (action == Dribble || action == Hold)
            {
                Log(p, EventKind.Touch, true);
                ready = Tick + (action == Dribble ? Kicking.DribbleTicks : 8);
                return;
            }
            StartCombination(p, action, restart);
            ResolveFlight(-1, false);
            MarkOffside(p, restart);
            lastRelease = p.Index;
            lastRestart = restart;
            int xg = 0;
            if (action == Shoot)
            {
                // Auch bei einem Block im selben Schritt ist der Abschluss erfolgt.
                advantageUntil = 0;
                attempt = shotIndex = events.Count; shooter = p.Index;
                keeperContact = -1;
                xg = ExpectedGoals(105000 - Depth(p.Side, Ball.X), Math.Abs(Ball.Y - 34000),
                    Pressure(p), shot, restart);
                var t = totals[p.Side];
                t.Shots++; t.XgMilli += xg;
                if (InBox(p.Side, Ball.X, Ball.Y)) t.BoxShots++;
                if (restart == Restart.Penalty) t.Penalties++;
            }
            else
            {
                advantagePass = Tick < advantageUntil;
                passIndex = events.Count;
                totals[p.Side].Passes++;
                attackPasses++;
            }
            events.Add(new MatchEvent(Tick, p, action == Shoot ? EventKind.Shot : EventKind.Pass, false,
                Ball.X, Ball.Y, tx, ty, p.Receiver < 0 ? 0 : Players[p.Receiver].PersonId, action, shot, restart, xg));
            owner = -1;
        }

        // xG ist eine Schätzung vor der Ausführung. Sie beeinflusst den Ballflug nie.
        internal static int ExpectedGoals(int depth, int lateral, int pressure, ShotKind shot, Restart restart)
        {
            if (restart == Restart.Penalty) return 770;
            int distance = MatchMath.Length(depth, lateral) / 100;
            int baseRate = 6600000 / (9000 + distance * distance);
            int angle = 1000 * Math.Max(1000, depth) / (Math.Max(1000, depth) + lateral);
            return Math.Clamp(baseRate * angle / 1000 * (200 - pressure) / 200 * (shot == ShotKind.Header ? 70 : 100) / 100, 1, 900);
        }

        private void ResolveFlight(int receiver, bool onTarget)
        {
            int index = passIndex >= 0 ? passIndex : shotIndex;
            if (index < 0) return;
            var e = events[index]; var t = totals[e.Side];
            bool success = passIndex >= 0 ? receiver >= 0 && receiver / 11 == e.Side && Players[receiver].PersonId != e.PlayerId : onTarget;
            if (passIndex >= 0)
            {
                if (success) t.Completed++;
                int length = MatchMath.Length(Ball.X - e.X, Ball.Y - e.Y);
                if (length < 15000) t.ShortPasses++; else if (length < 30000) t.MediumPasses++; else t.LongPasses++;
                if (success && Depth(e.Side, Ball.X) - Depth(e.Side, e.X) >= 10000) t.ProgressivePasses++;
            }
            else if (onTarget) t.OnTarget++;
            events[index] = new MatchEvent(e.Tick, Players[lastRelease], e.Kind, success, e.X, e.Y, Ball.X, Ball.Y,
                receiver < 0 ? 0 : Players[receiver].PersonId, e.Action, e.Shot, e.Restart, e.XgMilli);
            passIndex = shotIndex = -1;
        }

        internal void Take(MatchPlayer p, bool hands = false, bool airborne = false)
        {
            bool offside = (offsideMask & (1 << p.Index)) != 0;
            if (Tick < advantageUntil)
            {
                if (AdvantagePending && (p.Side != advantageSide || offside))
                {
                    RecallAdvantage();
                    return;
                }
                // Erst die regelkonforme Annahme macht den Raumgewinn
                // wirksam, auch wenn der Empfänger gleich danach umkehrt.
                advantagePass = false;
                if (!AdvantagePending) advantageUntil = 0;
            }
            if (offside)
            {
                totals[p.Side].Offsides++;
                Log(p, EventKind.Offside, false);
                Stop(1 - p.Side, Restart.IndirectFreeKick, p.X, p.Y);
                return;
            }
            if (lastRelease == p.Index && lastRestart != Restart.None && Ball.LastTouch == p.Index)
            {
                Stop(1 - p.Side, Restart.IndirectFreeKick, p.X, p.Y);
                return;
            }
            ReceiveCombination(p);
            ResolveFlight(p.Index, false);
            attempt = shooter = -1;
            offsideMask = 0; lastRestart = Restart.None; lastRelease = -1;
            bool interception = p.Side != team;
            if (interception)
            {
                team = p.Side; attackStart = Tick; attackPasses = 0; attackZone = AttackZone(Ball.Y);
                buildRestart = Restart.None;
                if (Depth(p.Side, p.X) > 70000) totals[team].HighRecoveries++;
                Log(p, EventKind.Recovery, true);
            }
            owner = p.Index; Ball.LastTouch = owner; Ball.Spin = 0;
            blockedPassUntil = 0;
            controlSince = Tick; p.NextThink = Tick; caught = hands;
            clearanceTick = -1;
            bool retreating = p.FacingX * p.Direction < -220 || p.VX * p.Direction < -90;
            Motion.Receive(p, Ball);
            if (hands) { Ball.VX = Ball.VY = Ball.VZ = 0; }
            if (airborne && !p.Keeper)
            {
                int distance = 105000 - Depth(p.Side, p.X);
                // Ohne Anlauf und bei fallenden Flanken zählt der Zeitpunkt des Absprungs.
                int lateral = Math.Abs(p.Y - 34000);
                int technique = p.Skill(PlayerAttribute.Heading);
                // Ein weit seitlich erreichter Kopfball lässt sich nur
                // schwer zum Tor umlenken. Bei körpernahem Kontakt bleibt
                // der normale Abschluss aus der Luft möglich.
                int stretch = Math.Max(0, MatchMath.Distance(Ball.X, Ball.Y, p) - 450);
                int difficulty = stretch * (30 - technique) / 500;
                bool header = distance < 15500 && lateral < 13000 &&
                    random.NextInt(0, 100) < 77 + 2 * technique - Pressure(p) / 4 - lateral / 500 - difficulty;
                // Im Angriffsdrittel kann der Spieler einen erreichbaren
                // Ball ablegen. Bei voller Streckung bleibt nur das Klären.
                if (!header && distance <= 35000 && stretch <= 300 &&
                    DecisionEngine.HeaderLayoff(p, Players, Tick, out int runner, out int x, out int y))
                {
                    p.Receiver = runner;
                    Send(p, Lead, x, y, Restart.None);
                    return;
                }
                int aimX = header ? 105000 : Math.Min(105000, Depth(p.Side, p.X) + 18000);
                int aimY = header ? 34000 + random.NextInt(-2100, 2101) : p.Y < 34000 ? 4800 : 63200;
                // Bei einer Hereingabe im Rückwärtslauf kann der Verteidiger
                // den Ball neben dem eigenen Pfosten über die Linie lenken.
                // Eine schnelle gegnerische Kopfballverlängerung oder ein
                // abgefälschter Befreiungsschlag kann dieselbe Gefahr erzeugen.
                // Massgeblich ist die Bewegung zum eigenen Tor.
                bool incoming = Ball.Action == Clear && Ball.VX * p.Direction < -180;
                if (distance > 88000 && lateral > 2800 && (Ball.Action is Cross or Switch || incoming) &&
                    (retreating || ContestedHeader(p)))
                {
                    aimX = 0;
                    // Auch unmittelbar vor der Linie ausserhalb des
                    // Pfostens zielen. Die Ausführung kann misslingen.
                    int width = Math.Max(4500, lateral + 105000 - distance);
                    aimY = Math.Clamp(34000 + Math.Sign(p.Y - 34000) * width, 1200, 66800);
                }
                Send(p, header ? Shoot : Clear, Depth(p.Side, aimX), aimY, Restart.None);
                return;
            }
            // Bis zur Entscheidung über eine Direktklärung bleibt die
            // Flugzeit für den Abgleich mit der letzten Beobachtung erhalten.
            // Bei einer flachen Hereingabe im Rückwärtslauf lässt sich
            // der Ball vor dem nahen Pfosten direkt nach aussen ablenken.
            // Der tatsächliche Austritt entscheidet über die Spielfortsetzung.
            if (!hands && !p.Keeper && retreating && Depth(p.Side, p.X) < 11200 &&
                Math.Abs(p.Y - 34000) > 3800 && Ball.VX * p.Direction < -180 &&
                Ball.Action is Cross or Switch or Lead or Through or MatchAction.Foot && PreparedToClear(p))
            {
                int width = p.Y - 34000;
                int wide = Math.Clamp(p.Y + Math.Sign(width) * (4500 + Depth(p.Side, p.X)), 1000, 67000);
                Send(p, Clear, Depth(p.Side, 0), wide, Restart.None);
                return;
            }
            if (interception && !hands && !p.Keeper && ClearFirstTouch(p)) return;
            Ball.Age = 0;
            int touch = p.Skill(p.Keeper ? PlayerAttribute.Footwork : PlayerAttribute.FirstTouch);
            int divisor = 8 + touch;
            // Die Annahme nimmt das Tempo des Spielers mit. Der erste Kontakt
            // führt den freien Ball in den Lauf und lässt einen Restimpuls.
            int cushion = 10 + touch / 2;
            Ball.VX = p.VX + (Ball.VX - p.VX) / divisor + (p.X - Ball.X) / cushion;
            Ball.VY = p.VY + (Ball.VY - p.VY) / divisor + (p.Y - Ball.Y) / cushion;
            if (!hands) Cushion(p, touch);
            // Vor der Grundlinie muss der erste Kontakt gegen die Laufrichtung
            // bremsen, sonst läuft der Ball noch vor dem nächsten Schritt ins Aus.
            int cushionLimit = 120 + touch * 5;
            if (Ball.X < 4100 || Ball.X > 100900)
            {
                int side = Ball.X < 4100 ? -1 : 1;
                int space = side < 0 ? Ball.X : 105000 - Ball.X;
                int pace = side * p.VX;
                int difficulty = (pace - 180) * 2 + Math.Max(0, MatchMath.Distance(Ball.X, Ball.Y, p) - 800) / 2;
                if (difficulty <= 0 || random.NextInt(0, 1000) + touch * 14 >= difficulty)
                    Ball.VX = side * Math.Min(side * Ball.VX, Math.Min(cushionLimit, space / 12));
            }
            Ball.VZ = 0; Ball.Z = 110; Ball.Action = Hold;
            int waitForControl = 15 - touch / 3 + (50 - plans[p.Side].Tempo) / 8;
            if (hands) waitForControl = 22;
            else if (!p.Keeper && PreparedToClear(p))
                waitForControl = Math.Min(waitForControl, ClearanceDelay(touch));
            int spaceAhead = 105000 - Depth(p.Side, p.X);
            if (spaceAhead < 3800 && p.VX * p.Direction > 150)
                waitForControl -= Math.Max(0, touch / 3 + random.NextInt(-4, 4));
            ready = Tick + Math.Clamp(waitForControl, 4, 22);
            duelAfter = Math.Max(duelAfter, Tick + 3);
            Log(p, EventKind.Touch, true);
        }

        // Ein Gegenspieler muss in Reichweite des Kopfballduells
        // sein. Publikumslärm allein erzwingt keine Notabwehr.
        private bool ContestedHeader(MatchPlayer p)
        {
            int first = (1 - p.Side) * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var rival = ref p.Vision.Contacts[i];
                int age = Tick - rival.SeenAt;
                if (!rival.Known || age > 3 + p.Skill(PlayerAttribute.Anticipation)) continue;
                var (dx, dy) = rival.RelativeTo(p, age);
                if ((long)dx * dx + (long)dy * dy <= 1500L * 1500) return true;
            }
            return false;
        }

        // Wie bei der Mitnahme in Cushion zählen die ersten 0,2 Sekunden.
        // Bereits verstrichene Zeit verbraucht einen Teil der Voraussicht.
        private const int ControlTicks = 4;
        private static bool WithinReachDuringControl(int x, int y, int vx, int vy, int remaining)
        {
            if ((long)x * x + (long)y * y <= StandingReach * StandingReach) return true;
            if ((long)x * vx + (long)y * vy >= 0) return false;
            for (int t = 1; t <= Math.Min(ControlTicks, remaining); t++)
            {
                x += vx;
                y += vy;
                if ((long)x * x + (long)y * y <= StandingReach * StandingReach) return true;
            }
            return false;
        }

        // Ein flaches Zuspiel bei engem Gegnerkontakt direkt zur Seite
        // lenken. Die Entscheidung setzt eine Beobachtung dieses Zuspiels
        // voraus. Der letzte Blick lag vor dem aktuellen Physikschritt.
        private bool ClearFirstTouch(MatchPlayer p)
        {
            if (Ball.Z >= 1100 || !InBox(1 - p.Side, Ball.X, Ball.Y) ||
                Ball.Action is not (Cross or Switch or Through or Lead or MatchAction.Foot)) return false;
            var view = p.Vision;
            int age = Tick - view.Ball.SeenAt;
            if (!view.Ball.Known || view.Owner >= 0 || view.AttackingSide != 1 - p.Side ||
                view.BallAction != Ball.Action || age < 0 || age > p.Reaction ||
                view.BallAge + age + 1 != Ball.Age) return false;

            int horizon = 3 + p.Skill(PlayerAttribute.Anticipation);
            int first = (1 - p.Side) * 11;
            for (int i = first; i < first + 11; i++)
            {
                ref var rival = ref view.Contacts[i];
                int elapsed = Tick - rival.SeenAt;
                if (!rival.Known || elapsed < 0 || elapsed > p.Reaction) continue;
                var (x, y) = rival.RelativeTo(p, Math.Min(elapsed, horizon));
                if (!WithinReachDuringControl(x, y, rival.VX - p.VX, rival.VY - p.VY, horizon - elapsed)) continue;

                // Bei einer gestreckten Annahme nicht durch das eigene
                // Standbein spielen. Sonst zur näheren Seitenlinie klären.
                int lateral = Ball.Y - p.Y;
                int flank = Math.Abs(lateral) > Motion.BodyRadius ? Math.Sign(lateral)
                    : Ball.Y == 34000 ? -Math.Sign(y) : Math.Sign(Ball.Y - 34000);
                if (flank == 0) flank = p.Direction;
                int ahead = (Ball.X - p.X) * p.Direction < -Motion.BodyRadius ? 0 : 16000;
                p.Receiver = -1;
                Send(p, Clear, Ball.X + p.Direction * ahead, 34000 + flank * 34000, Restart.None);
                return true;
            }
            return false;
        }

        private static int ClearanceDelay(int touch) => 9 - touch / 4;

        // Beim ersten Blick nach dem Kontakt kann ein zuvor verdeckter
        // Gegner sichtbar werden. Erst jetzt beginnt die Vorbereitung.
        // Eine andere Aktion darf diesen Zeitvorteil nicht übernehmen.
        private void PlanUrgentClearance(MatchPlayer p)
        {
            if (p.Keeper || caught || p.Action != Clear || !ClearancePressure(p, 0)) return;
            int earliest = Tick + ClearanceDelay(p.Skill(PlayerAttribute.FirstTouch));
            if (earliest < ready) clearanceTick = earliest;
        }

        // Vor der Annahme kann die letzte Beobachtung etwas zurückliegen.
        private bool PreparedToClear(MatchPlayer defender) => ClearancePressure(defender, 12);

        private bool ClearancePressure(MatchPlayer defender, int maxAge)
        {
            var sight = defender.Vision;
            if (!InBox(1 - defender.Side, Ball.X, Ball.Y) ||
                !sight.Ball.Known || Tick - sight.Ball.SeenAt > maxAge) return false;
            for (int i = 11 * (1 - defender.Side); i < 11 * (2 - defender.Side); i++)
            {
                ref var opponent = ref sight.Contacts[i];
                if (!opponent.Known || Tick - opponent.SeenAt > maxAge) continue;
                var (x, y) = opponent.RelativeTo(defender, Tick - opponent.SeenAt);
                if (Math.Abs(x) >= 3200 || Math.Abs(y) >= 3200) continue;
                int gap = MatchMath.Length(x, y);
                // In normaler Zweikampfreichweite genügt schon ein stehender Gegner.
                if (gap < 1120 || gap < 3200 && (long)x * (opponent.VX - defender.VX)
                    + (long)y * (opponent.VY - defender.VY) < 0) return true;
            }
            return false;
        }

        private void Cushion(MatchPlayer p, int touch)
        {
            int pace = MatchMath.Length(p.VX, p.VY);
            if (pace > 230 && MatchMath.Distance(p.TargetX, p.TargetY, p) < 1300)
            {
                // Nach einem Sprint fällt das Tempo bis zum zweiten Kontakt.
                // Den Bremsweg des Spielers schon in der ersten Berührung beachten.
                int brake = Math.Min(60 + 3 * touch, (pace - 150) / 2);
                Ball.VX -= p.VX * brake / pace;
                Ball.VY -= p.VY * brake / pace;
            }
            int closest = 3000, dx = 0, dy = 0;
            for (int i = 11 * (1 - p.Side); i < 11 * (2 - p.Side); i++)
            {
                ref var q = ref p.Vision.Contacts[i];
                if (!q.Known || Tick - q.SeenAt > 16) continue;
                // Die letzte Sichtung bis 0,2 s nach der Annahme fortschreiben.
                // X und Y können bereits eine ältere Schätzung enthalten.
                var (rx, ry) = q.RelativeTo(p, Tick - q.SeenAt + ControlTicks);
                int x = ControlTicks * p.VX - rx;
                int y = ControlTicks * p.VY - ry;
                int d = MatchMath.Length(x, y);
                if (d >= closest) continue;
                closest = d; dx = x; dy = y;
            }
            if (closest == 0 || closest > 1600) return;
            // Ball auf die gegnerferne Seite mitnehmen, wenn er dort
            // noch nicht liegt. Die Beobachtung kann bereits veraltet sein.
            // Derselbe Horizont wie für den Gegner. Der Restimpuls nach
            // dem Abbremsen kann den Ball bereits vom Gegner wegtragen
            // oder ihn trotz geschützter Ausgangslage vor dessen Fuss rollen.
            int bx = Ball.X - p.X + ControlTicks * (Ball.VX - p.VX);
            int by = Ball.Y - p.Y + ControlTicks * (Ball.VY - p.VY);
            int gap = (bx * dx + by * dy) / closest;
            int push = Math.Clamp((420 - gap) / 17, 0, 25 + 2 * touch) * (1650 - closest) / 1100;
            Ball.VX += push * dx / closest;
            Ball.VY += push * dy / closest;
        }

        // Beim Abspiel kann ein Verfolger den Ball nicht durch den
        // abschirmenden Körper hindurch annehmen. Abstand zur Strecke
        // vom Spielerzentrum bis zum Ball, begrenzt auf das Innere.
        private bool Shielded(MatchPlayer p)
        {
            var passer = Players[Ball.LastTouch];
            int dx = Ball.X - p.X, dy = Ball.Y - p.Y;
            int px = passer.X - p.X, py = passer.Y - p.Y;
            if (Math.Abs(px) > 1500 || Math.Abs(py) > 1500) return false;
            int dot = dx * px + dy * py, square = dx * dx + dy * dy;
            if (dot <= 0 || dot >= square) return false;
            long cross = dx * py - dy * px;
            return cross * cross < 300L * 300 * square;
        }

        private readonly BallPhysics.Segment[] ballPath = new BallPhysics.Segment[BallPhysics.MaxSegments];

        // Ein Kopf im direkten Flugweg kann vor den Händen am Ball sein.
        // Für einen zusätzlichen Ausfallschritt innerhalb von 50 ms fehlt
        // die Zeit. Weiter entfernte Spieler bleiben für das Luftduell dabei.
        private bool EarlierHeader(MatchPlayer keeper, ReadOnlySpan<BallPhysics.Segment> path)
        {
            var end = new BallPhysics.Segment(Ball, 0, 0);
            foreach (var segment in path)
            {
                segment.Apply(Ball);
                if (!Keeping.CanReach(keeper, Ball, false, segment.Duration, segment.Remaining, out var gloves))
                    continue;

                long first = gloves.Projection;
                int x = 0, y = 0, z = 0;
                foreach (var p in Players)
                {
                    if (p.Keeper || !p.Active || Tick < nextTouch[p.Index] ||
                        p.Index == Ball.LastTouch && Ball.Age < 5) continue;
                    var head = BallPhysics.ClosestPoint(Ball, p, segment.Duration);
                    if (head.Projection <= first || head.Height < 1560 ||
                        Math.Abs(head.DX) > CloseContact || Math.Abs(head.DY) > CloseContact ||
                        head.DX * head.DX + head.DY * head.DY > CloseContact * CloseContact ||
                        head.Height > Duels.HeaderReach(p, Ball.Age, out _)) continue;
                    first = head.Projection;
                    x = p.X + head.DX;
                    y = p.Y + head.DY;
                    z = head.Height;
                }
                if (first == gloves.Projection) break;
                Ball.X = x; Ball.Y = y; Ball.Z = z;
                return true;
            }
            end.Apply(Ball);
            return false;
        }

        private void AdvanceBall()
        {
            if (caught && owner >= 0)
            {
                Ball.X = Players[owner].X; Ball.Y = Players[owner].Y; Ball.Z = 1400;
                return;
            }
            Ball.Age++;
            int fromX = Ball.X, fromY = Ball.Y, fromZ = Ball.Z;
            var exit = BallPhysics.Step(Ball, setup.Surface, ballPath, out int count);
            if (owner >= 0 && MatchMath.Distance(Ball.X, Ball.Y, Players[owner]) > 1450) owner = -1;
            // Ein Ball in Reichweite des Ballführers kann vor dem nächsten
            // Fusskontakt einen anderen Körper treffen. Die Zweikampfpause
            // sperrt nur den aktiven Zugriff. Freie Bälle folgen unten.
            if (owner >= 0 && BlockOnPath(fromX, fromY, fromZ, ballPath.AsSpan(0, count), exclude: owner))
            {
                owner = -1;
                return;
            }
            // Beim Block wechselt die Ballkontrolle nicht. Im eigenen Strafraum
            // darf der Torhüter den unabsichtlich abgefälschten Ball dennoch greifen.
            bool returned = Ball.Action == Clear && reboundAt > 0 && Tick - reboundAt == Ball.Age &&
                InBox(1 - team, Ball.X, Ball.Y);
            int defending = returned ? team : 1 - team;
            if (owner < 0 && Ball.Z < 3350)
            {
                var gk = Players[defending * 11];
                if (gk.Active && (gk.Index != Ball.LastTouch || Ball.Age >= 5) && InBox(1 - defending, Ball.X, Ball.Y) &&
                    Math.Abs(gk.X - Ball.X) < 2500 && Math.Abs(gk.Y - Ball.Y) < 4500)
                {
                    var path = ballPath.AsSpan(0, count);
                    if (Ball.Action == Cross && EarlierHeader(gk, path))
                    {
                        ReceiveBall(defending, MatchMath.Length(Ball.VX, Ball.VY), out _);
                        return;
                    }
                    bool penalty = PenaltyInFlight();
                    if (BlockBeforeSave(fromX, fromY, fromZ, gk, penalty, path)) return;
                    var end = new BallPhysics.Segment(Ball, 0, 0);
                    int spin = Ball.Spin;
                    var save = Keeping.TrySave(gk, Ball, penalty, random, path);
                    if (save != SaveResult.Miss)
                    {
                        bool onTarget = false;
                        // Ein Körperblock beendet die erste Flugstrecke,
                        // aber ohne Ballkontrolle noch nicht den Schuss.
                        // Für den ersten Torwartkontakt zählt die abgelenkte
                        // Flugbahn. Ein späterer Treffer ersetzt die Parade.
                        bool deflectedShot = Ball.Action == Clear && attempt >= 0 &&
                            keeperContact < 0 && events[attempt].Side != gk.Side;
                        if (Ball.Action == Shoot || deflectedShot)
                        {
                            if (deflectedShot) shotIndex = attempt;
                            var goal = gk.Direction > 0 ? BallExit.LeftGoal : BallExit.RightGoal;
                            onTarget = BallPhysics.WouldEnterGoal(end, spin, exit, setup.Surface, goal);
                            // Auch ein Eingriff neben dem Tor bleibt im Verlauf sichtbar.
                            keeperContact = events.Count;
                            Log(gk, EventKind.Save, onTarget);
                        }
                        ResolveFlight(gk.Index, onTarget);
                        Ball.LastTouch = gk.Index;
                        if (save == SaveResult.Caught) Take(gk, true);
                        else
                        {
                            // Nach dem Abwehren beginnt die Wartezeit für den
                            // erneuten Zugriff mit diesem Kontakt von vorn.
                            reboundAt = Tick;
                            Ball.Action = Clear;
                            lastRestart = Restart.None;
                        }
                        return;
                    }
                }
            }
            if (exit != BallExit.None)
            {
                // Hier folgt keine Ballannahme mehr. Auch ein langsamer freier
                // Ball kann vor der Linie noch einen Körper gestreift haben.
                if (owner < 0 && BlockOnPath(fromX, fromY, fromZ, ballPath.AsSpan(0, count))) return;
                Out(exit);
                return;
            }
            int speed = MatchMath.Length(Ball.VX, Ball.VY);
            bool fast = speed > 930 || Ball.Action is Shoot or Cross && speed > 550;
            // Bei einem Aufsprung oder Rahmenkontakt im selben Schritt
            // gehört der abgelenkte Impuls nur zum späteren Teilstück.
            if (owner < 0 && fast && (count > 1
                ? BlockOnPath(fromX, fromY, fromZ, ballPath.AsSpan(0, count))
                : Block(fromX, fromY, fromZ))) return;
            if (owner >= 0 || Ball.Z > 3250) return;
            ReceiveBall(defending, speed, out bool waitingForChest);
            // Ein annehmbarer Ball kann trotzdem am Körper abprallen,
            // wenn ihn niemand unter Kontrolle bringt. Auch im Feld gilt
            // dieselbe Geometrie wie im letzten Schritt vor der Auslinie.
            // Bei einer Direktabgabe setzt Send das Ballalter auf null.
            // Der alte Flugweg gehört dann nicht mehr zum aktuellen Ball.
            // Auch oberhalb der Hüfte bleibt der Körper im Weg, wenn
            // der Spieler eine misslungene Annahme noch nicht korrigieren
            // kann. Beim bewussten Durchlassen zur Brust wartet er dagegen.
            if (!fast && owner < 0 && Ball.Age > 0 && pending == Restart.None && !waitingForChest)
                BlockOnPath(fromX, fromY, fromZ, ballPath.AsSpan(0, count));
        }

        private void ReceiveBall(int defending, int speed, out bool waitingForChest)
        {
            waitingForChest = false;
            MatchPlayer nearest = null, opponent = null;
            int best = 1500, other = 1500;
            for (int i = 0; i < 22; i++)
            {
                var p = Players[i];
                if (!p.Active || Tick < nextTouch[i] || i == Ball.LastTouch && Ball.Age < 5 || Math.Abs(p.X - Ball.X) > 1500 || Math.Abs(p.Y - Ball.Y) > 1500) continue;
                // Im eigenen Strafraum hat der Keeper den hohen Ball bereits
                // verfehlt. Die übrigen Spieler können noch zum Kopfball kommen.
                if (Ball.Z >= 1100 && p.Keeper && p.Side == defending && InBox(1 - defending, Ball.X, Ball.Y)) continue;
                int d = MatchMath.Distance(Ball.X, Ball.Y, p);
                // Nach einem Abspiel reicht ein Ausfallschritt nicht, solange der
                // Ball schneller vom Passgeber wegrollt, als dieser nachsetzt.
                if (passIndex >= 0 && i == lastRelease && i == Ball.LastTouch &&
                    d > CloseContact && Ball.Z == BallPhysics.Radius && Ball.VZ == 0)
                {
                    int dx = Ball.X - p.X, dy = Ball.Y - p.Y;
                    int away = dx * Ball.VX + dy * Ball.VY;
                    if (away > 0 && away > dx * p.VX + dy * p.VY) continue;
                }
                // Auch ein Schuss erfordert Zeit für einen bewussten Schritt
                // zum Ball. Körperblocks und Torwartparaden wurden auf der
                // Flugstrecke bereits unabhängig davon geprüft.
                if (Ball.Action is MatchAction.Foot or Lead or Through or Clear or Switch or Cross ||
                    Ball.Action == Shoot && !p.Keeper)
                {
                    if (Ball.Z < 1100 && Ball.Age <= 4 && Shielded(p)) continue;
                    // Nach einer Ablenkung reicht die Zeit weder für einen
                    // Ausfallschritt noch für einen weiten Sprung zum Kopfball.
                    // Ein körpernaher Kontakt bleibt in beiden Höhen möglich.
                    if (Ball.Age < Math.Max(4, p.Reaction) && speed > 300 &&
                        d > CloseContact + Ball.Age * 42 && (Ball.Age <= 4 || !p.Vision.Ball.Known || p.Vision.Ball.SeenAt <= Tick - Ball.Age))
                        continue;
                    // Solange ein zügiges Zuspiel im Rücken ungesehen bleibt,
                    // kann der Spieler höchstens den nahen Ball berühren.
                    if (speed > 140 &&
                        (Ball.X - p.X) * p.FacingX + (Ball.Y - p.Y) * p.FacingY < -400 * d &&
                        (!p.Vision.Ball.Known || p.Vision.Ball.SeenAt <= Tick - Ball.Age))
                    {
                        if (d > 480) continue;
                        // Ohne Sichtung der neuen Flugbahn kann eine hohe
                        // Klärung im Rücken nur am Körper abprallen.
                        if (Ball.Action == Clear && Ball.Z >= 1560) continue;
                    }
                }
                // Erst prüfen, wer die Ballhöhe erreicht. Sonst verdrängt
                // ein näherer Spieler ohne ausreichende Sprunghöhe den
                // möglichen Kopfball eines Mitspielers und zählt als Gegner.
                if (Ball.Z >= 1100 && Ball.Z > Duels.HeaderReach(p, Ball.Age, out _)) continue;
                if (p.Side == team) { if (d < best) { best = d; nearest = p; } }
                else if (d < other) { other = d; opponent = p; }
            }
            var receiver = best < other ? nearest : opponent;
            if (receiver != null && receiver.Keeper && receiver.Side != team && Ball.Action == Shoot) return;
            if (receiver == null) return;
            int distance = Math.Min(best, other);
            if (Ball.Z >= 1100)
            {
                if (Ball.Action == Shoot && speed > 580 && Ball.Z > receiver.Profile.HeightCm * 10 + 100) return;
                if (distance > Duels.FirstHeaderRange) return;
                // Ein beobachteter Einwurf kann wie eine Verlagerung bis
                // zur Brust sinken. Nur einen Schritt abwarten und danach
                // die Erreichbarkeit für alle Spieler erneut prüfen.
                bool watchedThrow = lastRestart == Restart.ThrowIn && Ball.Action == MatchAction.Foot &&
                    receiver.Side == team && !receiver.Keeper && receiver.Vision.Ball.Known &&
                    receiver.Vision.Ball.SeenAt > Tick - Ball.Age &&
                    Tick - receiver.Vision.Ball.SeenAt <= 3 + receiver.Skill(PlayerAttribute.Anticipation);
                if ((Ball.Action is Switch or Clear || watchedThrow) && Ball.Z >= 1560 && Ball.VZ < 0 &&
                    Ball.Z + Ball.VZ >= 1100 && speed < 750 && Pressure(receiver) < 60 &&
                    MatchMath.Distance(Ball.X + Ball.VX - receiver.VX, Ball.Y + Ball.VY - receiver.VY, receiver) < 800)
                {
                    waitingForChest = true;
                    return;
                }
                if (nearest != null && opponent != null && best <= 1000 && other <= 1000)
                {
                    var winner = Duels.Air(nearest, opponent, Ball, random);
                    if (winner == null) return;
                    Log(winner, EventKind.Duel, true);
                    receiver = winner; distance = MatchMath.Distance(Ball.X, Ball.Y, receiver);
                }
                if (Ball.Z < 1700 && distance > 510 && distance < 800 && !receiver.Keeper &&
                    Math.Abs(Ball.VX) + Math.Abs(Ball.VY) > 850 && random.NextInt(0, 80) == 0)
                {
                    Foul(receiver, Players[Ball.LastTouch], DuelResult.Foul, true);
                    return;
                }
                bool chest = Ball.Z < 1560 && Ball.VZ <= 0 && speed < 750 &&
                    Ball.Action != Shoot && Pressure(receiver) < 70;
                Take(receiver, airborne: !chest);
                return;
            }
            int range = receiver.Keeper ? 850 : 750 + receiver.Skill(PlayerAttribute.FirstTouch) * 20;
            // Sichtkontakt vor dem Anspiel ermöglicht einen Schritt zum Ball.
            if (!receiver.Keeper && receiver.Vision.Ball.Known &&
                receiver.Vision.Ball.SeenAt >= Tick - 14 && speed < 900)
                range += Math.Clamp((950 - speed) / 2, 80, 390);
            if (distance > range || speed > 1100) return;
            if (speed > 270 && Ball.Action != Dribble && Ball.Action != Hold)
            {
                int control = receiver.Skill(receiver.Keeper ? PlayerAttribute.Footwork : PlayerAttribute.FirstTouch);
                bool prepared = receiver.Vision.Ball.Known && receiver.Vision.Ball.SeenAt >= Tick - 16;
                // Den geraden Pass ohne Gegner im Rücken auf den sicheren
                // Kontakt zulaufen lassen. Bei einem Querball sofort strecken.
                if (prepared && Ball.Action is MatchAction.Foot or Lead or Through && distance > 740 &&
                    Math.Max(best, other) == 1500 &&
                    MatchMath.Distance(Ball.X + Ball.VX - receiver.VX, Ball.Y + Ball.VY - receiver.VY, receiver) < 620)
                    return;
                int sprint = Math.Max(0, MatchMath.Length(receiver.VX, receiver.VY) - 260);
                int stress = (speed - 430) / 4 + (distance - 630) / 4 + receiver.Fatigue + sprint * 2 +
                    (prepared ? 0 : 220) - control * 18;
                if (stress > 0 && random.NextInt(0, 1000) < stress)
                {
                    MissedControl(receiver);
                    return;
                }
            }
            bool backPass = receiver.Keeper && receiver.Side == team && InBox(1 - team, Ball.X, Ball.Y) &&
                passIndex >= 0 && Ball.LastTouch != receiver.Index;
            if (backPass && Pressure(receiver) > 80 && receiver.Skill(PlayerAttribute.Footwork) < random.NextInt(0, 12))
            {
                Stop(1 - team, Restart.IndirectFreeKick, receiver.X, receiver.Y);
                return;
            }
            // Ein verfehlter Griff schliesst die Annahme mit dem Fuss
            // nicht aus. Nur TrySave kann einen Handfang ergeben.
            Take(receiver);
        }

        internal void MissedControl(MatchPlayer player) =>
            nextTouch[player.Index] = Tick + Math.Max(4, player.Reaction);

        internal static int AttackZone(int y) => Math.Clamp(3 * y / MatchMath.WidthMm, 0, 2);

        private void Out(BallExit exit)
        {
            int last = Ball.LastTouch / 11;
            int attack = (Ball.X > 52500) == (Direction(0) > 0) ? 0 : 1;
            bool goal = exit == BallExit.RightGoal || exit == BallExit.LeftGoal;
            // Ohne weiteren Kontakt führt der direkte Weg ins eigene Tor
            // bei jeder Spielfortsetzung zum Eckstoss für den Gegner.
            if (goal && lastRestart != Restart.None && lastRelease == Ball.LastTouch &&
                (last != attack || lastRestart is Restart.IndirectFreeKick or Restart.ThrowIn or Restart.DropBall))
                goal = false;
            // Bei einem sofortigen Ausball für den Gegner ist der Vorteil
            // verloren. Ein eigener Abschluss hat ihn bereits aufgebraucht.
            if (!goal && AdvantagePending && last == advantageSide)
            {
                RecallAdvantage();
                return;
            }
            if (exit == BallExit.Touchline)
            {
                Stop(1 - last, Restart.ThrowIn, Math.Clamp(Ball.X, 0, 105000), Ball.Y < 0 ? 0 : 68000);
                return;
            }
            if (goal)
            {
                if (advantageUntil > Tick && advantageSide != attack) { RecallAdvantage(); return; }
                var t = totals[attack];
                bool fromShot = attempt >= 0 && events[attempt].Side == attack;
                var shot = fromShot ? events[attempt].Shot : ShotKind.None;
                if (fromShot && keeperContact >= 0)
                {
                    // Derselbe Abschluss ist trotz Eingriff im Tor. Keine Parade,
                    // auch wenn der ungestörte Flug das Tor getroffen hätte.
                    events[keeperContact] = new MatchEvent(events[keeperContact], false);
                }
                if (fromShot && !events[attempt].Success && shotIndex < 0)
                {
                    var e = events[attempt];
                    t.OnTarget++;
                    events[attempt] = keeperContact >= 0 ? new MatchEvent(e, true)
                        : new MatchEvent(e.Tick, Players[shooter], e.Kind, true, e.X, e.Y,
                            Ball.X, Ball.Y, 0, e.Action, e.Shot, e.Restart, e.XgMilli);
                }
                // Ein Eigentor nach eigenem Aufbau ist kein gegnerischer Standard.
                // Ein blosses Abfälschen wechselt die aufbauende Seite nicht.
                var restart = team == attack && Tick - setAt <= 200 ? buildRestart : Restart.None;
                t.Goals++;
                if (Period == 2) t.SecondHalfGoals++;
                if (shot == ShotKind.Header) t.HeaderGoals++;
                if (IsSetPiece(restart)) t.SetPieceGoals++;
                if (fromShot && events[attempt].Restart == Restart.Penalty) t.PenaltyGoals++;
                t.AddPattern((Tick - attackStart) / 20, attackPasses, attackZone, shot, restart);
                ResolveFlight(-1, true);
                events.Add(new MatchEvent(Tick, Players[fromShot ? shooter : Ball.LastTouch], EventKind.Goal, true, Ball.X, Ball.Y,
                    Ball.X, Ball.Y, 0, Ball.Action, shot, restart, awardedSide: attack));
                advantageUntil = 0;
                Stop(1 - attack, Restart.KickOff, 52500, 34000);
            }
            else if (last == attack) Stop(1 - attack, Restart.GoalKick, Depth(attack, 99500), 34000);
            else Stop(attack, Restart.Corner, Depth(attack, 105000), Ball.Y < 34000 ? 0 : 68000);
        }

        private static bool IsSetPiece(Restart r) => r == Restart.Penalty || r == Restart.Corner ||
            r == Restart.DirectFreeKick || r == Restart.IndirectFreeKick;
        private bool PenaltyInFlight() => shotIndex >= 0 && lastRestart == Restart.Penalty;
    }
}
