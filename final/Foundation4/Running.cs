public class Running : Activity
{
    private double _distance;
    

    public Running (double distance, DateTime date, int minsActivity) : base (date, minsActivity)
    {
        _distance = distance;
    }

    public override double Distance()
    {
        return _distance;
    }
    public override double Speed()
    {
        return (_distance / GetMinutes()) * 60;
    }
    public override double Pace()
    {
        return GetMinutes() / _distance;
    }
    public override string GetActivityType()
    {
        return "Running";
    }
}