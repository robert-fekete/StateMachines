using System.Collections.Generic;
using System.Diagnostics;

namespace StateMachines
{
    internal class StateMachine<InputType> : IStateMachine<InputType>, ITransitionHandler<InputType>
    {
        private readonly State<InputType> startingState;
        private readonly Stack<State<InputType>> states = new Stack<State<InputType>>();

        public StateMachine(State<InputType> startingState)
        {
            this.startingState = startingState;
            states.Push(startingState);
        }

        private State<InputType> CurrentState => states.Peek();

        public void Feed(InputType input)
        {
            var fromState = CurrentState.Name;

            CurrentState.Process(input);

            var toState = CurrentState.Name;

            Debug.WriteLine($"Moving from '{fromState}' to '{toState}' on input '{input}'");
        }

        public bool VerifyEndState(string name)
        {
            return states.Count == 1 && CurrentState.Name == name;
        }

        void ITransitionHandler<InputType>.PopState()
        {
            states.Pop();
        }

        void ITransitionHandler<InputType>.PushState(State<InputType> state)
        {
            states.Push(state);
        }

        void ITransitionHandler<InputType>.ChangeState(State<InputType> state)
        {
            states.Pop();
            states.Push(state);
        }
    }
}
