
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public int GetScore()
    {
        return _score;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }


    public void RecordEvent(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[index];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete!");
            return;
        }

        goal.RecordEvent();

        _score += goal.GetPoints();

        Console.WriteLine($"You earned {goal.GetPoints()} points!");

        if (goal is ChecklistGoal checklist)
        {
            if (checklist.IsComplete())
            {
                _score += checklist.GetBonus();

                Console.WriteLine($"Congratulations! You earned an extra {checklist.GetBonus()} bonus points!");
            }
        }
    }



    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.WriteLine($"\nYour current score: {_score}");
        Console.WriteLine($"Your level: {GetLevel()}");
        Console.WriteLine($"Your rank: {GetRank()}");
    }



    public int GetLevel()
    {
        return (_score / 1000) + 1;
    }


    public string GetRank()
    {
        int level = GetLevel();

        if (level >= 10)
        {
            return "Quest Master";
        }
        else if (level >= 7)
        {
            return "Champion";
        }
        else if (level >= 4)
        {
            return "Explorer";
        }
        else
        {
            return "Beginner";
        }
    }


    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter("goals.txt"))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                if (goal is SimpleGoal simple)
                {
                    outputFile.WriteLine(
                        $"SimpleGoal|{simple.GetName()}|{simple.GetDescription()}|{simple.GetPoints()}|{simple.IsComplete()}");
                }
                else if (goal is EternalGoal eternal)
                {
                    outputFile.WriteLine(
                        $"EternalGoal|{eternal.GetName()}|{eternal.GetDescription()}|{eternal.GetPoints()}");
                }
                else if (goal is ChecklistGoal checklist)
                {
                    outputFile.WriteLine(
                        $"ChecklistGoal|{checklist.GetName()}|{checklist.GetDescription()}|{checklist.GetPoints()}|{checklist.GetTarget()}|{checklist.GetBonus()}|{checklist.GetAmountCompleted()}");
                }
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }


    public void LoadGoals()
    {
        if (!File.Exists("goals.txt"))
        {
            Console.WriteLine("No saved goals found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines("goals.txt");

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            string type = parts[0];
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);

            if (type == "SimpleGoal")
            {
                SimpleGoal goal = new SimpleGoal(name, description, points);

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
            else if (type == "EternalGoal")
            {
                EternalGoal goal = new EternalGoal(name, description, points);

                _goals.Add(goal);
            }
            else if (type == "ChecklistGoal")
            {
                int target = int.Parse(parts[4]);
                int bonus = int.Parse(parts[5]);
                int completed = int.Parse(parts[6]);

                ChecklistGoal goal = new ChecklistGoal(
                    name, description, points, target, bonus);

                for (int j = 0; j < completed; j++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded successfully!");
    }




}
