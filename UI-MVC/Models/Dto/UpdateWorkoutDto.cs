using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models.Dto;

public class UpdateWorkoutDto
{
    [Required]
    [StringLength(500)]
    public string Description { get; set; } = "";
}