public class Exercise
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    protected string _date;
    protected string _title;
    protected int _length;
    protected decimal _speed;
    protected decimal _distance;
    protected decimal _pace;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Exercise(string date, string title, int length)
    {
        _date = date;
        _title = title;
        _length = length;
    }

    public virtual decimal GetSpeed()
    {
        Console.WriteLine("What's the speed?");
        string response = Console.ReadLine();
        int answer = int.Parse(response);
        return answer;
    }

    public virtual decimal GetDistance()
    {
        Console.WriteLine("What's the distance?");
        string response = Console.ReadLine();
        int answer = int.Parse(response);
        return answer;
    }

    public virtual decimal GetPace()
    {
        Console.WriteLine("What's the decimal?");
        string response = Console.ReadLine();
        int answer = int.Parse(response);
        return answer;
    }

    public virtual void GetSummary()
    {
        Console.WriteLine($" - {_date} {_title} ({_length} min) - Distance: {_distance} km, Speed: {_speed}kph, Pace: {_pace} min per km");
    }
}