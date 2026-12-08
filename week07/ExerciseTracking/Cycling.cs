using System;

public class Cycling : Activity
{
    private double _speed;

    public Cycling(DateTime date, int minutes, int waterMl, double speed)
        : base(date, minutes, waterMl)
    {
        _speed = speed;
    }

    public override double GetDistance() => _speed * GetMinutes() / 60;
    public override double GetSpeed() => _speed;
    public override double GetPace() => 60 / _speed;
}