using Microsoft.VisualStudio.TestTools.UnitTesting;
using StateMachines;
using System;
using System.Diagnostics.CodeAnalysis;

namespace StateMachineIntegrationTests
{
    [ExcludeFromCodeCoverage]
    [TestClass]
    public class ValidationTests
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestNotDefiningStartingState()
        {
            var statemachine = StateMachineBuilder<char>.Create()
                                .AddState("A")
                                    .AddChangeStateTransition("B", c => c == '1', c => { })
                                .AddState("B")
                                .Build();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestStartingStateDoesntExist()
        {
            var statemachine = StateMachineBuilder<char>.Create()
                                .AddState("A")
                                    .AddChangeStateTransition("B", c => c == '1', c => { })
                                .AddState("B")
                                .SetStartingState("C")
                                .Build();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestTargetStateDoesntExist()
        {
            var statemachine = StateMachineBuilder<char>.Create()
                                .AddState("A")
                                    .AddChangeStateTransition("B", c => c == '1', c => { })
                                .SetStartingState("A")
                                .Build();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSomeStatesAreUnreachableThroughTransitions()
        {
            var statemachine = StateMachineBuilder<char>.Create()
                                .AddState("A")
                                    .AddChangeStateTransition("B", c => c == '1', c => { })
                                .AddState("B")
                                    .AddChangeStateTransition("C", c => c == '1', c => { })
                                .AddState("C")
                                    .AddChangeStateTransition("A", c => c == '1', c => { })
                                .AddState("D")
                                    .AddChangeStateTransition("E", c => c == '1', c => { })
                                .AddState("E")
                                    .AddChangeStateTransition("D", c => c == '1', c => { })
                                .SetStartingState("A")
                                .Build();
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestNoTransitionIsDefinedForInput()
        {
            var statemachine = StateMachineBuilder<char>.Create()
                                .AddState("A")
                                    .AddChangeStateTransition("B", c => c == '1', c => { })
                                .AddState("B")
                                .SetStartingState("A")
                                .Build();

            statemachine.Feed('x');
        }
    }
}
