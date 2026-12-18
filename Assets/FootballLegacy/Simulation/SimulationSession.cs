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

    // Befehle laufen auch aus mehreren Threads einzeln nacheinander. Eine Abfrage
    // sieht nur den Stand vor oder nach einem Befehl. Die Projektion muss eine vom
    // veränderlichen Zustand getrennte Ansicht liefern.
    public sealed class SimulationSession<TState, TCommand, TView> :
        ISimulationQueries<TView>, ISimulationCommands<TCommand>
    {
        private readonly Func<TState, TCommand, TState> transition;
        private readonly Func<TState, TView> project;
        private readonly object gate = new object();
        private TState state;

        public SimulationSession(TState initialState,
            Func<TState, TCommand, TState> transition, Func<TState, TView> project)
        {
            this.transition = transition ?? throw new ArgumentNullException(nameof(transition));
            this.project = project ?? throw new ArgumentNullException(nameof(project));
            state = initialState;
        }

        public TView Query()
        {
            lock (gate) return project(state);
        }

        public void Execute(TCommand command)
        {
            lock (gate) state = transition(state, command);
        }
    }
}
