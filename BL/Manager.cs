﻿using System.ComponentModel.DataAnnotations;
using WorkoutManagement.DAL;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.BL;

public class Manager : IManager
{
    private readonly IRepository _repository;
    public Manager(IRepository repository)
    {
        _repository = repository;
    }

    public Exercise GetExercise(int id)
    {
        return _repository.ReadExercise(id);
    }

    public Workout GetWorkout(int id)
    {
        return _repository.ReadWorkout(id);
    }

    public IEnumerable<Exercise> GetAllExercises()
    {
        return _repository.ReadAllExercises();
    }

    public IEnumerable<Workout> GetAllWorkouts()
    {
        return _repository.ReadAllWorkouts();
    }
    
    public Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType type)
    {
        var exercise = new Exercise(name, sets, repetitions,difficultyLevel, type);

        var context = new ValidationContext(exercise);
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(exercise, context, results, validateAllProperties: true))
        {
            throw new ValidationException("Exercise validation failed: " +
                                          string.Join("\n", results.Select(r => r.ErrorMessage)));
        }

        _repository.CreateExercise(exercise);
        return exercise;
    }
    
    public Workout AddWorkout(string name, string description, double duration, WorkoutType type)
    {
        var workout = new Workout(name, description, duration, type);
        var context = new ValidationContext(workout);
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(workout, context, results, validateAllProperties: true))
        {
            throw new ValidationException("Workout validation failed: " +
                                          string.Join("\n", results.Select(r => r.ErrorMessage)));
        }
        _repository.CreateWorkout(workout);
        return workout;
    }

    public IEnumerable<Workout> GetWorkoutOfWorkoutType(WorkoutType workoutType)
    {
        return _repository.ReadWorkoutOfWorkoutType(workoutType);
    }

    public IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double duration)
    {
        return _repository.ReadAllWorkoutsByNameOrDuration(name, duration);
    }

    public IEnumerable<Exercise> GetExerciseByRepetition(int repetition)
    {
        return _repository.ReadExerciseByRepetition(repetition);
    }
}