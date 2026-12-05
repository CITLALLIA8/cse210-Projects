using System;

// Base class: holds what every kind of goal shares.
// Abstraction: the manager only talks to "Goal", never to the concrete types.
public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _name = Clean(name);
        _description = Clean(description);
        _points = points;
    }

    public string Name => _name;
    public string Description => _description;
    protected int Points => _points;

    // Habit goals need to know "how much" (glasses, hours...). The others don't.
    public virtual bool NeedsAmount => false;
    public virtual string AmountPrompt => "";

    // Records progress and returns the points earned (can be negative).
    public abstract int RecordEvent(double amount, out string message);

    public abstract bool IsComplete();

    // Polymorphism: derived classes override this to show extra info.
    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_name} ({_description})";
    }

    // Line used when saving to the file.
    public abstract string GetStringRepresentation();

    // The save file uses '|' as separator, so we never allow it inside text.
    private static string Clean(string text)
    {
        return (text ?? "").Replace("|", "/").Trim();
    }
}