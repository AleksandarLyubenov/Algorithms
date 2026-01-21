using GXPEngine; // Importing the GXPEngine library
using System; // Importing the System library for basic functions like Console.WriteLine
using System.Collections.Generic; // Importing the library for using collections like List and Dictionary

class BreadthFirstPathFinder : PathFinder
{
    public BreadthFirstPathFinder(NodeGraph pGraph) : base(pGraph) { }

    protected override List<Node> generate(Node pFrom, Node pTo)
    {
        Console.WriteLine("-----------------------------------------------------------------------------");
        Console.WriteLine("BreadthFirstPathFinder.Generate: Generating path...");
        Console.WriteLine("Generating path using BFS...");
        Console.WriteLine($"Starting from Node: {pFrom.id}, Target Node: {pTo.id}");
        Console.WriteLine("-----------------------------------------------------------------------------");

        // Queue to manage the nodes to be explored
        Queue<Node> nodeQueue = new Queue<Node>();
        // Dictionary to track the path taken to reach each node
        Dictionary<Node, Node> cameFrom = new Dictionary<Node, Node>();
        nodeQueue.Enqueue(pFrom);
        cameFrom[pFrom] = null;

        // Loop to explore nodes until there are none left in the queue
        while (nodeQueue.Count > 0)
        {
            // Dequeue/remove the node and print it
            Node current = nodeQueue.Dequeue();
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Exploring Node: {current.id}");

            // If the destination node is found, reconstruct the path
            if (current == pTo)
            {
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("Target Node found! Reconstructing path...");
                var path = reconstructPath(cameFrom, pFrom, pTo);
                Console.WriteLine("Final Path: " + string.Join(", ", path.ConvertAll(node => node.id.ToString())));
                Console.WriteLine("-----------------------------------------------------------------------------");
                return path;
            }

            // Loop through each neighbor of the current node
            foreach (Node neighbor in current.connections)
            {
                // If the neighbor has not been visited yet, enqueue it and track the path
                if (!cameFrom.ContainsKey(neighbor))
                {
                    Console.WriteLine($"Visiting Neighbor Node: {neighbor.id}, coming from Node: {current.id}");
                    nodeQueue.Enqueue(neighbor);
                    cameFrom[neighbor] = current;

                    // Print the path every time a node is visited
                    var currentPath = reconstructPath(cameFrom, pFrom, neighbor);
                    Console.WriteLine("Path: " + string.Join(", ", currentPath.ConvertAll(node => node.id.ToString())));
                }
            }
        }

        Console.WriteLine("No path found.");
        return new List<Node>();
    }

    // Method to reconstruct the path from the cameFrom dictionary
    private List<Node> reconstructPath(Dictionary<Node, Node> cameFrom, Node start, Node end)
    {
        // New List to track the path
        List<Node> path = new List<Node>();
        Node current = end;

        // Trace back from the end node to the start node
        while (current != null)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        // Reverse the path to get the correct order from start to end
        path.Reverse();
        return path;
    }
}
