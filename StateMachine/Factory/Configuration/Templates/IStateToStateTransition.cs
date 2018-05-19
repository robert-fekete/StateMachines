namespace StateMachines.Factory.Configuration.Templates
{
    internal interface IStateToStateTransition
    {
        string TargetStateName { get; }
    }
}
