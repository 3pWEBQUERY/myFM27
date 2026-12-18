using System;
using static FootballLegacy.Simulation.MatchAction;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    internal static class Kicking
    {
        internal const int DribbleTicks = 5;
        private const int PlacedSpeed = 1130;

        internal const int LowShotLimit = 490;
        internal const int StandTolerance = 110;
        private const int MaxStretch = 800;

        // Längs- und Querabstand zur Schussachse in Millimetern.
        internal static (int Behind, int Across) Stance(MatchPlayer p, MatchBall ball,
            int dx, int dy, int length)
        {
            int x = ball.X - p.X, y = ball.Y - p.Y;
            return (-(x * dx + y * dy) / length, (dx * y - dy * x) / length);
        }

        // Vom Pfosten her planen. Auf elf Meter entspricht der Grundfehler
        // einer seitlichen Unsicherheit. Ein Drittel davon bleibt zusätzlich
        // als Sicherheitsabstand. Der Kontakt selbst streut weiterhin frei.
        internal static int PenaltyTarget(MatchPlayer taker, SimulationRandom rng)
        {
            int side = rng.NextInt(0, 2) == 0 ? -1 : 1;
            int reserve = 11000 * BasicError(taker.Skill(Penalties)) / 3000;
            return MatchMath.WidthMm / 2 + side * (rng.NextInt(1200, 3201) - reserve);
        }

        // Der Kontakt bestimmt ausschliesslich den neuen Impuls. Ab hier bewegt
        // sich der Ball frei, auch beim Dribbling und beim Abschirmen.
        internal static ShotKind Kick(MatchBall ball, MatchPlayer actor, MatchAction action,
            int targetX, int targetY, int pressure, PitchSurface surface, bool rain, Restart restart,
            SimulationRandom rng)
        {
            int dx = targetX - ball.X, dy = targetY - ball.Y;
            if (dx == 0 && dy == 0) dx = actor.Direction * 1000;
            int distance = MatchMath.Length(dx, dy);
            int headingX = dx * 1000 / distance, headingY = dy * 1000 / distance;
            var shot = action == Shoot ? Shot(actor, restart, distance, dx, dy, ball.Z, pressure) : ShotKind.None;
            if (restart == Restart.None && !actor.Keeper && shot is (ShotKind.Placed or ShotKind.Power))
            {
                int? opening = PlacementMargin(actor, ball, distance, dx, dy);
                if (shot == ShotKind.Placed && opening <= 0) shot = ShotKind.Power;
                else if (shot == ShotKind.Power && distance > 13500 &&
                    opening > BallPhysics.Radius + distance * BasicError(actor.Skill(Finishing)) * 3 / 2000)
                {
                    // Bei erkennbar offener Ecke kann der Schütze den
                    // Vorwärtsimpuls seiner eigenen Vorlage mitnehmen.
                    int stretch = Math.Clamp(MatchMath.Distance(ball.X, ball.Y, actor) - 450, 0, MaxStretch);
                    int steady = RollingStride(actor, ball, headingX, headingY);
                    if (RollingControl(actor, ball, headingX, headingY, stretch, pressure) > 0)
                    {
                        int required = Math.Max(0, (distance - 13500) / 50 - steady / 2);
                        shot = RunningFinish(actor, distance, dx, dy, pressure, required);
                    }
                }
            }
            bool lowDrive = shot == ShotKind.Power && restart == Restart.None &&
                !actor.Keeper && ball.Z < LowShotLimit;
            if (lowDrive)
            {
                // Seitlich hinter dem Standbein ist die Schussbahn frei,
                // zum Durchschwingen fehlt aber Platz. Mit der Innenseite
                // führen, auch wenn der Torhüter diese Linie abdeckt.
                var (behind, across) = Stance(actor, ball, dx, dy, distance);
                if (behind > StandTolerance && Math.Abs(across) >= MatchEngine.GroundBlockRadius)
                    shot = ShotKind.Placed;
            }
            var primary = SkillFor(actor, action, shot, restart, distance);
            bool headedClearance = action == Clear && ball.Z >= 1100;
            bool headedPass = action == Lead && !actor.Keeper && restart == Restart.None && ball.Z >= 1100;
            if (headedClearance || headedPass) primary = Heading;
            int skill = actor.Skill(primary);
            int pace = MatchMath.Length(actor.VX, actor.VY);
            int control = 0, setup = 0, reach = 0;
            bool openFootShot = restart == Restart.None && action == Shoot && shot != ShotKind.Header && !actor.Keeper;
            int spread = Spread(actor, ball, headingX, headingY, pace, action, primary, pressure, surface, rain);
            // Beim freien Schuss eines Feldspielers wird der Grundfehler
            // zusammen mit dem gestreckten Kontakt nach Entfernung gewichtet.
            if (!openFootShot) spread += BasicError(skill);
            // Bei ruhendem Ball hat der Schütze Zeit für den Anlauf. Ein
            // Distanzschuss aus dem Spiel braucht dagegen mehr Kraft und Präzision.
            if (restart == Restart.Penalty)
            {
                // Die Platzierung profitiert vom ruhenden Ball und von
                // Konzentration während des frei gewählten Anlaufs.
                spread = spread * (94 - actor.Skill(Concentration)) / 100;
            }
            else if (action == Shoot && restart == Restart.None)
            {
                // Präzision unter Zeitdruck. Der Fehler in der Höhe und
                // der im Schusswinkel werden unabhängig voneinander gezogen.
                spread += pressure;
                if (shot == ShotKind.Header) spread += BasicError(skill);
                else
                {
                    // Bei einem Abschluss quer zur Laufrichtung muss das
                    // Standbein den seitlichen Impuls auffangen.
                    int across = Math.Abs(actor.VX * headingY - actor.VY * headingX) / 1000;
                    spread += Math.Max(0, across - 65) * (28 - actor.Skill(Technique)) / 20;
                    // Ein weit vorgelegter Ball erzwingt einen gestreckten Kontakt.
                    reach = Math.Clamp(MatchMath.Distance(ball.X, ball.Y, actor) - 450, 0, MaxStretch);
                    spread += openFootShot ? RangeError(actor, distance, reach) : StrikeError(skill, reach);
                    // Beim Anlauf in Schussrichtung stabilisiert das
                    // Standbein die Richtung des harten Schusses. Seitliche
                    // Bewegung und Druck nehmen diesen Vorteil wieder weg.
                    if (openFootShot && shot is (ShotKind.Power or ShotKind.Curled))
                    {
                        int along = (actor.VX * headingX + actor.VY * headingY) / 1000;
                        int stride = Math.Clamp(along - across, 0, 160);
                        control = stride * (20 + actor.Skill(Technique)) * (100 - pressure) / 16000;
                        setup = Preparation(actor, ball, distance, reach, pressure);
                    }
                    if (openFootShot)
                    {
                        int rolling = RollingControl(actor, ball, headingX, headingY, reach, pressure);
                        setup += (100 - setup) * rolling / 100;
                        control += (100 - control) * setup / 100;
                    }
                }
            }
            else if (primary == LongShots) spread += Math.Min(150, (distance - 15000) * (30 - skill) / 2400);
            else if (!headedPass && action is MatchAction.Foot or Lead or Through or Switch)
            {
                // Bei enger Deckung bleibt für einen Pass gegen die
                // Körperrichtung keine Zeit, das Standbein neu zu setzen.
                int facing = (actor.FacingX * headingX + actor.FacingY * headingY) / 1000;
                int rushed = Math.Max(0, pressure - 58) * (1100 - facing) / 1000;
                // Über den kurzen Innenseitenpass kann der Fuss den Ball
                // länger führen als bei einem harten Pass in den freien Raum.
                int guide = action == MatchAction.Foot ? 8 : action == Lead ? 6 : 4;
                spread = (spread + guide / 2) / guide + pressure / 16 + rushed;
            }
            int speed = Speed(actor, action, shot, restart, skill, distance, pace, surface);
            if (action == Dribble)
            {
                // Die Vorlage gilt bis zur nächsten Berührung. Der Ball kann
                // beim Kontakt bereits einen Teil davon vor dem Spieler liegen.
                int lead = ((ball.X - actor.X) * headingX + (ball.Y - actor.Y) * headingY) / 1000;
                // Unter Druck kann der Spieler einen gestreckten Kontakt
                // weniger gut dosieren. Direkt am Fuss bleibt die volle
                // Korrektur möglich, die Ausführungsstreuung gilt weiterhin.
                int stretch = Math.Clamp(lead - 320, 0, 600);
                int correction = 100 - pressure * stretch / 600;
                speed = Math.Max(25, speed - Math.Max(0, lead) * correction / (100 * DribbleTicks));
            }
            // Mit gestrecktem Bein sinkt der zusätzliche Impuls des
            // Vollspanns bis auf das Niveau der Innenseite.
            if (lowDrive && shot == ShotKind.Power)
                speed -= (speed - PlacedSpeed) * reach / MaxStretch;
            // Beim freien Vollspann zählt zusätzlich die Bewegung des
            // Schützen entlang der Schussachse. Ein seitlicher Lauf erhöht
            // die Streuung, liefert aber keinen Vorwärtsimpuls.
            if (shot == ShotKind.Power && restart == Restart.None)
                speed += (actor.VX * headingX + actor.VY * headingY) / 1000;
            // Beim gestreckten Kopfball bleibt ein Teil der Bewegung
            // der Flanke erhalten. Gute Kopfballtechnik mindert den Anteil.
            int drift = 0, drop = 0;
            if (shot == ShotKind.Header)
            {
                // In den letzten 25 cm der Sprunghöhe fehlt Spielraum zum
                // Umlenken. Unterhalb der Kopfhöhe ist kein Sprung nötig.
                // Für den Absprung zählt derselbe Zeitpunkt wie im Luftduell.
                int overhead = Math.Max(0, ball.Z - actor.Profile.HeightCm * 10 - 110);
                int reserve = Duels.HeaderReach(actor, ball.Age, out _) - ball.Z;
                int verticalReach = Math.Clamp(250 - reserve, 0, overhead);
                int stretch = Math.Max(0, MatchMath.Distance(ball.X, ball.Y, actor) - 450);
                int retained = Math.Min(550, stretch + verticalReach) * (40 - skill) / 40;
                int across = ((ball.VY - actor.VY) * headingX - (ball.VX - actor.VX) * headingY) / 1000;
                // Querimpuls in die Zielrichtung drehen, ohne dadurch
                // zusätzliche Energie in den Schuss zu bringen.
                drift = across * retained / speed;
                drop = ball.VZ * retained / 1000;
                speed -= speed * retained / 2000;
            }
            if (headedClearance) speed = 430 + 13 * skill;
            if (headedPass) speed = HeaderPassSpeed(distance, skill);
            int wallLift = 0;
            if (restart == Restart.DirectFreeKick && shot != ShotKind.None)
            {
                speed = FreeKickSpeed(distance);
                wallLift = PlanFreeKick(actor, distance, ref speed, out _);
                spread = spread * 9 / 10;
            }
            int flight = FlightSteps(distance, speed);
            int rise = 1180 - ball.Z;
            int shotLift = 13 * flight + rise / flight;
            if (shot == ShotKind.Power && restart == Restart.None)
                shotLift = BallPhysics.InstepLift(distance, speed, rise, shotLift);

            int spin = 0, curve = 0;
            if (shot == ShotKind.Curled)
            {
                int bend = 10 + actor.Skill(Technique) / 2;
                spin = Math.Sign(dy) * actor.Direction * bend;
                curve = -spin * Math.Min(flight, bend) / 3;
                if (restart is Restart.None or Restart.Penalty or Restart.DirectFreeKick)
                {
                    // Beim Freistoss bestimmt die Mauer die Höhe. Für den
                    // seitlichen Vorhalt zählt die Bahn bis der ganze Ball
                    // die Torlinie überquert hat, auch aus spitzem Winkel.
                    bool freeKick = restart == Restart.DirectFreeKick;
                    int aimX = dx;
                    if (freeKick && (targetX == 0 || targetX == MatchMath.LengthMm))
                        aimX += Math.Sign(dx) * (BallPhysics.Radius + 1);
                    if (freeKick) shotLift = wallLift == 0 ? FreeKickLift(distance, speed) : wallLift;

                    // Die Drehung nimmt bei jedem Schritt ab. Alle Korrekturen
                    // liegen vor der Streuung des tatsächlichen Kontakts.
                    var probe = new MatchBall();
                    for (int pass = 0; pass < 3; pass++)
                    {
                        var (vx, vy) = ShotVelocity(headingX, headingY, curve, speed);
                        var (across, z) = BallPhysics.FreeFlight(probe, vx, vy, shotLift, spin, aimX, dy);
                        curve -= across;
                        if (!freeKick) shotLift += (rise - z) * speed / distance;
                    }
                }
            }

            // Die Ecke wird vor der Ausführungsstreuung auf die gewählte
            // Zielebene geschlagen. Richtung und Schärfe bleiben unverändert.
            bool cornerCross = restart == Restart.Corner && action == Cross;
            int cornerLift = 0;
            if (cornerCross)
            {
                int height = 1680 - ball.Z;
                cornerLift = BallPhysics.CornerLift(dx, dy, speed, height, 13 * flight + height / flight);
            }

            // Unabhängige Streuung von Richtung und Schärfe in Promille.
            int directionDraw = rng.NextInt(-1000, 1001);
            if (openFootShot && shot == ShotKind.Power)
                directionDraw = InstepDirection(directionDraw, distance);
            int angle = spread * directionDraw / 1000;
            int power = spread * rng.NextInt(-1000, 1001) / 1000;
            int vertical = spread * rng.NextInt(-1000, 1001) / 1000;
            if (shot != ShotKind.None)
            {
                angle = angle * (100 - control) / 100;
                vertical = vertical * (100 - control) / 100;
                // Die eigene Vorlage hilft, den Ball mittig zu treffen und
                // die Schärfe zu dosieren. Der Anlauf allein genügt dafür nicht.
                power = power * (100 - setup) / 100;
                // Ein kurzer Schlenzer mit der Innenseite lässt sich
                // genauer führen als ein weiter Bogen aus der Distanz.
                bool guided = shot == ShotKind.Placed || shot == ShotKind.Curled && distance <= 13500;
                angle = angle * (guided ? 3 : 4) / 2 + drift;
                // Ein misslungener Kontakt kann den gesamten waagrechten
                // Impuls verlieren. Die Schärfe darf ihn nicht umkehren.
                power = Math.Max(-1000, power);
            }
            speed += speed * power / 1000;
            ball.Spin = spin;
            if (shot != ShotKind.None)
                (ball.VX, ball.VY) = ShotVelocity(headingX, headingY, angle + curve, speed);
            else
            {
                ball.VX = speed * (headingX - headingY * angle / 1000) / 1000;
                ball.VY = speed * (headingY + headingX * angle / 1000) / 1000;
            }
            ball.VZ = shot != ShotKind.None ? Math.Clamp(shotLift + vertical * speed / 1000 + drop, -440, 610)
                // Zur Ablage den Ball auf Kniehöhe des Läufers senken.
                : headedPass ? Math.Clamp(13 * flight + (500 - ball.Z) / flight + vertical / 3, -240, 300)
                : headedClearance ? Math.Clamp(220 + vertical / 3, 110, 350)
                : cornerCross ? cornerLift + vertical / 2
                : Loft(ball.Z, action, restart, primary, flight, vertical);
            if (cornerCross)
            {
                // Seitlicher und vertikaler Trefffehler lenken den Impuls um.
                // Seine Stärke ergibt sich aus Anlauf und Kraftstreuung.
                int flat = MatchMath.Length(speed * headingX / 1000, speed * headingY / 1000);
                int intended = MatchMath.Length(flat, cornerLift);
                int actual = MatchMath.Length(MatchMath.Length(ball.VX, ball.VY), ball.VZ);
                ball.VX = ball.VX * intended / actual;
                ball.VY = ball.VY * intended / actual;
                ball.VZ = ball.VZ * intended / actual;
            }
            if (restart == Restart.DirectFreeKick && shot != ShotKind.None)
            {
                // Die tatsächliche Schärfe kann vom vorbereiteten Anlauf abweichen.
                int lift = wallLift == 0 ? FreeKickLift(distance, speed) : wallLift;
                ball.VZ = Math.Clamp(lift + vertical / 2, 220, 550);
            }
            return shot;
        }

        internal const int WallClearance = 2300;

        internal static int FreeKickWallRisk(MatchPlayer actor, int distance)
        {
            int speed = FreeKickSpeed(distance);
            PlanFreeKick(actor, distance, ref speed, out int risk);
            return risk;
        }

        // Vor der Streuung einen Bogen zwischen Mauer und Latte suchen.
        // Reicht der Platz nicht aus, etwas Schärfe herausnehmen. Ein
        // unerreichbarer Bogen lässt den normalen Freistoss unverändert.
        private static int PlanFreeKick(MatchPlayer actor, int distance, ref int speed, out int risk)
        {
            risk = 0;
            int gap = MatchEngine.VisibleWallDistance(actor);
            if (gap == 0 || gap >= distance) return 0;
            var probe = new MatchBall();
            int initial = FreeKickLift(distance, speed);
            int atWall = BallPhysics.FreeFlight(probe, speed, 0, initial, 0, gap, 0).Height + 110;
            if (atWall >= WallClearance) return 0;
            risk = Math.Min(24, (WallClearance - atWall) / 9);

            for (int pace = speed; pace >= 800; pace -= 25)
            {
                int lift = BallPhysics.InstepLift(gap, pace, WallClearance - 110, initial);
                int height = BallPhysics.FreeFlight(probe, pace, 0, lift, 0, distance, 0).Height + 110;
                if (height > 2100 || height < 300) continue;
                // Bei einem möglichen Bogen zählen die verlorene Schärfe
                // und die kleinere Reserve unter der Latte.
                risk = Math.Min(risk, (speed - pace) / 8 + Math.Max(0, height - 1500) / 28);
                speed = pace;
                return lift;
            }
            return 0;
        }

        internal static int FreeKickSpeed(int distance) => Math.Clamp(810 + distance / 85, 980, 1310);

        internal static int FreeKickLift(int distance, int speed)
        {
            int airTicks = Math.Max(1, distance * (1000 + distance / 132) / (Math.Max(1, speed) * 1000));
            return 13 * airTicks + 1400 / airTicks;
        }

        private static int BasicError(int skill) => 5 * (20 - skill);

        private static int StrikeError(int skill, int reach) =>
            9 * (20 - skill) + reach * (25 - skill) / 58;

        private static int RollingStride(MatchPlayer p, MatchBall ball, int dx, int dy)
        {
            int stride = (p.VX * dx + p.VY * dy) / 1000;
            int along = (ball.VX * dx + ball.VY * dy) / 1000;
            int across = Math.Abs(ball.VX * dy - ball.VY * dx) / 1000;
            return Math.Clamp(Math.Min(along, stride) - across, 0, 120);
        }

        // Rollt die eigene Vorlage in Schussrichtung im Schritt mit, lässt
        // sich der Kontakt führen. Querdrall des Balls ist davon unabhängig.
        // Ein Ball quer zum Lauf oder ausserhalb des Schritts nimmt den Vorteil.
        private static int RollingControl(MatchPlayer p, MatchBall ball, int dx, int dy, int reach, int pressure)
        {
            if (ball.LastTouch != p.Index || ball.Action is not (Dribble or Hold) ||
                ball.Age <= 0 || ball.Z > 450 || reach == 800 || pressure >= 100) return 0;
            int steady = RollingStride(p, ball, dx, dy);
            int mismatch = MatchMath.Length(ball.VX - p.VX, ball.VY - p.VY);
            int pace = Math.Clamp(300 - mismatch, 0, 200);
            int precision = (20 + 2 * p.Skill(FirstTouch)) * steady * pace / (120 * 200);
            return precision * (800 - reach) * (100 - pressure) / 80000;
        }

        // Ab der Grenze für den langen Abschluss nimmt der Vorteil über
        // vier Meter stetig zu. Der Spieler kann nach einer eigenen Vorlage
        // den Treffpunkt vorbereiten. Bei einem wegspringenden Ball, einem
        // gestreckten Kontakt oder unter vollem Druck fehlt diese Kontrolle.
        private static int Preparation(MatchPlayer actor, MatchBall ball, int distance, int reach, int pressure)
        {
            if (ball.LastTouch != actor.Index || ball.Action is not (Hold or Dribble) ||
                ball.Age <= 0 || ball.Z > 450 || distance <= 13500) return 0;
            int relative = MatchMath.Length(ball.VX - actor.VX, ball.VY - actor.VY);
            int touch = Math.Clamp(300 - relative, 0, 200);
            int time = Math.Min(DribbleTicks, ball.Age);
            int range = Math.Min(4000, distance - 13500);
            int precision = (30 + actor.Skill(Technique)) * time * touch / (DribbleTicks * 200);
            precision = precision * (800 - reach) * range / (800 * 4000);
            return precision * (100 - pressure) / 100;
        }

        // Beim Vollspann aus der Distanz können sich Abweichungen von
        // Standbein und Treffpunkt ausgleichen. Die symmetrische Dreiecks-
        // verteilung bildet das mit derselben Ziehung und denselben Extremen ab.
        private static int InstepDirection(int draw, int distance)
        {
            if (distance <= 13500) return draw;
            int magnitude = Math.Abs(draw);
            int triangular = 1000 - (int)MatchMath.IntegerRoot(1000 * (1000 - magnitude));
            // Zwischen kurzem Abschluss und Distanzschuss stufenlos überblenden.
            int weight = Math.Min(distance - 13500, 4500);
            return draw + Math.Sign(draw) * (triangular - magnitude) * weight / 4500;
        }

        private static int RangeError(MatchPlayer actor, int distance, int reach)
        {
            // Rund um 18 m ändert sich der Anteil der beiden Fähigkeiten
            // stetig. Erst darüber wächst der zusätzliche Distanzfehler.
            int finish = actor.Skill(Finishing), far = actor.Skill(LongShots);
            int nearError = BasicError(finish) + StrikeError(finish, reach);
            int farError = BasicError(far) + StrikeError(far, reach);
            int weight = Math.Clamp(distance - 16000, 0, 4000);
            int extra = Math.Clamp((distance - 18000) * (30 - far) / 2400, 0, 150);
            return (nearError * (4000 - weight) + farError * weight + 2000) / 4000 + extra;
        }

        // Richtungsfehler und Effet dürfen den horizontalen Impuls nicht verstärken.
        private static (int X, int Y) ShotVelocity(int headingX, int headingY, int angle, int speed)
        {
            int aimX = headingX - headingY * angle / 1000;
            int aimY = headingY + headingX * angle / 1000;
            int length = MatchMath.Length(aimX * 1000, aimY * 1000);
            return (ShotComponent(aimX, speed, length), ShotComponent(aimY, speed, length));
        }

        private static int ShotComponent(int axis, int speed, int length)
        {
            long impulse = (long)axis * speed * 1000;
            return (int)((impulse + Math.Sign(impulse) * (length / 2)) / length);
        }

        private static ShotKind Shot(MatchPlayer actor, Restart restart, int range,
            int dx, int dy, int height, int pressure)
        {
            if (height >= 1100) return ShotKind.Header;
            int lateral = Math.Abs(dy);
            int technique = actor.Skill(Technique);
            if (range > 13500)
            {
                if (lateral >= 2500 && technique >= 13 && range <= 28000) return ShotKind.Curled;
                if (restart != Restart.None) return ShotKind.Power;
                // Je zusätzlichem Meter braucht die Innenseite 0,4 m/s
                // mehr Anlauf zum Ziel. Zugleich bleibt weniger Spielraum,
                // um den Ball bei hohem Tempo kontrolliert zu platzieren.
                return RunningFinish(actor, range, dx, dy, pressure, (range - 13500) / 50);
            }

            // Auf kurze Entfernung kann der Ball nur mit ausreichend
            // Flugzeit und passendem Fuss um den Torhüter herumdrehen.
            int bendSide = actor.Profile.StrongFoot == FootballLegacy.Simulation.Foot.Left ? 1 : -1;
            int bend = Math.Max(restart == Restart.Penalty ? 1700 : 1250, 1700 - 75 * (technique - 11));
            if (range >= 5500 && dy * actor.Direction * bendSide > bend && lateral * 4 < range * 3 &&
                (technique >= 11 || restart == Restart.Penalty && PreparedPenaltyCurl(actor, dx, dy, range)))
                return ShotKind.Curled;

            // Aus der Vorwärtsbewegung ist ein gebogener Abschluss auch
            // mit dem anderen Fuss möglich, wenn dieser gut ausgebildet ist.
            if (restart == Restart.None && range >= 5500 && actor.VX * actor.Direction > 50 &&
                dy * actor.Direction * bendSide < -1700 && lateral * 4 < range * 3 &&
                actor.Profile.WeakFootSkill >= 14 && technique >= 11)
                return ShotKind.Curled;

            // Beim Strafstoss lässt ein zentraleres Ziel mehr Platz für
            // den kräftigeren, aber weniger präzisen Vollspannstoss.
            if (restart == Restart.Penalty)
            {
                int margin = 1650 + 35 * (actor.Skill(Strength) - actor.Skill(Composure));
                return lateral < margin ? ShotKind.Power : ShotKind.Placed;
            }

            return RunningFinish(actor, range, dx, dy, pressure, 0);
        }

        // Am Punkt kann der Schütze den Bogen üben, auch wenn ihm im Spiel
        // die Ballkontrolle dafür fehlt. Er braucht Platz für den seitlichen
        // Fehler eines geführten Schusses und einen ruhigen, geraden Anlauf.
        private static bool PreparedPenaltyCurl(MatchPlayer actor, int dx, int dy, int range)
        {
            if (actor.Skill(Penalties) < 11) return false;
            int clearance = 3660 - BallPhysics.Radius - Math.Abs(dy);
            int error = range * BasicError(actor.Skill(Technique)) * 3 / 2000;
            if (clearance < error) return false;
            int facing = (actor.FacingX * dx + actor.FacingY * dy) / range;
            int along = (actor.VX * dx + actor.VY * dy) / range;
            int across = Math.Abs(actor.VX * dy - actor.VY * dx) / range;
            return facing > 865 && along >= 0 && across <= 65;
        }

        private static ShotKind RunningFinish(MatchPlayer actor, int range, int dx, int dy,
            int pressure, int requiredPace)
        {
            // Im Spiel erlaubt ein gerader Anlauf den Vollspann. Bei
            // Zeitdruck wird früher direkt durch den Ball geschossen.
            int approach = (actor.VX * dx + actor.VY * dy) / range;
            int facing = (actor.FacingX * dx + actor.FacingY * dy) / range;
            if (requiredPace > 0 && (approach < requiredPace || facing <= 865)) return ShotKind.Power;
            // Gute Vollstrecker kontrollieren auch bei höherem Tempo
            // noch den gezielten Kontakt mit der Innenseite.
            int control = 220 + 13 * (actor.Skill(Finishing) - actor.Skill(Strength)) - requiredPace;
            // Steht ein Gegner bereits auf Schrittdistanz, fehlt oft der
            // zweite Kontakt für die Platzierung. Ein kurzer gerader Anlauf
            // genügt dann, um mit dem Spann durch den Ball zu schlagen.
            int hurry = approach > 55 ? 3 * Math.Max(0, pressure - 67) : 0;
            return range > 4450 && facing > 865 && approach + pressure / 2 + hurry + Math.Min(55, Math.Abs(dy) / 60) > control
                ? ShotKind.Power : ShotKind.Placed;
        }

        // Bei geradem Anlauf kann der Schütze die Flugzeit verkürzen,
        // wenn der Torwart das anvisierte Ziel mit einem Sprung abdeckt.
        private static int? PlacementMargin(MatchPlayer actor, MatchBall ball, int range, int dx, int dy)
        {
            ref var keeper = ref actor.Vision.Contacts[11 * (1 - actor.Side)];
            if (!keeper.Known || !actor.Vision.Ball.Known || keeper.SeenAt != actor.Vision.Ball.SeenAt)
                return null;
            int forward = dx * actor.Direction;
            int depth = (keeper.X - ball.X) * actor.Direction;
            if (depth <= 0 || depth > forward) return null;
            if ((actor.VX * dx + actor.VY * dy) / range <= 55 ||
                (actor.FacingX * dx + actor.FacingY * dy) / range <= 865) return null;

            // In den ersten vier Schritten verändert ein herauslaufender
            // Torwart auch die Flugzeit und bei schrägem Schuss den Schnittpunkt.
            // Nur die gemeinsam beobachtete Bewegung bis zur Torlinie ansetzen.
            const int steps = 4;
            depth = Math.Min(forward, depth + steps * keeper.VX * actor.Direction);
            if (depth <= 0) return null;
            int flight = (int)((long)depth * range / forward) / PlacedSpeed;
            if (flight < 6) return null;
            int gap = keeper.Y + steps * keeper.VY - ball.Y - (int)((long)dy * depth / forward);

            // Geschätzte Reichweite in mm mit Auftaktschritt und Sprung
            // nach zwei Schritten. Die Fähigkeiten des Torwarts kennt nur
            // die anschliessende physische Parade.
            int reach = 950 + Math.Min(1800, (flight - 2) * 200);
            return Math.Abs(gap) - reach;
        }

        private static PlayerAttribute SkillFor(MatchPlayer actor, MatchAction action,
            ShotKind shot, Restart restart, int range)
        {
            if (actor.Keeper)
            {
                if (restart == Restart.GoalKick || action == Clear) return PlayerAttribute.Kicking;
                return action == Lead ? Throwing : Footwork;
            }
            switch (restart)
            {
                case Restart.Corner: return action == MatchAction.Foot ? Passing : Corners;
                case Restart.ThrowIn: return LongThrows;
                case Restart.Penalty: return Penalties;
                case Restart.DirectFreeKick:
                case Restart.IndirectFreeKick: return FreeKicks;
            }
            return action switch
            {
                Shoot when shot == ShotKind.Header => Heading,
                Shoot => range > 18000 ? LongShots : Finishing,
                Cross => Crossing,
                Dribble or Hold => Dribbling,
                _ => Passing
            };
        }

        private static int Spread(MatchPlayer actor, MatchBall ball, int headingX, int headingY,
            int pace, MatchAction action, PlayerAttribute primary, int pressure, PitchSurface surface, bool rain)
        {
            int error = 8;
            if (!actor.Keeper && primary is not (LongThrows or Heading))
            {
                int control = actor.Skill(action is Dribble or Hold ? FirstTouch : Technique);
                error += 3 * (20 - control);
            }

            int alignment = (actor.FacingX * headingX + actor.FacingY * headingY) / 1000;
            error += Math.Clamp(1000 - alignment, 0, 2000) / 35;
            if (primary is not (LongThrows or Throwing or Heading))
            {
                int side = (actor.FacingX * (ball.Y - actor.Y) - actor.FacingY * (ball.X - actor.X)) / 1000;
                int dominant = actor.Profile.StrongFoot == FootballLegacy.Simulation.Foot.Left ? -1 : 1;
                if (side * dominant < -70)
                    error += 5 * (20 - actor.Profile.WeakFootSkill);
            }

            error += pressure / 2 + pace / 10 + actor.Fatigue / 2;
            if (surface == PitchSurface.Poor) error += 28;
            if (surface == PitchSurface.Wet) error += 12;
            if (rain) error += 14;
            return error;
        }

        internal static int FlightSteps(int distance, int speed) =>
            Math.Max(1, distance * 108 / (speed * 100));

        // Kurze Kopfballablagen dosieren. Die Reichweite bleibt durch
        // dieselbe Schärfe begrenzt wie bei einer Kopfballklärung.
        internal static int HeaderPassSpeed(int distance, int skill) =>
            Math.Min(430 + 13 * skill, 260 + distance / 36);

        internal static int AerialSpeed(int distance, bool cross) =>
            cross ? Math.Min(1090, 700 + distance / 140) : Math.Min(1240, 760 + distance / 105);

        // Geschwindigkeit in mm je 50 ms. Das Ziel ist eine Richtung und
        // Entfernung, keine garantierte Ankunft an einem bestimmten Punkt.
        private static int Speed(MatchPlayer actor, MatchAction action, ShotKind shot,
            Restart restart, int skill, int distance, int pace, PitchSurface surface)
        {
            if (shot == ShotKind.Header) return 840;
            if (shot == ShotKind.Power) return 1390;
            if (shot == ShotKind.Curled) return 1280;
            if (shot == ShotKind.Placed) return restart == Restart.Penalty ? 1310 : PlacedSpeed;
            if (restart == Restart.ThrowIn) return Math.Min(680 + skill * 7, 350 + distance / 58);
            if (restart == Restart.GoalKick) return Math.Min(1420, 880 + distance / 100);
            if (restart == Restart.Corner && action == Cross) return Math.Min(1150, 710 + distance / 100);
            if (action is Dribble or Hold)
            {
                int touch = 4 * (20 - skill) + 3 * (20 - actor.Skill(FirstTouch));
                return action == Hold ? 40 + pace / 3 + touch / 3 : pace + 76 + touch;
            }
            return action switch
            {
                Switch => AerialSpeed(distance, false),
                Cross => AerialSpeed(distance, true),
                Clear => 1340,
                _ => PassSpeed(actor, distance, action, surface)
            };
        }

        internal static int PassSpeed(MatchPlayer actor, int distance, MatchAction action, PitchSurface surface) =>
            actor.Keeper && action == Lead ? Math.Min(980, 420 + distance / 60) :
            GroundSpeed(distance, action, surface);

        internal static int GroundSpeed(int distance, MatchAction action, PitchSurface surface)
        {
            // Längere Zuspiele verlieren über die gesamte Strecke Tempo. Auf
            // stumpfem Rasen muss besonders bei langen Pässen stärker gespielt werden.
            int resistance = surface == PitchSurface.Poor ? distance / 190 :
                surface == PitchSurface.Wet ? -distance / 500 : 0;
            int ground = Math.Min(1500, 410 + distance / 52 + resistance);
            if (distance < 13500) ground -= (13500 - distance) / 74;
            return action switch
            {
                Through => ground + 140,
                Lead => ground + 65,
                _ => ground
            };
        }

        private static int Loft(int z, MatchAction action, Restart restart,
            PlayerAttribute primary, int flight, int vertical)
        {
            // Aus z(t) = z(0) + v*t - g*t²/2, mit g ≈ 25 mm/Schritt².
            int lift = 13 * flight;
            if (restart == Restart.ThrowIn || primary == Throwing)
                return Math.Clamp(lift + (600 - z) / flight + vertical / 2, 50, 500);
            if (restart == Restart.GoalKick || action == Clear)
                return Math.Clamp(lift + vertical / 2, 440, 760);
            if (action == Cross)
                return Math.Clamp(lift + (1680 - z) / flight + vertical / 2, 145, 590);
            if (action == Switch) return Math.Clamp(lift + vertical / 2, 175, 650);
            return 0;
        }
    }
}
