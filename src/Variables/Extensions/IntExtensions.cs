using System;
namespace SardBasics;

public static class IntExtensions
{
    public static int Count(this int number) { return number.ToString().Length; }
}