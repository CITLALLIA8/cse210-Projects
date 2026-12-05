// A goal that is never complete; every record gives points (e.g. read scriptures).
public class EternalGoal : Goal
{
    private int _timesRecorded;

    public EternalGoal(string name, string description, int points, int timesRecorded = 0)
        : base(name, description, points)
    {
        _timesRecorded = timesRecorded;
    }

    public override int RecordEvent(double amount, out string message)
    {
        _timesRecorded++;
        message = $"Well done! +{Points} points (recorded {_timesRecorded} times).";
        return Points;
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return base.GetDetailsString() + $" -- Recorded {_timesRecorded} times";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Name}|{Description}|{Points}|{_timesRecorded}";
    }
}