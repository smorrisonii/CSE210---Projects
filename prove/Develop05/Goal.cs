class Goal
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    protected string _title;
    protected string _description;
    protected int _pointsToGive;
    protected string _completedSymbol = "X";
    protected LevelManager _levelManager;

    // ---------------------------------------
    // Define methods.
    // ---------------------------------------

    public Goal(LevelManager levelManager)
    {
        _levelManager = levelManager;
    }

    // A virtual method to display the goal and description.
    public virtual void Display(int position)
    {
        Console.WriteLine(_title);
    }

    public virtual void CompleteGoal()
    {
        Console.WriteLine("Completing Goal!");
    }

    // A virtual method to save the goals.
    public virtual void Save(StreamWriter writer)
    {
        Console.WriteLine($"Saving your {_title} goal!");
    }

    // A virtual method to load the goals.
    public virtual void Load(StreamReader reader)
    {
        Console.WriteLine($"Loading your {_title} goal!");
    }

    public string GetTitle()
    {
        return _title;
    }
}