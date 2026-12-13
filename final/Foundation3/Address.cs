public class Address
{
    private string _streetAddress;
    private string _city;
    private string _state;
    private string _country;
    private string _zipCode;

    public Address(string streetAddress, string city, string state, string country, string zipcode)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
        _zipCode = zipcode;
    }



    public string CompleteAddress()
    {
        return $"Street: {_streetAddress} \nCity: {_city} \nState: {_state} \nCountry: {_country} \nZip Code: {_zipCode}";
    }
}