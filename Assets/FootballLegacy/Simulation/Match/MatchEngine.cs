using System;
using System.Collections.Generic;
using System.Threading;

namespace FootballLegacy.Simulation
{
    // Sämtliche Ortswerte sind Millimeter. Eine Geschwindigkeit gilt für 50 ms.
    public sealed partial class MatchEngine : ISimulationQueries<MatchFrame>
    {
        private readonly MatchFactory factory;
        private readonly MatchSetup setup;
        private readonly int travelFatigue;
        private readonly TeamPlan[] plans;
        private readonly int[][] rosters = new int[2][];
        private readonly SimulationRandom random;
        private readonly DecisionEngine decisions;
        private readonly Trace trace = new Trace();
        private readonly TeamStats[] totals = { new TeamStats(), new TeamStats() };
        private readonly uint[] colors = new uint[2];
        private readonly List<MatchEvent> events = new List<MatchEvent>(512);
        private readonly int[] runX = new int[22], runY = new int[22], runStart = new int[22];
        internal readonly MatchPlayer[] Players = new MatchPlayer[22];
        internal readonly MatchBall Ball = new MatchBall();
        public IReadOnlyList<MatchEvent> Events { get; }
        public int Tick { get; private set; }
        // Für Spielstand und Taktik zählt die Minute des laufenden
        // Abschnitts. Bewegung, Sichtkontakte und Befehle behalten Tick.
        internal int TacticalTick => periodOffset + periodTicks;
        public int Period { get; private set; } = 1;
        public bool Finished => result != null;
        private MatchResult result;
        private int fieldTicks, periodOffset;
        private int owner = -1, team, periodTicks, lostTicks, ready, duelAfter, pressureFromCrowd;
        private int blockedPassUntil;
        private int controlSince, passIndex = -1, shotIndex = -1, attackStart, attackPasses, attackZone;
        private int setAt = -1000;
        private Restart buildRestart;
        private int score(int side) => totals[side].Goals - totals[1 - side].Goals;
        private int Direction(int side) => (Period % 2 == 1) == (side == 0) ? 1 : -1;
        private int Depth(int side, int x) => Direction(side) > 0 ? x : 105000 - x;
        private bool InBox(int side, int x, int y) => Depth(side, x) >= 88500 && Math.Abs(y - 34000) <= 20160;
        private int ClubId(int side) => side == 0 ? setup.HomeId : setup.AwayId;

        internal MatchEngine(MatchFactory factory, MatchSetup setup)
        {
            this.factory = factory;
            this.setup = setup;
            random = new SimulationRandom(setup.Seed);
            decisions = new DecisionEngine(factory.RoleText, setup.Surface);
            plans = new[] { setup.Home.Copy(), setup.Away.Copy() };
            Events = events.AsReadOnly();
            for (int side = 0; side < 2; side++)
            {
                var club = factory.World.Club(ClubId(side));
                colors[side] = club.Design.PrimaryColor;
                if (side == 1 && Contrast(colors[0], colors[1]) < 155) colors[1] = club.Design.SecondaryColor;
                rosters[side] = factory.Lineup(club.Id, plans[side].Formation);
                for (int i = 0; i < 11; i++)
                {
                    int id = rosters[side][i];
                    var player = new MatchPlayer(11 * side + i, factory.World.Person(id).Profile, id);
                    Players[player.Index] = player;
                    totals[side].Strength += player.Profile.Ability;
                }
                totals[side].Strength /= 11;
            }
            if (!setup.Neutral)
            {
                var home = factory.World.Club(setup.HomeId);
                var away = factory.World.Club(setup.AwayId);
                pressureFromCrowd = Math.Min(10, home.Stadium.Capacity / 6000 + home.Fans / 60000);
                // Reiseaufwand durch unterschiedliche Spielorte und Landesgrenzen.
                travelFatigue = home.Place == away.Place ? 0 : home.NationId == away.NationId ? 2 : 5;
                for (int i = 11; i < 22; i++) ApplyAwayConditions(Players[i]);
            }
            StartPeriod();
        }

        // Die Ersatzspieler des Gastes sind mit der Startelf angereist.
        private void ApplyAwayConditions(MatchPlayer player)
        {
            if (player.Side != 1) return;
            player.Fatigue = Math.Min(100, player.Fatigue + travelFatigue);
            player.Vision.CrowdNoise = pressureFromCrowd;
        }

        private static int Contrast(uint a, uint b)
        {
            int d = 0;
            for (int i = 8; i <= 24; i += 8) d += Math.Abs((int)((a >> i) & 255) - (int)((b >> i) & 255));
            return d;
        }

        private void SetShape(int side)
        {
            var slots = factory.Formations[plans[side].Formation];
            for (int i = 0; i < 11; i++)
            {
                var p = Players[side * 11 + i]; var slot = slots[i];
                p.Direction = Direction(side);
                p.BaseX = Depth(side, slot.X); p.BaseY = p.Direction > 0 ? slot.Y : 68000 - slot.Y;
                p.Role = slot.Role; p.DefRole = slot.DefRole;
            }
        }

        private void StartPeriod()
        {
            periodTicks = lostTicks = 0;
            periodOffset = Math.Min(Period - 1, 2) * factory.HalfTicks
                + Math.Max(0, Period - 3) * factory.ExtraTicks;
            for (int side = 0; side < 2; side++) SetShape(side);
            foreach (var p in Players)
            {
                p.X = p.TargetX = KickOffX(p, (Period - 1) % 2);
                p.Y = p.TargetY = p.BaseY;
                p.FacingX = p.LookX = p.Direction * 1000;
                p.VX = p.VY = p.FacingY = p.LookY = 0;
                p.NextThink = Tick + p.Index % 7;
                if (Period > 1)
                {
                    p.Sprint = 1000;
                    p.Fatigue = Math.Max(0, p.Fatigue - 4);
                }
            }
            int sideOnBall = (Period - 1) % 2;
            int kicker = FindKicker(sideOnBall, Restart.KickOff, 52500, 34000);
            Players[kicker].X = 52500; Players[kicker].Y = 34000;
            Log(Players[kicker], EventKind.Period, true);
            Stop(sideOnBall, Restart.KickOff, 52500, 34000, kicker);
        }

        internal void SetScene(int index, Restart restart = Restart.None) =>
            SetScene(index, restart, index < 0 ? 9 : index);

        internal void SetSceneFlight(int contact) => SetScene(-1, Restart.None, contact);

        private void SetScene(int index, Restart restart, int contact)
        {
            if (Tick != 0 || index < -1 || contact < 0 || contact >= Players.Length ||
                (index < 0 && restart != Restart.None))
                throw new ArgumentException("Ungültige Laborszene.");
            owner = index; Ball.LastTouch = contact; team = contact / 11;
            pending = restart; kickerIndex = index; wait = 0;
            events.Clear();
            for (int i = 0; i < 22; i++) Players[i].NextThink = 0;
            if (index >= 0)
            {
                Ball.X = Players[index].X; Ball.Y = Players[index].Y;
                ready = 4;
            }
            // Im Flug zählt die Ballposition bei Szenenbeginn, nicht der Standort des Passgebers.
            attackZone = AttackZone(Ball.Y);
        }

        public MatchFrame Query() => new MatchFrame(this, totals, owner, colors);

        public MatchResult Run(bool fast = false, CancellationToken cancellation = default)
        {
            // Schnelllauf bündelt die Rechenschritte ohne den Takt des Anzeigethreads.
            int batch = fast ? 256 : 1;
            while (!Finished)
            {
                cancellation.ThrowIfCancellationRequested();
                for (int i = 0; i < batch && !Finished; i++) Step();
            }
            return result;
        }

        public bool Step()
        {
            if (Finished) return false;
            ApplyCommands();
            Tick++; periodTicks++;
            if (!shootout) fieldTicks = Tick;
            if (shootout) ShootoutStep();
            else if (pending != Restart.None) DeadBall();
            else LiveBall();
            if (Finished) return false;
            trace.Add(Players, Ball, Tick, owner, random.State);
            if (finishRequested) Finish();
            if (!shootout && !Finished)
            {
                int regulation = Period <= 2 ? factory.HalfTicks : factory.ExtraTicks;
                // Auch in der Nachspielzeit zählt weiter jeder echte
                // Zeitverlust. Eine normale Vorbereitung bleibt Spielzeit.
                if (periodTicks - lostTicks >= regulation &&
                    pending != Restart.Penalty && !PenaltyInFlight())
                    EndPeriod();
            }
            return !Finished;
        }

        private void EndPeriod()
        {
            ResolveFlight(-1, false);
            for (int i = 0; i < 22; i++) EndRun(i);
            if (Period == 1 || Period == 3 || Period == 2 && setup.Knockout && score(0) == 0)
            {
                Period++;
                StartPeriod();
            }
            else if (Period == 4 && score(0) == 0) BeginShootout();
            else Finish();
        }

        private bool finishRequested;
        private void Finish()
        {
            if (shootout && !finishRequested) { finishRequested = true; return; }
            foreach (var p in Players) totals[p.Side].Distance += p.Distance;
            result = new MatchResult(totals, trace.Finish(Events), Events, Tick, fieldTicks, rosters);
        }

        private readonly MatchBall rememberedBall = new MatchBall();
        // Bei einem Strafstoss verfolgt der Keeper vom Schuss an den Ball.
        // Der nächste Blick fällt auf den möglichen Beginn des Abdrucks.
        // Für beide Spielformen zählt nur die sichtbare Bahn zur Torlinie.
        private void WatchPenalty(MatchPlayer keeper)
        {
            var sight = keeper.Vision;
            sight.Observe(keeper, Players, Ball, -1, team, Tick);
            keeper.TargetX = keeper.Direction > 0 ? 0 : MatchMath.LengthMm;
            keeper.TargetY = MatchMath.WidthMm / 2;
            keeper.Speed = 0;
            if (!sight.Ball.Known || sight.Ball.SeenAt != Tick) return;
            int waitForFlight = Keeping.ReactionTime(keeper) - sight.BallAge;
            if (waitForFlight > 0)
            {
                keeper.NextThink = Tick + waitForFlight;
                return;
            }
            ref var seen = ref sight.Ball;
            if (seen.VX * keeper.Direction >= 0) return;
            int gap = keeper.TargetX - seen.X;
            int crossing = seen.Y + (int)((long)gap * seen.VY / seen.VX);
            keeper.TargetY = Math.Clamp(crossing, 30450, 37550);
            keeper.Speed = 280 + 6 * keeper.Skill(PlayerAttribute.GoalPositioning);
        }

        private void WatchPlay(MatchPlayer keeper)
        {
            var sight = keeper.Vision;
            sight.Observe(keeper, Players, Ball, owner, team, Tick);
            if (!sight.Ball.Known) return;
            if (sight.Owner >= 0 && sight.AttackingSide == keeper.Side)
            {
                // Beim eigenen Aufbau neben dem Tor anbieten, ohne gegen
                // den eigenen Ballführer herauszulaufen.
                int distance = Depth(keeper.Side, sight.Ball.X);
                if (distance < 16500)
                {
                    // Ein eigener Ballkontakt unter unmittelbarem Druck
                    // reicht noch nicht für den Schritt neben das Tor.
                    for (int i = 11 * (1 - keeper.Side); i < 11 * (2 - keeper.Side); i++)
                    {
                        ref var rival = ref sight.Contacts[i];
                        if (!rival.Known || Tick - rival.SeenAt > 14) continue;
                        int dx = rival.X - sight.Ball.X, dy = rival.Y - sight.Ball.Y;
                        if (Math.Abs(dx) >= 2900 || Math.Abs(dy) >= 2900 || dx * dx + dy * dy >= 2900 * 2900) continue;
                        keeper.TargetX = Depth(keeper.Side, Math.Clamp(distance / 5, 750, 2600));
                        keeper.TargetY = 34000 + Math.Clamp((sight.Ball.Y - 34000) / 3, -2250, 2250);
                        keeper.Speed = 185;
                        return;
                    }
                }
                keeper.TargetX = Depth(keeper.Side, Math.Clamp(distance / 6, 1700, 10500));
                int side = sight.Ball.Y < 34000 ? 1 : -1;
                keeper.TargetY = 34000 + side * Math.Clamp(10500 - distance / 3, 0, 6200);
                keeper.Speed = 160;
                return;
            }
            if (sight.Ball.SeenAt == Tick)
            {
                Keeping.Position(keeper, Ball);
                return;
            }
            rememberedBall.X = sight.Ball.X; rememberedBall.Y = sight.Ball.Y;
            rememberedBall.VX = sight.Ball.VX; rememberedBall.VY = sight.Ball.VY;
            // Nur den zuletzt gesehenen Flug fortschreiben. Für die Höhe
            // gilt derselbe Horizont wie für die geschätzte Position.
            int unseen = Tick - sight.Ball.SeenAt;
            int steps = Math.Min(unseen, 3 + keeper.Skill(PlayerAttribute.Anticipation));
            rememberedBall.Action = sight.BallAction;
            rememberedBall.Age = sight.BallAge + unseen;
            rememberedBall.Z = Math.Max(110, sight.Height + steps * sight.VerticalSpeed - 12 * steps * steps);
            rememberedBall.VZ = rememberedBall.Z == 110 ? 0 : sight.VerticalSpeed - 25 * steps;
            Keeping.Position(keeper, rememberedBall);
        }

        // Der Torhüter nimmt einen Schuss auch zwischen zwei Entscheidungen
        // im aktuellen Blickfeld wahr. Nur bis zur ersten Sicht zählen.
        // Ein späteres Wegschauen unterbricht die begonnene Reaktion nicht.
        private void WatchShot()
        {
            var keeper = Players[(1 - team) * 11];
            var sight = keeper.Vision;
            if (Ball.Age == 0) sight.UnseenShotSteps = 0;
            if (sight.UnseenShotSteps == Ball.Age && !PitchVision.Visible(keeper, Ball.X, Ball.Y))
                sight.UnseenShotSteps++;
        }

        private void LiveBall()
        {
            if (advantageUntil > 0 && !PlayAdvantage()) return;
            int lastOwner = owner;
            // Alle fälligen Entscheidungen beruhen auf demselben Zeitpunkt.
            // Erst danach bewegen sich die Spieler um einen Rechenschritt.
            foreach (var p in Players)
            {
                if (!p.Active) continue;
                // Nach drei Sekunden endet das Abschirmen. Auch zwischen
                // zwei geplanten Blicken muss vor dem nächsten Ballkontakt
                // eine neue Aktion samt Ziel gewählt werden.
                bool release = p.Index == owner && !caught && Tick - controlSince > 3 * MatchMath.Hertz;
                if (Tick < p.NextThink && !(release && Tick >= ready && p.Action == MatchAction.Hold)) continue;
                if (p.Keeper && p.Side != team && PenaltyInFlight())
                    WatchPenalty(p);
                else if (p.Keeper && p.Index != owner)
                    WatchPlay(p);
                else decisions.Think(p, Players, Ball, owner, team, plans[p.Side], Tick, score(p.Side),
                    random, TacticalTick, InFreeKickWall(p), release,
                    p.Index == owner ? Math.Max(0, ready - Tick) : 0);
            }
            if (owner < 0 && Ball.Action == MatchAction.Shoot) WatchShot();
            foreach (var p in Players)
            {
                if (!p.Active) continue;
                // Bei einem zurückgezogenen Pass bleibt der erste Kontakt
                // bis zum nächsten Entscheid relevant. Das Laufziel des
                // Passgebers liegt sonst bereits beim Empfänger.
                bool receiving = p.Index == owner && !caught && Tick <= ready &&
                    Ball.Action == MatchAction.Hold && (Tick - controlSince <= 22 ||
                    Tick <= blockedPassUntil && p.Receiver >= 0 &&
                    p.Action is MatchAction.Foot or MatchAction.Lead);
                Motion.Step(p, receiving ? Ball : null);
                TrackRun(p);
            }
            SeparateBodies();
            if (owner >= 0)
            {
                var carrier = Players[owner];
                if (Tick >= duelAfter && Challenge(carrier)) return;
                if (Tick >= ready && lastOwner == owner) Play(carrier);
                // Ein Abschluss aus dem Lauf beginnt erst nach der Bewegung.
                if (owner < 0 && Ball.Action == MatchAction.Shoot) WatchShot();
            }
            AdvanceBall();
        }

        private void SeparateBodies()
        {
            for (int i = 0; i < 21; i++)
            {
                var a = Players[i];
                if (!a.Active) continue;
                for (int j = i + 1; j < 22; j++)
                {
                    var b = Players[j];
                    if ((uint)(a.X - b.X + 599) < 1199 && (uint)(a.Y - b.Y + 599) < 1199 && b.Active)
                        Motion.Separate(a, b);
                }
            }
        }

        private void TrackRun(MatchPlayer p)
        {
            int i = p.Index;
            int speed2 = p.VX * p.VX + p.VY * p.VY;
            if (runStart[i] != 0 && (speed2 < 6400 || Tick - runStart[i] >= 100)) EndRun(i);
            if (runStart[i] == 0 && speed2 >= 14400)
            {
                runStart[i] = Tick;
                runX[i] = p.X - p.VX; runY[i] = p.Y - p.VY;
            }
        }

        private void EndRun(int i)
        {
            if (runStart[i] == 0) return;
            var p = Players[i];
            events.Add(new MatchEvent(Tick, p, EventKind.Run, MatchMath.Distance(p.TargetX, p.TargetY, p) < 1800,
                runX[i], runY[i], p.X, p.Y));
            runStart[i] = 0;
        }

        private void Log(MatchPlayer p, EventKind kind, bool success, Restart restart = Restart.None, int target = 0)
        {
            events.Add(new MatchEvent(Tick, p, kind, success, p.X, p.Y, Ball.X, Ball.Y, target, p.Action, ShotKind.None, restart));
        }
    }
}
