namespace Exercise.Tests;

using Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public sealed class ExerciseWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        this.connection.Open();

        builder
            .UseEnvironment("Testing")
            .ConfigureLogging(static logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services
                    .Where(static descriptor =>
                        descriptor.ServiceType.FullName is not null &&
                        (descriptor.ServiceType == typeof(GameDbContext) ||
                        descriptor.ServiceType.FullName.Contains(
                            "DbContext",
                            StringComparison.InvariantCultureIgnoreCase) ||
                        descriptor.ServiceType.FullName.Contains(
                            "SqlServer",
                            StringComparison.InvariantCultureIgnoreCase) ||
                        descriptor.ServiceType.FullName.Contains(
                            "Relational",
                            StringComparison.InvariantCultureIgnoreCase) ||
                        (descriptor.ServiceType.IsGenericType &&
                        descriptor
                            .ServiceType
                            .GetGenericArguments()
                            .Any(static arg => arg == typeof(GameDbContext)))))
                    .ToList()
                    .ForEach(descriptor => services.Remove(descriptor));

                services.AddDbContext<GameDbContext>(options =>
                    options
                        .UseSqlite(this.connection)
                        .ConfigureWarnings(static warning =>
                            warning.Ignore(RelationalEventId.PendingModelChangesWarning)));

                var serviceProvider = services.BuildServiceProvider();
                using var scope = serviceProvider.CreateScope();

                var data = scope
                    .ServiceProvider
                    .GetRequiredService<GameDbContext>();

                data.Database.EnsureCreated();

                data.Games.AddRange(
                    new() { Title = "The Witcher 3", Genre = "RPG", Price = 29.99m, ReleaseYear = 2_015 },
                    new() { Title = "Hollow Knight", Genre = "Metroidvania", Price = 14.99m, ReleaseYear = 2_017 },
                    new() { Title = "Celeste", Genre = "Platformer", Price = 19.99m, ReleaseYear = 2_018 },
                    new() { Title = "Hades", Genre = "Roguelike", Price = 24.99m, ReleaseYear = 2_020 });

                data.SaveChanges();
            });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        this.connection.Dispose();
    }
}
