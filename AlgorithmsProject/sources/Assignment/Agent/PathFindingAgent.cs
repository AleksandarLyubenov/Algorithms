using GXPEngine;
using System;
using System.Collections.Generic;

class PathFindingAgent : NodeGraphAgent
{
    private Node _target = null;
    private List<Node> _path = null;
    private int _currentPathIndex = 0;
    private PathFinder _pathFinder;
    private Node _currentNode = null;

    public PathFindingAgent(NodeGraph pNodeGraph, PathFinder pPathFinder) : base(pNodeGraph)
    {
        nodeGraph = pNodeGraph;
        _pathFinder = pPathFinder;

        // Position ourselves on a random node
        if (pNodeGraph.nodes.Count > 0)
        {
            jumpToNode(pNodeGraph.nodes[Utils.Random(0, pNodeGraph.nodes.Count)]); // Jump to a random node
        }

        pNodeGraph.OnNodeLeftClicked += onNodeClickHandler;
    }

    protected virtual void onNodeClickHandler(Node pNode)
    {
        _target = pNode; // Set the clicked node as the target
        _path = _pathFinder.Generate(_currentNode, _target); // Generate the path to the target
        _currentPathIndex = 0; // Reset the path index
    }

    protected override void Update()
    {
        if (_path == null || _path.Count == 0) return; // If there's no path, return

        // Move towards the next node in the path
        if (moveTowardsNode(_path[_currentPathIndex]))
        {
            _currentPathIndex++; // Move to the next node in the path
            if (_currentPathIndex >= _path.Count)
            {
                _path = null; // Clear the path
            }
        }
    }

    protected override void jumpToNode(Node pNode)
    {
        base.jumpToNode(pNode); // Call the base class method
        _currentNode = pNode;
    }
}
