using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WorkoutManagement.BL.Domain;

public class Workout : IValidatableObject
{
    [Required]
    [MinLength(2)]
    public string Name { get; set; }
    
    [Required]
    public string Description { get; set; }
    
    [Required]
    public double Duration { get; set; }
    
    [Required]
    public WorkoutType WorkoutType { get; set; }
    
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
    
    public int Id { get; set; }
    
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }

    
    
    public Workout(string name, string description, double duration, WorkoutType workoutType)
    {
        Name = name;
        Description = description;
        Duration = duration;
        WorkoutType = workoutType;
        
        WorkoutExercises = new List<WorkoutExercise>();
    }
    
    // Custom validatie: naam en beschrijving mogen niet identiek zijn
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(Name, Description, StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "Workout name and description cannot be the same.",
                new[] { nameof(Name), nameof(Description) });
        }

        if (Duration <= 0)
        {
            yield return new ValidationResult(
                "Workout duration must be greater than 0.",
                new[] { nameof(Duration) });
        }
    }

    public override string ToString()
    {
        var exerciseList = WorkoutExercises != null && WorkoutExercises.Any()
            ? string.Join("\n      ", WorkoutExercises.Select(we => we.Exercise.Name))
            : "No exercises";

        return $"{Name} [{WorkoutType}] - {Description} ({Duration}h)\n   Exercises:\n      {exerciseList}";
    }



 
}