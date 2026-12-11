using System.Xml.Serialization;

public class Address
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _street;
    private string _city;
    private string _state;
    private string _country;

    // ------------------------------------
    // Define methods variables.
    // ------------------------------------

    public Address(
        string street,
        string city,
        string state
    )
    {
        _street = street;
        _city = city;
        _state = state;
    }

    public string ReturnEntireAddress()
    {
        return $"{_street}, {_city} {_state}";
    }
}