using System.Diagnostics;

public class Address
{
    private string _streetAddress;

    private string _city;

    private string _stateOrProvince;

    private string _country;

    public Address(string streetAddress, string city, string stateorprovince, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _stateOrProvince = stateorprovince;
        _country = country;
    }

    public bool IsInUSA()
    {
        if (_country == "USA")
            return true;
        else
            return false;
    }

    public string CompleteAddress()
    {
        return $"{_streetAddress}\n{_city}, {_stateOrProvince}\n{_country}";
    }
}