using System;

namespace StateMachines
{
    internal class Transition<InputType>
    {
        public readonly Action<InputType> Callback; // Can be null
        public readonly Action GoNextState;
        
        public Transition(Predicate<InputType> condition, Action<InputType> callback, Action goNextState)
        {
            Callback = callback;
            IsMatch = condition;
            GoNextState = goNextState;
        }

        public Predicate<InputType> IsMatch { get; }

        public void Execute(InputType input)
        {
            Callback?.Invoke(input);
            GoNextState();
        }
    }
}
