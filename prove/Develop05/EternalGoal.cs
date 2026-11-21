class EternalGoal : Goal
{
    // ---------------------------------------
    // Define methods.
    // ---------------------------------------
    public EternalGoal(LevelManager levelManager, string title, string description, int pointsToGive)
        :base(levelManager)
    {
        _title = title;
        _description = description;
        _pointsToGive = pointsToGive;
    }

    public override void Display(int position)
    {
        Console.WriteLine($"{position}. [ ] {_title} ({_description})");
    }

    public override void CompleteGoal()
    {
        Console.WriteLine($"Congratulations! You have earned {_pointsToGive} points!");
        _levelManager.AddPoints(_pointsToGive);
        _levelManager.ManageLevels();
    }

    public override void Save(StreamWriter writer)
    {
        writer.WriteLine($"Eternal Goal, {_title}, {_description}, {_pointsToGive}");
    }

    public override void Load(StreamReader reader)
    {
        string line = reader.ReadLine()!;
        string[] data = line.Split(", ");

        _title = data[1];
        _description = data[2];
        _pointsToGive = int.Parse(data[3]);
    }
}