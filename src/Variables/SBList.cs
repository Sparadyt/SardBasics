using System;
using System.Collections.Generic;

public static class SBList
{
    public static void PrintElements(List<object> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (i != list.Count - 1) Console.Write($"{list[i]}, ");
            else Console.Write(list[i]);
        }

        Console.WriteLine();
    }
}