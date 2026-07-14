// This program will demonstrate how to use break
// Austen Hernandez
// 7.14.26

using System.Numerics;

public class Program
{
    public static async Task Main()
    {
        await EnterDungeon();
        await SearchDungeon();
    }
    public static async Task EnterDungeon()
    {
        int[] hallwayTiles = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
        List<int> trappedTiles = new List<int> { 3, 7};
        Console.WriteLine("Before you can enter the dungeon,");
        Console.WriteLine("you must get passed a trapped hallway.");
        for (int i = 0; i < hallwayTiles.Length; i++)
        {
            await Task.Delay(1500);
            if (hallwayTiles[i] == trappedTiles[0] || hallwayTiles[i] == trappedTiles[1])
            {
                Console.WriteLine($"Tile {hallwayTiles[i]} is trapped! Skipping.");
                continue;
            }
            Console.WriteLine($"Stepping on tile {i + 1}.");
        }

    }
    public static async Task SearchDungeon()
    {
        int[] dungeonRooms = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int treasureRoom = RandomTreasureRoom();
        int roomSearchCount = 0;
        Console.WriteLine("Searching Dungeon...");
        for (int i = 1; i < 11; i++)
        {
            Console.WriteLine($"Searching room {i}.");
            await Task.Delay(1000);
            if(dungeonRooms[i] == treasureRoom)
            {
                Console.WriteLine("Treature found");
                roomSearchCount++;
                break;
            }
            roomSearchCount++;
        }
        Console.WriteLine($"Rooms searched: {roomSearchCount}");
    }
    public static int RandomTreasureRoom()
    {
        Random rnd = new Random();
        int randomRoom = rnd.Next(1, 10);
        return randomRoom;
    }
}