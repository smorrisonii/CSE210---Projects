class LevelManager
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    private int _points = 0;
    private int _level = 1;
    private int _pointsForNextLevel;
    private int _basePointThreshold = 100;
    private int _pointsNeededPerLevel = 10;
    private InputVerifier verifier = new InputVerifier();

    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    public void AddPoints(int points)
    {
        _points += points;
        ManageLevels();
    }

    public void ShowInfo()
    {
        GetPointsForNextLevel();
        Console.WriteLine($"Level: {_level}");
        Console.WriteLine($"Points: {_points}");
        Console.WriteLine($"Points Required For Next Level-up: {_pointsForNextLevel}");
    }

    public void ManageLevels()
    {
        bool done = false;

        while (!done)
        {
            GetPointsForNextLevel();

            if (_points < _pointsForNextLevel)
            {
                done = true;
                Console.WriteLine($"You have {_points} now.");
                Console.WriteLine($"You need {_pointsForNextLevel} to level up again.");
                Console.WriteLine($"Please press enter to continue");
                Console.ReadLine();
            }

            else
            {
                _level += 1;
                _points -= _pointsForNextLevel;
                Console.WriteLine($"Congratulations! You are now level {_level}!");
                Console.WriteLine("Please press enter to continue.");
                Console.ReadLine();
            }
        }
    }

    private void GetPointsForNextLevel()
    {
        _pointsForNextLevel = _basePointThreshold + ((_level - 1) * _pointsNeededPerLevel);
    }

    public void ChangeLeveling()
    {
        bool done = false;

        Console.WriteLine("What should be the base amount of points you need to level up?");
        Console.WriteLine("(This starts at 100)");

        while (!done)
        {
            string points = Console.ReadLine();
            if (verifier.IntVerifier(points, "Please input a whole number", 1, int.MaxValue))
            {
                _basePointThreshold = int.Parse(points);
                done = true;
            }
        }

        done = false;

        Console.WriteLine("How many more points will you need to gain after each level-up?");
        Console.WriteLine("(This starts at 10)");

        while (!done)
        {
            string points = Console.ReadLine();
            if (verifier.IntVerifier(points, "Please input a whole number", 0, int.MaxValue))
            {
                _basePointThreshold = int.Parse(points);
                done = true;
            }
        }
    }

    public void SavePoints(StreamWriter writer)
    {
        writer.WriteLine(_points);
        writer.WriteLine(_level);
        writer.WriteLine(_basePointThreshold);
        writer.WriteLine(_pointsNeededPerLevel);
    }

    public void LoadPoints(StreamReader reader)
    {
        _points = int.Parse(reader.ReadLine()!);
        _level = int.Parse(reader.ReadLine()!);
        _basePointThreshold = int.Parse(reader.ReadLine()!);
        _pointsNeededPerLevel = int.Parse(reader.ReadLine()!);
    }
}