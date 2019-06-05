using StateMachines.Factory.Configuration;
using StateMachines.Factory.Configuration.Templates;
using System;
using System.Collections.Generic;
using System.Text;

namespace StateMachines
{
    public class StateBuilder<InputType>
    {
        private readonly ConfigurationBuilder<InputType> configBuilder;
        private readonly string stateName;

        internal StateBuilder(ConfigurationBuilder<InputType> configBuilder, string stateName)
        {
            this.configBuilder = configBuilder;
            this.stateName = stateName;
        }

        public StateBuilder<InputType> AddPushStateTransition(string nextState, Predicate<InputType> condition)
        {
            return AddPushStateTransition(nextState, condition, null);
        }

        public StateBuilder<InputType> AddPushStateTransition(string nextState, Predicate<InputType> condition,
        Action<InputType> callback)
        {
            configBuilder.AddTransition(stateName, new StateTransitionTemplate<InputType>(nextState,
                                condition, callback, (transitionHandler, state) => transitionHandler.PushState(state)));

            return this;
        }

        public StateBuilder<InputType> AddPopStateTransition(Predicate<InputType> condition)
        {
            return AddPopStateTransition(condition, null);
        }

        public StateBuilder<InputType> AddPopStateTransition(Predicate<InputType> condition, Action<InputType> callback)
        {
            configBuilder.AddTransition(stateName, new VoidTransitionTemplate<InputType>(condition,
                                callback, transitionHandler => transitionHandler.PopState()));

            return this;
        }

        public StateBuilder<InputType> AddChangeStateTransition(string nextState, Predicate<InputType> condition)
        {
            return AddChangeStateTransition(nextState, condition, null);
        }

        public StateBuilder<InputType> AddChangeStateTransition(string nextState, Predicate<InputType> condition,
            Action<InputType> callback)
        {
            configBuilder.AddTransition(stateName, new StateTransitionTemplate<InputType>(nextState, 
                                condition, callback, (transitionHandler, state) => transitionHandler.ChangeState(state)));

            return this;
        }
        public StateBuilder<InputType> AddSelfLoopTransition(Predicate<InputType> condition)
        {
            return AddSelfLoopTransition(condition, null);
        }

        public StateBuilder<InputType> AddSelfLoopTransition(Predicate<InputType> condition, Action<InputType> callback)
        {
            configBuilder.AddTransition(stateName, new VoidTransitionTemplate<InputType>(condition, callback, _ => { }));

            return this;
        }
    }
}
