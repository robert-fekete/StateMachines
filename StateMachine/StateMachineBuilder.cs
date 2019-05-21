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
        private string currentState = string.Empty;
        
        public static StateMachineBuilder<InputType> Create()
        {
            return new StateMachineBuilder<InputType>();
        }

        public StateMachineBuilder<InputType> AddState(string name)
        {
            configBuilder.AddState(name);
            currentState = name;

            return this;
        }

        public StateMachineBuilder<InputType> SetStartingState(string name)
        {
            startingState = name;

            return this;
        }

        public StateMachineBuilder<InputType> AddPushStateTransition(string nextState, Predicate<InputType> condition,
            Action<InputType> callback)
        {
            configBuilder.AddTransition(currentState, 
                                        new StateTransitionTemplate<InputType>(nextState, condition, callback, 
                                                                               ((transitionHandler, state) => transitionHandler.PushState(state))));

            return this;
        }

        public StateMachineBuilder<InputType> AddPopStateTransition(Predicate<InputType> condition, Action<InputType> callback)
        {
            configBuilder.AddTransition(currentState, 
                                        new VoidTransitionTemplate<InputType>(condition, callback, transitionHandler => transitionHandler.PopState()));

            return this;
        }

        public StateMachineBuilder<InputType> AddChangeStateTransition(string nextState, Predicate<InputType> condition,
            Action<InputType> callback)
        {
            configBuilder.AddTransition(currentState,
                                        new StateTransitionTemplate<InputType>(nextState, condition, callback,
                                                                               ((transitionHandler, state) => transitionHandler.ChangeState(state))));

            return this;
        }

        public StateMachineBuilder<InputType> AddSelfLoopTransition(Predicate<InputType> condition, Action<InputType> callback)
        {
            configBuilder.AddTransition(currentState, new VoidTransitionTemplate<InputType>(condition, callback, _ => { }));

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
