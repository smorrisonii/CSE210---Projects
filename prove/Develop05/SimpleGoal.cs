using System.Runtime.CompilerServices;

class SimpleGoal : Goal
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    private bool _complete;
    
    // ---------------------------------------
    // Define methods.
    // ---------------------------------------
    public SimpleGoal(LevelManager levelManager, string title, string description, int pointsToGive)
        :base(levelManager)
    {
        _title = title;
        _description = description;
        _pointsToGive = pointsToGive;
    }
    public override void Display(int position)
    {
        if (!_complete)
        {
            _completedSymbol = " ";
        }
        else
        {
            _completedSymbol = "x";
        }

        Console.WriteLine($"{position}. [{_completedSymbol}] {_title} ({_description})");
    }

    public override void CompleteGoal()
    {
        _complete = true;
        Console.WriteLine($"Congratulations! You have earned {_pointsToGive} points!");
        _levelManager.AddPoints(_pointsToGive);
        _levelManager.ManageLevels();
    }

    public override void Save(StreamWriter writer)
    {
        writer.WriteLine($"Simple Goal, {_title}, {_description}, {_pointsToGive}, {_complete}");
    }

    public override void Load(StreamReader reader)
    {
        string line = reader.ReadLine()!;
        string[] data = line.Split(", ");

        _title = data[1];
        _description = data[2];
        _pointsToGive = int.Parse(data[3]);
        _complete = bool.Parse(data[4]);
    }
}