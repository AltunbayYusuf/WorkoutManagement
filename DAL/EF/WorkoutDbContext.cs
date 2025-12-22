using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL.EF
{
    public class WorkoutDbContext : DbContext
    {
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }

        public WorkoutDbContext(DbContextOptions<WorkoutDbContext> options)
            : base(options)
        {
        }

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
                .IsRequired(false);


        }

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
