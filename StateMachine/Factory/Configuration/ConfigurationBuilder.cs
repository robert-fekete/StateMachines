using System.Collections.Generic;
using StateMachines.Factory.Configuration.Templates;

namespace StateMachines.Factory.Configuration
{
    internal class ConfigurationBuilder<InputType>
    {
        private readonly IDictionary<string, IList<ITransitionTemplate<InputType>>> configuration = new Dictionary<string, IList<ITransitionTemplate<InputType>>>();
        
        internal void AddState(string name)
        {
            configuration[name] = new List<ITransitionTemplate<InputType>>();
        }

        internal void AddTransition(string state, ITransitionTemplate<InputType> template)
        {
            configuration[state].Add(template);
        }

        internal Configuration<InputType> Build(string startingState)
        {
            var config = new Configuration<InputType>(configuration, startingState);
            var validator = new ConfigurationValidator<InputType>(config);
            validator.Validate();

            return config;
        }
    }
}
