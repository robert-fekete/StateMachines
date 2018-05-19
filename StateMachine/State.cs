using System;
using System.Collections.Generic;
using System.Linq;

namespace StateMachines
{
    internal class State<InputType>
    {
        private readonly IList<Transition<InputType>> transitions = new List<Transition<InputType>>();
        
        public void Process(InputType input)
        {
            var transition = transitions.Where(t => t.IsMatch(input)).FirstOrDefault();
            if (transition == null)
            {
                throw new InvalidOperationException($"No transition is defined for the given input: {input}");
            }

            transition.Execute(input);
        }

        public void Add(Transition<InputType> transition)
        {
            transitions.Add(transition);
        }
    }
}

