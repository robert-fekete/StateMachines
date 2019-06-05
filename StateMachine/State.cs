using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace StateMachines
{
    [DebuggerDisplay("State: {Name}")]
    internal class State<InputType>
    {
        private readonly IList<Transition<InputType>> transitions = new List<Transition<InputType>>();
        private Action<InputType> undefinedInputHandler;

        public string Name { get; }

        public State(string name, Action<InputType> undefinedInputHandler)
        {
            Name = name;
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

