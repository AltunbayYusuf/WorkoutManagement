using System.ComponentModel.DataAnnotations;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI_MVC.Models;

public class WorkoutCreateViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.1, 24)]
    public double Duration { get; set; }

    [Required]
    public WorkoutType WorkoutType { get; set; }
}