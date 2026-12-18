using System;

namespace FootballLegacy.Simulation
{
    public sealed class MatchCommand
    {
        public readonly int Tick, Side, Slot, Substitute;
        private readonly TeamPlan plan;
        public TeamPlan Plan => plan?.Copy();

        private MatchCommand(int tick, int side)
        {
            if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick));
            if (side < 0 || side > 1) throw new ArgumentOutOfRangeException(nameof(side));
            Tick = tick;
            Side = side;
        }

        public MatchCommand(int tick, int side, TeamPlan plan) : this(tick, side)
        {
            this.plan = plan?.Copy() ?? throw new ArgumentNullException(nameof(plan));
            Slot = Substitute = -1;
        }

        public MatchCommand(int tick, int side, int slot, int substitute) : this(tick, side)
        {
            if (slot < 0 || slot > 10) throw new ArgumentOutOfRangeException(nameof(slot));
            if (substitute < 11 || substitute > 24) throw new ArgumentOutOfRangeException(nameof(substitute));
            Slot = slot;
            Substitute = substitute;
        }

        internal MatchCommand Copy() => plan != null
            ? new MatchCommand(Tick, Side, plan)
            : new MatchCommand(Tick, Side, Slot, Substitute);
    }
}
