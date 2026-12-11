public class Reception : Event
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _rspvEmail;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Reception(
        string title,
        string description,
        string date,
        string time,
        Address address,
        string rspvEmail
    ) : base(title, description, date, time, address)
    {
        _rspvEmail = rspvEmail;
    }

    public override void FullDetails()
    {
        string address = _address.ReturnEntireAddress();
        
        Console.WriteLine();
        Console.WriteLine($"Reception: {_title}");
        Console.WriteLine($"{_description}");
        Console.WriteLine();
        Console.WriteLine($"    {_date}");
        Console.WriteLine($"    {_time}");
        Console.WriteLine($"    {address}");
        Console.WriteLine();
        Console.WriteLine($"RSPV: {_rspvEmail}");
        Console.WriteLine();
    }

    public override void ShortDescription()
    {
        Console.WriteLine();
        Console.WriteLine($"Reception: {_title}");
        Console.WriteLine($"    {_date}");
        Console.WriteLine();
    }
}