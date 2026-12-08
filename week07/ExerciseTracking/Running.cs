using System;

public class Running : Activity
{
    private double _distance;

    public Running(DateTime date, int minutes, int waterMl, double distance)
        : base(date, minutes, waterMl)
    {
        _distance = distance;
    }

    public override double GetDistance() => _distance;
    public override double GetSpeed() => GetDistance() / GetMinutes() * 60;
    public override double GetPace() => GetMinutes() / GetDistance();
}