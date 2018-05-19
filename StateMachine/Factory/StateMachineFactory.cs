using System.Collections.Generic;
using StateMachines.Factory.Configuration;

namespace StateMachines.Factory
{
    internal class StateMachineFactory<InputType>
    {
        private readonly Configuration<InputType> configuration;

        internal StateMachineFactory(Configuration<InputType> configuration)
        {
            this.configuration = configuration;
        }

        internal IStateMachine<InputType> Create()
        {
            var stateObjects = new Dictionary<string, State<InputType>>();
            foreach (var name in configuration.States)
            {
                stateObjects[name] = new State<InputType>();
            }

            var result = new StateMachine<InputType>(stateObjects[configuration.StartingState]);

            foreach (var name in configuration.States)
            {
                foreach (var template in configuration.GetTemplates(name))
                {
                    stateObjects[name].Add(template.Create(stateObjects, result));
                }
            }

            return result;
        }
    }
}
