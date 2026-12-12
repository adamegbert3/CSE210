public class Cycling : Activity
{
    private double _speed;

    public Cycling (double speed, DateTime date, int minsActivity) : base (date, minsActivity)
    {
        _speed = speed;
    }

    public override double Distance()
    {
        return (GetMinutes() / 60.0) * _speed;
    }
    public override double Speed()
    {
        return _speed;
    }
    public override double Pace()
    {
        return 60.0 / _speed;
    }

    public override string GetActivityType()
    {
        return "Cycling";
    }
}