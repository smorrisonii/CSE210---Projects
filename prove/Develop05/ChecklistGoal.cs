class ChecklistGoal : Goal
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    private int _timesToComplete;
    private int _timesCompleted;
    private int _bonusPoints;

    // ---------------------------------------
    // Define methods.
    // ---------------------------------------

    public ChecklistGoal(LevelManager levelManager, string title, string description, int pointsToGive, int timesToComplete, int bonusPoints)
        :base(levelManager)
    {
        _title = title;
        _description = description;
        _pointsToGive = pointsToGive;
        _timesToComplete = timesToComplete;
        _bonusPoints = bonusPoints;
    }

    public override void Display(int position)
    {
        Console.WriteLine($"{position}. [ ] {_title} ({_description}) -- Currently Completed: {_timesCompleted}/{_timesToComplete}");
    }

    public override void CompleteGoal()
    {
        _timesCompleted += 1;

        if (_timesCompleted >= _timesToComplete)
        {
            _levelManager.AddPoints(_pointsToGive + _bonusPoints);
            _levelManager.ManageLevels();
            Console.WriteLine($"Congratulations! You completed this checklist and earned {_pointsToGive + _bonusPoints} points!");
            Console.WriteLine("Your progress will now be reset.");
            _timesCompleted = 0;
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {_pointsToGive} points!");
            _levelManager.AddPoints(_pointsToGive);
            _levelManager.ManageLevels();
        }
    }

    public override void Save(StreamWriter writer)
    {
        writer.WriteLine($"Checklist Goal, {_title}, {_description}, {_pointsToGive}, {_bonusPoints}, {_timesCompleted}, {_timesToComplete}");
    }

    public override void Load(StreamReader reader)
    {
        string line = reader.ReadLine()!;
        string[] data = line.Split(", ");

        _title = data[1];
        _description = data[2];
        _pointsToGive = int.Parse(data[3]);
        _bonusPoints = int.Parse(data[4]);
        _timesCompleted = int.Parse(data[5]);
        _timesToComplete = int.Parse(data[6]);
    }
}