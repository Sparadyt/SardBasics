using System;
namespace SardBasics;

public static class SBMath
{
    public static int Closest(int target, int number1, int number2) { return Math.Abs(number1 - target) < Math.Abs(number2 - target) ? number1 : number2; }
    public static long Closest(long target, long number1, long number2) { return Math.Abs(number1 - target) < Math.Abs(number2 - target) ? number1 : number2; }
    public static double Closest(double target, double number1, double number2) { return Math.Abs(number1 - target) < Math.Abs(number2 - target) ? number1 : number2; }
    public static decimal Closest(decimal target, decimal number1, decimal number2) { return Math.Abs(number1 - target) < Math.Abs(number2 - target) ? number1 : number2; }
} 