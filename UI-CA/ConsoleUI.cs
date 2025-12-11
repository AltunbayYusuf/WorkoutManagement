using System;
using System.Collections.Generic;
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

                string choice = Console.ReadLine();
                Console.WriteLine();

                if (int.TryParse(choice, out int numericChoice) && numericChoice >= 0 && numericChoice <= 8)
                {
                    switch (numericChoice)
                    {
                        case 0:
                            Console.WriteLine("Bye! Until next time! :)");
                            _continueRunning = false;
                            Environment.Exit(0);
                            break;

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

                            Console.Write("\nChoose a workout type: ");
                            if (Enum.TryParse(Console.ReadLine(), true, out WorkoutType chosenType))
                            {
                                Console.WriteLine($"\nExercises for {chosenType}:");
                                Console.WriteLine("============================");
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
                            {
                                Console.WriteLine(workout.ToString());
                            }
                            break;

                        case 4:
                            Console.Write("Enter (part of) a workout name or leave blank: ");
                            string nameTyped = Console.ReadLine();

                            Console.Write("Enter duration (e.g. 1.5) or leave blank: ");
                            double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double duration);

                            var filtered = _imanager.GetAllWorkoutsByNameOrDuration(nameTyped, duration);

                            Console.WriteLine("\nFiltered workouts:");
                            Console.WriteLine("==================");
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

                                    Console.Write("Sets: ");
                                    int.TryParse(Console.ReadLine(), out int sets);

                                    Console.Write("Repetitions: ");
                                    int.TryParse(Console.ReadLine(), out int reps);

                                    Console.Write("Difficulty (1-5): ");
                                    int.TryParse(Console.ReadLine(), out int difficulty);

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

                                    Console.Write("Duration (e.g. 1.5): ");
                                    double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double dur);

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
                            Console.WriteLine("Add exercise to workout");
                            Console.WriteLine("========================");

                            Console.WriteLine("\nWorkouts:");
                            foreach (var w in _imanager.GetAllWorkouts())
                                Console.WriteLine($"[{w.Id}] {w.Name}");

                            Console.Write("Choose workout ID: ");
                            int workoutId = int.Parse(Console.ReadLine());

                            Console.WriteLine("\nExercises:");
                            foreach (var e in _imanager.GetAllExercises())
                                Console.WriteLine($"[{e.Id}] {e.Name}");

                            Console.Write("Choose exercise ID: ");
                            int exerciseId = int.Parse(Console.ReadLine());

                            _imanager.AddExerciseToWorkout(workoutId, exerciseId);
                            Console.WriteLine("Exercise added to workout.");
                            break;

                        case 8:
                            Console.WriteLine("Remove exercise from workout");
                            Console.WriteLine("============================");

                            Console.WriteLine("\nWorkouts:");
                            foreach (var w in _imanager.GetAllWorkouts())
                                Console.WriteLine($"[{w.Id}] {w.Name}");

                            Console.Write("Choose workout ID: ");
                            int removeWorkoutId = int.Parse(Console.ReadLine());

                            Console.WriteLine("\nExercises in this workout:");
                            var exercisesOfWorkout = _imanager.GetExercisesOfWorkout(removeWorkoutId);

                            foreach (var e in exercisesOfWorkout)
                                Console.WriteLine($"[{e.Id}] {e.Name}");

                            Console.Write("Choose exercise ID to remove: ");
                            int removeExerciseId = int.Parse(Console.ReadLine());

                            _imanager.RemoveExerciseFromWorkout(removeWorkoutId, removeExerciseId);
                            Console.WriteLine("Exercise removed from workout.");
                            break;
                    }

                    Thread.Sleep(700);
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                    Thread.Sleep(700);
                }
            }
        }
    }
}
