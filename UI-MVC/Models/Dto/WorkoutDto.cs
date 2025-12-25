using WorkoutManagement.BL.Domain;

namespace UI_MVC.Models.Dto;

public class WorkoutDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Duration { get; set; }
    public WorkoutType WorkoutType { get; set; }
}