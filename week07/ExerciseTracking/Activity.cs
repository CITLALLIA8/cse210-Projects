using System;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;
    private int _waterMl;

    public Activity(DateTime date, int minutes, int waterMl)
    {
        _date = date;
        _minutes = minutes;
        _waterMl = waterMl;
    }

    public int GetMinutes() => _minutes;
    public int GetWaterMl() => _waterMl;

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    protected string GetHeader(string name) => $"{_date:dd MMM yyyy} {name} ({_minutes} min)";

    public virtual string GetSummary()
    {
        return $"{GetHeader(GetType().Name)}: Distance {GetDistance():F1} km, " +
               $"Speed: {GetSpeed():F1} kph, Pace: {GetPace():F2} min per km, Water: {_waterMl} ml";
    }
}