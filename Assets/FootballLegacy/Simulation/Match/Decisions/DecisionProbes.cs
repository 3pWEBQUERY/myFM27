using System;
using System.Linq;

namespace FootballLegacy.Simulation
{
    // Gepaarte Versuche mit Profilen aus der erzeugten Spielwelt. Die Messung
    // ruft dieselbe Entscheidung wie die Live-Partie auf und ändert keine Weltdaten.
    internal static class DecisionProbes
    {
        internal static (decimal Change, decimal UnrelatedChange) Measure(MatchFactory factory,
            string name, int trials)
        {
            if (trials < 100) throw new ArgumentOutOfRangeException(nameof(trials));
            bool instruction = name is "Mentality" or "Tempo" or "Width" or "Passing" or "Risk"
                or "Press" or "Line" or "Tackling" or "TimeWasting";
            PlayerAttribute attribute = default;
            if (!instruction && (!Enum.TryParse(name, out attribute) || attribute.ToString() != name))
                throw new ArgumentException("Unbekannte Messreihe.", nameof(name));
            bool keeper = name is "Communication" or "Footwork";
            var profiles = factory.World.Persons.Where(person => person.Job == Occupation.Player)
                .Select(person => person.Profile)
                .Where(p => (p.PrimaryPosition == Position.Goalkeeper) == keeper &&
                    (attribute != PlayerAttribute.Anticipation || p.Attribute(PlayerAttribute.Vision) <= 15) &&
                    (instruction || p.HasAttribute(attribute) && p.Attribute(attribute) <= 15))
                .Take(256).ToArray();
            if (profiles.Length == 0)
                throw new InvalidOperationException("Kein Spieler für die Attributmessung vorhanden.");

            var engine = new DecisionEngine(factory.RoleText);
            var partner = factory.World.Persons.First(person => person.Job == Occupation.Player &&
                person.Profile.PrimaryPosition == Position.CentralMidfield).Profile;
            var entries = new SimulationRandom(0x4d452d31302d3136UL);
            decimal effect = 0, control = 0;
            for (int i = 0; i < trials; i++)
            {
                var profile = profiles[entries.NextInt(0, profiles.Length)];
                ulong seed = entries.NextUInt64();
                var low = Sample(engine, profile, partner, seed, name, instruction, attribute, false);
                var high = Sample(engine, profile, partner, seed, name, instruction, attribute, true);
                effect += high.Measure - low.Measure;
                // Absolute Differenz, damit gegenläufige Kontrollfehler nicht verschwinden.
                control += Math.Abs(high.Control - low.Control);
            }
            return (effect / trials, control / trials);
        }

        private static TeamPlan Instructions(string name, int value)
        {
            var plan = new TeamPlan();
            switch (name)
            {
                case "Mentality": plan.Mentality = value; break;
                case "Tempo": plan.Tempo = value; break;
                case "Width": plan.Width = value; break;
                case "Passing": plan.Passing = value; break;
                case "Risk": plan.Risk = value; break;
                case "Press": plan.Press = value; break;
                case "Line": plan.Line = value; break;
                case "Tackling": plan.Tackling = value; break;
                case "TimeWasting": plan.TimeWasting = value; break;
            }
            return plan;
        }

        private static (int Measure, int Control) Sample(DecisionEngine engine, PlayerProfile profile,
            PlayerProfile partner, ulong seed, string name, bool instruction, PlayerAttribute attribute, bool raise)
        {
            var rng = new SimulationRandom(seed);
            var plan = Instructions(name, raise ? 75 : 25);
            var players = new MatchPlayer[22];
            int subject = profile.PrimaryPosition == Position.Goalkeeper ? 0 : 6;
            MatchPlayer Place(int index, int x, int y)
            {
                var player = new MatchPlayer(index, index == subject ? profile : partner)
                {
                    X = x,
                    BaseX = x,
                    Y = y,
                    BaseY = y,
                    Role = 5,
                    DefRole = 13
                };
                players[index] = player;
                return player;
            }

            int offset = rng.NextInt(-700, 701);
            var p = Place(subject, subject == 0 ? 6000 : 42000, 34000 + offset);
            if (p.Keeper) p.Role = 0;
            if (!instruction && raise) p.Boost(attribute, 5);

            MatchPlayer carrier;
            switch (name)
            {
                case "Positioning":
                case "Marking":
                case "Leadership":
                case "Line":
                    p.X = p.BaseX = 22000;
                    p.DefRole = 11;
                    carrier = Place(16, 39500 + offset, 41000);
                    if (name is "Positioning" or "Marking") Place(15, 25500, 37500);
                    if (name == "Leadership") Place(3, 35500, 44000);
                    break;
                case "OffTheBall":
                case "Mentality":
                case "Width":
                    p.Role = 8;
                    p.Y = p.BaseY = 49000;
                    carrier = Place(7, 55000 + offset, 28500);
                    break;
                case "Press":
                case "WorkRate":
                case "Tackling":
                    int gap = name == "Tackling" ? 1430 : name == "Press" ? 12000 + offset : 4900;
                    carrier = Place(16, p.X + gap, p.Y);
                    break;
                default:
                    carrier = p;
                    Place(7, p.X + 10800 + offset, 35500).VX = 155;
                    if (name != "Bravery") Place(15, p.X + 2400, p.Y - 950);
                    break;
            }
            var ball = new MatchBall { X = carrier.X, Y = carrier.Y };
            void Decide() => engine.Think(p, players, ball, carrier.Index, carrier.Side, plan, 92000, -1, rng);
            Decide();

            int Score(MatchAction action)
            {
                int value = p.Options[(int)action];
                if (value == -1000) throw new InvalidOperationException($"Fehlende Option bei «{name}».");
                return value;
            }
            // Bei gleichbleibender Lage soll ein entscheidungsstarker Spieler
            // weniger stark schwanken. Acht unabhängige Paare pro Spielprofil.
            int Dispersion()
            {
                int sum = 0;
                for (int i = 0; i < 8; i++)
                {
                    int first = Score(MatchAction.Shoot);
                    Decide();
                    sum += Math.Abs(Score(MatchAction.Shoot) - first);
                    if (i < 7) Decide();
                }
                return sum;
            }
            int Foul()
            {
                var duel = Duels.Challenge(p, carrier, plan.Tackling, rng);
                return duel is DuelResult.Foul or DuelResult.Reckless or DuelResult.TacticalFoul ? 1 : 0;
            }
            int ProjectionError()
            {
                // Nach dem Abdrehen läuft der Mitspieler 0,9 s im Rücken weiter.
                var mate = players[7];
                p.FacingX = -1000;
                mate.X += 18 * mate.VX;
                engine.Think(p, players, ball, carrier.Index, carrier.Side, plan, 92018, -1, rng);
                return Math.Abs(mate.X - p.Vision.Contacts[7].X);
            }
            int measured = name switch
            {
                "Vision" => -p.Vision.NextScan,
                "Anticipation" => -ProjectionError(),
                "Concentration" => -p.Reaction,
                "Decisions" => -Dispersion(),
                "Flair" or "Dribbling" or "Footwork" => Score(MatchAction.Dribble),
                "Composure" or "Bravery" or "Risk" => Score(MatchAction.Shoot),
                "Determination" => Score(MatchAction.Through),
                "Teamwork" or "Tempo" => Score(MatchAction.Foot),
                "Communication" => Score(MatchAction.Lead),
                "Mentality" or "OffTheBall" or "Line" or "Marking" => p.TargetX,
                "Leadership" => p.TargetY,
                "Positioning" => -Math.Abs(p.TargetY - players[15].Y),
                "WorkRate" or "Press" => p.Speed,
                "Width" => Math.Abs(p.TargetY - 34000),
                "Passing" => -Score(MatchAction.Foot),
                "TimeWasting" => Score(MatchAction.Hold),
                "Tackling" => Foul(),
                _ => throw new ArgumentException("Keine Entscheidungskennzahl für dieses Attribut.", nameof(name))
            };
            int control = name switch
            {
                "Anticipation" => Score(MatchAction.Shoot),
                "Concentration" => Score(MatchAction.Foot),
                _ => p.Reaction
            };
            return (measured, control);
        }
    }
}
