using GXPEngine;
using System.Drawing;

/**
 * This class generates a tile view based on the dungeon's rooms and doors.
 */
class TiledDungeonView : TiledView
{
    private Dungeon _dungeon;

    /**
     * This constructor takes a dungeon and initializes the TiledView parameters with size and scale data from the dungeon.
     */
    public TiledDungeonView(Dungeon pDungeon, TileType pDefaultTileType) : base(pDungeon.size.Width, pDungeon.size.Height, (int)pDungeon.scale, pDefaultTileType)
    {
        _dungeon = pDungeon;
    }

    /**
     * Fill the tileview with data from the dungeon.
     */
    protected override void generate()
    {
        // Debug: Print the dungeon size
        System.Console.WriteLine($"Dungeon size: {columns}x{rows}");

        // Initially, set all tiles to walls
        for (int column = columns - 1; column >= 0; column--)
        {
            for (int row = 0; row < rows; row++)
            {
                SetTileType(column, row, TileType.WALL);
            }
        }

        // Debug: Verify all tiles are set to walls
        System.Console.WriteLine("All tiles initially set to WALL.");

        // Mark tiles inside rooms as ground
        foreach (Room room in _dungeon.rooms)
        {
            System.Console.WriteLine($"Room: {room.area}"); // Debug: Print room area
            // Has +1 offsets because it used to turn everything into ground
            for (int column = (int)room.area.Left + 1; column < (int)room.area.Right - 1; column++)
            {
                for (int row = (int)room.area.Top + 1; row < (int)room.area.Bottom - 1; row++)
                {
                    if (column >= 0 && column < columns && row >= 0 && row < rows)
                    {
                        SetTileType(column, row, TileType.GROUND);
                    }
                }
            }
        }

        // Mark door tiles as ground
        foreach (Door door in _dungeon.doors)
        {
            System.Console.WriteLine($"Door: {door.location}"); // Debug: Print door location
            int column = door.location.X;
            int row = door.location.Y;
            if (column >= 0 && column < columns && row >= 0 && row < rows)
            {
                SetTileType(column, row, TileType.GROUND);
            }
        }

        // Debug: Confirm completion of tile setting
        System.Console.WriteLine("Tile generation complete.");
    }

    // Didn't use this
    private bool IsPointInRectangle(int x, int y, RectangleF rect)
    {
        return x >= rect.Left && x < rect.Right && y >= rect.Top && y < rect.Bottom;
    }
}
