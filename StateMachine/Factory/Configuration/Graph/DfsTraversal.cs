using System;
using System.Collections.Generic;

namespace StateMachines.Factory.Configuration.Graph
{
    internal class DfsTraversal<NodeType>
    {
        private readonly Func<NodeType, IEnumerable<NodeType>> edgeGenerator;

        public DfsTraversal(Func<NodeType, IEnumerable<NodeType>> edgeGenerator)
        {
            this.edgeGenerator = edgeGenerator;
        }

        public void Traverse(Action<NodeType> callback, NodeType startingNode)
        {
            var visited = new HashSet<NodeType>();
            var stack = new Stack<NodeType>();
            stack.Push(startingNode);

            while (stack.Count > 0)
            {
                var node = stack.Pop();
                if (visited.Contains(node))
                {
                    continue;
                }

                visited.Add(node);
                callback(node);

                foreach(var next in edgeGenerator(node))
                {
                    stack.Push(next);
                }
            }
        }
    }
}
