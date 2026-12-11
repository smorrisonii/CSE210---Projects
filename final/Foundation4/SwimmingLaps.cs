public class SwimmingLaps : Exercise
{

    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private int _numberOfLaps;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public SwimmingLaps(
        string date,
        string title,
        int length,
        int numberOfLaps
    ) : base(date, title, length)
    {
        _numberOfLaps = numberOfLaps;
        _distance = GetDistance();
        _speed = GetSpeed();
        _pace = GetPace();
    }

    public override decimal GetDistance()
    {
        return _numberOfLaps * 50m / 1000;
    }

    public override decimal GetSpeed()
    {
        return _distance / _length * 60;
    }

    public override decimal GetPace()
    {
        return 60 / _speed;
    }

    public override void GetSummary()
    {
        Console.WriteLine($" - {_date} {_title} ({_length} min) - Number of Laps: {_numberOfLaps}, Distance: {_distance} km, Speed: {_speed}kph, Pace: {_pace} min per km");
    }
}