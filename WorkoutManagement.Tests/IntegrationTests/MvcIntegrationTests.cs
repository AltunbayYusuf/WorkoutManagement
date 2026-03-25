using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkoutManagement.DAL.EF;

namespace WorkoutManagement.Tests.IntegrationTests;

public class MvcIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly SqliteConnection _connection;

    public MvcIntegrationTests(WebApplicationFactory<Program> factory)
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

        if (!await roleManager.RoleExistsAsync("user"))
            await roleManager.CreateAsync(new IdentityRole("user"));

        var user1 = new IdentityUser { UserName = "user1@demo.com", Email = "user1@demo.com", EmailConfirmed = true };
        await userManager.CreateAsync(user1, "User123!");
        await userManager.AddToRoleAsync(user1, "user");
    }

    private async Task<HttpClient> CreateLoggedInClientAsync(string email, string password)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var getResponse = await client.GetAsync("/Identity/Account/Login");
        var html = await getResponse.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(html);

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

    [Fact]
    public async Task WorkoutAdd_AnonymousUser_RedirectsToLogin()
    {
        var response = await _client.GetAsync("/Workout/Add");
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("Login", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task WorkoutIndex_AnonymousUser_ReturnsOk()
    {
        var response = await _client.GetAsync("/Workout");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WorkoutAddPost_AnonymousUser_RedirectsToLogin()
    {
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Name", "Test Workout"),
            new KeyValuePair<string, string>("Description", "Integration test"),
            new KeyValuePair<string, string>("Duration", "1.5"),
            new KeyValuePair<string, string>("WorkoutType", "0")
        });

        var response = await _client.PostAsync("/Workout/Add", formData);

        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("Login", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task WorkoutAddPost_LoggedInUser_ValidData_RedirectsToDetails()
    {
        var client = await CreateLoggedInClientAsync("user1@demo.com", "User123!");

        // Haal eerst de Add-pagina op om het antiforgery token te krijgen
        var getResponse = await client.GetAsync("/Workout/Add");
        var html = await getResponse.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(html);

        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Name", "Test Workout"),
            new KeyValuePair<string, string>("Description", "Integration test beschrijving"),
            new KeyValuePair<string, string>("Duration", "1.5"),
            new KeyValuePair<string, string>("WorkoutType", "0"),
            new KeyValuePair<string, string>("__RequestVerificationToken", token)
        });

        var response = await client.PostAsync("/Workout/Add", formData);

        // Succesvolle Add redirect naar Details
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Workout/Details", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task WorkoutAddPost_LoggedInUser_InvalidData_ReturnsView()
    {
        var client = await CreateLoggedInClientAsync("user1@demo.com", "User123!");

        var getResponse = await client.GetAsync("/Workout/Add");
        var html = await getResponse.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(html);

        // Lege naam => validatiefout
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Name", ""),
            new KeyValuePair<string, string>("Description", "Beschrijving"),
            new KeyValuePair<string, string>("Duration", "1.5"),
            new KeyValuePair<string, string>("WorkoutType", "0"),
            new KeyValuePair<string, string>("__RequestVerificationToken", token)
        });

        var response = await client.PostAsync("/Workout/Add", formData);

        // Bij validatiefout wordt de view opnieuw getoond (200 OK, geen redirect)
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}