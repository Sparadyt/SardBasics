using System;
using System.Collections.Generic;
namespace SardBasics.ConsoleBasics;

public static class MenuHelper
{
    public static void FullMenu(string name, string description, ButtonData[] menu)
    {
        while(true)
        {
            Console.Clear();

            PrintMenu(name, description, menu);
            
            Console.Write("> ");
            object input = GetInput(menu);
            if (input is Error)
            {
                continue;
            }

            long number = (long)input;
            menu[number - 1].Function.Invoke();
        }
    }
    
    public static void PrintMenu(string name, string description, ButtonData[] menu)
    {
        Console.WriteLine(name);
        Console.WriteLine(description);
        if(!string.IsNullOrWhiteSpace(description)) Console.WriteLine();

        for (int i = 0; i < menu.Length; i++)
        {
            Console.Write($"{i + 1}. {menu[i].Name}");
            if (string.IsNullOrWhiteSpace(description)) Console.Write($": {description}");
            Console.WriteLine();
        }
    }

    public static object GetInput(ButtonData[] menu)
    {
        object input = Input.GetNumber(1, menu.Length, false);
        if (input is Error)
        {
            SBPrint.PrintError(((Error)input).Title, ((Error)input).Description, ((Error)input).Bug);
            return (Error)input;
        } 
        return (long)input;
    }
}

public struct ButtonData
{
    public string Name;
    public string? Description;
    public Action Function;

    public ButtonData(string name, string? description, Action function)
    {
        Name = name;
        Description = description;
        Function = function;
    }
}