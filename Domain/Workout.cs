using System.ComponentModel.DataAnnotations;

namespace WorkoutManagement.BL.Domain;

public class Workout : IValidatableObject
{
    public int Id { get; set; }
    
    [Required] [MinLength(2)] public string Name { get; set; }

    [Required] public string Description { get; set; }

    [Required] public double Duration { get; set; }

    [Required] public WorkoutType WorkoutType { get; set; }

    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    
    public string? ManagerUserId { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
        = new List<WorkoutExercise>();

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
}