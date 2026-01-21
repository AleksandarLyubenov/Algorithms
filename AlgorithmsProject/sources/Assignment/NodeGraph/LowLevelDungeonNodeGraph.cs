using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;

class LowLevelDungeonNodeGraph : NodeGraph
{
    protected Dungeon _dungeon;
    private TiledDungeonView _tiledDungeonView;

    public LowLevelDungeonNodeGraph(Dungeon pDungeon) : base((int)(pDungeon.size.Width * pDungeon.scale), (int)(pDungeon.size.Height * pDungeon.scale), (int)pDungeon.scale / 3)
    {
        Debug.Assert(pDungeon != null, "Please pass in a dungeon.");
        _dungeon = pDungeon;

        // Create an instance of TiledDungeonView to reference tile types
        _tiledDungeonView = new TiledDungeonView(pDungeon, TileType.WALL);
        _tiledDungeonView.Generate();
    }

    protected override void generate()
    {
        // Clear existing nodes
        // nodes.Clear();

        // Dictionary to keep track of walkable tiles and their nodes
        Dictionary<Point, Node> walkableTiles = new Dictionary<Point, Node>();

        // Iterate over each tile in the dungeon
        for (int column = 0; column < _dungeon.size.Width; column++)
        {
            for (int row = 0; row < _dungeon.size.Height; row++)
            {
                // If the tile is walkable, create a node
                if (IsWalkableTile(column, row))
                {
                    Point tilePoint = new Point(column, row);
                    Node tileNode = new Node(getTileCenter(tilePoint));
                    nodes.Add(tileNode);
                    walkableTiles[tilePoint] = tileNode;
                }
            }
        }

        // Create connections between adjacent walkable tiles
        foreach (var entry in walkableTiles)
        {
            Point point = entry.Key;
            Node node = entry.Value;

            // Check adjacent tiles (up, down, left, right)
            List<Point> adjacentPoints = new List<Point>
            {
                new Point(point.X, point.Y - 1), // Up
                new Point(point.X, point.Y + 1), // Down
                new Point(point.X - 1, point.Y), // Left
                new Point(point.X + 1, point.Y)  // Right
            };

            // Loops through and creates connections to the left, right, up and down
            foreach (Point adjacentPoint in adjacentPoints)
            {
                if (walkableTiles.ContainsKey(adjacentPoint))
                {
                    AddConnection(node, walkableTiles[adjacentPoint]);
                }
            }
        }
    }

    private bool IsWalkableTile(int column, int row)
    {
        // Use TiledDungeonView to determine if a tile is walkable (a bit of a hack but makes my life easier)
        TileType tileType = _tiledDungeonView.GetTileType(column, row);
        return tileType == TileType.GROUND;
    }

    /**
     * A helper method for your convenience so you don't have to meddle with coordinate transformations.
     * @return the location of the center of the given point you can use for your nodes in this class
     */
    protected Point getTileCenter(Point pLocation)
    {
        float centerX = (pLocation.X + 0.5f) * _dungeon.scale;
        float centerY = (pLocation.Y + 0.5f) * _dungeon.scale;
        return new Point((int)centerX, (int)centerY);
    }
}
