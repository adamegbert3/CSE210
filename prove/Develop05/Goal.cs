public abstract class Goal {

private string _name;

private string _description;

private int _points;

public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

public virtual void Display()
    {
        if (IsComplete() == true)
        {
            Console.WriteLine($" [X] {_name}");
            Console.WriteLine($"You have earned {_points} points for this goal.");
        }
        else
        {
            Console.WriteLine($" [ ] {_name}");
        }
        Console.WriteLine($"Goal: {_name}. \n Description: {_description}. \n Points: {_points}");
    }

public abstract int RecordEvent();

public abstract bool IsComplete();

public abstract string GetString();

public int GetPoints()
    {
        return _points;
    }

public string GetName()
    {
        return _name;
    }

public string GetDescription()
    {
        return _description;
    }

}