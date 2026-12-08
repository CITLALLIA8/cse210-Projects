using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // Keeps English month names and decimal points on any computer.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        DateTime date = new DateTime(2022, 11, 3);

        List<Activity> activities = new List<Activity>
        {
            new Running(date, 30, 500, 4.8),
            new Cycling(date, 45, 600, 20.0),
            new Swimming(date, 30, 400, 20),
            new Mindfulness(date, 10, 250, "Deep breathing")
        };

        int totalMinutes = 0;
        int totalWater = 0;
        double totalDistance = 0;

        Console.WriteLine("=== Exercise Tracking ===");
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
            totalMinutes += activity.GetMinutes();
            totalWater += activity.GetWaterMl();
            totalDistance += activity.GetDistance();
        }

        Console.WriteLine();
        Console.WriteLine("=== Daily Summary ===");
        Console.WriteLine($"Active and mindful time: {totalMinutes} min");
        Console.WriteLine($"Total distance: {totalDistance:F1} km");
        Console.WriteLine($"Water logged: {totalWater} ml");
        Console.WriteLine("Great job! Take a moment to notice how you feel.");
    }
}