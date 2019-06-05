using StateMachines.Factory;
using StateMachines.Factory.Configuration;
using System;

namespace StateMachines
{
    public class StateMachineBuilder<InputType>
    {
        private readonly ConfigurationBuilder<InputType> configBuilder = new ConfigurationBuilder<InputType>();
        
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
            configBuilder.SetStartingState(name);

            return this;
        }

        public StateMachineBuilder<InputType> SetErrorHandler(Action<InputType> errorHandler)
        {
            configBuilder.SetErrorHandler(errorHandler);

            return this;
        }

        public IStateMachine<InputType> Build()
        {
            var configuration = configBuilder.Build();
            var factory = new StateMachineFactory<InputType>(configuration);

            return factory.Create();
        }
    }
}
