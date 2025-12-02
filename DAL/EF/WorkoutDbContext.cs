using Microsoft.EntityFrameworkCore;

namespace WorkoutManagement.DAL.EF;

public class WorkoutDbContext : DbContext
{
    public WorkoutDbContext(DbContextOptions options) : base(options)
    {
        
    }
    
}