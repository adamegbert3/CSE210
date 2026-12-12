public class Activity
{
    private DateTime _date;
    private int _minsActivity;

    public Activity (DateTime date, int minsActivity)
    {
        _date = date;
        _minsActivity = minsActivity;
    }


    public virtual double Distance()
    {
        return 0;
    }
    public virtual double Speed()
    {
        return 0; 
    }
    public virtual double Pace()
    {
        return 0;
    }
        
    public virtual string GetActivityType()
    {
        return "";
    }

    public int GetMinutes()
    {
        return _minsActivity;
    }

    public string GetSummary()
    {
        return $"Name: {GetActivityType()}\nDate: {_date:MMMM d yyyy}\nMinutes: {GetMinutes()}\nDistance: {Distance():F1} mi\nSpeed: {Speed():F1} mph\nPace: {Pace():F1} min per mi";
    }


}