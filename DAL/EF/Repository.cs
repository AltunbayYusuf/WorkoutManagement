﻿using WorkoutManagement.BL.Domain;
using Microsoft.EntityFrameworkCore;

namespace WorkoutManagement.DAL.EF;

public class Repository : IRepository
{
    private readonly WorkoutDbContext _context;

    public Repository(WorkoutDbContext context)
    {
        _context = context;
    }

    // CREATE METHODS
    public void CreateExercise(Exercise exercise)
    {
        _context.Exercises.Add(exercise);
        _context.SaveChanges();
    }

    public void CreateWorkout(Workout workout)
    {
        _context.Workouts.Add(workout);
        _context.SaveChanges();
    }

    // READ SINGLE
    public Exercise ReadExercise(int id)
    {
        return _context.Exercises
            .AsNoTracking()
            .FirstOrDefault(e => e.Id == id);
    }

    public Workout ReadWorkout(int id)
    {
        return _context.Workouts
            .AsNoTracking()
            .FirstOrDefault(w => w.Id == id);
    }

    // READ ALL
    public IEnumerable<Exercise> ReadAllExercises()
    {
        return _context.Exercises.AsNoTracking().ToList();
    }

    public IEnumerable<Workout> ReadAllWorkouts()
    {
        return _context.Workouts.AsNoTracking().ToList();
    }

    // FILTERS
    public IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType)
    {
        return _context.Workouts
            .AsNoTracking()
            .Where(w => w.WorkoutType == workoutType)
            .ToList();
    }

    public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration)
    {
        IQueryable<Workout> query = _context.Workouts;

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(w => w.Name.Contains(name));
        }

        if (duration > 0)
        {
            query = query.Where(w => w.Duration == duration);
        }

        return query
            .AsNoTracking()
            .ToList();
    }

    public IEnumerable<Exercise> ReadExerciseByRepetition(int repetition)
    {
        return _context.Exercises
            .AsNoTracking()
            .Where(e => e.Repetitions == repetition)
            .ToList();
    }
}
