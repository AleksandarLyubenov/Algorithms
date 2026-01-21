using GXPEngine;
using System;
using System.Collections.Generic;
using System.Drawing;

class GoodDungeon : Dungeon
{
    private Random random = new Random();

    public GoodDungeon(Size pSize) : base(pSize) { }

    protected override void generate(int pMinimumRoomSize)
    {
        // Start with a single large room
        Room initialRoom = new Room(new Rectangle(0, 0, size.Width, size.Height));
        rooms.Add(initialRoom);

        // Recursively split the room
        SplitRoom(initialRoom, pMinimumRoomSize);

        // Remove rooms with the smallest and largest areas
        RemoveMinMaxAreaRooms();

        // Add doors between adjacent rooms
        AddDoorsBetweenAdjacentRooms();

        // Paint rooms based on the number of doors
        PaintRoomsBasedOnDoors();
    }

    private void SplitRoom(Room room, int pMinimumRoomSize) // HOLY HELL THIS IS FAST
    {
        Rectangle area = room.area;

        // If room can be split check, aka if it is wider than pMinimumRoomSize
        if (area.Width <= pMinimumRoomSize * 2 || area.Height <= pMinimumRoomSize * 2) 
            return;

        // Decides direction of split based on dimensions
        bool splitVertically = (area.Width > area.Height); 

        // Randomly decides the point from which to split the room
        int splitPoint = random.Next(pMinimumRoomSize, (splitVertically ? area.Width : area.Height) - pMinimumRoomSize);

        Rectangle room1Area, room2Area;

        if (splitVertically)
        {
            // Based on the split point draw new room1 and room2
            room1Area = new Rectangle(area.X, area.Y, splitPoint, area.Height);
            room2Area = new Rectangle(area.X + splitPoint - 1, area.Y, area.Width - splitPoint + 1, area.Height);
        }
        else
        {
            room1Area = new Rectangle(area.X, area.Y, area.Width, splitPoint);
            room2Area = new Rectangle(area.X, area.Y + splitPoint - 1, area.Width, area.Height - splitPoint + 1);
        }

        Room room1 = new Room(room1Area);
        Room room2 = new Room(room2Area);

        // Add the new split rooms to the array
        rooms.Add(room1);
        rooms.Add(room2);
        rooms.Remove(room); // Removes the old room (so instead of 6 rooms being drawn and 13 being logged (and existing), the old 7 rooms are deleted

        // Split until you can't split no more (these 2 lines also make it recursive)
        SplitRoom(room1, pMinimumRoomSize);
        SplitRoom(room2, pMinimumRoomSize);
    }

    private void RemoveMinMaxAreaRooms()
    {
        if (rooms.Count == 0) return;

        // Find the minimum and maximum area
        int minArea = int.MaxValue;
        int maxArea = int.MinValue;

        // Sets and stores the size of the largest and smallest rooms
        foreach (Room room in rooms)
        {
            int area = room.area.Width * room.area.Height;
            if (area < minArea) minArea = area;
            if (area > maxArea) maxArea = area;
        }

        // Remove rooms with the smallest and largest areas (this does all rooms that match up with the smallest/largest stored area
        rooms.RemoveAll(room => room.area.Width * room.area.Height == minArea || room.area.Width * room.area.Height == maxArea);
    }
    
    private void AddDoorsBetweenAdjacentRooms() // Need to refactor this
    {
        Door door;
        for (int i = 0; i < rooms.Count; i++)
        {
            // Iterate through all rooms
            foreach (Room room in rooms)
            {
                // Checks if 2 rooms share a X wall based on X coordinates
                if (rooms[i].area.X <= room.area.X && room.area.X <= rooms[i].area.X + rooms[i].area.Width
                    || rooms[i].area.X <= room.area.X + room.area.Width && room.area.X + room.area.Width <= rooms[i].area.X + rooms[i].area.Width)
                {
                    // Checks if 2 rooms share a Y wall based on Y coordinates
                    if (rooms[i].area.Y <= room.area.Y && room.area.Y <= rooms[i].area.Y + rooms[i].area.Height
                    || rooms[i].area.Y <= room.area.Y + room.area.Height && room.area.Y + room.area.Height <= rooms[i].area.Y + rooms[i].area.Height)
                    {
                        if (room != null) // Null checks my beloved (this one is actually needed otherwise you get a funny exception)
                        {
                            if (rooms[i].area.X == room.area.X + room.area.Width - 1)
                            {
                                // This calculates the Y boundaries for the door
                                int top;
                                int bottom;
                                if (rooms[i].area.Y < room.area.Y)
                                {
                                    top = room.area.Y;
                                }
                                else
                                {
                                    top = rooms[i].area.Y;
                                }

                                if (rooms[i].area.Y + rooms[i].area.Height < room.area.Y + room.area.Height)
                                {
                                    bottom = rooms[i].area.Y + rooms[i].area.Height;
                                }
                                else
                                {
                                    bottom = room.area.Y + room.area.Height;
                                }

                                // This actually places the door wihtin the limits and adds it to the list (also acts as a corner check, as there have to be at least
                                // 2 units of distance to place a door
                                if (top + 1 < bottom - 1)
                                {
                                    door = new Door(new Point(rooms[i].area.X, Utils.Random(top + 1, bottom - 1)));
                                    doors.Add(door);
                                }
                            }

                            if (rooms[i].area.Y == room.area.Y + room.area.Height - 1)
                            {
                                // This entire wall of code calculates a random point to place the door on the horizontal wall
                                int top;
                                int bottom;
                                if (rooms[i].area.X < room.area.X)
                                {
                                    top = room.area.X;
                                }
                                else
                                {
                                    top = rooms[i].area.X;
                                }

                                if (rooms[i].area.X + rooms[i].area.Width < room.area.X + room.area.Width)
                                {
                                    bottom = rooms[i].area.X + rooms[i].area.Width;
                                }
                                else
                                {
                                    bottom = room.area.X + room.area.Width;
                                }

                                if (top + 1 < bottom - 1)
                                {
                                    door = new Door(new Point(Utils.Random(top + 1, bottom - 1), rooms[i].area.Y));
                                    doors.Add(door);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    private void PaintRoomsBasedOnDoors()
    {
        foreach (Room room in rooms)
        {
            int doorCount = CountDoors(room);

            switch (doorCount)
            {
                case 0:
                    room.color = Color.Red;
                    break;
                case 1:
                    room.color = Color.Orange;
                    break;
                case 2:
                    room.color = Color.Yellow;
                    break;
                case 3:
                    room.color = Color.Green;
                    break;
                default:
                    room.color = Color.Purple;
                    break;
            }
        }
    }

    private int CountDoors(Room room) // Per-room basis
    {
        int count = 0;
        foreach (Door door in doors)
        {
            // if the door is within the bounds of the room rectangle, then count += 1
            if (door.location.X >= room.area.X && door.location.X <= room.area.Right &&
                door.location.Y >= room.area.Y && door.location.Y <= room.area.Bottom)
            {
                count++;
            }
        }
        // Debug line
        Console.WriteLine("Room " + room + " has " + count + " doors.");
        return count;
    }
}