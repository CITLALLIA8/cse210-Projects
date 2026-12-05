using System;
using System.Globalization;

// EXTRA: a daily habit measured in a quantity (glasses of water, hours slept...).
// - You earn points for every unit you log.
// - When you reach the daily target you get a bonus + a streak bonus.
// - The daily amount resets automatically every new day.
public class HabitGoal : Goal
{
    private const string DateFormat = "yyyy-MM-dd";

    private string _unit;
    private double _dailyTarget;
    private int _bonus;
    private double _todayAmount;
    private DateTime _lastDate;          // day that _todayAmount belongs to
    private DateTime _lastCompletedDate; // last day the target was reached
    private int _streak;

    // 'pointsPerUnit' is the value of each glass / hour.
    public HabitGoal(string name, string description, int pointsPerUnit, string unit,
                     double dailyTarget, int bonus, double todayAmount = 0,
                     DateTime? lastDate = null, DateTime? lastCompletedDate = null, int streak = 0)
        : base(name, description, pointsPerUnit)
    {
        _unit = unit;
        _dailyTarget = dailyTarget;
        _bonus = bonus;
        _todayAmount = todayAmount;
        _lastDate = lastDate ?? DateTime.MinValue;
        _lastCompletedDate = lastCompletedDate ?? DateTime.MinValue;
        _streak = streak;
    }

    public override bool NeedsAmount => true;
    public override string AmountPrompt => $"How many {_unit} do you want to add? ";

    public override int RecordEvent(double amount, out string message)
    {
        if (amount <= 0 || amount > _dailyTarget * 3)
        {
            message = "That amount doesn't look right. Nothing was recorded.";
            return 0;
        }

        ResetIfNewDay();
        bool alreadyMet = TargetMetToday();

        _todayAmount += amount;
        int earned = (int)Math.Round(amount * Points);
        message = $"Logged {amount} {_unit}. Today: {_todayAmount}/{_dailyTarget} {_unit}. +{earned} points.";

        if (!alreadyMet && TargetMetToday())
        {
            // Streak: consecutive days reaching the target.
            _streak = (_lastCompletedDate == DateTime.Today.AddDays(-1)) ? _streak + 1 : 1;
            _lastCompletedDate = DateTime.Today;

            int streakBonus = 5 * (_streak - 1);
            earned += _bonus + streakBonus;
            message += $" DAILY TARGET REACHED! Bonus +{_bonus}";
            if (streakBonus > 0) message += $" + streak bonus +{streakBonus}";
            message += $" (streak: {_streak} days)";
        }

        return earned;
    }

    // "Complete" here means: today's target has been reached.
    public override bool IsComplete() => TargetMetToday();

    public override string GetDetailsString()
    {
        double today = (_lastDate == DateTime.Today) ? _todayAmount : 0;
        int streak = CurrentStreak();
        return base.GetDetailsString() +
               $" -- Today: {today}/{_dailyTarget} {_unit} | Streak: {streak} days";
    }

    public override string GetStringRepresentation()
    {
        string inv(double d) => d.ToString(CultureInfo.InvariantCulture);
        return $"HabitGoal|{Name}|{Description}|{Points}|{_unit}|{inv(_dailyTarget)}|{_bonus}|" +
               $"{inv(_todayAmount)}|{_lastDate.ToString(DateFormat, CultureInfo.InvariantCulture)}|" +
               $"{_lastCompletedDate.ToString(DateFormat, CultureInfo.InvariantCulture)}|{_streak}";
    }

    private bool TargetMetToday()
    {
        return _lastDate == DateTime.Today && _todayAmount >= _dailyTarget;
    }

    private void ResetIfNewDay()
    {
        if (_lastDate != DateTime.Today)
        {
            _todayAmount = 0;
            _lastDate = DateTime.Today;
        }
    }

    // The streak only counts if you reached the target today or yesterday.
    private int CurrentStreak()
    {
        if (_lastCompletedDate == DateTime.Today || _lastCompletedDate == DateTime.Today.AddDays(-1))
            return _streak;
        return 0;
    }
}