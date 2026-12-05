// EXTRA: a "bad habit" goal. Recording it means you slipped, so you LOSE points.
public class NegativeGoal : Goal
{
    private int _timesSlipped;

    // 'penalty' is stored as a positive number and subtracted when recorded.
    public NegativeGoal(string name, string description, int penalty, int timesSlipped = 0)
        : base(name, description, penalty)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent(double amount, out string message)
    {
        _timesSlipped++;
        message = $"Oops... -{Points} points. Tomorrow is a new chance! (slipped {_timesSlipped} times)";
        return -Points;
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[!] {Name} ({Description}) -- Bad habit, -{Points} pts each time. Slipped {_timesSlipped} times";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{Name}|{Description}|{Points}|{_timesSlipped}";
    }
}