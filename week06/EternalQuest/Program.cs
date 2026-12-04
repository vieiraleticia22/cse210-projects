
using System;

class Program
{
    /*
     *  Exceeding Requirements:
     *
     * 1. Level System, 2. Ranking System, 3. Input Validation, 4. Bonus Rewards.
     */
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        int choice = 0;

        Console.WriteLine("Welcome to Eternal Quest!");

        while (choice != 6)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Display Goals");
            Console.WriteLine("2. Create New Goal");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");

            Console.Write("Select an option: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                choice = 0;
                continue;
            }

            switch (choice)
            {
                case 1:
                    manager.DisplayGoals();
                    break;

                case 2:
                    CreateGoal(manager);
                    break;

                case 3:
                    RecordGoal(manager);
                    break;

                case 4:
                    manager.SaveGoals();
                    break;

                case 5:
                    manager.LoadGoals();
                    break;

                case 6:
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int type))
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description? ");
        string description = Console.ReadLine();

        Console.Write("How many points is this goal worth? ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Please enter a valid positive number.");
            return;
        }

        Goal goal;

        if (type == 1)
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == 2)
        {
            goal = new EternalGoal(name, description, points);
        }
        else if (type == 3)
        {
            Console.Write("How many times must this goal be completed? ");
            if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
            {
                Console.WriteLine("Please enter a valid positive number.");
                return;
            }

            Console.Write("What is the bonus for completing the goal? ");
            if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
            {
                Console.WriteLine("Please enter a valid bonus.");
                return;
            }

            goal = new ChecklistGoal(name, description, points, target, bonus);
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        manager.AddGoal(goal);

        Console.WriteLine("Goal created successfully!");
    }


    static void RecordGoal(GoalManager manager)
    {
        manager.DisplayGoals();

        Console.Write("\nWhich goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int goalNumber))
        {
            Console.WriteLine("Please enter a valid number.");
            return;
        }

        manager.RecordEvent(goalNumber - 1);
    }

}
