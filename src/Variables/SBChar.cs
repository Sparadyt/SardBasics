using System;
using System.Linq;
namespace SardBasics;

public static class SBChar
{
    public static readonly char[] Digits         = "0123456789".ToCharArray();
    public static readonly char[] SmallLetters   = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
    public static readonly char[] CapitalLetters = SmallLetters.Select(letter => letter.ToUpper()).ToArray();
    public static readonly char[] Letters        = SmallLetters.Concat(CapitalLetters).ToArray();
    public static readonly char[] Alphanumeric   = Letters.Concat(Digits).ToArray();
    public static readonly char[] Symbols        = "`~!@#$%^&*()-_=+[{]};:'\"|,<.>/?\\ ".ToCharArray();
}