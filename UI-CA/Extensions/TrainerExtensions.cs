using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI.CA.Extensions;

public static class TrainerExtensions
{
    public static string GetStringRepresentation(this Trainer trainer)
    {
        var phone = string.IsNullOrWhiteSpace(trainer.PhoneNumber) ? "unknown" : trainer.PhoneNumber;

        return $"Name: {trainer.Name}\t" +
               $"Email: {trainer.Email}\t" +
               $"BirthDate: {trainer.BirthDate:yyyy-MM-dd}\t" +
               $"ExperienceYears: {trainer.ExperienceYears}\t" +
               $"Rating: {trainer.Rating:0.##}\t" +
               $"Phone: {phone}";
    }
    
}