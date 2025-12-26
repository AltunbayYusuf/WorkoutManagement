using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(WorkoutDbContext context)
    {
        var e1 = new Exercise
        {
            Name = "Dumbell Incline Chest Press", Sets = 3, Repetitions = 12, DifficultyLevel = 5,
            WorkoutType = WorkoutType.Push
        };
        var e2 = new Exercise
        {
            Name = "Machine Chest Press", Sets = 3, Repetitions = 12, DifficultyLevel = 2,
            WorkoutType = WorkoutType.Push
        };
        var e3 = new Exercise
        {
            Name = "Machine Chest Fly", Sets = 3, Repetitions = 12, DifficultyLevel = 3, WorkoutType = WorkoutType.Push
        };
        var e4 = new Exercise
        {
            Name = "Barbell Bench Press", Sets = 3, Repetitions = 8, DifficultyLevel = 4, WorkoutType = WorkoutType.Push
        };
        var e5 = new Exercise
        {
            Name = "Barbell Bench Fly", Sets = 2, Repetitions = 8, DifficultyLevel = 5, WorkoutType = WorkoutType.Push
        };

        var e6 = new Exercise
        {
            Name = "Rope Push-Down", Sets = 2, Repetitions = 10, DifficultyLevel = 3, WorkoutType = WorkoutType.Push
        };
        var e7 = new Exercise
        {
            Name = "Cable Overhead Tricep Extension", Sets = 3, Repetitions = 10, DifficultyLevel = 4,
            WorkoutType = WorkoutType.Push
        };
        var e8 = new Exercise
        {
            Name = "V-Bar Push-Down", Sets = 2, Repetitions = 10, DifficultyLevel = 2, WorkoutType = WorkoutType.Push
        };
        var e9 = new Exercise
            { Name = "Assisted Dips", Sets = 3, Repetitions = 8, DifficultyLevel = 4, WorkoutType = WorkoutType.Push };

        var e10 = new Exercise
            { Name = "Lat Pulldown", Sets = 3, Repetitions = 12, DifficultyLevel = 5, WorkoutType = WorkoutType.Pull };
        var e11 = new Exercise
        {
            Name = "Seated Cable Row", Sets = 3, Repetitions = 12, DifficultyLevel = 3, WorkoutType = WorkoutType.Pull
        };
        var e12 = new Exercise
            { Name = "Barbell Row", Sets = 3, Repetitions = 10, DifficultyLevel = 5, WorkoutType = WorkoutType.Pull };
        var e13 = new Exercise
        {
            Name = "Assisted Pull up", Sets = 2, Repetitions = 8, DifficultyLevel = 4, WorkoutType = WorkoutType.Pull
        };
        var e14 = new Exercise
        {
            Name = "Back Extension", Sets = 2, Repetitions = 10, DifficultyLevel = 2, WorkoutType = WorkoutType.Pull
        };

        var e15 = new Exercise
        {
            Name = "Seated Dumbbell Curl", Sets = 3, Repetitions = 12, DifficultyLevel = 3,
            WorkoutType = WorkoutType.Pull
        };
        var e16 = new Exercise
            { Name = "Hammer Curl", Sets = 3, Repetitions = 12, DifficultyLevel = 3, WorkoutType = WorkoutType.Pull };
        var e17 = new Exercise
        {
            Name = "High Cable Bicep Curl", Sets = 3, Repetitions = 10, DifficultyLevel = 4,
            WorkoutType = WorkoutType.Pull
        };
        var e18 = new Exercise
        {
            Name = "Cable Hammer Curl", Sets = 3, Repetitions = 10, DifficultyLevel = 4, WorkoutType = WorkoutType.Pull
        };

        var e19 = new Exercise
        {
            Name = "Dumbbell Shoulder Press", Sets = 2, Repetitions = 10, DifficultyLevel = 5,
            WorkoutType = WorkoutType.Shoulders
        };
        var e20 = new Exercise
        {
            Name = "Dumbbell Lateral Raise", Sets = 3, Repetitions = 10, DifficultyLevel = 3,
            WorkoutType = WorkoutType.Shoulders
        };
        var e21 = new Exercise
        {
            Name = "Dumbbell Rear Delt Fly", Sets = 2, Repetitions = 10, DifficultyLevel = 5,
            WorkoutType = WorkoutType.Shoulders
        };
        var e22 = new Exercise
        {
            Name = "Machine Rear Delt Fly", Sets = 2, Repetitions = 10, DifficultyLevel = 3,
            WorkoutType = WorkoutType.Shoulders
        };
        var e23 = new Exercise
        {
            Name = "Cable Front Raise", Sets = 2, Repetitions = 10, DifficultyLevel = 3,
            WorkoutType = WorkoutType.Shoulders
        };
        var e24 = new Exercise
        {
            Name = "Cable Lateral Raise", Sets = 3, Repetitions = 10, DifficultyLevel = 4,
            WorkoutType = WorkoutType.Shoulders
        };

        var e25 = new Exercise
            { Name = "Leg Press", Sets = 3, Repetitions = 12, DifficultyLevel = 2, WorkoutType = WorkoutType.Legs };
        var e26 = new Exercise
            { Name = "Leg Curl", Sets = 3, Repetitions = 12, DifficultyLevel = 3, WorkoutType = WorkoutType.Legs };
        var e27 = new Exercise
            { Name = "Leg Extension", Sets = 3, Repetitions = 12, DifficultyLevel = 3, WorkoutType = WorkoutType.Legs };
        var e28 = new Exercise
            { Name = "Calf Raise", Sets = 2, Repetitions = 10, DifficultyLevel = 2, WorkoutType = WorkoutType.Legs };
        var e29 = new Exercise
            { Name = "Hip Thrust", Sets = 3, Repetitions = 12, DifficultyLevel = 4, WorkoutType = WorkoutType.Legs };

        context.Exercises.AddRange(
            e1, e2, e3, e4, e5, e6, e7, e8, e9,
            e10, e11, e12, e13, e14, e15, e16, e17, e18,
            e19, e20, e21, e22, e23, e24,
            e25, e26, e27, e28, e29
        );

        var t1 = new Trainer
        {
            Name = "John Doe", Email = "john@fit.com", BirthDate = new DateTime(1985, 3, 12), ExperienceYears = 10,
            Rating = 4.5,PhoneNumber = "0471 23 45 67"
        };
        var t2 = new Trainer
        {
            Name = "Sarah Fit", Email = "sarah@fit.com", BirthDate = new DateTime(1990, 7, 5), ExperienceYears = 7,
            Rating = 4.2,PhoneNumber = "0485 91 34 82"
        };
        var t3 = new Trainer
        {
            Name = "Mike Strong", Email = "mike@fit.com", BirthDate = new DateTime(1982, 11, 20), ExperienceYears = 15,
            Rating = 4.8,PhoneNumber = "0492 56 78 10"
        };
        var t4 = new Trainer
        {
            Name = "Emma Power", Email = "emma@fit.com", BirthDate = new DateTime(1995, 1, 8), ExperienceYears = 4,
            Rating = 3.9,PhoneNumber = "0468 77 22 94"
        };
        var t5 = new Trainer
        {
            Name = "Liam Coach", Email = "liam@fit.com", BirthDate = new DateTime(1988, 6, 30), ExperienceYears = 9,
            Rating = 4.1,PhoneNumber = "0479 04 68 31"
        };

        context.Trainers.AddRange(t1, t2, t3, t4, t5);
        context.SaveChanges();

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
            Name = "Push Day Home",
            Description = "At home dumbbell workout",
            Duration = 1.5,
            WorkoutType = WorkoutType.Push,
            Trainer = t1
        };

        var w3 = new Workout
        {
            Name = "Pull Day Lat Pulldown",
            Description = "Lat pulldown based routine",
            Duration = 1.5,
            WorkoutType = WorkoutType.Pull,
            Trainer = t2
        };

        var w4 = new Workout
        {
            Name = "Pull Day Pull Ups",
            Description = "Pull-up centered routine",
            Duration = 1.5,
            WorkoutType = WorkoutType.Pull,
            Trainer = t3
        };

        var w5 = new Workout
        {
            Name = "Leg Day",
            Description = "Leg day with long rests",
            Duration = 1.75,
            WorkoutType = WorkoutType.Legs,
            Trainer = t4
        };

        var w6 = new Workout
        {
            Name = "Shoulder Day Home",
            Description = "Shoulders at home",
            Duration = 0.45,
            WorkoutType = WorkoutType.Shoulders,
            Trainer = t5
        };

        var w7 = new Workout
        {
            Name = "Shoulder Day Gym",
            Description = "Shoulders with machines",
            Duration = 0.45,
            WorkoutType = WorkoutType.Shoulders,
            Trainer = t5
        };


        context.Workouts.AddRange(w1, w2, w3, w4, w5, w6, w7);
        context.SaveChanges();

        context.WorkoutExercises.AddRange(
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e1.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e2.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e3.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e6.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e7.Id, Order = 5 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e8.Id, Order = 6 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e1.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e4.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e5.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e9.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e10.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e11.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e12.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e14.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e13.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e11.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e12.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e14.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e25.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e26.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e27.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e28.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e19.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e20.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e21.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e23.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e24.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e22.Id, Order = 3 }
        );

        context.SaveChanges();
        context.ChangeTracker.Clear();
    }
}