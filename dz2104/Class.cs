// Class1.cs
using System;
using System.Collections.Generic;
using System.Threading;

public class TreeType
{
    public string Name { get; }
    public string Color { get; }
    public byte[] TextureData { get; }

    public TreeType(string name, string color, byte[] textureData)
    {
        Name = name;
        Color = color;
        TextureData = textureData;
    }

    public void Draw(int x, int y)
    {
        Console.WriteLine($"Drawing {Name} tree at ({x}, {y}) with color {Color}");
    }
}

public class Tree
{
    private int X { get; }
    private int Y { get; }
    private TreeType Type { get; }

    public Tree(int x, int y, TreeType type)
    {
        X = x;
        Y = y;
        Type = type;
    }

    public void Draw()
    {
        Type.Draw(X, Y);
    }
}

public class TreeFactory
{
    private static Dictionary<string, TreeType> treeTypes = new Dictionary<string, TreeType>();

    public static TreeType GetTreeType(string name, string color, byte[] textureData)
    {
        string key = $"{name}_{color}";

        if (!treeTypes.ContainsKey(key))
        {
            treeTypes[key] = new TreeType(name, color, textureData);
            Console.WriteLine($"Created new TreeType: {name} with color {color}");
        }

        return treeTypes[key];
    }

    public static int GetTreeTypeCount()
    {
        return treeTypes.Count;
    }
}

public interface ICamera
{
    string GetStream();
}

public class RealCamera : ICamera
{
    private string cameraId;

    public RealCamera(string id)
    {
        cameraId = id;
        Console.WriteLine($"RealCamera {cameraId}: Loading heavy resources...");
        Thread.Sleep(2000);
        Console.WriteLine($"RealCamera {cameraId}: Resources loaded");
    }

    public string GetStream()
    {
        return $"RealCamera {cameraId}: Live video stream data";
    }
}

public class CameraProxy : ICamera
{
    private string cameraId;
    private string accessToken;
    private RealCamera realCamera;
    private static int accessLogCount = 0;

    public CameraProxy(string id, string token)
    {
        cameraId = id;
        accessToken = token;
        Console.WriteLine($"CameraProxy {cameraId}: Created (RealCamera not initialized yet)");
    }

    public string GetStream()
    {
        accessLogCount++;
        Console.WriteLine($"CameraProxy {cameraId}: Access attempt #{accessLogCount}");

        if (!ValidateAccessToken())
        {
            Console.WriteLine($"CameraProxy {cameraId}: ACCESS DENIED - Invalid token");
            return "Access Denied: Invalid token";
        }

        Console.WriteLine($"CameraProxy {cameraId}: Access granted");

        if (realCamera == null)
        {
            Console.WriteLine($"CameraProxy {cameraId}: Lazy initializing RealCamera...");
            realCamera = new RealCamera(cameraId);
        }

        return realCamera.GetStream();
    }

    private bool ValidateAccessToken()
    {
        return accessToken == "VALID_TOKEN_123";
    }

    public static void ResetAccessLog()
    {
        accessLogCount = 0;
    }
}