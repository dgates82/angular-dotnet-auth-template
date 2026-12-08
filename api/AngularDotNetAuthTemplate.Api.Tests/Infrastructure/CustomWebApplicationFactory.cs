using AngularDotNetAuthTemplate.Api.Data;
using AngularDotNetAuthTemplate.Api.ExtensionMethods;
using AngularDotNetAuthTemplate.Api.Models;
using DGates.Identity.Jwt2Fa.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace AngularDotNetAuthTemplate.Api.Tests.Infrastructure;

// Points the app at a disposable "AuthTemplateTest" database on the same postgres/sendgridmock/
// smsmock containers docker-compose.yml already brings up for local dev, so CI only
// needs `docker compose up -d postgres sendgridmock smsmock` before `dotnet test`.
//
// Program.cs has an explicit Main (not a CreateHostBuilder method or top-level
// statements), so WebApplicationFactory drives it through its "deferred host" path.
// In that path, ConfigureWebHost's ConfigureAppConfiguration callback does not layer
// on top of Program's own WebApplicationBuilder in time - Program.Main still sees the
// unmodified appsettings.json. Environment variables are the one override channel that
// reliably wins, since WebApplication.CreateBuilder always adds AddEnvironmentVariables()
// after appsettings.json/appsettings.{env}.json - the same mechanism the "api" service
// in docker-compose.yml already relies on to point at its containers.
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestConnectionString =
        "Host=localhost;Port=5433;Database=AuthTemplateTest;Username=webapp;Password=mypass";

    public CustomWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", TestConnectionString);
        Environment.SetEnvironmentVariable("SendGridEmailConfigs__BaseUrlOverride", "http://localhost:3040");
        Environment.SetEnvironmentVariable("TwilioSmsConfigs__BaseUrlOverride", "http://localhost:3030");
        Environment.SetEnvironmentVariable("SeedAdmin__Email", "");
        Environment.SetEnvironmentVariable("SeedAdmin__Password", "");
    }

    // Program.Main seeds roles/admin synchronously during host startup, before Run() and
    // before any test code gets a chance to run - so the schema must exist *before* the
    // factory's own Services/CreateClient triggers that startup. Migrate with a standalone
    // context here rather than one resolved from Services, which would trigger the same
    // chicken-and-egg startup this is trying to get ahead of.
    async Task IAsyncLifetime.InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>();
        options.UseAppDatabase(TestConnectionString);

        await using var db = new ApplicationDbContext(options.Options);
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
    }

    // Swaps IAuthCoreService for a fake whose AdminUpdateUserAsync always throws, so tests
    // can exercise a controller's generic-500 catch block without needing a real failure
    // condition (e.g. a dropped database connection) to trigger it.
    public HttpClient CreateClientWithThrowingAuthService()
    {
        return WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAuthCoreService<ApplicationUser>>();
                services.AddScoped<IAuthCoreService<ApplicationUser>>(_ => new ThrowingAuthCoreService());
            })).CreateClient();
    }
}
