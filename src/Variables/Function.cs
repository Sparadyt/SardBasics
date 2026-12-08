using System;
using System.Numerics;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace SardBasics;

public static class Function
{
    public static Dictionary<string, Delegate> Methods { private get; set; } = new Dictionary<string, Delegate>();
    public static object GetMethod(string name)
    {
        if (Methods.ContainsKey(name)) return Methods[name];
        return new Error("Invalid Function", "There exists no funciton with that name, from: SardBasics");
    }

    public static async void ForceAsync(Delegate function, params object[] parameters) { function.DynamicInvoke(parameters); }
    public static async Task<T>? ForceAsync<T>(Delegate function, params object[] parameters) {return (T)function.DynamicInvoke(parameters); }
    public static async Task<T> ForceAsync<T>(Func<T> function) {return function(); }
    public static async Task<T> ForceAsync<T>(Func<T, T> function, T arg1) {return function(arg1); }
    public static async Task<T> ForceAsync<T>(Func<T, T, T> function, T arg1, T arg2) {return function(arg1, arg2); }
    public static async Task<T> ForceAsync<T>(Func<T, T, T, T> function, T arg1, T arg2, T arg3) { return function(arg1, arg2, arg3); }
    public static async Task<T> ForceAsync<T>(Func<T[], T> function, T[] parameters) { return function(parameters); }
    public static async Task ForceAsync<T>(Action function) { function(); }
    public static async Task ForceAsync<T>(Action<T> function, T arg1) {function(arg1); }
    public static async Task ForceAsync<T>(Action<T, T> function, T arg1, T arg2) {function(arg1, arg2); }
    public static async Task ForceAsync<T>(Action<T, T, T> function, T arg1, T arg2, T arg3) {function(arg1, arg2, arg3); }
    public static async Task ForceAsync<T>(Action<T, T, T, T> function, T arg1, T arg2, T arg3, T arg4) {function(arg1, arg2, arg3, arg4); }
    public static async Task ForceAsync<T>(Action<T[]> function, T[] parameters) {function(parameters); }
}