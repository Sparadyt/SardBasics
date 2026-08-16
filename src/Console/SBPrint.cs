using System;
using System.Threading;
namespace SardBasics.ConsoleBasics;

public static class SBPrint
{
    public static void PrintPlus(SBPrintData data)
    {
        if (data.Color.ToString() != null) Console.ForegroundColor = data.Color;

        //Printing text
        if (data.NewLine) Console.WriteLine(data.Text);
        else Console.Write(data.Text);

        if (data.Color.ToString() != null) Console.ResetColor();
        Thread.Sleep(data.DelayMs);
    }
    public static void PrintError(string title, string description, bool bug = false)
    {
        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine($"{(!bug ? "ERROR" : "BUG")}: {title}");
        Console.WriteLine(description);

        Console.WriteLine("(Enter any key to continue...)");
        Console.ResetColor();
        Console.ReadKey(true);
    }

    public static void PrintColored(object text, ConsoleColor color, bool newLine = true)
    {
        Console.ForegroundColor = color;
        if (newLine)  Console.WriteLine(text);
        if (!newLine) Console.Write(text);
        Console.ResetColor();
    }

    public static void PrintDelay(object text, int timeMs)
    {
        Console.WriteLine(text);
        Thread.Sleep(timeMs);
    }
}

public struct SBPrintData
{
    public object Text = "";
    public ConsoleColor Color;
    public int DelayMs = 0;
    public bool NewLine = true;

    public SBPrintData(object text)
    {
        Text = text;
    }
}