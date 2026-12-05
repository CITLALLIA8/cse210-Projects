using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Manages the list of goals, the score, the menu and save/load.
public class GoalManager
{
    private const int PointsPerLevel = 500;
    private static readonly string[] LevelTitles =
    {
        "Sleepy Sloth", "Curious Squirrel", "Brave Fox", "Swift Ninja",
        "Ninja Unicorn", "Mighty Dragon", "Legendary Phoenix"
    };

    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        string choice = "";
        while (choice != "7")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quick Habits (water / sleep)");
            Console.WriteLine("  7. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": QuickHabits(); break;
                case "7": Console.WriteLine("Keep going on your Eternal Quest! See you soon."); break;
                default: Console.WriteLine("Invalid option, try again."); break;
            }
        }
    }

    // ---------- Score, level and progress bar (gamification) ----------

    private int GetLevel() => Math.Max(1, _score / PointsPerLevel + 1);

    private string GetTitle()
    {
        int index = Math.Min(GetLevel() - 1, LevelTitles.Length - 1);
        return LevelTitles[index];
    }

    private void DisplayPlayerInfo()
    {
        int inLevel = Math.Max(0, _score) % PointsPerLevel;
        int filled = inLevel * 20 / PointsPerLevel;
        string bar = new string('#', filled) + new string('-', 20 - filled);

        Console.WriteLine("==============================================");
        Console.WriteLine($" You have {_score} points");
        Console.WriteLine($" Level {GetLevel()}: {GetTitle()}");
        Console.WriteLine($" [{bar}] {inLevel}/{PointsPerLevel} to next level");
        Console.WriteLine("==============================================");
    }

    private void AddPoints(int points)
    {
        int levelBefore = GetLevel();
        _score += points;
        if (GetLevel() > levelBefore)
        {
            Console.WriteLine();
            Console.WriteLine("*** LEVEL UP! ***");
            Console.WriteLine($"You are now level {GetLevel()}: {GetTitle()}!");
        }
    }

    // ---------- Menu actions ----------

    private void ListGoalDetails()
    {
        Console.WriteLine("\nThe goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("  (no goals yet)");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nThe types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        Console.WriteLine("  5. Daily Habit (water, sleep, custom)");
        int type = ReadInt("Which type of goal would you like to create? ", 1, 5);

        if (type == 5)
        {
            CreateHabit();
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, ReadInt("What is the amount of points for this goal? ", 0)));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, description, ReadInt("How many points each time you do it? ", 0)));
                break;
            case 3:
                int points = ReadInt("How many points each time? ", 0);
                int target = ReadInt("How many times to complete the goal? ", 1);
                int bonus = ReadInt("What is the bonus for completing it? ", 0);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case 4:
                _goals.Add(new NegativeGoal(name, description, ReadInt("How many points do you lose each time? ", 0)));
                break;
        }
        Console.WriteLine("Goal created!");
    }

    private void CreateHabit()
    {
        Console.WriteLine("\nHabit templates:");
        Console.WriteLine("  1. Drink water (glasses per day)");
        Console.WriteLine("  2. Sleep (hours per night)");
        Console.WriteLine("  3. Custom habit");
        int option = ReadInt("Choose a template: ", 1, 3);

        switch (option)
        {
            case 1:
                _goals.Add(new HabitGoal("Drink water", "Stay hydrated every day", 10, "glasses", 8, 50));
                break;
            case 2:
                _goals.Add(new HabitGoal("Sleep well", "Get enough rest every night", 10, "hours", 8, 50));
                break;
            default:
                Console.Write("Name of the habit: ");
                string name = Console.ReadLine();
                Console.Write("Short description: ");
                string description = Console.ReadLine();
                Console.Write("Unit (e.g. minutes, pages, km): ");
                string unit = Console.ReadLine();
                double target = ReadDouble($"Daily target in {unit}: ");
                int perUnit = ReadInt($"Points per {unit}: ", 0);
                int bonus = ReadInt("Bonus for reaching the daily target: ", 0);
                _goals.Add(new HabitGoal(name, description, perUnit, unit, target, bonus));
                break;
        }
        Console.WriteLine("Habit created! Record it every day to build a streak.");
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].Name}");
        }

        int number = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        RecordGoal(_goals[number - 1]);
    }

    // Shortcut: log water or sleep without searching through the whole list.
    private void QuickHabits()
    {
        var habits = _goals.FindAll(g => g is HabitGoal);
        if (habits.Count == 0)
        {
            Console.WriteLine("You have no habits yet. Create one with option 1 -> Daily Habit.");
            return;
        }

        Console.WriteLine("\nYour habits today:");
        for (int i = 0; i < habits.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {habits[i].GetDetailsString()}");
        }

        int number = ReadInt("Which habit do you want to log? ", 1, habits.Count);
        RecordGoal(habits[number - 1]);
    }

    private void RecordGoal(Goal goal)
    {
        double amount = 0;
        if (goal.NeedsAmount)
        {
            amount = ReadDouble(goal.AmountPrompt);
        }

        int earned = goal.RecordEvent(amount, out string message);
        Console.WriteLine(message);

        if (earned != 0)
        {
            AddPoints(earned);
            string sign = earned > 0 ? "+" : "";
            Console.WriteLine($"{sign}{earned} points. You now have {_score} points.");
        }
    }

    // ---------- Save / Load ----------

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved!");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file doesn't exist.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        var loaded = new List<Goal>();
        try
        {
            int score = int.Parse(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                loaded.Add(ParseGoal(lines[i]));
            }
            _score = score;
            _goals = loaded;
            Console.WriteLine($"Loaded {_goals.Count} goals.");
        }
        catch (Exception)
        {
            Console.WriteLine("The file is corrupted or has the wrong format. Nothing was loaded.");
        }
    }

    private Goal ParseGoal(string line)
    {
        string[] p = line.Split('|');
        var inv = CultureInfo.InvariantCulture;

        switch (p[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(p[1], p[2], int.Parse(p[3]), bool.Parse(p[4]));
            case "EternalGoal":
                return new EternalGoal(p[1], p[2], int.Parse(p[3]), int.Parse(p[4]));
            case "ChecklistGoal":
                return new ChecklistGoal(p[1], p[2], int.Parse(p[3]), int.Parse(p[5]), int.Parse(p[4]), int.Parse(p[6]));
            case "NegativeGoal":
                return new NegativeGoal(p[1], p[2], int.Parse(p[3]), int.Parse(p[4]));
            case "HabitGoal":
                return new HabitGoal(p[1], p[2], int.Parse(p[3]), p[4],
                    double.Parse(p[5], inv), int.Parse(p[6]), double.Parse(p[7], inv),
                    ParseDate(p[8]), ParseDate(p[9]), int.Parse(p[10]));
            default:
                throw new FormatException("Unknown goal type");
        }
    }

    private DateTime ParseDate(string text)
    {
        return DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    // ---------- Input helpers (avoid crashes on bad input) ----------

    private int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Please enter a valid number.");
        }
    }

    private double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value > 0)
                return value;
            Console.WriteLine("Please enter a number greater than 0 (e.g. 7.5).");
        }
    }
}