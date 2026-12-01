public class EternalGoal : Goal {

public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        
    }

public override int RecordEvent()
    {
        return GetPoints();
    }

public override string GetString()
    {
        return $"Eternal Goal: {GetName()} | Description:{GetDescription()} | Points: {GetPoints() } | Completed: {false}";
    }

public override bool IsComplete()
    {
        return false;
    }


}