using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.DAL.EF;

namespace WorkoutManagement.Tests.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly SqliteConnection _connection;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<WorkoutDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<WorkoutDbContext>(options =>
                    options.UseSqlite(_connection));
            });
        });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        SeedDatabaseAsync().GetAwaiter().GetResult();
    }

    private async Task SeedDatabaseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<WorkoutDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.EnsureCreatedAsync();

        // Rollen aanmaken
        if (!await roleManager.RoleExistsAsync("user"))
            await roleManager.CreateAsync(new IdentityRole("user"));
        if (!await roleManager.RoleExistsAsync("admin"))
            await roleManager.CreateAsync(new IdentityRole("admin"));

        // user1 = owner van de workout
        var user1 = new IdentityUser { UserName = "user1@demo.com", Email = "user1@demo.com", EmailConfirmed = true };
        await userManager.CreateAsync(user1, "User123!");
        await userManager.AddToRoleAsync(user1, "user");

        // user2 = gewone user, GEEN owner
        var user2 = new IdentityUser { UserName = "user2@demo.com", Email = "user2@demo.com", EmailConfirmed = true };
        await userManager.CreateAsync(user2, "User123!");
        await userManager.AddToRoleAsync(user2, "user");

        // admin1 = admin, GEEN owner maar mag toch PUT
        var admin1 = new IdentityUser { UserName = "admin1@demo.com", Email = "admin1@demo.com", EmailConfirmed = true };
        await userManager.CreateAsync(admin1, "Admin123!");
        await userManager.AddToRoleAsync(admin1, "admin");

        // Workout aanmaken en koppelen aan user1 als owner
        var workout = new Workout
        {
            Name = "Test Workout",
            Description = "Test beschrijving",
            Duration = 1.0,
            WorkoutType = WorkoutType.Push,
            ManagerUserId = user1.Id
        };
        context.Workouts.Add(workout);
        await context.SaveChangesAsync();
    }

    private async Task<HttpClient> CreateLoggedInClientAsync(string email, string password)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // Stap 1: loginpagina ophalen om antiforgery token te krijgen
        var getResponse = await client.GetAsync("/Identity/Account/Login");
        var html = await getResponse.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(html);

        // Stap 2: inloggen
        var loginData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Input.Email", email),
            new KeyValuePair<string, string>("Input.Password", password),
            new KeyValuePair<string, string>("Input.RememberMe", "false"),
            new KeyValuePair<string, string>("__RequestVerificationToken", token)
        });

        await client.PostAsync("/Identity/Account/Login", loginData);
        return client;
    }

    private static string ExtractAntiForgeryToken(string html)
    {
        var match = System.Text.RegularExpressions.Regex.Match(
            html, @"<input name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        return match.Success ? match.Groups[1].Value : "";
    }

    public void Dispose() => _connection.Dispose();

    // ─── Anonieme tests (bestaand) ───────────────────────────────────────────

    [Fact]
    public async Task GetTrainers_AnonymousUser_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/trainers");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostTrainer_AnonymousUser_Returns401()
    {
        var json = """{"name":"Test","email":"test@test.com","birthDate":"1990-01-01","experienceYears":5,"rating":4.0}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/trainers", content);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PutWorkout_AnonymousUser_Returns401()
    {
        var json = """{"description":"nieuwe beschrijving"}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PutAsync("/api/workouts/1", content);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ─── Complexe authorization tests (nieuw) ────────────────────────────────

    [Fact]
    public async Task PutWorkout_OwnerUser_Returns204()
    {
        var client = await CreateLoggedInClientAsync("user1@demo.com", "User123!");

        var json = """{"description":"owner update"}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PutAsync("/api/workouts/1", content);

        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task PutWorkout_NonOwnerUser_Returns403()
    {
        var client = await CreateLoggedInClientAsync("user2@demo.com", "User123!");

        var json = """{"description":"niet mijn workout"}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PutAsync("/api/workouts/1", content);

        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task PutWorkout_AdminUser_Returns204()
    {
        var client = await CreateLoggedInClientAsync("admin1@demo.com", "Admin123!");

        var json = """{"description":"admin update"}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PutAsync("/api/workouts/1", content);

        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }
}