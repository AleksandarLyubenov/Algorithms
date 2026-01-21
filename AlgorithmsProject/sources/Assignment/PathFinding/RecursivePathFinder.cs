using GXPEngine;
using System;
using System.Collections.Generic;
using System.Linq;

class RecursivePathFinder : PathFinder // Also called Depth-First Search
{
    public RecursivePathFinder(NodeGraph pGraph) : base(pGraph) { }

    protected override List<Node> generate(Node pFrom, Node pTo)
    {
        Console.WriteLine("Generating path recursively...");

        // Initialize the shortest path as null
        List<Node> shortestPath = null;

        // A List to keep track of visited nodes to avoid repeating
        List<Node> visitedNodes = new List<Node>();

        // Recursive function to find the path
        void findPath(Node currentNode, List<Node> currentPath)
        {
            // If the node is already visited, return to avoid repeating
            if (visitedNodes.Contains(currentNode))
                return;

            // Add the current node to the path and mark it as visited
            currentPath.Add(currentNode);
            visitedNodes.Add(currentNode);

            // If the current node is the target node, check if this path is shorter
            if (currentNode == pTo)
            {
                if (shortestPath == null || currentPath.Count < shortestPath.Count)
                {
                    // Update the shortest path
                    shortestPath = new List<Node>(currentPath);
                    //Console.WriteLine("Shortest path:" + shortestPath);
                }
            }
            else
            {
                // Recursively explore all neighbors
                // Copy the currentPath List so it doesn't break/lost track
                foreach (var neighbor in currentNode.connections)
                {
                    findPath(neighbor, currentPath); // Recursion starts here
                }
            }

            // Backtrack: remove the current node from the path and "mark" it as unvisited
            currentPath.Remove(currentNode);
            visitedNodes.Remove(currentNode);
        }

        // Start the recursive pathfinding from the starting node
        findPath(pFrom, new List<Node>());

        if (shortestPath == null)
        {
            Console.WriteLine("No path found.");
            return new List<Node>();
        }

        Console.WriteLine("Path found.");
        return shortestPath;
    }
}
