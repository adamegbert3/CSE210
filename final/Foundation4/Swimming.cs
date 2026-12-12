public class Swimming : Activity
{
    private int _laps;

    public Swimming (int laps, DateTime date, int minsActivity) : base (date, minsActivity)
    {
        _laps = laps;
    }

    public override double Distance()
    {
        return _laps * 50 / 1000.0 * 0.62;
    }
    public override double Speed()
    {
        return Distance() / GetMinutes() * 60.0;
    }
    public override double Pace()
    {
        return GetMinutes() / Distance();
    }
    public override string GetActivityType()
    {
        return "Swimming";
    }
}