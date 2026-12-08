using System;
using System.Linq;
using System.Collections.Generic;
namespace SardBasics;

public static class ArrayExtensions
{
    public static void PrintElements(this object[] array)
    {
        foreach (object element in array) Console.Write($"{element}, ");
        Console.WriteLine("\b\b\b");
    }
}