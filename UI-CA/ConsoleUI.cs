using System.ComponentModel.DataAnnotations;
using System.Globalization;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI.CA;

class ConsoleUi
{
    private bool _continueRunning = true;
    private readonly IManager _imanager;

    public ConsoleUi(IManager imanager)
    {
        _imanager = imanager;
    }

    private static string FormatExercise(Exercise exercise)
    {
        return
            $"Title: {exercise.Name}\tSets: {exercise.Sets}\tReps: {exercise.Repetitions}\tDifficulty: {exercise.DifficultyLevel}\tType: {exercise.WorkoutType}";
    }

    private static string FormatWorkoutBasic(Workout workout)
    {
        return
            $"Name: {workout.Name}\tDescription: {workout.Description}\tDuration: {workout.Duration:0.##}h\tType: {workout.WorkoutType}";
    }

    // 🔽 NIEUW – zoals Sami
    private static void PrintWorkoutWithExercises(Workout workout)
    {
        Console.WriteLine($"{workout.Name} ({workout.WorkoutType}) - {workout.Duration:0.##}h");

        if (workout.WorkoutExercises == null || !workout.WorkoutExercises.Any())
        {
            Console.WriteLine("    No exercises.");
            return;
        }

        foreach (var we in workout.WorkoutExercises.OrderBy(x => x.Order))
        {
            Console.WriteLine($"    Exercise: {we.Exercise.Name}");
        }
    }

    public void Run()
    {
        while (_continueRunning)
        {
            ShowMenu();

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 8)
            {
                Console.WriteLine("Invalid choice.");
                Thread.Sleep(700);
                continue;
            }

            Console.WriteLine();

            switch (choice)
            {
                case 0:
                    Exit();
                    return;
                case 1:
                    ShowAllExercises();
                    break;
                case 2:
                    ShowExercisesByWorkoutType();
                    break;
                case 3:
                    ShowAllWorkoutsWithExercises();
                    break;
                case 4:
                    ShowWorkoutsByNameOrDuration();
                    break;
                case 5:
                    AddExercise();
                    break;
                case 6:
                    AddWorkout();
                    break;
                case 7:
                    AddExerciseToWorkout();
                    break;
                case 8:
                    RemoveExerciseFromWorkout();
                    break;
            }

            Thread.Sleep(700);
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("\nWhat would you like to do?");
        Console.WriteLine("===========================");
        Console.WriteLine("0) Quit");
        Console.WriteLine("1) Show all exercises");
        Console.WriteLine("2) Show exercises of workout type");
        Console.WriteLine("3) Show all workouts (with exercises)");
        Console.WriteLine("4) Show workouts by name and/or duration");
        Console.WriteLine("5) Add a new exercise");
        Console.WriteLine("6) Add a new workout");
        Console.WriteLine("7) Add exercise to workout");
        Console.WriteLine("8) Remove exercise from workout");
        Console.Write("Choose (0-8): ");
    }

    private void Exit()
    {
        Console.WriteLine("Bye! Until next time! :)");
        _continueRunning = false;
    }

    private void ShowAllExercises()
    {
        Console.WriteLine("All exercises");
        Console.WriteLine("==============");
        foreach (var exercise in _imanager.GetAllExercises())
            Console.WriteLine(FormatExercise(exercise));
    }

    private void ShowExercisesByWorkoutType()
    {
        Console.WriteLine("Workout types:");
        foreach (var type in Enum.GetValues(typeof(WorkoutType)))
            Console.WriteLine(type);

        Console.Write("Choose a workout type: ");
        if (Enum.TryParse(Console.ReadLine(), true, out WorkoutType chosenType))
        {
            var exercises = _imanager.GetAllExercises()
                .Where(e => e.WorkoutType == chosenType);

            foreach (var e in exercises)
                Console.WriteLine(FormatExercise(e));
        }
        else
        {
            Console.WriteLine("Invalid workout type.");
        }
    }

    // 🔧 AANGEPAST
    private void ShowAllWorkoutsWithExercises()
    {
        Console.WriteLine("All workouts (with exercises)");
        Console.WriteLine("==============================");

        foreach (var workout in _imanager.GetAllWorkoutsWithExercises())
            PrintWorkoutWithExercises(workout);
    }

    private void ShowWorkoutsByNameOrDuration()
    {
        Console.Write("Enter (part of) a workout name or leave blank: ");
        string name = Console.ReadLine();

        Console.Write("Enter duration (e.g. 1.5) or leave blank: ");
        string durationInput = Console.ReadLine();

        double? duration = null;
        if (!string.IsNullOrWhiteSpace(durationInput) &&
            double.TryParse(durationInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double d))
        {
            duration = d;
        }

        var workouts = _imanager
            .GetAllWorkoutsByNameOrDuration(name, duration)
            .ToList();

        if (!workouts.Any())
        {
            Console.WriteLine("No workouts found.");
        }
        else
        {
            foreach (var workout in workouts)
                Console.WriteLine(FormatWorkoutBasic(workout));
        }
    }

    private void AddExercise()
    {
        bool valid;
        do
        {
            try
            {
                string title = ReadString("Title: ");
                int sets = ReadInt("Sets: ");
                int reps = ReadInt("Repetitions: ");
                int difficulty = ReadInt("Difficulty (1-5): ");
                WorkoutType type = ReadWorkoutType();

                _imanager.AddExercise(title, sets, reps, difficulty, type);
                Console.WriteLine($"{title} has been added.");
                valid = true;
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
                valid = false;
            }
        } while (!valid);
    }

    private void AddWorkout()
    {
        bool valid;
        do
        {
            try
            {
                string name = ReadString("Name: ");
                string description = ReadString("Description: ");
                double duration = ReadDouble("Duration (e.g. 1.5): ");
                WorkoutType type = ReadWorkoutType();

                _imanager.AddWorkout(name, description, duration, type);
                Console.WriteLine($"{name} has been added.");
                valid = true;
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
                valid = false;
            }
        } while (!valid);
    }

    private void AddExerciseToWorkout()
    {
        try
        {
            Console.WriteLine("Available workouts:");
            foreach (var w in _imanager.GetAllWorkouts())
                Console.WriteLine($"[{w.Id}] {w.Name}");

            Console.WriteLine();

            Console.WriteLine("Available exercises:");
            foreach (var e in _imanager.GetAllExercises())
                Console.WriteLine($"[{e.Id}] {e.Name}");

            Console.WriteLine();

            int workoutId = ReadInt("Choose workout ID: ");
            int exerciseId = ReadInt("Choose exercise ID: ");

            _imanager.AddExerciseToWorkout(workoutId, exerciseId);
            Console.WriteLine("Exercise added to workout.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


    private void RemoveExerciseFromWorkout()
    {
        Console.WriteLine("Available workouts:");
        foreach (var w in _imanager.GetAllWorkouts())
            Console.WriteLine($"[{w.Id}] {w.Name}");

        Console.WriteLine();

        int workoutId = ReadInt("Choose workout ID: ");

        Console.WriteLine("\nExercises in this workout:");
        var exercises = _imanager.GetExercisesOfWorkout(workoutId);

        foreach (var e in exercises)
            Console.WriteLine($"[{e.Id}] {e.Name}");

        Console.WriteLine();

        int exerciseId = ReadInt("Choose exercise ID to remove: ");

        _imanager.RemoveExerciseFromWorkout(workoutId, exerciseId);
        Console.WriteLine("Exercise removed from workout.");
    }

    private int ReadInt(string message)
    {
        int value;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number. Try again: ");
        return value;
    }

    private double ReadDouble(string message)
    {
        double value;
        Console.Write(message);
        while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            Console.Write("Invalid number. Try again: ");
        return value;
    }

    private string ReadString(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    private WorkoutType ReadWorkoutType()
    {
        Console.Write("Workout type (Push, Pull, Legs, Shoulders): ");
        Enum.TryParse(Console.ReadLine(), true, out WorkoutType type);
        return type;
    }
}