using System;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation
{
    // Paarversuche für ME-05. Jeder Versuch geht durch denselben Kontakt wie im Spiel.
    internal static class BallProbes
    {
        private readonly struct Contact
        {
            private readonly MatchAction action;
            private readonly int distance, height;
            private readonly Restart restart;

            internal Contact(MatchAction action, int distance = 11000, int height = 110, Restart restart = Restart.None)
            {
                this.action = action;
                this.distance = distance;
                this.height = height;
                this.restart = restart;
            }

            internal void Execute(MatchPlayer player, SimulationRandom impulses, MatchBall ball)
            {
                ball.X = player.X;
                ball.Y = player.Y;
                ball.Z = height;
                ball.VX = ball.VY = ball.VZ = ball.Spin = 0;
                FootballLegacy.Simulation.Kicking.Kick(ball, player, action, player.X + distance, player.Y,
                    0, PitchSurface.Dry, false, restart, impulses);
            }
        }

        private static Contact? Scenario(PlayerAttribute attribute) => attribute switch
        {
            FirstTouch or Dribbling => new Contact(MatchAction.Dribble),
            Passing or Footwork => new Contact(MatchAction.Foot),
            Crossing => new Contact(MatchAction.Cross),
            Finishing => new Contact(MatchAction.Shoot),
            LongShots => new Contact(MatchAction.Shoot, 23000),
            Heading => new Contact(MatchAction.Shoot, height: 1750),
            Technique => new Contact(MatchAction.Through),
            FreeKicks => new Contact(MatchAction.Shoot, 22000, restart: Restart.DirectFreeKick),
            Corners => new Contact(MatchAction.Cross, 28000, restart: Restart.Corner),
            Penalties => new Contact(MatchAction.Shoot, restart: Restart.Penalty),
            LongThrows => new Contact(MatchAction.Foot, 15000, 1800, Restart.ThrowIn),
            PlayerAttribute.Kicking => new Contact(MatchAction.Clear, 44000, restart: Restart.GoalKick),
            Throwing => new Contact(MatchAction.Lead, 22000, 1750),
            _ => null
        };

        internal static bool Supports(PlayerAttribute attribute) => Scenario(attribute).HasValue;

        internal static (decimal Change, decimal UnrelatedChange) Measure(WorldRules rules, string name, int trials)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (trials < 100) throw new ArgumentOutOfRangeException(nameof(trials));
            if (!Enum.TryParse(name, out PlayerAttribute attribute) || attribute.ToString() != name ||
                Scenario(attribute) is not Contact target)
                throw new ArgumentException("Kein Ballversuch für dieses Attribut.", nameof(name));

            bool keeper = attribute is PlayerAttribute.Kicking or Footwork or Throwing;
            var position = keeper ? Position.Goalkeeper : Position.CentralMidfield;
            var profile = PlayerProfile.Generate(new SimulationRandom(7), position, 65, 23, rules.Players);
            var original = new MatchPlayer(keeper ? 0 : 8, profile) { X = 52500, Y = 34000, Fatigue = 0 };
            var boosted = new MatchPlayer(original.Index, profile) { X = original.X, Y = original.Y, Fatigue = 0 };
            boosted.Boost(attribute, 5);
            if (boosted.Skill(attribute) != original.Skill(attribute) + 5)
                throw new InvalidOperationException("Attributgrenze verhindert den Vergleich mit fünf Zusatzpunkten.");

            var control = attribute switch
            {
                Footwork => new Contact(MatchAction.Lead, height: 1700),
                PlayerAttribute.Kicking or Throwing or LongThrows => new Contact(MatchAction.Foot),
                _ => new Contact(MatchAction.Foot, height: 1800, restart: Restart.ThrowIn)
            };
            var before = new MatchBall();
            var after = new MatchBall();
            var reference = new SimulationRandom(197309);
            var changed = new SimulationRandom(reference.State);
            var controlReference = new SimulationRandom(1559);
            var controlChanged = new SimulationRandom(controlReference.State);
            long reduction = 0, unrelated = 0;
            for (int i = 0; i < trials; i++)
            {
                target.Execute(original, reference, before);
                target.Execute(boosted, changed, after);
                // Querfehler auf 10 m in mm. Die Zielrichtung ist die positive x-Achse.
                reduction += Math.Abs(10000L * before.VY / before.VX) - Math.Abs(10000L * after.VY / after.VX);

                control.Execute(original, controlReference, before);
                control.Execute(boosted, controlChanged, after);
                // Absolute Änderungen je Kontrollkontakt erlauben keine gegenseitige Aufhebung.
                unrelated += Math.Abs(before.VX - after.VX) + Math.Abs(before.VY - after.VY) + Math.Abs(before.VZ - after.VZ);
            }
            return (reduction / (decimal)trials, unrelated / (decimal)trials);
        }
    }
}
