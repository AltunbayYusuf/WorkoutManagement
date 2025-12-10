﻿using System.ComponentModel.DataAnnotations;
using System.Globalization;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI_CA;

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
        return $"Title: {exercise.Name}\t" +
               $"Sets: {exercise.Sets}\t" +
               $"Reps: {exercise.Repetitions}\t" +
               $"Difficultylevel: {exercise.DifficultyLevel}\t" +
               $"Type: {exercise.WorkoutType}";
    }

    private static string FormatWorkout(Workout workout)
    {
        return $"Name: {workout.Name}\t" +
               $"Description: {workout.Description}\t" +
               $"Duration: {workout.Duration}h\t" +
               $"Type: {workout.WorkoutType}";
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
            Console.WriteLine("3) Show all workouts");
            Console.WriteLine("4) Show workouts by name and/or duration");
            Console.WriteLine("5) Add a new exercise");
            Console.WriteLine("6) Add a new workout");
            Console.Write("Choose (0-6): ");
            string choice = Console.ReadLine();

            if (int.TryParse(choice, out int numericChoice) && numericChoice >= 0 && numericChoice <= 6)
            {
                switch (numericChoice)
                {
                    case 0:
                        Console.WriteLine("Bye! Until next time! :)");
                        _continueRunning = false;
                        Environment.Exit(1);
                        break;

                    case 1:
                        Console.WriteLine("\nAll exercises");
                        Console.WriteLine("==============");
                        foreach (var exercise in _imanager.GetAllExercises())
                        {
                            Console.WriteLine(FormatExercise(exercise));
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nWorkout types:");
                        Console.WriteLine("==============");

                        // Toon alle mogelijke workout types
                        foreach (var type in Enum.GetValues(typeof(WorkoutType)))
                        {
                            Console.WriteLine(type);
                        }

                        Console.WriteLine("\nChoose a workout type:");
                        string inputType = Console.ReadLine();

                        // Probeer de input om te zetten naar een geldige WorkoutType
                        if (Enum.TryParse(inputType, true, out WorkoutType chosenType))
                        {
                            Console.WriteLine($"\nExercises for {chosenType}:");
                            Console.WriteLine("============================");

                            // Haal alle oefeningen op via de manager en filter op type
                            var exercisesOfType = _imanager.GetAllExercises()
                                .Where(e => e.WorkoutType == chosenType)
                                .ToList();

                            if (exercisesOfType.Any())
                            {
                                foreach (var exercise in exercisesOfType)
                                {
                                    Console.WriteLine(FormatExercise(exercise));
                                }
                            }
                            else
                            {
                                Console.WriteLine("No exercises found for this workout type.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid workout type.");
                        }
                        break;


                    case 3:
                        Console.WriteLine("\nAll workouts");
                        Console.WriteLine("==============");
                        foreach (var workout in _imanager.GetAllWorkouts())
                        {
                            Console.WriteLine(FormatWorkout(workout));
                        }
                        break;

                    case 4:
                        Console.Write("\nEnter (part of) a workout name or leave blank: ");
                        string nameTyped = Console.ReadLine();

                        Console.Write("Enter duration (as number, e.g. 1.5) or leave blank: ");
                        string durationTyped = Console.ReadLine();
                        double convertedDuration = 0;
                        double.TryParse(durationTyped, NumberStyles.Any, CultureInfo.InvariantCulture, out convertedDuration);

                        var filteredWorkouts = _imanager.GetAllWorkoutsByNameOrDuration(nameTyped, convertedDuration).ToList();

                        if (filteredWorkouts.Any())
                        {
                            Console.WriteLine("\nFiltered workouts:");
                            Console.WriteLine("==================");
                            foreach (var workout in filteredWorkouts)
                            {
                                Console.WriteLine(FormatWorkout(workout));
                            }
                        }
                        else
                        {
                            Console.WriteLine("No workouts found! Check if the name or duration was correct.");
                        }
                        break;

                    case 5:
                        bool validExercise;
                        do
                        {
                            try
                            {
                                Console.Write("\nTitle: ");
                                string title = Console.ReadLine();

                                Console.Write("Sets: ");
                                int.TryParse(Console.ReadLine(), out int sets);

                                Console.Write("Repetitions: ");
                                int.TryParse(Console.ReadLine(), out int reps);

                                Console.Write("Difficultylevel (1-5): ");
                                int.TryParse(Console.ReadLine(), out int difficulty);

                                Console.Write("Workout type (Push, Pull, Legs, Shoulders): ");
                                Enum.TryParse(Console.ReadLine(), true, out WorkoutType type);

                                _imanager.AddExercise(title, sets, reps, difficulty, type);
                                Console.WriteLine($"{title} has been added to the database.");
                                validExercise = true;
                            }
                            catch (ValidationException ve)
                            {
                                Console.WriteLine($"\nError: {ve.ValidationResult.ErrorMessage}");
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
                                Console.Write("\nName: ");
                                string name = Console.ReadLine();

                                Console.Write("Description: ");
                                string description = Console.ReadLine();

                                Console.Write("Duration (hours, e.g. 1.5): ");
                                double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double duration);

                                Console.Write("Workout type (Push, Pull, Legs, Shoulders): ");
                                Enum.TryParse(Console.ReadLine(), true, out WorkoutType type);

                                _imanager.AddWorkout(name, description, duration, type);
                                Console.WriteLine($"{name} has been added to the database.");
                                validWorkout = true;
                            }
                            catch (ValidationException ve)
                            {
                                Console.WriteLine($"\nError: {ve.ValidationResult.ErrorMessage}");
                                validWorkout = false;
                            }
                        } while (!validWorkout);
                        break;
                }

                Thread.Sleep(1000);
            }
            else
            {
                Console.WriteLine("Invalid choice. Please choose a number between 0 and 6.");
                Thread.Sleep(1000);
            }
        }
    }
}