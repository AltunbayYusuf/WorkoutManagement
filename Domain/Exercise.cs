using System.ComponentModel.DataAnnotations;

namespace WorkoutManagement.BL.Domain;

public class Exercise
{
    [Required] [MinLength(2)] public string Name { get; set; }

    [Required] public int Sets { get; set; }

    [Required] public int Repetitions { get; set; }

    [Range(1, 5)] public int? DifficultyLevel { get; set; }

    [Required] public WorkoutType WorkoutType { get; set; }

    public int Id { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
        = new List<WorkoutExercise>();
}