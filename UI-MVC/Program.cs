using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ MVC activeren
builder.Services.AddControllersWithViews();
builder.Services.AddLiveMonitoring();


// 2️⃣ DbContext registreren (SQLite)
builder.Services.AddDbContext<WorkoutDbContext>(options =>
    options.UseSqlite("Data Source=WorkoutManagement.db"));

// 3️⃣ Repository + Manager (Dependency Injection)
builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IManager, Manager>();

var app = builder.Build();

// 4️⃣ Database aanmaken + seeden
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WorkoutDbContext>();
    bool created = context.CreateDatabase(false);

    if (created)
    {
        DataSeeder.Seed(context);
    }
}

// 5️⃣ Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAndMapLiveMonitoring();
app.UseAuthorization();

// 6️⃣ Default route → Workout/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();