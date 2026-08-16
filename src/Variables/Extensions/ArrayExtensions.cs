using System;
using System.Linq;
using System.Collections.Generic;
namespace SardBasics;

public static class ArrayExtensions
{
    public static bool Contains(this object[] array, object value)
    {
        if (array.Length == 0) return false;
        if (array.ToList().Contains(value)) return true;
        return false;
    }

    public static void PrintElements(this object[] array)
    {
        foreach (object element in array) Console.Write($"{element}, ");
        Console.WriteLine("\b\b\b");
    }
}