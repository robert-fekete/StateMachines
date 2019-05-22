using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StateMachines;

namespace StateMachineIntegrationTests
{
    [ExcludeFromCodeCoverage]
    [TestClass]
    public class CreationalTests
    {
        /// <summary>
        /// Basic state machine that goes to higher numbered states if a higher input comes and to a lower 
        /// state if lower comes.
        /// </summary>
        [TestMethod]
        public void CreateValidAcyclicStateMachine()
        {
            var actual = new List<string>();
            var stateMachine = StateMachineBuilder<int>.Create()
                                    .AddState("1", state =>
                                        state.AddSelfLoopTransition(i => i <= 1, i => actual.Add("11"))
                                             .AddChangeStateTransition("2", i => i > 1, i => actual.Add("12")))
                                    .AddState("2", state =>
                                        state.AddChangeStateTransition("1", i => i < 2, i => actual.Add("21"))
                                             .AddSelfLoopTransition(i => i == 2, i => actual.Add("22"))
                                             .AddChangeStateTransition("3", i => i > 2, i => actual.Add("23")))
                                    .AddState("3")
                                    .SetStartingState("1")
                                    .Build();

            foreach (var i in new[] { 1, 1, 2, 1, 2, 3 })
            {
                stateMachine.Feed(i);
            }

            var expected = new string[] { "11", "11", "12", "21", "12", "23" };
            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Similar like before, but not states go into each other in a loop. Whatever the input is, the state 
        /// machine changes into that state.
        /// </summary>
        [TestMethod]
        public void CreateValidCyclicStateMachine()
        {
            var actual = new List<string>();
            var stateMachine = StateMachineBuilder<int>.Create()
                                    .AddState("1", state => 
                                        state.AddChangeStateTransition("3", i => i == 3, i => actual.Add("13"))
                                             .AddSelfLoopTransition(i => i == 1, i => actual.Add("11"))
                                             .AddChangeStateTransition("2", i => i == 2, i => actual.Add("12")))
                                    .AddState("2", state =>
                                        state.AddChangeStateTransition("1", i => i < 2, i => actual.Add("21"))
                                             .AddSelfLoopTransition(i => i == 2, i => actual.Add("22"))
                                             .AddChangeStateTransition("3", i => i > 2, i => actual.Add("23")))
                                    .AddState("3", state =>
                                        state.AddChangeStateTransition("2", i => i == 2, i => actual.Add("32"))
                                             .AddSelfLoopTransition(i => i == 3, i => actual.Add("33"))
                                             .AddChangeStateTransition("1", i => i == 1, i => actual.Add("31")))
                                    .SetStartingState("1")
                                    .Build();

            foreach (var i in new[] { 1, 2, 3, 2, 1, 3, 1 })
            {
                stateMachine.Feed(i);
            }

            var expected = new string[] { "11", "12", "23", "32", "21", "13", "31" };
            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// The state machine counts the "level" of paranthesis. Openning brackets raise the level, closing brackets lowers the level.
        /// Also, 'p' toggles between "printing" (test output) the level or not.
        /// </summary>
        [TestMethod]
        public void CreatePushPopStateMachine()
        {
            var actual = new List<string>();
            var stateMachine = StateMachineBuilder<char>.Create()
                                    .AddState("A", state =>
                                        state.AddPushStateTransition("B", c => c == '(', c => {  })
                                             .AddSelfLoopTransition(c => c == 'p', c => actual.Add("A"))
                                             .AddPopStateTransition(c => c == ')', c => { }))
                                    .AddState("B", state =>
                                        state.AddPushStateTransition("C", c => c == '(', c => {  })
                                             .AddSelfLoopTransition(c => c == 'p', c => actual.Add("B"))
                                             .AddPopStateTransition(c => c == ')', c => { }))
                                    .AddState("C", state =>
                                        state.AddPushStateTransition("D", c => c == '(', c => {  })
                                             .AddSelfLoopTransition(c => c == 'p', c => actual.Add("C"))
                                             .AddPopStateTransition(c => c == ')', c => { }))
                                    .AddState("D", state =>
                                        state.AddPopStateTransition(c => c == ')', c => { })
                                             .AddSelfLoopTransition(c => c == 'p', c => actual.Add("D")))
                                    .SetStartingState("A")
                                    .Build();

            foreach (var c in "(((pp)p)p(p)p)p")
            {
                stateMachine.Feed(c);
            }

            var expected = new string[] { "D", "D", "C", "B", "C","B", "A" };
            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
