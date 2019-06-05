using System;
using System.Collections.Generic;
using System.Linq;
using StateMachines.Factory.Configuration.Templates;

namespace StateMachines.Factory.Configuration
{
    internal class Configuration<InputType>
    {
        private readonly IDictionary<string, IList<ITransitionTemplate<InputType>>> configuration;

        public Configuration(IDictionary<string, IList<ITransitionTemplate<InputType>>> configuration, string startingState, Action<InputType> errorHandler)
        {
            this.configuration = configuration;
            StartingState = startingState;
            ErrorHandler = errorHandler;
        }

        public IEnumerable<string> States => configuration.Keys;
        public string StartingState { get; }

        public Action<InputType> ErrorHandler { get; }

        internal IEnumerable<ITransitionTemplate<InputType>> GetTemplates(string name)
        {
            return configuration.Where(kvp => kvp.Key == name).SelectMany(kvp => kvp.Value);
        }

        internal IEnumerable<IStateToStateTransition> GetStateTransitions(string name)
        {
            return configuration.Where(kvp => kvp.Key == name)
                                .SelectMany(kvp => kvp.Value)
                                .Where(t => t is IStateToStateTransition)
                                .Cast<IStateToStateTransition>();
        }

        internal bool HasState(string name)
        {
            return configuration.ContainsKey(name);
        }
    }
}
