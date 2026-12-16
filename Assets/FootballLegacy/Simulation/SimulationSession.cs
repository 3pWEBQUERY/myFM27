using System;

namespace FootballLegacy.Simulation
{
    public interface ISimulationQueries<out TView>
    {
        TView Query();
    }

    public interface ISimulationCommands<in TCommand>
    {
        void Execute(TCommand command);
    }

    // Befehle nacheinander ausführen. Die Projektion muss eine vom veränderlichen
    // Zustand getrennte Ansicht liefern.
    public sealed class SimulationSession<TState, TCommand, TView> :
        ISimulationQueries<TView>, ISimulationCommands<TCommand>
    {
        private readonly Func<TState, TCommand, TState> transition;
        private readonly Func<TState, TView> project;
        private TState state;

        public SimulationSession(TState initialState,
            Func<TState, TCommand, TState> transition, Func<TState, TView> project)
        {
            this.transition = transition ?? throw new ArgumentNullException(nameof(transition));
            this.project = project ?? throw new ArgumentNullException(nameof(project));
            state = initialState;
        }

        public TView Query() => project(state);

        public void Execute(TCommand command)
        {
            state = transition(state, command);
        }
    }
}
