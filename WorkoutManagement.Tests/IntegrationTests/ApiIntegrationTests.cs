using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkoutManagement.DAL.EF;

namespace WorkoutManagement.Tests.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly SqliteConnection _connection;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _client = factory.WithWebHostBuilder(builder =>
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
        }).CreateClient();
    }

    public void Dispose() => _connection.Dispose();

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
}