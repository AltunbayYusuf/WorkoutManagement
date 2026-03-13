using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkoutManagement.DAL.EF;

namespace WorkoutManagement.Tests.IntegrationTests;

public class MvcIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly SqliteConnection _connection;

    public MvcIntegrationTests(WebApplicationFactory<Program> factory)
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
        }).CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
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
}