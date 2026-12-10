public class Address
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _streetAddress;
    private string _city;
    private string _state;
    private string _country;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Address(
        string streetAddress,
        string city,
        string state,
        string country
    )
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
    }

    public bool LivesInTheUSA()
    {
        string placeholder = _country.Trim().ToUpperInvariant();
        if (
            placeholder == "UNITED STATES" ||
            placeholder == "UNITED STATES OF AMERICA" ||
            placeholder == "AMERICA" ||
            placeholder == "USA" ||
            placeholder == "US")
        {
            return true;
        }
        
        else
        {
            return false;
        }
    }

    public string ReturnEntireAddress()
    {
        return $"{_streetAddress}, {_city} {_state}, {_country}";
    }
}