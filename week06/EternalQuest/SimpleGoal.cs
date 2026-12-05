// A goal that is completed once (e.g. run a marathon = 1000 points).
public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent(double amount, out string message)
    {
        if (_isComplete)
        {
            message = "This goal was already completed. No extra points.";
            return 0;
        }

        _isComplete = true;
        message = $"Goal completed! You earned {Points} points.";
        return Points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{Name}|{Description}|{Points}|{_isComplete}";
    }
}