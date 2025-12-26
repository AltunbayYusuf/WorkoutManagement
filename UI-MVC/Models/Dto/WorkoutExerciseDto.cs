using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models.Dto;

public class WorkoutExerciseDto
{
    [Required] [Range(1, int.MaxValue)] public int WorkoutId { get; set; }

    [Required] [Range(1, int.MaxValue)] public int ExerciseId { get; set; }

}