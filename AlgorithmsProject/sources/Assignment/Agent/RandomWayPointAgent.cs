using GXPEngine;
using System;
using System.Collections.Generic;
using System.Linq;

class RandomWayPointAgent : NodeGraphAgent
{
    private Queue<Node> _nodeQueue = new Queue<Node>();
    private Node _currentNode = null;
    private Node _previousNode = null;
    private bool _isMoving = false;

    public RandomWayPointAgent(NodeGraph pNodeGraph) : base(pNodeGraph)
    {
        SetOrigin(width / 2, height / 2);

        if (pNodeGraph.nodes.Count > 0)
        {
            _currentNode = pNodeGraph.nodes[Utils.Random(0, pNodeGraph.nodes.Count)]; // Selects a random node
            jumpToNode(_currentNode);
        }

        pNodeGraph.OnNodeLeftClicked += onNodeClickHandler;
    }

    void onNodeClickHandler(Node pNode)
    {
        if (!_isMoving)
        {
            _nodeQueue.Enqueue(pNode); // Adds clicked tile to queue (had to learn Enqueue for this)
            PrintQueue(); // Debug: good to know where the guy is trying to go
        }
    }

    protected override void Update()
    {
        if (!_isMoving && _nodeQueue.Count > 0) // If there is something the queue and is not moving
        {
            Node targetNode = _nodeQueue.Peek(); // Peek to check the target node without dequeuing
            if (isConnected(_currentNode, targetNode))
            {
                // Directly connected, move to the target node
                _isMoving = true;
                MoveToNode(targetNode);
                _nodeQueue.Dequeue(); // Removes target from queue
            }
            else
            {
                // Move randomly towards the target node
                MoveRandomlyTowards(targetNode);
            }
        }

        if (_isMoving)
        {
            if (moveTowardsNode(_currentNode)) // Moves and checks if the agent/Morc has arrived
            {
                _isMoving = false;
            }
        }
    }

    private void MoveToNode(Node targetNode)
    {
        _previousNode = _currentNode;
        _currentNode = targetNode;
    }

    private void MoveRandomlyTowards(Node targetNode)
    {
        _isMoving = true;
        List<Node> neighbors = _currentNode.connections.ToList(); // List of nodes connected to the current one

        // If only one connection, must go back
        if (neighbors.Count == 1)
        {
            _previousNode = _currentNode;
            _currentNode = neighbors[0];
        }
        else
        {
            // Filter out the previous node unless it is the only option
            List<Node> validNeighbors = neighbors.Where(n => n != _previousNode).ToList(); // Checks that the node selected isn't the one Morc came from
            if (validNeighbors.Count == 0) validNeighbors = neighbors;

            Node nextNode = validNeighbors[Utils.Random(0, validNeighbors.Count)];
            _previousNode = _currentNode;
            _currentNode = nextNode;
        }
    }

    private bool isConnected(Node fromNode, Node toNode)
    {
        return fromNode.connections.Contains(toNode);
    }

    private void PrintQueue()
    {
        System.Console.WriteLine("Current queued nodes:");
        foreach (var node in _nodeQueue)
        {
            System.Console.WriteLine("Node number: " + node); // Assuming node has a 'number' property
        }
    }
}
