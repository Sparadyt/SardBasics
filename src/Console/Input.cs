using System;
using System.Linq;
namespace SardBasics.ConsoleBasics;

public static class Input
{
    public static object GetNumber(long? min, long? max, bool key, long[]? exceptions = null)
    {
        //Giving parameters' values
        if (min == null) min = long.MinValue;
        if (max == null) max = long.MaxValue;

        string input = !key ? Console.ReadLine() ?? "" : Console.ReadKey(true).KeyChar.ToString();
        if (!long.TryParse(input, out long result))
        {
            return new Error("Error: NaN Input", "The user's input was not a number", input);
        }

        //Checking if the input mets the parameters
        if (result < min)
        {
            return new Error("Error: Too Low Input", "The user's input was lower than the given minimum valve", result);
        }

        if (result > max)
        {
            return new Error("Error: Too High Input", "The user's input was higher than the given maximum", result);
        }

        if (exceptions.Contains(result))
        {
            return new Error("Error: Excepted Input", "The user's input was an exception in exceptions", result);
        }

        return result;
    }

    public static void FlushInput()
    {
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }
    }

    
}