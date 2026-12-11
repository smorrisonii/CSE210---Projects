using System;

class Program
{
    static void Main(string[] args)
    {
        List<Exercise> exercises = new List<Exercise>();

        Running runningExercise = new Running(
            "12 Oct 2026",
            "Running",
            5m,
            30
        );

        exercises.Add(runningExercise);

        StationaryBicycle stationaryBicycleExercise = new StationaryBicycle(
            "07 Feb 2026",
            "Stationary Bicycle",
            25,
            30
        );

        exercises.Add(stationaryBicycleExercise);

        SwimmingLaps swimmingLapsExercise = new SwimmingLaps(
            "21 Jul 2026",
            "Swimming Laps",
            30,
            30
        );

        exercises.Add(swimmingLapsExercise);

        Console.Clear();
        Console.WriteLine();
        foreach (Exercise exercise in exercises)
        {
            exercise.GetSummary();
            Console.WriteLine();
        }
    }
}