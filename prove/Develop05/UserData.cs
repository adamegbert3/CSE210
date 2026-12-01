using System.IO;
public class UserData {

private int _totalPoints;

private List<Goal> _goals;

private DateTime _lastCompletedGoal;

public UserData()
    {
        _totalPoints = 0;
        _goals = new List<Goal>();
    }

public void Save()
    {
        Console.WriteLine("What is the name of your txt file?");
        string txtFile = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(txtFile))
        {
            outputFile.WriteLine(_totalPoints);
            outputFile.WriteLine(_lastCompletedGoal);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetString());

                
            }
        }
    }

public void Load()
    {
        Console.WriteLine("What is the name of your .txt file?");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);
    
        _totalPoints = int.Parse(lines[0]);

        _lastCompletedGoal = DateTime.Parse(lines[1]);

        _goals.Clear();
        
        for (int i = 2; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split("|");

            string goalType = parts[0];
            string[] goalTypeAndName = goalType.Split(":");
            
            string goalTypeName = goalTypeAndName[0];
            string goalName = goalTypeAndName[1];
            




            string[] descriptionParts = parts[1].Split(":");
            string goalDescription = descriptionParts[1].Trim();



            string[] goalPointsParts = parts[2].Split(":");
            string goalPoints = goalPointsParts[1].Trim();
            int points = int.Parse(goalPoints);
            


            
            if (goalTypeName == "Simple Goal" || goalTypeName == "Eternal Goal")
            {
                string[] goalCompletionStatusParts = parts[3].Split(":");
                bool goalCompletionStatus = bool.Parse(goalCompletionStatusParts[1].Trim());

                if (goalTypeName == "Eternal Goal")
                {
                    _goals.Add(new EternalGoal(goalName, goalDescription, points));
                }
                else if (goalTypeName == "Simple Goal")
                {
                    _goals.Add(new SimpleGoal(goalName, goalDescription, points, goalCompletionStatus));
                }
                else
                {
                    Console.WriteLine("Error importing goal.");
                }
                
            }
            else
            {
                string timesNeeded = parts[3];
                string[] timesNeededParts = timesNeeded.Split(":");
                string[] timesParts = timesNeededParts[1].Split("/");
                int timesNeededValue = int.Parse(timesParts[1].Trim());
                int timesCompletedValue = int.Parse(timesParts[0].Trim());
    


                
                string[] bonusPoints = parts[4].Split(":");
                int bonusNumber = int.Parse(bonusPoints[1].Trim());
                _goals.Add(new ChecklistGoal(goalName, goalDescription, points, timesNeededValue, timesCompletedValue, bonusNumber));
                
            }
        }
        DateLastCompleted();
    }

public void DisplayGoals()
    {
        int goalNumber = 0;
        foreach (Goal goal in _goals)
        {
            goalNumber++;
            Console.WriteLine($"{goalNumber}. ");
            goal.Display();
        }
    }

public void CreateGoal()
    {
        Console.Clear();
        Console.WriteLine("What type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("4. Quit");
        int choice = int.Parse(Console.ReadLine());
        if (choice == 4)
        {
            // quit program
            return;
        }

        Console.WriteLine("What is your goal?");
        string goalName = Console.ReadLine();
        Console.WriteLine("Describe your goal?");
        string goalDescription = Console.ReadLine();
        Console.WriteLine("How many points is it worth?");
        int goalPoints = int.Parse(Console.ReadLine());
        if (choice == 1)
        {
            // Simple Goal
            _goals.Add(new SimpleGoal(goalName, goalDescription, goalPoints, false));
            
            
        }
        else if (choice == 2)
        {
            // Eternal Goal
            _goals.Add(new EternalGoal(goalName, goalDescription, goalPoints));
        }
        else if (choice == 3)
        {
            // Checklist Goal
            Console.WriteLine("How many times do you need this goal?");
            int timesNeeded = int.Parse(Console.ReadLine());
            Console.WriteLine("When you are done, how many bonus points?");
            int bonusPoints = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(goalName, goalDescription, goalPoints, timesNeeded, 0, bonusPoints));
            
        }
        else
        {
            Console.WriteLine("Wrong.");
        }

    }

public void MarkGoalComplete()
    {
        
    }

public void DateLastCompleted()
    {
        if (_lastCompletedGoal == DateTime.MinValue)
        {
            Console.WriteLine($"You haven't done a goal yet.");
        }
        else
        {
            Console.WriteLine($"The last time you did a goal was {_lastCompletedGoal}");
        }
    }

public void RecordEvent()
    {
        DisplayGoals();
        DateLastCompleted();
        
        Console.WriteLine("Which goal did you do?");
        int goalNumber = int.Parse(Console.ReadLine());
        goalNumber --;
        
        Goal selectedGoal = _goals[goalNumber];

        if (selectedGoal.IsComplete() == true)
        {
            Console.WriteLine("Completed.");
            return;
        }
        else
        {
        Console.WriteLine($"You selected {selectedGoal.GetName()}");
        int selectedGoalToPoints = selectedGoal.RecordEvent();
        _totalPoints += selectedGoalToPoints;
        Console.WriteLine($"You now have {_totalPoints} points.");
        _lastCompletedGoal = DateTime.Now;
        }

        
        
    }

public void DisplayScore()
    {
        Console.WriteLine($"You have {_totalPoints} points in the bank right now.");
    }


}