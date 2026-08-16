using System;
using System.Linq;

public static class StringExtensions
{
    public static bool IsNumber(this string str)
    {
        foreach (char c in str) if (!char.IsDigit(c)) return false;
        return true;
    }

    public static bool IsString(this string str)
    {
        foreach (char c in str) if (!char.IsAsciiLetter(c)) return false;
        return true;
    }

    public static bool IsAlphanumeric(this string str)
    {
        foreach(char c in str) if(!char.IsAsciiLetter(c) && !char.IsAsciiDigit(c)) return false;
        return true;
    }
}