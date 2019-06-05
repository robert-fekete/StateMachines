using System;
using System.Collections.Generic;

namespace StateMachines.Factory.Configuration.Templates
{
    internal class StateTransitionTemplate<InputType> : ITransitionTemplate<InputType>, IStateToStateTransition
    {
        private readonly string nextState;
        private readonly Predicate<InputType> condition;
        private readonly Action<InputType> callback;    // Can be null
        private readonly Action<ITransitionHandler<InputType>, State<InputType>> transition;

        public StateTransitionTemplate(string nextState, Predicate<InputType> condition, Action<InputType> callback, 
                Action<ITransitionHandler<InputType>, State<InputType>> transition)
        {
            this.nextState = nextState;
            this.condition = condition;
            this.callback = callback;
            this.transition = transition;
        }

        string IStateToStateTransition.TargetStateName => nextState;

        public Transition<InputType> Create(Dictionary<string, State<InputType>> stateObjects, ITransitionHandler<InputType> transitionHandler)
        {
            var state = stateObjects[nextState];

            return new Transition<InputType>(condition, callback, () => transition(transitionHandler, state));
        }
    }
}
