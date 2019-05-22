using System;
using StateMachines.Factory;
using StateMachines.Factory.Configuration;
using StateMachines.Factory.Configuration.Templates;

namespace StateMachines
{
    public class StateMachineBuilder<InputType>
    {
        private readonly ConfigurationBuilder<InputType> configBuilder = new ConfigurationBuilder<InputType>();
        private string startingState = string.Empty;
        
        public static StateMachineBuilder<InputType> Create()
        {
            return new StateMachineBuilder<InputType>();
        }

        public StateMachineBuilder<InputType> AddState(string name)
        {
            configBuilder.AddState(name);

            return this;
        }

        public StateMachineBuilder<InputType> AddState(string name, Action<StateBuilder<InputType>> stateBuilderAction)
        {
            configBuilder.AddState(name);

            var stateBuilder = new StateBuilder<InputType>(configBuilder, name);
            stateBuilderAction(stateBuilder);

            return this;
        }

        public StateMachineBuilder<InputType> SetStartingState(string name)
        {
            startingState = name;

            return this;
        }

        public IStateMachine<InputType> Build()
        {
            var configuration = configBuilder.Build(startingState);
            var factory = new StateMachineFactory<InputType>(configuration);

            return factory.Create();
        }
    }
}
