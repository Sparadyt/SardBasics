using System;
using System.Linq;

public static class CharExtensions
{
    public static char ToUpper(this char c) { return c.ToString().ToUpper()[0]; }
    public static char ToLower(this char c) { return c.ToString().ToLower()[0]; }
}