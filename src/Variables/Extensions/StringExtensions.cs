using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;

public static class StringExtensions
{
    public static bool SafeStarts(this string str, string section) => str.Length > section.Length && str.StartsWith(section);
    public static bool SafeEnds(this string str, string section) => str.Length > section.Length && str.EndsWith(section);
    /*public static string? MiddleOf(this string str, string start, string end)
    {
        string middle = "";

        return middle;
    }*/

    public static bool IsNumber(this string str)
    {
        foreach (char c in str) if (!char.IsDigit(c)) return false;
        return true;
    }

    public static bool IsAllLetters(this string str)
    {
        foreach (char c in str) if (!char.IsAsciiLetter(c)) return false;
        return true;
    }

    public static bool IsAlphanumeric(this string str)
    {
        foreach(char c in str) if(!char.IsAsciiLetter(c) && !char.IsAsciiDigit(c)) return false;
        return true;
    }

    public static string ToTitleCase(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;
        string[] split = str.Split(" ").Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToUpper() + word[1..].ToLower()).ToArray();
        return string.Join(" ", split);
    }

    public static string Multiply(this string str, int times) => string.Concat(Enumerable.Repeat(str, times));

    public static string Reverse(this string str)
    {
        string reversed = "";
        foreach (char c in str) reversed = c.ToString() + reversed;
        return reversed;
    } 

    public static string[] Break(this string str, int sectionLength)
    {
        if (string.IsNullOrWhiteSpace(str) || str.Length <= sectionLength) return [str];
        List<string> sections = new List<string>();

        StringBuilder latest = new StringBuilder(str[0..(sectionLength - 1)]);
        for (int i = 0; i < str.Length; i++)
        {
            latest.Append(str[i]);
            if (i % sectionLength == 0 || i == str.Length - 1) { sections.Add(latest.ToString()); latest.Clear(); }
        }

        return sections.ToArray();
    }

    public static bool IsEmpty(this string str) => String.IsNullOrWhiteSpace(str);
}