namespace StateMachines
{
    public interface IStateMachine<InputType>
    {
        void Feed(InputType input);
        bool VerifyEndState(string name);
    }
}
