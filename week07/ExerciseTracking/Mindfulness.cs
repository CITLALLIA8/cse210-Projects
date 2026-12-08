using System;

public class Mindfulness : Activity
{
    private string _technique;

    public Mindfulness(DateTime date, int minutes, int waterMl, string technique)
        : base(date, minutes, waterMl)
    {
        _technique = technique;
    }

    // Mindfulness has no movement, so these values are zero.
    public override double GetDistance() => 0;
    public override double GetSpeed() => 0;
    public override double GetPace() => 0;

    public override string GetSummary()
    {
        return $"{GetHeader("Mindfulness")}: Technique: {_technique}, Water: {GetWaterMl()} ml";
    }
}