// A goal that must be done a number of times; bonus on the last one.
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent(double amount, out string message)
    {
        if (IsComplete())
        {
            message = "This checklist goal is already complete. No extra points.";
            return 0;
        }

        _amountCompleted++;
        int earned = Points;
        message = $"Progress {_amountCompleted}/{_target}. +{Points} points.";

        if (IsComplete())
        {
            earned += _bonus;
            message += $" GOAL ACHIEVED! Bonus +{_bonus} points!";
        }

        return earned;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override string GetDetailsString()
    {
        return base.GetDetailsString() + $" -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{Name}|{Description}|{Points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}