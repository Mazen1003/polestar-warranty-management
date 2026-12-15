using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Polestar.Application.Auth;
using Polestar.Infrastructure.Persistence;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>Startar API:t med en databas i minnet och fiktiva testkonton.</summary>
public sealed class PolestarApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "Endast-For-Tester-1";
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
            services.AddDbContext<PolestarDbContext>(options => options.UseInMemoryDatabase(_databaseName)));
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        await DbSeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<PolestarDbContext>(),
            scope.ServiceProvider.GetRequiredService<IPasswordService>(),
            Password);
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    public async Task<HttpClient> LoginAsync(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }
}
