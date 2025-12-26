using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static readonly List<Workout> Workouts = new();
    private static readonly List<Exercise> Exercises = new();
    private static readonly List<Trainer> Trainers = new();

    private static int _workoutIdCounter = 1;
    private static int _exerciseIdCounter = 1;
    private static int _trainerIdCounter = 1;

    static InMemoryRepository()
    {
        Seed();
    }

    private static void Seed()
    {
        var e1 = new Exercise
        {
            Name = "Dumbell Incline Chest Press",
            Sets = 3,
            Repetitions = 12,
            DifficultyLevel = 5,
            WorkoutType = WorkoutType.Push
        };

        var e2 = new Exercise
        {
            Name = "Machine Chest Press",
            Sets = 3,
            Repetitions = 12,
            DifficultyLevel = 2,
            WorkoutType = WorkoutType.Push
        };

        var e3 = new Exercise
        {
            Name = "Machine Chest Fly",
            Sets = 3,
            Repetitions = 12,
            DifficultyLevel = 3,
            WorkoutType = WorkoutType.Push
        };

        var e4 = new Exercise
        {
            Name = "Barbell Bench Press",
            Sets = 3,
            Repetitions = 8,
            DifficultyLevel = 4,
            WorkoutType = WorkoutType.Push
        };

        var e5 = new Exercise
        {
            Name = "Assisted Dips",
            Sets = 3,
            Repetitions = 8,
            DifficultyLevel = 4,
            WorkoutType = WorkoutType.Push
        };

        AddExercise(e1);
        AddExercise(e2);
        AddExercise(e3);
        AddExercise(e4);
        AddExercise(e5);

        var t1 = new Trainer
        {
            Name = "John Doe",
            Email = "john@fit.com",
            BirthDate = new DateTime(1985, 3, 12),
            ExperienceYears = 10,
            Rating = 4.5
        };

        var t2 = new Trainer
        {
            Name = "Sarah Fit",
            Email = "sarah@fit.com",
            BirthDate = new DateTime(1990, 7, 5),
            ExperienceYears = 7,
            Rating = 4.2
        };

        AddTrainer(t1);
        AddTrainer(t2);

        var w1 = new Workout
        {
            Name = "Push Day Gym",
            Description = "Gym machines + barbell focus",
            Duration = 2,
            WorkoutType = WorkoutType.Push,
            Trainer = t1
        };

        var w2 = new Workout
        {
            Name = "Pull Day",
            Description = "Full pull routine",
            Duration = 1.5,
            WorkoutType = WorkoutType.Pull,
            Trainer = t2
        };

        AddWorkout(w1);
        AddWorkout(w2);
    }

    private static void AddExercise(Exercise exercise)
    {
        exercise.Id = _exerciseIdCounter++;
        Exercises.Add(exercise);
    }

    private static void AddTrainer(Trainer trainer)
    {
        trainer.Id = _trainerIdCounter++;
        Trainers.Add(trainer);
    }

    private static void AddWorkout(Workout workout)
    {
        workout.Id = _workoutIdCounter++;
        workout.WorkoutExercises ??= new List<WorkoutExercise>();
        Workouts.Add(workout);
    }

    public IEnumerable<Exercise> ReadAllExercises()
        => Exercises;

    public IEnumerable<Workout> ReadAllWorkouts()
        => Workouts;

    public IEnumerable<Trainer> ReadAllTrainers()
        => Trainers;

    public void CreateExercise(Exercise exercise)
    {
        exercise.Id = _exerciseIdCounter++;
        Exercises.Add(exercise);
    }

    public void CreateWorkout(Workout workout)
    {
        workout.Id = _workoutIdCounter++;
        workout.WorkoutExercises ??= new List<WorkoutExercise>();
        Workouts.Add(workout);
    }

    public void CreateTrainer(Trainer trainer)
    {
        trainer.Id = _trainerIdCounter++;
        Trainers.Add(trainer);
    }

    public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double? duration)
    {
        IEnumerable<Workout> result = Workouts;

        if (!string.IsNullOrWhiteSpace(name))
            result = result.Where(w =>
                w.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

        if (duration.HasValue)
            result = result.Where(w => w.Duration == duration.Value);

        return result;
    }

    public Exercise ReadExerciseWithWorkouts(int id)
        => Exercises.FirstOrDefault(e => e.Id == id);

    public Workout ReadWorkoutWithExercises(int id)
        => Workouts.FirstOrDefault(w => w.Id == id);

    public IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId)
    {
        return Workouts
                   .FirstOrDefault(w => w.Id == workoutId)?
                   .WorkoutExercises
                   .Select(we => we.Exercise)
               ?? Enumerable.Empty<Exercise>();
    }

    public IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId)
    {
        return Exercises
                   .FirstOrDefault(e => e.Id == exerciseId)?
                   .WorkoutExercises
                   .Select(we => we.Workout)
               ?? Enumerable.Empty<Workout>();
    }

    public IEnumerable<WorkoutExercise> ReadWorkoutExercisesOfWorkout(int workoutId)
    {
        return Workouts
                   .FirstOrDefault(w => w.Id == workoutId)?
                   .WorkoutExercises
               ?? Enumerable.Empty<WorkoutExercise>();
    }

    public void CreateWorkoutExercise(WorkoutExercise workoutExercise)
    {
        var workout = Workouts.FirstOrDefault(w => w.Id == workoutExercise.WorkoutId);
        var exercise = Exercises.FirstOrDefault(e => e.Id == workoutExercise.ExerciseId);

        if (workout == null || exercise == null) return;

        workoutExercise.Workout = workout;
        workoutExercise.Exercise = exercise;

        workout.WorkoutExercises.Add(workoutExercise);
        exercise.WorkoutExercises.Add(workoutExercise);
    }

    public void DeleteWorkoutExercise(int workoutId, int exerciseId)
    {
        var workout = Workouts.FirstOrDefault(w => w.Id == workoutId);
        var exercise = Exercises.FirstOrDefault(e => e.Id == exerciseId);

        if (workout == null || exercise == null) return;

        var we = workout.WorkoutExercises
            .FirstOrDefault(x => x.ExerciseId == exerciseId);

        if (we == null) return;

        workout.WorkoutExercises.Remove(we);
        exercise.WorkoutExercises.Remove(we);
    }

    public IEnumerable<Workout> ReadAllWorkoutsWithExercises()
        => Workouts;
    
    public bool WorkoutExists(int workoutId)
    {
        return Workouts.Any(w => w.Id == workoutId);
    }

    public bool ExerciseExists(int exerciseId)
    {
        return Exercises.Any(e => e.Id == exerciseId);
    }

    public bool WorkoutExerciseExists(int workoutId, int exerciseId)
    {
        return Workouts
                   .FirstOrDefault(w => w.Id == workoutId)?
                   .WorkoutExercises
                   .Any(we => we.ExerciseId == exerciseId)
               ?? false;
    }

    public int GetNextWorkoutExerciseOrder(int workoutId)
    {
        var workout = Workouts.FirstOrDefault(w => w.Id == workoutId);

        if (workout == null || workout.WorkoutExercises == null || !workout.WorkoutExercises.Any())
            return 1;

        return workout.WorkoutExercises.Max(we => we.Order) + 1;
    }

    
}