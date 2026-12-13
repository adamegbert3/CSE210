public class OutdoorGathering : Event
{
    private string _weatherForecast;

    public OutdoorGathering(string weatherForecast, string title, string description, DateTime date, DateTime time, Address address) : base( title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public string DetailsWithWeather()
    {
        return $"\n\n\n\n FULL DETAILS: \nOutdoor Gathering:\nDetails: {StandardDetails()}\nWeather: {_weatherForecast}";
    }
}