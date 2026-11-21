class GoalManager
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------
    private LevelManager _levelManager;
    private Menu _goalMenu = new Menu(
        ["Simple Goal", "Eternal Goal", "Checklist Goal"]
    );
    private InputVerifier verifier = new InputVerifier();

    // ---------------------------------------
    // Define methods.
    // ---------------------------------------

    public GoalManager(LevelManager levelManager)
    {
        _levelManager = levelManager;
    }

    // A method to create new goals.
    public Goal CreateGoal()
    {
        int response;

        _goalMenu.ShowMenu();

        response = _goalMenu.GetResponse(
            "What type of goal would you like to make?"
        );

        if (response == 1)
        {
            return CreateSimpleGoal();
        }
        else if (response == 2)
        {
            return CreateEternalGoal();
        }
        else
        {
            return CreateChecklistGoal();
        }
    }

    private SimpleGoal CreateSimpleGoal()
    {
        (string title, string description, int pointsToGive)
            = SetGoalParameters();

        SimpleGoal simpleGoal = new SimpleGoal(
            _levelManager, title, description, pointsToGive
        );

        return simpleGoal;
    }

    private EternalGoal CreateEternalGoal()
    {
        (string title, string description, int pointsToGive)
            = SetGoalParameters();

        EternalGoal eternalGoal = new EternalGoal(
            _levelManager, title, description, pointsToGive
        );

        return eternalGoal;
    }

    private ChecklistGoal CreateChecklistGoal()
    {
        int bonusPoints = 0;
        int timesToComplete = 0;
        string response;
        bool done = false;

        (string title, string description, int pointsToGive)
            = SetGoalParameters();

        Console.WriteLine(
            "How many times does this goal need to be accomplished for a bonus?"
        );

        while (!done)
        {
            response = Console.ReadLine() ?? "";

            if (verifier.IntVerifier(
                response, "Please input a whole number", 1, int.MaxValue))
            {
                timesToComplete = int.Parse(response);
                done = true;
            }
        }

        done = false;

        Console.WriteLine(
            "What is the bonus for completing it that many times?"
        );

        while (!done)
        {
            response = Console.ReadLine() ?? "";

            if (verifier.IntVerifier(
                response, "Please input a whole number", 1, int.MaxValue))
            {
                bonusPoints = int.Parse(response);
                done = true;
            }
        }

        ChecklistGoal checklistGoal = new ChecklistGoal(
            _levelManager,
            title,
            description,
            pointsToGive,
            timesToComplete,
            bonusPoints
        );

        return checklistGoal;
    }

    private (string, string, int) SetGoalParameters()
    {
        int pointsToGive = 0;
        bool done = false;

        Console.WriteLine("What is the name of your goal?");
        string title = Console.ReadLine() ?? "";

        Console.WriteLine("Write a short description of it:");
        string description = Console.ReadLine() ?? "";

        Console.WriteLine(
            "How many points should completing this goal give you?"
        );

        while (!done)
        {
            string response = Console.ReadLine() ?? "";

            if (verifier.IntVerifier(
                response, "Please input a whole number", 1, int.MaxValue))
            {
                pointsToGive = int.Parse(response);
                done = true;
            }
        }

        return (title, description, pointsToGive);
    }
}