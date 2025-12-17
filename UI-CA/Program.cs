using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.DAL.EF;
using WorkoutManagement.UI_CA;
using Microsoft.EntityFrameworkCore;

var optionsBuilder = new DbContextOptionsBuilder<WorkoutDbContext>();
optionsBuilder.UseSqlite("Data Source=WorkoutManagement.db");

var context = new WorkoutDbContext(optionsBuilder.Options);

bool databaseCreated = context.CreateDatabase(false);

if (databaseCreated)
{
    DataSeeder.Seed(context);
}

IRepository repository = new Repository(context);

IManager manager = new Manager(repository);

var ui = new ConsoleUi(manager);
ui.Run();