public class StationaryBicycle : Exercise
{
    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public StationaryBicycle(
        string date,
        string title,
        decimal speed,
        int length
    ) : base(date, title, length)
    {
        _speed = speed;
        _distance = GetDistance();
        _pace = GetPace();
    }

    public override decimal GetDistance()
    {
        return _speed * (_length / 60m);
    }

    public override decimal GetPace()
    {
        return 60 / _speed;
    }
}