﻿using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static readonly List<Workout> Workouts = new List<Workout>();
    private static readonly List<Exercise> Exercises = new List<Exercise>();
    private static int _workoutIdCounter = 1;
    private static int _exerciseIdCounter = 1;

    static InMemoryRepository()
    {
        Seed();
    }

    private static void Seed()
    {
        InMemoryRepository repository = new InMemoryRepository();
        // Chest Exercises
        repository.CreateExercise(new Exercise("Dumbell Incline Chest Press", 3, 12, 5, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Machine Chest Press", 3, 12, 2, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Machine Chest Fly", 3, 12, 3, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Barbell Bench Press", 3, 8, 4, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Barbell Bench Fly", 2, 8, 5, WorkoutType.Push));

// Tricep Exercises
        repository.CreateExercise(new Exercise("Rope Push-Down", 2, 10, 3, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Cable Overhead Tricep Extension", 3, 10, 4, WorkoutType.Push));
        repository.CreateExercise(new Exercise("V-Bar Push-Down", 2, 10, 2, WorkoutType.Push));
        repository.CreateExercise(new Exercise("Assisted Dips", 3, 8, 4, WorkoutType.Push));

// Back Exercises
        repository.CreateExercise(new Exercise("Lat Pulldown", 3, 12, 5, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Seated Cable Row", 3, 12, 3, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Barbell Row", 3, 10, 5, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Assisted Pull up", 2, 8, 4, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Back Extension", 2, 10, 2, WorkoutType.Pull));

// Bicep Exercises
        repository.CreateExercise(new Exercise("Seated Dumbbel Curl", 3, 12, 3, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Hammer Curl", 3, 12, 3, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("High Cable Bicep Curl", 3, 10, 4, WorkoutType.Pull));
        repository.CreateExercise(new Exercise("Cable Hammer Curl", 3, 10, 4, WorkoutType.Pull));

// Shoulder Exercises
        repository.CreateExercise(new Exercise("Dumbbel Shoulder Press", 2, 10, 5, WorkoutType.Shoulders));
        repository.CreateExercise(new Exercise("Dumbbel Lateral Raise", 3, 10, 3, WorkoutType.Shoulders));
        repository.CreateExercise(new Exercise("Dumbbell Rear Delt Fly", 2, 10, 5, WorkoutType.Shoulders));
        repository.CreateExercise(new Exercise("Machine Rear Delt Fly", 2, 10, 3, WorkoutType.Shoulders));
        repository.CreateExercise(new Exercise("Cable Front Raise", 2, 10, 3, WorkoutType.Shoulders));
        repository.CreateExercise(new Exercise("Cable Lateral Raise", 3, 10, 4, WorkoutType.Shoulders));

// Leg Exercises
        repository.CreateExercise(new Exercise("Leg Press", 3, 12, 2, WorkoutType.Legs));
        repository.CreateExercise(new Exercise("Leg Curl", 3, 12, 3, WorkoutType.Legs));
        repository.CreateExercise(new Exercise("Leg Extension", 3, 12, 3, WorkoutType.Legs));
        repository.CreateExercise(new Exercise("Calf Raise", 2, 10, 2, WorkoutType.Legs));
        repository.CreateExercise(new Exercise("Hip Thrust", 3, 12, 4, WorkoutType.Legs));

        repository.CreateWorkout(new Workout("Push Day Gym",
            "This workout is for people who can make use of machines and barbells and workout in a gym", 2,
            WorkoutType.Push));
        repository.CreateWorkout(new Workout("Push Day Home",
            "This workout is for people who like to train at home and have dumbbels", 1.5, WorkoutType.Push));
        repository.CreateWorkout(new Workout("Pull Day pull ups",
            "This workout is for people who are having issues with lat pulldowns", 1.5, WorkoutType.Pull));
        repository.CreateWorkout(new Workout("Pull Day Lat Pulldown",
            "This workout is for people who are already comfortable doing Lat Pulldowns", 1.5, WorkoutType.Pull));
        repository.CreateWorkout(new Workout("Leg Day", "A leg day with longs rests", 1.75, WorkoutType.Legs));
        repository.CreateWorkout(new Workout("Shoulder Day Home",
            "This a shoulders day for people who want to train at home with no machines", 0.45, WorkoutType.Shoulders));
        repository.CreateWorkout(new Workout("Shoulder Day Gym",
            "This shoulder day is for people who make use of machines", 0.45, WorkoutType.Shoulders));

        AddExerciseToWorkout("Push Day Gym", "Dumbell Incline Chest Press", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Gym", "Machine Chest Press", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Gym", "Machine Chest Fly", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Gym", "Rope Push-Down", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Gym", "Cable Overhead Tricep Extension", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Gym", "V-Bar Push-Down", Workouts, Exercises);

//Workout2
        AddExerciseToWorkout("Push Day Home", "Dumbell Incline Chest Press", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Home", "Barbell Bench Press", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Home", "Barbell Bench Fly", Workouts, Exercises);
        AddExerciseToWorkout("Push Day Home", "Assisted Dips", Workouts, Exercises);

//Workout3
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Lat Pulldown", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Seated Cable Row", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Barbell Row", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day Lat Pulldown", "Back Extension", Workouts, Exercises);

//Workout4
        AddExerciseToWorkout("Pull Day pull ups", "Assisted Pull up", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Seated Cable Row", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Barbell Row", Workouts, Exercises);
        AddExerciseToWorkout("Pull Day pull ups", "Back Extension", Workouts, Exercises);

//Workout5
        AddExerciseToWorkout("Leg Day", "Leg Press", Workouts, Exercises);
        AddExerciseToWorkout("Leg Day", "Leg Curl", Workouts, Exercises);
        AddExerciseToWorkout("Leg Day", "Leg Extension", Workouts, Exercises);
        AddExerciseToWorkout("Leg Day", "Calf Raise", Workouts, Exercises);
        AddExerciseToWorkout("Leg Day", "Leg Press", Workouts, Exercises);

//Workout6
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbel Shoulder Press", Workouts, Exercises);
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbel Lateral Raise", Workouts, Exercises);
        AddExerciseToWorkout("Shoulder Day Home", "Dumbbell Rear Delt Fly", Workouts, Exercises);

//Workout7
        AddExerciseToWorkout("Shoulder Day Gym", "Cable Front Raise", Workouts, Exercises);
        AddExerciseToWorkout("Shoulder Day Gym", "Cable Lateral Raise", Workouts, Exercises);
        AddExerciseToWorkout("Shoulder Day Gym", "Machine Rear Delt Fly", Workouts, Exercises);
    }

    public void CreateWorkout(Workout workout)
    {
        workout.Id = _workoutIdCounter++;
        Workouts.Add(workout);
    }

    private static void AddExerciseToWorkout(string workoutTitle, string exerciseTitle, List<Workout> workouts,
        List<Exercise> exercises)
    {
        var targetWorkout = workouts.FirstOrDefault(workout => workout.Name == workoutTitle);
        var targetExercise = exercises.FirstOrDefault(exercise => exercise.Name == exerciseTitle);
        targetWorkout.Exercises.Add(targetExercise);
        targetExercise.Workouts.Add(targetWorkout);
    }

    public void CreateExercise(Exercise exercise)
    {
        exercise.Id = _exerciseIdCounter++;
        Exercises.Add(exercise);
    }

    public Workout ReadWorkout(int id)
    {
        return Workouts.First(workout => workout.Id.Equals(id));
    }

    public Exercise ReadExercise(int id)
    {
        return Exercises.First(exercise => exercise.Id.Equals(id));
    }

    public IEnumerable<Exercise> ReadAllExercises()
    {
        return Exercises;
    }

    public IEnumerable<Workout> ReadAllWorkouts()
    {
        return Workouts;
    }

    public IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType)
    {
        return Workouts.Where(workout => workout.WorkoutType.Equals(workoutType));
    }

    public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration)
    {
        var query = Workouts.AsEnumerable();

        if (!string.IsNullOrEmpty(name))
        {
            var lowerName = name.ToLower();
            query = query.Where(workout => workout.Name.ToLower().Contains(lowerName));
        }

        if (duration > 0)
        {
            query = query.Where(workout => workout.Duration == duration);
        }

        return query;
    }

    public IEnumerable<Exercise> ReadExerciseByRepetition(int repetition)
    {
        return Exercises.Where(exercise => exercise.Repetitions.Equals(repetition));
    }
}