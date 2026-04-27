// Program.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PART 1: FLYWEIGHT PATTERN ===\n");

        byte[] oakTexture = new byte[1024];
        byte[] birchTexture = new byte[1024];

        Stopwatch stopwatch = Stopwatch.StartNew();

        List<Tree> forest = new List<Tree>();
        Random rand = new Random();

        for (int i = 0; i < 100000; i++)
        {
            int x = rand.Next(0, 10000);
            int y = rand.Next(0, 10000);

            TreeType type;
            if (i % 2 == 0)
            {
                type = TreeFactory.GetTreeType("Oak", "Green", oakTexture);
            }
            else
            {
                type = TreeFactory.GetTreeType("Birch", "LightGreen", birchTexture);
            }

            forest.Add(new Tree(x, y, type));
        }

        stopwatch.Stop();

        Console.WriteLine($"\nCreated {forest.Count} trees");
        Console.WriteLine($"Number of TreeType objects created: {TreeFactory.GetTreeTypeCount()}");

        long memoryUsed = GC.GetTotalMemory(true);
        Console.WriteLine($"Memory used: {memoryUsed / 1024} KB");

        Console.WriteLine($"\nTime taken: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine("Memory saved: Only 2 TreeType objects instead of 100,000!");

        Console.WriteLine("\n=== PART 2: PROXY PATTERN ===\n");

        ICamera[] cameras = new ICamera[]
        {
            new CameraProxy("CAM-001", "VALID_TOKEN_123"),
            new CameraProxy("CAM-002", "INVALID_TOKEN"),
            new CameraProxy("CAM-003", "VALID_TOKEN_123"),
            new CameraProxy("CAM-004", "WRONG_TOKEN")
        };

        Console.WriteLine("\nAccessing Camera 1 (valid token):");
        Console.WriteLine(cameras[0].GetStream());

        Console.WriteLine("\nAccessing Camera 2 (invalid token):");
        Console.WriteLine(cameras[1].GetStream());

        Console.WriteLine("\nAccessing Camera 3 (valid token):");
        Console.WriteLine(cameras[2].GetStream());

        Console.WriteLine("\nAccessing Camera 1 again (already initialized):");
        Console.WriteLine(cameras[0].GetStream());

        Console.WriteLine("\nAccessing Camera 4 (invalid token):");
        Console.WriteLine(cameras[3].GetStream());

        Console.WriteLine("\n=== DEMONSTRATION COMPLETE ===");
        Console.WriteLine("Proxy pattern achieved:");
        Console.WriteLine("- Lazy initialization (RealCamera only created when needed)");
        Console.WriteLine("- Access control via token validation");
        Console.WriteLine("- Request logging for all access attempts");
    }
}