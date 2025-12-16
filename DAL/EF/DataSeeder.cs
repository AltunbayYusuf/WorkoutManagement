﻿using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(WorkoutDbContext context)
    {
        // --- 1) EXERCISES AANMAKEN ---
        var e1 = new Exercise("Dumbell Incline Chest Press", 3, 12, 5, WorkoutType.Push);
        var e2 = new Exercise("Machine Chest Press", 3, 12, 2, WorkoutType.Push);
        var e3 = new Exercise("Machine Chest Fly", 3, 12, 3, WorkoutType.Push);
        var e4 = new Exercise("Barbell Bench Press", 3, 8, 4, WorkoutType.Push);
        var e5 = new Exercise("Barbell Bench Fly", 2, 8, 5, WorkoutType.Push);

        var e6 = new Exercise("Rope Push-Down", 2, 10, 3, WorkoutType.Push);
        var e7 = new Exercise("Cable Overhead Tricep Extension", 3, 10, 4, WorkoutType.Push);
        var e8 = new Exercise("V-Bar Push-Down", 2, 10, 2, WorkoutType.Push);
        var e9 = new Exercise("Assisted Dips", 3, 8, 4, WorkoutType.Push);

        var e10 = new Exercise("Lat Pulldown", 3, 12, 5, WorkoutType.Pull);
        var e11 = new Exercise("Seated Cable Row", 3, 12, 3, WorkoutType.Pull);
        var e12 = new Exercise("Barbell Row", 3, 10, 5, WorkoutType.Pull);
        var e13 = new Exercise("Assisted Pull up", 2, 8, 4, WorkoutType.Pull);
        var e14 = new Exercise("Back Extension", 2, 10, 2, WorkoutType.Pull);

        var e15 = new Exercise("Seated Dumbbel Curl", 3, 12, 3, WorkoutType.Pull);
        var e16 = new Exercise("Hammer Curl", 3, 12, 3, WorkoutType.Pull);
        var e17 = new Exercise("High Cable Bicep Curl", 3, 10, 4, WorkoutType.Pull);
        var e18 = new Exercise("Cable Hammer Curl", 3, 10, 4, WorkoutType.Pull);

        var e19 = new Exercise("Dumbbel Shoulder Press", 2, 10, 5, WorkoutType.Shoulders);
        var e20 = new Exercise("Dumbbel Lateral Raise", 3, 10, 3, WorkoutType.Shoulders);
        var e21 = new Exercise("Dumbbell Rear Delt Fly", 2, 10, 5, WorkoutType.Shoulders);
        var e22 = new Exercise("Machine Rear Delt Fly", 2, 10, 3, WorkoutType.Shoulders);
        var e23 = new Exercise("Cable Front Raise", 2, 10, 3, WorkoutType.Shoulders);
        var e24 = new Exercise("Cable Lateral Raise", 3, 10, 4, WorkoutType.Shoulders);

        var e25 = new Exercise("Leg Press", 3, 12, 2, WorkoutType.Legs);
        var e26 = new Exercise("Leg Curl", 3, 12, 3, WorkoutType.Legs);
        var e27 = new Exercise("Leg Extension", 3, 12, 3, WorkoutType.Legs);
        var e28 = new Exercise("Calf Raise", 2, 10, 2, WorkoutType.Legs);
        var e29 = new Exercise("Hip Thrust", 3, 12, 4, WorkoutType.Legs);

        context.Exercises.AddRange(new[]
        {
            e1,e2,e3,e4,e5,e6,e7,e8,e9,
            e10,e11,e12,e13,e14,e15,e16,e17,e18,
            e19,e20,e21,e22,e23,e24,e25,e26,e27,e28,e29
        });

        // --- 2) WORKOUTS AANMAKEN ---
        var w1 = new Workout("Push Day Gym", "Gym machines + barbell focus", 2, WorkoutType.Push);
        var w2 = new Workout("Push Day Home", "At home dumbbell workout", 1.5, WorkoutType.Push);
        var w3 = new Workout("Pull Day Lat Pulldown", "Lat pulldown based routine", 1.5, WorkoutType.Pull);
        var w4 = new Workout("Pull Day pull ups", "Pull-up centered routine", 1.5, WorkoutType.Pull);
        var w5 = new Workout("Leg Day", "Leg day with long rests", 1.75, WorkoutType.Legs);
        var w6 = new Workout("Shoulder Day Home", "Shoulders at home", 0.45, WorkoutType.Shoulders);
        var w7 = new Workout("Shoulder Day Gym", "Shoulders with machines", 0.45, WorkoutType.Shoulders);

        context.Workouts.AddRange(new[] { w1, w2, w3, w4, w5, w6, w7 });

        // --- 3) TRAINERS TOEVOEGEN ---
        // --- 3) TRAINERS TOEVOEGEN ---
        var trainers = new List<Trainer>
        {
            // Basis trainers
            new Trainer(
                "John Doe",
                "john@trainer.com",
                new DateTime(1982, 4, 12),
                10,
                4.5
            ),
            new Trainer(
                "Sarah Smith",
                "sarah@trainer.com",
                new DateTime(1990, 7, 21),
                5,
                4.2
            ),

            // Bekende bodybuilders
            new Trainer(
                "Arnold Schwarzenegger",
                "arnold@bodybuilding.com",
                new DateTime(1947, 7, 30),
                45,
                5.0
            ),
            new Trainer(
                "Ronnie Coleman",
                "ronnie@bodybuilding.com",
                new DateTime(1964, 5, 13),
                40,
                5.0
            ),
            new Trainer(
                "Chris Bumstead",
                "cbum@classic.com",
                new DateTime(1995, 2, 2),
                10,
                4.9
            ),
            new Trainer(
                "Dorian Yates",
                "dorian@bodybuilding.com",
                new DateTime(1962, 4, 19),
                35,
                4.8
            )
        };

        context.Trainers.AddRange(trainers);
        
        // --- 4) SAVE zodat Id's bestaan ---
        context.SaveChanges();

        // --- 5) WORKOUTEXERCISE RELATIES TOEVOEGEN ---
        context.WorkoutExercises.AddRange(new[]
        {
            // PUSH DAY GYM
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e1.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e2.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e3.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e6.Id, Order = 4 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e7.Id, Order = 5 },
            new WorkoutExercise { WorkoutId = w1.Id, ExerciseId = e8.Id, Order = 6 },

            // PUSH DAY HOME
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e1.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e4.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e5.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w2.Id, ExerciseId = e9.Id, Order = 4 },

            // PULL DAY LAT PULLDOWN
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e10.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e11.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e12.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w3.Id, ExerciseId = e14.Id, Order = 4 },

            // PULL DAY PULL UPS
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e13.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e11.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e12.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w4.Id, ExerciseId = e14.Id, Order = 4 },

            // LEG DAY
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e25.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e26.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e27.Id, Order = 3 },
            new WorkoutExercise { WorkoutId = w5.Id, ExerciseId = e28.Id, Order = 4 },

            // SHOULDER DAY HOME
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e19.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e20.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w6.Id, ExerciseId = e21.Id, Order = 3 },

            // SHOULDER DAY GYM
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e23.Id, Order = 1 },
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e24.Id, Order = 2 },
            new WorkoutExercise { WorkoutId = w7.Id, ExerciseId = e22.Id, Order = 3 },
        });

        // --- 6) SAVE + CLEAR TRACKER ---
        context.SaveChanges();
        context.ChangeTracker.Clear();
    }
}
