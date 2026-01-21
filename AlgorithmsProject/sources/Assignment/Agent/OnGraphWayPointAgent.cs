using GXPEngine;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

class OnGraphWayPointAgent : NodeGraphAgent
{
    private Queue<Node> _nodeQueue = new Queue<Node>();
    private List<Node> _path = new List<Node>();
    private Node _currentNode = null;

    public OnGraphWayPointAgent(NodeGraph pNodeGraph) : base(pNodeGraph)
    {
        SetOrigin(width / 2, height / 2);

        // If there are nodes in the graph, initialize the agent at a random node
        if (pNodeGraph.nodes.Count > 0)
        {
            _currentNode = pNodeGraph.nodes[Utils.Random(0, pNodeGraph.nodes.Count)];
            jumpToNode(_currentNode); // Sets the agent to the current node
        }

        // Add to the node click event
        pNodeGraph.OnNodeLeftClicked += onNodeClickHandler;
    }

    protected virtual void onNodeClickHandler(Node pNode)
    {
        _nodeQueue.Enqueue(pNode); // Adds the clicked node to the queue
        PrintQueue();
    }

    protected override void Update()
    {
        // Check if the agent has no path and there are nodes in the queue
        if (_path.Count == 0 && _nodeQueue.Count > 0)
        {
            Node nextNode = _nodeQueue.Dequeue(); // Dequeue the next node
            if (_currentNode != null)
            {
                _path = FindPath(_currentNode, nextNode); // Find a path to the next node
                if (_path.Count > 0)
                {
                    _currentNode = _path[0];
                }
            }
        }

        // If the agent has a path, move towards the next node
        if (_path.Count > 0)
        {
            if (moveTowardsNode(_path[0])) // Move towards the first node and check if arrived
            {
                _path.RemoveAt(0); // Remove the node from the path after arriving
                if (_path.Count > 0)
                {
                    _currentNode = _path[0]; // Update the current node to the next node in the path
                }
            }
        }
    }

    // Pathfinding method using Breadth-First Search (BFS) instead of A* (If you want to view the A* version scroll down to the code graveyard)
    private List<Node> FindPath(Node start, Node goal)
    {
        var queue = new Queue<Node>();
        var cameFrom = new Dictionary<Node, Node>();
        var visited = new HashSet<Node>();

        queue.Enqueue(start); // Start BFS from the starting node
        visited.Add(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == goal) // If we reached the goal, reconstruct the path
            {
                return ReconstructPath(cameFrom, current);
            }

            foreach (var neighbor in current.connections) // Explore each neighbor of the current node
            {
                if (!visited.Contains(neighbor)) // If the neighbor hasn't been visited
                {
                    queue.Enqueue(neighbor); // Enqueue the neighbor for further exploration
                    visited.Add(neighbor); // Mark the neighbor as visited
                    cameFrom[neighbor] = current; // Keep track of the path
                }
            }
        }

        return new List<Node>(); // Return an empty path if no path is found
    }

    private List<Node> ReconstructPath(Dictionary<Node, Node> cameFrom, Node current)
    {
        var totalPath = new List<Node> { current }; // Start constructing the path from the goal
        while (cameFrom.ContainsKey(current)) // Backtrack from the goal to the start
        {
            current = cameFrom[current];
            totalPath.Insert(0, current); // Insert each node at the beginning of the path list
        }
        return totalPath; // Return the reconstructed path
    }

    private float GetDistance(Point a, Point b)
    {
        return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    private void PrintQueue()
    {
        System.Console.WriteLine("Current queued nodes:");
        foreach (var node in _nodeQueue)
        {
            System.Console.WriteLine("Node at position: (" + node.location.X + ", " + node.location.Y + ")");
        }
    }
}