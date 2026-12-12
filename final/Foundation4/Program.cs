using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Foundation4 World!");

        Running running = new Running(20, new DateTime(1776, 3, 1), 93);

        Swimming swimming = new Swimming(6, new DateTime(2040, 2, 3), 24);

        Cycling cycling = new Cycling(38, new DateTime(1933, 4, 2), 76);

        List<Activity> allActivity = new List<Activity>(); 
        allActivity.Add(running);
        allActivity.Add(cycling);
        allActivity.Add(swimming);

        foreach (Activity currentActivity in allActivity)
        {
            Console.WriteLine($"\n{currentActivity.GetSummary()}");
        }

    }
}