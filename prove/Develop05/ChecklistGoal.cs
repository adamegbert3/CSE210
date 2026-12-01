public class ChecklistGoal : Goal {

private int _timesCompleted;
private int _timesRequired;
private int _bonusPoints;

public ChecklistGoal(string name, string description, int points, int timesNeeded, int timesCompletedValue, int bonusPoints) : base(name, description, points) {
    _timesCompleted = timesCompletedValue;
    _timesRequired = timesNeeded;
    _bonusPoints = bonusPoints;
}

public override bool IsComplete()
    {
        return _timesCompleted >= _timesRequired;
    }
        
public override int RecordEvent()
    {
        if (_timesCompleted < _timesRequired)
        {
            _timesCompleted ++;
        
        {
            if (_timesCompleted == _timesRequired)
                return GetPoints() + _bonusPoints;
        else
            return GetPoints();
        }
    }
        else
            return 0;
    }

public override void Display()
    {
        base.Display();
        Console.WriteLine($"Status: {_timesCompleted}/{_timesRequired}");
    }

public override string GetString()
    {
        return $"Checklist Goal: {GetName()} | Description:{GetDescription()} | Points: {GetPoints() } | Completed: {_timesCompleted}/{_timesRequired} | Bonus Points: {_bonusPoints}";
    }





}