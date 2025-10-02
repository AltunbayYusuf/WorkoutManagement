using System.Globalization;

namespace CA;

public class ConsoleUI
{
    public void Run()
    {
        List<Exercise> exercises = SeedExercises();
        List<Workout> workouts = SeedWorkouts();

        static List<Exercise> SeedExercises()
        {
            return new List<Exercise>
            {
                //Chest Exercises

                new Exercise("Dumbell Incline Chest Press", 3, 12, 5, WorkoutType.Push),
                new Exercise("Machine Chest Press", 3, 12, 2, WorkoutType.Push),
                new Exercise("Machine Chest Fly", 3, 12, 3, WorkoutType.Push),
                new Exercise("Barbell Bench Press", 3, 8, 4, WorkoutType.Push),
                new Exercise("Barbell Bench Fly", 2, 8, 5, WorkoutType.Push),

                //Tricep Exercises
                new Exercise("Rope Push-Down", 2, 10, 3, WorkoutType.Push),
                new Exercise("Cable Overhead Tricep Extension", 3, 10, 4, WorkoutType.Push),
                new Exercise("V-Bar Push-Down", 2, 10, 2, WorkoutType.Push),
                new Exercise("Assisted Dips", 3, 8, 4, WorkoutType.Push),

                //Back Exercises

                new Exercise("Lat Pulldown", 3, 12, 5, WorkoutType.Pull),
                new Exercise("Seated Cable Row", 3, 12, 3, WorkoutType.Pull),
                new Exercise("Barbell Row", 3, 10, 5, WorkoutType.Pull),
                new Exercise("Assisted Pull up", 2, 8, 4, WorkoutType.Pull),
                new Exercise("Back Extension", 2, 10, 2, WorkoutType.Pull),

                //Bicep Exercises
                new Exercise("Seated Dumbbel Curl", 3, 12, 3, WorkoutType.Pull),
                new Exercise("Hammer Curl", 3, 12, 3, WorkoutType.Pull),
                new Exercise("High Cable Bicep Curl", 3, 10, 4, WorkoutType.Pull),
                new Exercise("Cable Hammer Curl", 3, 10, 4, WorkoutType.Pull),

                //Shoulder Exercises
                new Exercise("Dumbbel Shoulder Press", 2, 10, 5, WorkoutType.Shoulders),
                new Exercise("Dumbbel Lateral Raise", 3, 10, 3, WorkoutType.Shoulders),
                new Exercise("Dumbbell Rear Delt Fly", 2, 10, 5, WorkoutType.Shoulders),
                new Exercise("Machine Rear Delt Fly", 2, 10, 3, WorkoutType.Shoulders),
                new Exercise("Cable Front Raise", 2, 10, 3, WorkoutType.Shoulders),
                new Exercise("Cable Lateral Raise", 3, 10, 4, WorkoutType.Shoulders),

                //Leg Exercises
                new Exercise("Leg Press", 3, 12, 2, WorkoutType.Legs),
                new Exercise("Leg Curl", 3, 12, 3, WorkoutType.Legs),
                new Exercise("Leg Extension", 3, 12, 3, WorkoutType.Legs),
                new Exercise("Calf Raise", 2, 10, 2, WorkoutType.Legs),
                new Exercise("Hip Thrust", 3, 12, 4, WorkoutType.Legs)
            };
        }

        static List<Workout> SeedWorkouts()
        {
            return new List<Workout>
            {
                new Workout("Push Day Gym", "This workout is for people who can make use of machines and barbells and workout in a gym", 2, WorkoutType.Push),
                new Workout("Push Day Home", "This workout is for people who like to train at home and have dumbbels", 1.5, WorkoutType.Push),
                new Workout("Pull Day pull ups", "This workout is for people who are having issues with lat pulldowns", 1.5, WorkoutType.Pull),
                new Workout("Pull Day Lat Pulldown", "This workout is for people who are already comfortable doing Lat Pulldowns", 1.5, WorkoutType.Pull),
                new Workout("Leg Day", "A leg day with longs rests", 1.75, WorkoutType.Legs),
                new Workout("Shoulder Day Home", "This a shoulders day for people who want to train at home with no machines", 0.45, WorkoutType.Shoulders),
                new Workout("Shoulder Day Gym", "This shoulder day is for people who make use of machines", 0.45, WorkoutType.Shoulders)
            };
        }

        //Workout1
        AddExerciseToWorkout("Push Day Gym", "Dumbell Incline Chest Press", workouts, exercises);
        AddExerciseToWorkout("Push Day Gym", "Machine Chest Press", workouts, exercises);
        AddExerciseToWorkout("Push Day Gym", "Machine Chest Fly", workouts, exercises);
        AddExerciseToWorkout("Push Day Gym", "Rope Push-Down", workouts, exercises);
        AddExerciseToWorkout("Push Day Gym", "Cable Overhead Tricep Extension", workouts, exercises);
        AddExerciseToWorkout("Push Day Gym", "V-Bar Push-Down", workouts, exercises);


        //Workout2
        AddExerciseToWorkout("Push Day Home", "Dumbell Incline Chest Press", workouts, exercises);
        AddExerciseToWorkout("Push Day Home", "Barbell Bench Press", workouts, exercises);
        AddExerciseToWorkout("Push Day Home", "Barbell Bench Fly", workouts, exercises);
        AddExerciseToWorkout("Push Day Home", "Assisted Dips", workouts, exercises);

        //Workout3
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Lat Pulldown", workouts, exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Seated Cable Row", workouts, exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Barbell Row", workouts, exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Back Extension", workouts, exercises);

        //Workout4
        AddExerciseToWorkout("Pull Day pull ups", "Assisted Pull up", workouts, exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Seated Cable Row", workouts, exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Barbell Row", workouts, exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Back Extension", workouts, exercises);

        //workout5
        AddExerciseToWorkout("Leg Day", "Leg Press", workouts, exercises);
        AddExerciseToWorkout("Leg Day", "Leg Curl", workouts, exercises);
        AddExerciseToWorkout("Leg Day", "Leg Extension", workouts, exercises);
        AddExerciseToWorkout("Leg Day", "Calf Raise", workouts, exercises);
        AddExerciseToWorkout("Leg Day", "Leg Press", workouts, exercises);

        //workout6
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbel Shoulder Press", workouts, exercises);
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbel Lateral Raise", workouts, exercises);
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbell Rear Delt Fly", workouts, exercises);

        //workout7
        AddExerciseToWorkout("Shoulder Day Gym", "Cable Front Raise", workouts, exercises);
        AddExerciseToWorkout("Shoulder Day Gym", "Cable Lateral Raise", workouts, exercises);
        AddExerciseToWorkout("Shoulder Day Gym", "Machine Rear Delt Fly", workouts, exercises);


        static void AddExerciseToWorkout(string workoutTitle, string exerciseTitle, List<Workout> workouts,
            List<Exercise> exercises)
        {
            var targetWorkout = workouts.FirstOrDefault(workout => workout.Title == workoutTitle);
            var targetExercise = exercises.FirstOrDefault(exercise => exercise.Title == exerciseTitle);
            targetWorkout.Exercises.Add(targetExercise);
            targetExercise.Workouts.Add(targetWorkout);
        }
        
        bool continueRunning = true;
        while (continueRunning)
        {
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("==========================");
            Console.WriteLine("0) Quit");
            Console.WriteLine("1) Show all exercises");
            Console.WriteLine("2) Show exercises of workout type");
            Console.WriteLine("3) Show all workouts");
            Console.WriteLine("4) Show all workouts with name and/or duration");
            Console.WriteLine("Choise (0-4): ");
            String choise = Console.ReadLine();

            if (int.TryParse(choise, out int numericChoise) && numericChoise >= 0 && numericChoise <= 4)
            {
                switch (choise)
                {
                    case "0":
                        Console.WriteLine("Bye! Until next time");
                        continueRunning = false;
                        break;
                    case "1":
                        Console.WriteLine("\nAll exercises");
                        Console.WriteLine("==============");
                        foreach (var exercise in exercises)
                        {
                            Console.WriteLine(exercise);
                        }
                        break;
                    case "2":
                        Console.WriteLine("\nWorkout types:");
                        Console.WriteLine("==============");

                        // Toon dynamisch alle enum waarden
                        foreach (var type in Enum.GetValues(typeof(WorkoutType)))
                        {
                            Console.WriteLine(type);
                        }

                        Console.WriteLine("\nKies een workout type:");
                        string inputType = Console.ReadLine();

                        // Probeer de input te parsen naar de enum
                        if (Enum.TryParse(inputType, true, out WorkoutType chosenType))
                        {
                            Console.WriteLine($"\nExercises for {chosenType}:");
                            Console.WriteLine("============================");
                            foreach (var exercise in exercises.Where(e => e.Type == chosenType))
                            {
                                Console.WriteLine(exercise);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid workout type.");
                        }
                        break;
                    case "3":
                        Console.WriteLine("\nAll workouts:");
                        Console.WriteLine("==============");
                        foreach (var workout in workouts)
                        {
                            Console.WriteLine(workout);
                        }

                        break;
                    case "4":
                        Console.WriteLine("\nEnter (part of) a workout name or leave blank: ");
                        string nameTyped = Console.ReadLine();

                        Console.WriteLine("Enter a duration (as number, e.g. 1.5) or leave blank: ");
                        string durationTyped = Console.ReadLine();

                        double convertedDuration = 0;
                        bool hasDuration = double.TryParse(durationTyped, NumberStyles.Any, CultureInfo.InvariantCulture, out convertedDuration);

                        var filteredWorkouts = workouts.Where(workout =>
                            // filter op naam
                            (string.IsNullOrWhiteSpace(nameTyped) || 
                             workout.Title.IndexOf(nameTyped, StringComparison.OrdinalIgnoreCase) >= 0)
                            &&
                            // filter op duration
                            (string.IsNullOrWhiteSpace(durationTyped) || Math.Abs(workout.Duration - convertedDuration) < 0.0001)
                        );

                        if (filteredWorkouts.Any())
                        {
                            Console.WriteLine("\nFiltered workouts:");
                            Console.WriteLine("==================");
                            foreach (var workout in filteredWorkouts)
                            {
                                Console.WriteLine(workout);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No workouts found! Check if the name or duration was correct.");
                        }
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please choose a number between 0 and 4.");
            }
        }
    }
}