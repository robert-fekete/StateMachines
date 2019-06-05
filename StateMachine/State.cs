using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace StateMachines
{
    [DebuggerDisplay("State: {name}")]
    internal class State<InputType>
    {
        private readonly IList<Transition<InputType>> transitions = new List<Transition<InputType>>();
        private readonly string name;
        private Action<InputType> undefinedInputHandler;

        public State(string name, Action<InputType> undefinedInputHandler)
        {
            this.name = name;
            this.undefinedInputHandler = undefinedInputHandler;
        }

        public void Process(InputType input)
        {
            var transition = transitions.Where(t => t.IsMatch(input)).FirstOrDefault();
            if (transition == null)
            {
                undefinedInputHandler(input);
            }

            transition.Execute(input);
        }

        public void Add(Transition<InputType> transition)
        {
            transitions.Add(transition);
        }
    }
}

