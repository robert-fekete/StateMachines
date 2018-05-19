using System;
using System.Collections.Generic;
using System.Linq;
using StateMachines.Factory.Configuration.Graph;

namespace StateMachines.Factory.Configuration
{
    internal class ConfigurationValidator<InputType>
    {
        private readonly Configuration<InputType> configuration;

        public ConfigurationValidator(Configuration<InputType> configuration)
        {
            this.configuration = configuration;
        }

        internal void Validate()
        {
            ValidateStartingState();
            ValidateTargetStates();
            ValidateStateReachability();
        }

        private void ValidateStartingState()
        {
            if (string.IsNullOrEmpty(configuration.StartingState))
            {
                throw new ArgumentNullException("Starting node is not set.");
            }

            if (!configuration.HasState(configuration.StartingState))
            {
                throw new ArgumentException($"Invalid starting state {configuration.StartingState}. There is no state definition for it.");
            }
        }

        private void ValidateTargetStates()
        {
            foreach (var name in configuration.States)
            {
                foreach (var transition in configuration.GetStateTransitions(name))
                {
                    if (!configuration.HasState(transition.TargetStateName))
                    {
                        throw new ArgumentException($"Transition from {name} to an invalid state: {transition.TargetStateName}");
                    }
                }
            }
        }

        private void ValidateStateReachability()
        {
            var dfsTraversal = new DfsTraversal<string>((state) => configuration.GetStateTransitions(state).Select(t => t.TargetStateName));

            var visitedStates = new HashSet<string>();
            dfsTraversal.Traverse((state) => visitedStates.Add(state), configuration.StartingState);

            foreach (var state in configuration.States)
            {
                if (!visitedStates.Contains(state))
                {
                    throw new ArgumentException($"State {state} is unreachable from {configuration.StartingState}");
                }
            }
        }
    }
}