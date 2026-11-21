using System;

class Program
{
    static void Main(string[] args)
    {
        LevelManager levelManager = new LevelManager();
        Menu menu = new Menu(["Create new Goal", "List Goals", "Save Goals", "List Goals", "Record Event", "Change Leveling System", "Quit"]);
        GoalManager goalManager = new GoalManager(levelManager);

        List<Goal> goals = new List<Goal>();
        
        bool done = false;
        int response = 0;

        Console.WriteLine("Welcome to your goal-tracking app!");
        
        while (!done)
        {
            levelManager.ShowInfo();

            Console.WriteLine();

            menu.ShowMenu();
            response = menu.GetResponse("Choose an option from the menu.");

            if (response == 1)
            {
                Goal newGoal = goalManager.CreateGoal();
                goals.Add(newGoal);
            }

            else if (response == 2)
            {
                Console.WriteLine("Your Goals:");

                for (int index = 0; index < goals.Count; index++)
                {
                    goals[index].Display(index + 1);
                }
            }

            else if (response == 3)
            {
                using StreamWriter writer = new StreamWriter("goals.txt");
                levelManager.SavePoints(writer);
                writer.WriteLine(goals.Count);
                foreach (Goal goal in goals)
                {
                    goal.Save(writer);
                }

                Console.WriteLine("Your progress has been saved!");
            }

            else if (response == 4)
            {
                if (File.Exists("goals.txt"))
                {
                    using StreamReader reader = new StreamReader("goals.txt");

                    // Load the level information.
                    levelManager.LoadPoints(reader);

                    // Get the number of goals saved.
                    int goalCount = int.Parse(reader.ReadLine()!);

                    // Clear the existing goals.
                    goals.Clear();

                    // Load each goal.
                    for (int index = 0; index < goalCount; index++)
                    {
                        Goal goal;

                        // Check which type of goal comes next.
                        char goalType = (char)reader.Peek();

                        if (goalType == 'S')
                        {
                            goal = new SimpleGoal(levelManager, "", "", 0);
                        }
                        else if (goalType == 'E')
                        {
                            goal = new EternalGoal(levelManager, "", "", 0);
                        }
                        else if (goalType == 'C')
                        {
                            goal = new ChecklistGoal(levelManager, "", "", 0, 0, 0);
                        }
                        else
                        {
                            throw new InvalidDataException("Unknown goal type.");
                        }

                        // Load the goal's information.
                        goal.Load(reader);

                        // Add the goal to the list.
                        goals.Add(goal);
                    }

                    Console.WriteLine("Your progress has been loaded!");
                }
                else
                {
                    Console.WriteLine("No save file found!");
                }
            }
            
            else if (response == 5)
            {
                if (goals.Count == 0)
                {
                    Console.WriteLine("You don't have any goals to complete!");
                    return;
                }

                // Build a list of goal titles for the menu.
                List<string> options = new List<string>();

                foreach (Goal goal in goals)
                {
                    options.Add(goal.GetTitle());
                }

                // Create a menu using those titles.
                Menu goalMenu = new Menu(options);

                // Display the menu and get the user's selection.
                goalMenu.ShowMenu();

                int response2 = goalMenu.GetResponse(
                    "Which goal did you accomplish?"
                );

                // Complete the selected goal.
                goals[response2 - 1].CompleteGoal();
            }

            else if (response == 6)
            {
                levelManager.ChangeLeveling();
            }

            else
            {
                done = true;
            }
        }
    }
}