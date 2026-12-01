public class SimpleGoal : Goal {

public SimpleGoal(string name, string description, int points, bool isComplete) : base(name, description, points)
    {
        _isComplete = isComplete;
    }

private bool _isComplete;

public override int RecordEvent()
    {
        if (_isComplete == true)
        {
            Console.WriteLine("This goal was previously done.");
            return 0;
        }
        else
        {
            _isComplete = true;
            return GetPoints();
        }
    }

public override bool IsComplete()
    {
        return _isComplete;
    }

public override string GetString()
    {
        return $"Simple Goal: {GetName()} | Description:{GetDescription()} | Points: {GetPoints() } | Completed: {_isComplete}";
    }
}