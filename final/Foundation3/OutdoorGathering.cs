public class OutdoorGathering : Event
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _weatherForecast;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

        public OutdoorGathering(
        string title,
        string description,
        string date,
        string time,
        Address address,
        string weatherForecast
    ) : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public override void FullDetails()
    {
        string address = _address.ReturnEntireAddress();
        
        Console.WriteLine();
        Console.WriteLine($"Outdoor Gathering: {_title}");
        Console.WriteLine($"{_description}");
        Console.WriteLine();
        Console.WriteLine($"    {_date}");
        Console.WriteLine($"    {_time}");
        Console.WriteLine($"    {address}");
        Console.WriteLine();
        Console.WriteLine($"Weather Forecast: {_weatherForecast}");
        Console.WriteLine();
    }

    public override void ShortDescription()
    {
        Console.WriteLine();
        Console.WriteLine($"Outdoor Gathering: {_title}");
        Console.WriteLine($"    {_date}");
        Console.WriteLine();
    }
}