using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddLiveMonitoring();

builder.Services.AddDbContext<WorkoutDbContext>(options =>
    options.UseSqlite("Data Source=WorkoutManagement.db"));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<WorkoutDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IManager, Manager>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WorkoutDbContext>();

    await context.Database.EnsureCreatedAsync();

    if (!app.Environment.IsEnvironment("Testing"))
    {
        if (!context.Workouts.Any() && !context.Trainers.Any())
        {
            DataSeeder.Seed(context);
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        if (!await roleManager.RoleExistsAsync("user"))
            await roleManager.CreateAsync(new IdentityRole("user"));

        if (!await roleManager.RoleExistsAsync("admin"))
            await roleManager.CreateAsync(new IdentityRole("admin"));

        var seedUsers = new (string Email, string Password, string Role)[]
        {
            ("user1@demo.com",  "User123!",  "user"),
            ("user2@demo.com",  "User123!",  "user"),
            ("user3@demo.com",  "User123!",  "user"),
            ("admin1@demo.com", "Admin123!", "admin"),
            ("admin2@demo.com", "Admin123!", "admin")
        };

        foreach (var u in seedUsers)
        {
            var existing = await userManager.FindByEmailAsync(u.Email);

            if (existing == null)
            {
                var newUser = new IdentityUser { UserName = u.Email, Email = u.Email };
                var create = await userManager.CreateAsync(newUser, u.Password);

                if (create.Succeeded)
                    await userManager.AddToRoleAsync(newUser, u.Role);
            }
            else
            {
                if (!await userManager.IsInRoleAsync(existing, u.Role))
                    await userManager.AddToRoleAsync(existing, u.Role);
            }
        }

        var user1 = await userManager.FindByEmailAsync("user1@demo.com");
        if (user1 != null)
        {
            var workoutsWithoutOwner = context.Workouts
                .Where(w => w.ManagerUserId == null)
                .ToList();

            if (workoutsWithoutOwner.Count > 0)
            {
                foreach (var w in workoutsWithoutOwner)
                {
                    w.ManagerUserId = user1.Id;
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAndMapLiveMonitoring();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

await app.RunAsync();

public partial class Program { }