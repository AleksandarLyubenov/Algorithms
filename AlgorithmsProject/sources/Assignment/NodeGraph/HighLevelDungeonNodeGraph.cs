using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;

class HighLevelDungeonNodeGraph : NodeGraph
{
    protected Dungeon _dungeon;

    public HighLevelDungeonNodeGraph(Dungeon pDungeon) : base((int)(pDungeon.size.Width * pDungeon.scale), (int)(pDungeon.size.Height * pDungeon.scale), (int)pDungeon.scale / 3)
    {
        Debug.Assert(pDungeon != null, "Please pass in a dungeon.");
        _dungeon = pDungeon;
    }

    protected override void generate()
    {
        // Clear existing nodes
        // nodes.Clear();

        // Dictionary to keep track of room centers to avoid duplicate nodes
        Dictionary<Point, Node> roomCenters = new Dictionary<Point, Node>();

        // Add nodes for each room
        foreach (Room room in _dungeon.rooms)
        {
            Point roomCenter = getRoomCenter(room);
            if (!roomCenters.ContainsKey(roomCenter)) // We like avoiding duplicates
            {
                Node roomNode = new Node(roomCenter);
                nodes.Add(roomNode);
                roomCenters[roomCenter] = roomNode;
            }
        }

        // Add nodes for each door and create connections to the rooms they connect
        foreach (Door door in _dungeon.doors)
        {
            Point doorCenter = getDoorCenter(door);
            Node doorNode = new Node(doorCenter);
            nodes.Add(doorNode);

            // Find the rooms connected by this door
            foreach (Room room in _dungeon.rooms)
            {
                if (room.area.Contains(door.location))
                {
                    Point roomCenter = getRoomCenter(room);
                    if (roomCenters.ContainsKey(roomCenter))
                    {
                        AddConnection(roomCenters[roomCenter], doorNode);
                    }
                }
            }
        }
    }

    private float GetDistance(Point a, Point b)
    {
        return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    /**
     * A helper method for your convenience so you don't have to meddle with coordinate transformations.
     * @return the location of the center of the given room you can use for your nodes in this class
     */
    protected Point getRoomCenter(Room pRoom)
    {
        float centerX = ((pRoom.area.Left + pRoom.area.Right) / 2.0f) * _dungeon.scale;
        float centerY = ((pRoom.area.Top + pRoom.area.Bottom) / 2.0f) * _dungeon.scale;
        return new Point((int)centerX, (int)centerY);
    }

    /**
     * A helper method for your convenience so you don't have to meddle with coordinate transformations.
     * @return the location of the center of the given door you can use for your nodes in this class
     */
    protected Point getDoorCenter(Door pDoor)
    {
        return getPointCenter(pDoor.location);
    }

    /**
     * A helper method for your convenience so you don't have to meddle with coordinate transformations.
     * @return the location of the center of the given point you can use for your nodes in this class
     */
    protected Point getPointCenter(Point pLocation)
    {
        float centerX = (pLocation.X + 0.5f) * _dungeon.scale;
        float centerY = (pLocation.Y + 0.5f) * _dungeon.scale;
        return new Point((int)centerX, (int)centerY);
    }
}