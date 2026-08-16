using System;
namespace SardBasics;

public struct Error
{
    public string Title { get; private set; } = "No Error";
    public string Description { get; private set; } = "";
    public object Value { get; private set; } //Used for situations where an error is not guarented(wrong spelling)
    public bool Bug { get; private set; }

    public Error(object value)
    {
        Value = value;
    }

    public Error(string title, string description, bool bug = false)
    {
        Title = title;
        Description = description;
        Value = "";
        Bug = bug;
    }

    public Error(string title, string description, object value, bool bug = false)
    {
        Title = title;
        Description = description;
        Value = value;
        Bug = bug;
    }
} 