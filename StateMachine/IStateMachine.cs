namespace StateMachines
{
    public interface IStateMachine<InputType>
    {
        void Feed(InputType input);
    }
}
