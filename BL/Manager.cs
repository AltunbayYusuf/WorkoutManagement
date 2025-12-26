using System.ComponentModel.DataAnnotations;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.DAL;

namespace WorkoutManagement.BL;

public class Manager : IManager
{
    private readonly IRepository _repository;

    public Manager(IRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Exercise> GetAllExercises()
        => _repository.ReadAllExercises();

    public IEnumerable<Workout> GetAllWorkouts()
        => _repository.ReadAllWorkouts();

    public IEnumerable<Trainer> GetAllTrainers()
        => _repository.ReadAllTrainers();

    public Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType type)
    {
        var exercise = new Exercise
        {
            Name = name,
            Sets = sets,
            Repetitions = repetitions,
            DifficultyLevel = difficultyLevel,
            WorkoutType = type
        };

        Validate(exercise);
        _repository.CreateExercise(exercise);
        return exercise;
    }

    public Workout AddWorkout(string name, string description, double duration, WorkoutType type)
    {
        var workout = new Workout
        {
            Name = name,
            Description = description,
            Duration = duration,
            WorkoutType = type
        };

        Validate(workout);
        _repository.CreateWorkout(workout);
        return workout;
    }

    public Trainer AddTrainer(string name, string email, DateTime birthDate, int experienceYears, double rating)
    {
        var trainer = new Trainer
        {
            Name = name,
            Email = email,
            BirthDate = birthDate,
            ExperienceYears = experienceYears,
            Rating = rating
        };

        Validate(trainer);
        _repository.CreateTrainer(trainer);
        return trainer;
    }

    public IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double? duration)
        => _repository.ReadAllWorkoutsByNameOrDuration(name, duration);

    public IEnumerable<Workout> GetAllWorkoutsWithExercises()
        => _repository.ReadAllWorkoutsWithExercises();

    public Workout GetWorkoutWithExercises(int id)
        => _repository.ReadWorkoutWithExercises(id);

    public IEnumerable<Workout> GetWorkoutsOfExercise(int exerciseId)
        => _repository.ReadWorkoutsOfExercise(exerciseId);

    public void AddExerciseToWorkout(int workoutId, int exerciseId, int order = 1)
    {
        var workout = _repository.ReadWorkoutWithExercises(workoutId);
        if (workout == null)
            throw new ArgumentException("Selected workout does not exist.");

        var exercise = _repository.ReadAllExercises()
            .FirstOrDefault(e => e.Id == exerciseId);
        if (exercise == null)
            throw new ArgumentException("Selected exercise does not exist.");

        var workoutExercises = _repository
            .ReadWorkoutExercisesOfWorkout(workoutId)
            .ToList();

        if (workoutExercises.Any(we => we.ExerciseId == exerciseId))
            throw new InvalidOperationException("This exercise is already part of the selected workout.");

        if (order < 1) order = 1;
        if (order > workoutExercises.Count + 1) order = workoutExercises.Count + 1;

        foreach (var we in workoutExercises.Where(we => we.Order >= order))
            we.Order++;

        _repository.CreateWorkoutExercise(new WorkoutExercise
        {
            WorkoutId = workoutId,
            ExerciseId = exerciseId,
            Order = order
        });
    }


    public void RemoveExerciseFromWorkout(int workoutId, int exerciseId)
        => _repository.DeleteWorkoutExercise(workoutId, exerciseId);

    public IEnumerable<Exercise> GetExercisesOfWorkout(int workoutId)
        => _repository.ReadExercisesOfWorkout(workoutId);

    public Exercise GetExerciseWithWorkouts(int id)
        => _repository.ReadExerciseWithWorkouts(id);

    private static void Validate(object obj)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(obj, new ValidationContext(obj), results, true))
            throw new ValidationException(string.Join("\n", results.Select(r => r.ErrorMessage)));
    }
}