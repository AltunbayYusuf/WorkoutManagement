using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.DAL.EF;
using WorkoutManagement.UI_CA;
using Microsoft.EntityFrameworkCore;

// 1) Configure EF SQLite
var optionsBuilder = new DbContextOptionsBuilder<WorkoutDbContext>();
optionsBuilder.UseSqlite("Data Source=WorkoutManagement.db");

// 2) Create DbContext
var context = new WorkoutDbContext(optionsBuilder.Options);

// 3) Create database (Sprint 3 requirement)
bool databaseCreated = context.CreateDatabase(false);

// 4) Seed only when database is new
if (databaseCreated)
{
    DataSeeder.Seed(context);
}

// 5) Create EF repository
IRepository repository = new Repository(context);

// 6) Create manager
IManager manager = new Manager(repository);

// 7) Start UI
var ui = new ConsoleUi(manager);
ui.Run();