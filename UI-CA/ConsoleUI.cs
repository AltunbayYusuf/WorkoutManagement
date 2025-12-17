using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI_CA
{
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
            return $"Title: {exercise.Name}\tSets: {exercise.Sets}\tReps: {exercise.Repetitions}\tDifficulty: {exercise.DifficultyLevel}\tType: {exercise.WorkoutType}";
        }

        private static string FormatWorkoutBasic(Workout workout)
        {
            return $"Name: {workout.Name}\tDescription: {workout.Description}\tDuration: {workout.Duration}h\tType: {workout.WorkoutType}";
        }

        public void Run()
        {
            while (_continueRunning)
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

                if (!int.TryParse(Console.ReadLine(), out int numericChoice) ||
                    numericChoice < 0 || numericChoice > 8)
                {
                    Console.WriteLine("Invalid choice.");
                    Thread.Sleep(700);
                    continue;
                }

                Console.WriteLine();

                switch (numericChoice)
                {
                    case 0:
                        Console.WriteLine("Bye! Until next time! :)");
                        _continueRunning = false;
                        return;

                    case 1:
                        Console.WriteLine("All exercises");
                        Console.WriteLine("==============");
                        foreach (var exercise in _imanager.GetAllExercises())
                            Console.WriteLine(FormatExercise(exercise));
                        break;

                    case 2:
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
                        break;

                    case 3:
                        Console.WriteLine("All workouts (with exercises)");
                        Console.WriteLine("==============================");
                        foreach (var workout in _imanager.GetAllWorkoutsWithExercises())
                            Console.WriteLine(workout);
                        break;

                    case 4:
                        Console.Write("Enter (part of) a workout name or leave blank: ");
                        string nameTyped = Console.ReadLine();

                        double duration;
                        Console.Write("Enter duration (e.g. 1.5) or leave blank: ");
                        while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out duration))
                        {
                            Console.Write("Invalid number. Try again: ");
                        }

                        var filtered = _imanager.GetAllWorkoutsByNameOrDuration(nameTyped, duration);
                        foreach (var workout in filtered)
                            Console.WriteLine(FormatWorkoutBasic(workout));
                        break;

                    case 5:
                        bool validExercise;
                        do
                        {
                            try
                            {
                                Console.Write("Title: ");
                                string title = Console.ReadLine();

                                int sets;
                                Console.Write("Sets: ");
                                while (!int.TryParse(Console.ReadLine(), out sets))
                                    Console.Write("Invalid number. Try again: ");

                                int reps;
                                Console.Write("Repetitions: ");
                                while (!int.TryParse(Console.ReadLine(), out reps))
                                    Console.Write("Invalid number. Try again: ");

                                int difficulty;
                                Console.Write("Difficulty (1-5): ");
                                while (!int.TryParse(Console.ReadLine(), out difficulty))
                                    Console.Write("Invalid number. Try again: ");

                                Console.Write("Workout type (Push, Pull, Legs, Shoulders): ");
                                Enum.TryParse(Console.ReadLine(), true, out WorkoutType type);

                                _imanager.AddExercise(title, sets, reps, difficulty, type);
                                Console.WriteLine($"{title} has been added.");
                                validExercise = true;
                            }
                            catch (ValidationException ex)
                            {
                                Console.WriteLine(ex.Message);
                                validExercise = false;
                            }
                        } while (!validExercise);
                        break;

                    case 6:
                        bool validWorkout;
                        do
                        {
                            try
                            {
                                Console.Write("Name: ");
                                string name = Console.ReadLine();

                                Console.Write("Description: ");
                                string description = Console.ReadLine();

                                double dur;
                                Console.Write("Duration (e.g. 1.5): ");
                                while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out dur))
                                    Console.Write("Invalid number. Try again: ");

                                Console.Write("Workout type: ");
                                Enum.TryParse(Console.ReadLine(), true, out WorkoutType wType);

                                _imanager.AddWorkout(name, description, dur, wType);
                                Console.WriteLine($"{name} has been added.");
                                validWorkout = true;
                            }
                            catch (ValidationException ex)
                            {
                                Console.WriteLine(ex.Message);
                                validWorkout = false;
                            }
                        } while (!validWorkout);
                        break;

                    case 7:
                        int workoutId;
                        Console.Write("Choose workout ID: ");
                        while (!int.TryParse(Console.ReadLine(), out workoutId))
                            Console.Write("Invalid ID. Try again: ");

                        int exerciseId;
                        Console.Write("Choose exercise ID: ");
                        while (!int.TryParse(Console.ReadLine(), out exerciseId))
                            Console.Write("Invalid ID. Try again: ");

                        _imanager.AddExerciseToWorkout(workoutId, exerciseId);
                        Console.WriteLine("Exercise added to workout.");
                        break;

                    case 8:
                        int rwId;
                        Console.Write("Choose workout ID: ");
                        while (!int.TryParse(Console.ReadLine(), out rwId))
                            Console.Write("Invalid ID. Try again: ");

                        int reId;
                        Console.Write("Choose exercise ID to remove: ");
                        while (!int.TryParse(Console.ReadLine(), out reId))
                            Console.Write("Invalid ID. Try again: ");

                        _imanager.RemoveExerciseFromWorkout(rwId, reId);
                        Console.WriteLine("Exercise removed from workout.");
                        break;
                }

                Thread.Sleep(700);
            }
        }
    }
}
