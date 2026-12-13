public class Event
{
    private string _eventTitle;

    private string _eventDescription;

    private DateTime _eventDate;

    private DateTime _eventTime;

    private Address _eventAddress;

    public Event(string title, string description, DateTime date, DateTime time, Address address)
    {
        _eventTitle = title;
        _eventDescription = description;
        _eventDate = date;
        _eventTime = time;
        _eventAddress = address;
    }

    public string StandardDetails()
    {
        return $"\nTitle: {_eventTitle}\nDescription: {_eventDescription}\nDate: {_eventDate:MMMM d yyyy}\nTime: {_eventTime:h:mm tt}\nAddress: {_eventAddress.CompleteAddress()}";
    }
    
    public string ShortDetails(string _eventType)
    {
        return $"\n\n{_eventType}:\nTitle: {_eventTitle}\nDate: {_eventDate:MMMM d yyyy}\n";
    }
}