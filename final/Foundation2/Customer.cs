public class Customer
{
    private string _personName;

    private Address _personAddress;

    public Customer(string personName, Address personAddress)
    {
        _personName = personName;
        _personAddress = personAddress;
    }

    public bool IfUSA()
    {
        return _personAddress.IsInUSA();
    }


    public string GetName()
    {
        return _personName;
    }

    public string GetAddress()
    {
        return _personAddress.CompleteAddress();
    }


}