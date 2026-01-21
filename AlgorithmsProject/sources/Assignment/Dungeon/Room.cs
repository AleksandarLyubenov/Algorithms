using System;
using System.Drawing;

/**
 * This class represents (the data for) a Room, at this moment only a rectangle in the dungeon.
 */
class Room
{
    public Rectangle area;
    public Color color; // Added color property, actually was easier than other methods

    public Room(Rectangle pArea)
    {
        area = pArea;
        color = Color.White; // Default color
        Console.WriteLine(area);
    }

    public override string ToString()
    {
        return $"[room {area.X}, {area.Y}, {area.Width}, {area.Height}, color={color}]";
    }

    //TODO: Implement a toString method for debugging? -- Done
    //Return information about the type of object and it's data -- Done
    //eg Room: (x, y, width, height)
}
