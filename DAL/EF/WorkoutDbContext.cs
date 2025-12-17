using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL.EF
{
    public class WorkoutDbContext : DbContext
    {
        // DbSets voor ALLE entiteiten in jouw Domain
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Trainer> Trainers { get; set; }

        // ➕ DbSet voor de tussenklasse (Scenario 2)
        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }

        // Constructor volgens EF patroon
        public WorkoutDbContext(DbContextOptions<WorkoutDbContext> options)
            : base(options)
        {
        }

        // Configureer SQLite + logging (Sprint 3)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseSqlite("Data Source=WorkoutManagement.db")  // .db in solution root
                    .EnableSensitiveDataLogging()
                    .UseLoggerFactory(LoggerFactory.Create(builder =>
                    {
                        builder.AddDebug();
                    }))
                    .LogTo(message => Debug.WriteLine(message), LogLevel.Information);
            }
        }

        // ➕ OnModelCreating voor Scenario 2 (composite key + relaties)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WorkoutExercise>()
                .HasKey(we => new { we.WorkoutId, we.ExerciseId });

            modelBuilder.Entity<WorkoutExercise>()
                .HasOne(we => we.Workout)
                .WithMany(w => w.WorkoutExercises)
                .HasForeignKey(we => we.WorkoutId);

            modelBuilder.Entity<WorkoutExercise>()
                .HasOne(we => we.Exercise)
                .WithMany(e => e.WorkoutExercises)
                .HasForeignKey(we => we.ExerciseId);
            modelBuilder.Entity<Trainer>()
                .HasMany(t => t.Workouts)
                .WithOne(w => w.Trainer)
                .HasForeignKey(w => w.TrainerId)
                .IsRequired();

        }

        // CreateDatabase volgens opdracht
        public bool CreateDatabase(bool deleteIfExists)
        {
            if (deleteIfExists)
            {
                Database.EnsureDeleted();
            }

            // True = database aangemaakt, False = bestond al
            return Database.EnsureCreated();
        }
    }
}
