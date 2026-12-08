using System;
namespace SardBasics;

public static class SBArray
{
    public static string GetElements<T>(T[] array)
    {
        string output = "";
        foreach (T element in array) output += $"{element}, ";
        return output[0..^2];
    }

    public static T GetRandomElement<T>(T[] array) => array[Random.Shared.Next(array.Length)];
    public static void PrintElements<T>(T[] array)
    {
        Console.WriteLine(GetElements(array));
    }
}