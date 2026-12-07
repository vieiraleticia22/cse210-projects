using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // Create a running activity
        Running running = new Running(
            new DateTime(2026, 12, 1), 30, 5.0);

        // Create a cycling activity
        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 2), 30, 20.0);

        // Create a swimming activity
        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 3), 30, 40);

        // Add activities to the list
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display each activity summary
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
            Console.WriteLine();
        }
    }
}