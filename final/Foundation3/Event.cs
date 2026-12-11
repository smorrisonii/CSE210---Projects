public class Event
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    protected string _title;
    protected string _description;
    protected string _date;
    protected string _time;
    protected Address _address;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Event(
        string title,
        string description,
        string date,
        string time,
        Address address
    )
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public void StandardDetails()
    {
        string address = _address.ReturnEntireAddress();
        
        Console.WriteLine();
        Console.WriteLine($"{_title}");
        Console.WriteLine($"{_description}");
        Console.WriteLine();
        Console.WriteLine($"    {_date}");
        Console.WriteLine($"    {_time}");
        Console.WriteLine($"    {address}");
        Console.WriteLine();
    }

    public virtual void FullDetails()
    {
        StandardDetails();
    }

    public virtual void ShortDescription()
    {
        Console.WriteLine();
        Console.WriteLine($"Normal Event: {_title}");
        Console.WriteLine($"    {_date}");
        Console.WriteLine();
    }
}