namespace StateMachines
{
    internal interface ITransitionHandler<InputType>
    {
        void PopState();
        void PushState(State<InputType> state);
        void ChangeState(State<InputType> state);
    }
}