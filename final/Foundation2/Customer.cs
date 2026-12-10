public class Customer
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _name;
    private Address _address;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public bool LivesInTheUSA()
    {
        return _address.LivesInTheUSA();
    }

    public string ReturnName()
    {
        return _name;
    }

    public string ReturnAddress()
    {
        return _address.ReturnEntireAddress();
    }
}