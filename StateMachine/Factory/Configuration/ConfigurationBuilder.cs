using System;
using System.Collections.Generic;
using StateMachines.Factory.Configuration.Templates;

namespace StateMachines.Factory.Configuration
{
    internal class ConfigurationBuilder<InputType>
    {
        private readonly IDictionary<string, IList<ITransitionTemplate<InputType>>> configuration = new Dictionary<string, IList<ITransitionTemplate<InputType>>>();
        private string startingState = string.Empty;
        private Action<InputType> errorHandler;

        internal void AddState(string name)
        {
            configuration[name] = new List<ITransitionTemplate<InputType>>();
        }

        internal void AddTransition(string state, ITransitionTemplate<InputType> template)
        {
            configuration[state].Add(template);
        }

        internal void SetStartingState(string state)
        {
            startingState = state;
        }

        internal void SetErrorHandler(Action<InputType> errorHandler)
        {
            this.errorHandler = errorHandler;
        }

        internal Configuration<InputType> Build()
        {
            var config = new Configuration<InputType>(configuration, startingState, errorHandler);
            var validator = new ConfigurationValidator<InputType>(config);
            validator.Validate();

            return config;
        }
    }
}
