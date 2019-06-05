using System;
using System.Collections.Generic;

namespace StateMachines.Factory.Configuration.Templates
{
    internal class VoidTransitionTemplate<InputType> : ITransitionTemplate<InputType>
    {
        private readonly Predicate<InputType> condition;
        private readonly Action<InputType> callback;    // Can be null
        private readonly Action<ITransitionHandler<InputType>> transition;

        public VoidTransitionTemplate(Predicate<InputType> condition, Action<InputType> callback, 
                Action<ITransitionHandler<InputType>> transition)
        {
            this.condition = condition;
            this.callback = callback;
            this.transition = transition;
        }

        public Transition<InputType> Create(Dictionary<string, State<InputType>> stateObjects, ITransitionHandler<InputType> transitionHandler)
        {
            return new Transition<InputType>(condition, callback, () => transition(transitionHandler));
        }
    }
}
