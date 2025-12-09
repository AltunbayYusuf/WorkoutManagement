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
    
    [NotMapped] 
    public List<Exercise> Exercises { get; set; }
    
    public int Id { get; set; }
    
    
    public Workout(string name, string description, double duration, WorkoutType workoutType)
    {
        Name = name;
        Description = description;
        Duration = duration;
        WorkoutType = workoutType;
        Exercises = new List<Exercise>();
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
        return $"{Name} [{WorkoutType}] - {Description} ({Duration}h)\n   Exercises:\n      {string.Join("\n      ", Exercises.Select(e => e.Name))}";
    }


 
}