using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddLiveMonitoring();


builder.Services.AddDbContext<WorkoutDbContext>(options =>
    options.UseSqlite("Data Source=WorkoutManagement.db"));

builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IManager, Manager>();

var app = builder.Build();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();