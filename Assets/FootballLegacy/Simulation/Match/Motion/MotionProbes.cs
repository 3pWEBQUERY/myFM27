using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    // Das Labor betreibt pro Messpaar denselben Spieler mit demselben
    // Zufallsstrom zweimal. Nur das untersuchte Attribut steigt um fünf.
    internal static class MotionProbes
    {
        internal static bool Supports(PlayerAttribute a) =>
            a is Acceleration or Pace or Agility or FirstTouch or Footwork or Strength or Balance
                or Stamina or NaturalFitness or Resilience or SprintRecovery or Tackling or Anticipation
                or Aggression or Dribbling or Bravery or Jumping or GoalPositioning or CommandOfArea
                or ClaimingCrosses or RushingOut or Handling or Reflexes or OneOnOnes or SavingPenalties or Punching;

        internal static (decimal Change, decimal UnrelatedChange) Measure(WorldRules rules, string name, int trials)
        {
            if (trials < 1) throw new ArgumentOutOfRangeException(nameof(trials));
            if (!Enum.TryParse(name, out PlayerAttribute a) || a.ToString() != name || !Supports(a))
                throw new ArgumentException("Unbekanntes Bewegungsattribut.", nameof(name));
            var rng = new SimulationRandom(0x464c4d4f54494f4eUL);
            var position = a >= Handling ? Position.Goalkeeper : Position.CentralMidfield;
            long change = 0, control = 0;
            for (int i = 0; i < trials; i++)
            {
                // Auch mit Positionsbonus bleibt die Ausgangsstärke höchstens 15.
                var profile = PlayerProfile.Generate(rng, position, rng.NextInt(60, 96), 23, rules.Players);
                var rival = PlayerProfile.Generate(rng, Position.CentralMidfield, rng.NextInt(60, 110), 23, rules.Players);
                ulong seed = rng.NextUInt64();
                var before = Trial(profile, rival, a, 0, seed);
                var after = Trial(profile, rival, a, 5, seed);
                change += after.Value - before.Value;
                control += Math.Abs(after.Control - before.Control);
            }
            return ((decimal)change / trials, (decimal)control / trials);
        }

        private static (int Value, int Control) Trial(PlayerProfile profile, PlayerProfile rival,
            PlayerAttribute a, int delta, ulong seed)
        {
            MatchPlayer Start()
            {
                var p = new MatchPlayer(0, profile)
                {
                    X = 1200,
                    Y = 34000,
                    TargetX = 103000,
                    TargetY = 34000,
                    Speed = 500,
                    Reaction = 5,
                    Fatigue = 0
                };
                p.Boost(a, delta);
                return p;
            }
            var other = new MatchPlayer(17, rival) { X = 1400, Y = 34000, Fatigue = 0 };
            var p = Start();
            int metric = Metric(p, other, a, new SimulationRandom(seed));

            // Eine eigene Szene verhindert, dass Folgeeffekte der Hauptmessung
            // in die Kontrolle einfliessen. Die Abweichungen zählen betragsmässig.
            var control = Start();
            if (a is Strength or Balance)
            {
                for (int i = 0; i < 45; i++) Motion.Step(control);
                return (metric, (int)control.Distance);
            }
            Motion.Separate(control, new MatchPlayer(17, rival) { X = 1400, Y = 34000 });
            return (metric, 1200 - control.X);
        }

        // Für Kostenmasse das Vorzeichen drehen, damit eine Verbesserung
        // über alle Kennzahlen hinweg eine positive Differenz ergibt.
        private static int Metric(MatchPlayer p, MatchPlayer rival, PlayerAttribute a, SimulationRandom rng)
        {
            switch (a)
            {
                case Acceleration:
                    for (int i = 0; i < 8; i++) Motion.Step(p);
                    return (int)p.Distance;
                case Pace:
                    for (int i = 0; i < 45; i++) Motion.Step(p);
                    return p.VX;
                case Agility:
                    p.TargetX = p.X;
                    p.TargetY += 9000;
                    Motion.Step(p);
                    return p.FacingY;
                case FirstTouch:
                case Footwork:
                    p.FacingX = 0;
                    p.FacingY = 1000;
                    Motion.Receive(p, new MatchBall { X = p.X, Y = p.Y, VX = rng.NextInt(350, 670) });
                    return p.FacingX;
                case Strength:
                case Balance:
                    Motion.Separate(p, rival);
                    return p.X - 1200;
                case Stamina:
                case NaturalFitness:
                case Resilience:
                    p.Speed = rng.NextInt(90, 140);
                    for (int i = 0; i < 10 * 60 * MatchMath.Hertz; i++)
                    {
                        if (p.X > 100000) p.TargetX = 0;
                        if (p.X < 5000) p.TargetX = 105000;
                        Motion.Step(p);
                    }
                    return -p.Fatigue;
                case SprintRecovery:
                    p.Sprint = 0;
                    p.Speed = 50;
                    for (int i = 0; i < 80; i++) Motion.Step(p);
                    return p.Sprint;
                case Tackling:
                case Anticipation:
                case Dribbling:
                case Aggression:
                    rival.X = p.X + rng.NextInt(650, 1151);
                    int outcomes = 0;
                    for (int i = 0; i < 128; i++)
                    {
                        var outcome = a == Dribbling ? Duels.Challenge(rival, p, 65, rng)
                            : Duels.Challenge(p, rival, 65, rng);
                        if (a == Aggression ? outcome >= DuelResult.Foul :
                            a == Dribbling ? outcome == DuelResult.Miss : outcome == DuelResult.Won)
                            outcomes++;
                    }
                    return outcomes;
                case Jumping:
                case Bravery:
                    var ball = new MatchBall { X = p.X + 100, Y = p.Y, Z = rng.NextInt(1880, 2250), Age = 14, VZ = -74 };
                    int wins = 0;
                    for (int i = 0; i < 128; i++)
                        if (Duels.Air(p, rival, ball, rng) == p) wins++;
                    return wins;
                case GoalPositioning:
                    Keeping.Position(p, new MatchBall { X = 22000, Y = 46500 });
                    return -Math.Abs(12500 * p.TargetX / 22000 - (p.TargetY - 34000));
                case RushingOut:
                    Keeping.Position(p, new MatchBall { X = 9200, Y = 34000, Action = MatchAction.Dribble });
                    return p.TargetX;
                case CommandOfArea:
                    Keeping.Position(p, new MatchBall
                    {
                        X = 8000,
                        Y = 26900,
                        Z = 2500,
                        VY = 470,
                        Action = MatchAction.Cross
                    });
                    return p.Speed;
                default:
                    return Saves(p, a, rng);
            }
        }

        private static int Saves(MatchPlayer p, PlayerAttribute a, SimulationRandom rng)
        {
            int value = 0;
            bool cross = a is ClaimingCrosses or Punching;
            for (int offset = 0; offset < 3000; offset += 50)
            {
                var ball = new MatchBall
                {
                    X = p.X,
                    Y = p.Y + offset,
                    Z = cross ? 2130 : 800,
                    VX = -1050,
                    Age = cross ? 22 : 8,
                    Action = cross ? MatchAction.Cross :
                        a == OneOnOnes ? MatchAction.Dribble : MatchAction.Shoot
                };
                var outcome = Keeping.TrySave(p, ball, a == SavingPenalties, rng);
                if (a is Handling or ClaimingCrosses)
                    value += outcome == SaveResult.Caught ? 1 : 0;
                else if (a == Punching)
                    value += outcome == SaveResult.Punched ? ball.VX : 0;
                else if (outcome != SaveResult.Miss)
                    value++;
            }
            return value;
        }
    }
}
