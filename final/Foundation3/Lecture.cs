public class Lecture : Event
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _speaker;
    private int _maxCapacity;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Lecture(
        string title,
        string description,
        string date,
        string time,
        Address address,
        string speaker,
        int maxCapacity
    ) : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _maxCapacity = maxCapacity;
    }

    public override void FullDetails()
    {
        string address = _address.ReturnEntireAddress();

        Console.WriteLine();
        Console.WriteLine($"Lecture: {_title} by {_speaker}");
        Console.WriteLine($"{_description}");
        Console.WriteLine();
        Console.WriteLine($"Max seating capacity: {_maxCapacity}");
        Console.WriteLine($"    {_date}");
        Console.WriteLine($"    {_time}");
        Console.WriteLine($"    {address}");
        Console.WriteLine();
    }

    public override void ShortDescription()
    {
        Console.WriteLine();
        Console.WriteLine($"Lecture: {_title}");
        Console.WriteLine($"    {_date}");
        Console.WriteLine();
    }
}