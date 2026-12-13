public class Lecture : Event
{
    private string _lectureSpeaker;
    private string _lectureCapacity;

    public Lecture(string lecturespeaker, string lecturecapacity, string title, string description, DateTime date, DateTime time, Address address) : base( title, description, date, time, address)
    {
        _lectureSpeaker = lecturespeaker;
        _lectureCapacity = lecturecapacity;
    }
    // {
    //     _streetAddress = streetAddress;
    //     _city = city;
    //     _state = state;
    //     _country = country;
    //     _zipCode = zipcode;
    // }

    public string DetailsWithSpeakerCapacity()
    {
        return $"\n\n\n\n FULL DETAILS: \nLecture:\nDetails: {StandardDetails()}\nSpeaker: {_lectureSpeaker}\nCapacity: {_lectureCapacity}";
    }
}