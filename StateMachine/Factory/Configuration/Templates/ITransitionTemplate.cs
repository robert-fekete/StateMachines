using System.Collections.Generic;

namespace StateMachines.Factory.Configuration.Templates
{
    internal interface ITransitionTemplate<InputType>
    {
        Transition<InputType> Create(Dictionary<string, State<InputType>> stateObjects, ITransitionHandler<InputType> transitionHandler);
    }
}