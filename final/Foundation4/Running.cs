using System.ComponentModel.DataAnnotations;

public class Running : Exercise
{
    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Running(
        string date,
        string title,
        decimal distance,
        int length
    ) : base(date, title, length)
    {
        _distance = distance;
        _speed = GetSpeed();
        _pace = GetPace();
    }

    public override decimal GetSpeed()
    {
        return _distance / _length * 60;
    }

    public override decimal GetPace()
    {
        return _length / _distance;
    }
}