using System;

// ============================================================================
// ETERNAL QUEST - W06 Project
//
// HOW I EXCEEDED THE REQUIREMENTS (creativity):
//
// 1. LEVELS AND TITLES: every 500 points you level up and get a new title
//    (Sleepy Sloth -> Curious Squirrel -> Brave Fox -> Swift Ninja ->
//    Ninja Unicorn -> ...), with a progress bar and a "LEVEL UP!" message.
//
// 2. NEGATIVE GOALS (NegativeGoal class): bad habits that make you LOSE
//    points when you record them.
//
// 3. DAILY HABITS (HabitGoal class): track quantities like glasses of water
//    or hours slept.
//      - Points are earned for every glass / hour logged.
//      - Reaching the daily target gives a bonus.
//      - The daily amount resets automatically every new day.
//      - Streaks: consecutive days reaching the target give extra bonus points.
//      - Templates for "Drink water" (8 glasses) and "Sleep" (8 hours),
//        plus custom habits (minutes, pages, km...).
//      - A "Quick Habits" menu option to log them fast.
//
// 4. ROBUST INPUT AND FILES: invalid numbers don't crash the program, and a
//    corrupted save file will not erase the goals already in memory.
//
// OOP: Goal (abstract base) -> SimpleGoal, EternalGoal, ChecklistGoal,
// NegativeGoal, HabitGoal. Each overrides RecordEvent, IsComplete,
// GetDetailsString and GetStringRepresentation (polymorphism). All member
// variables are private (encapsulation).
// ============================================================================
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Eternal Quest Program!");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}