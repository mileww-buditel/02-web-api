namespace Exercise.Data;

using Microsoft.EntityFrameworkCore;
using Models.Data;

public static class DbSeeder
{
    public static async Task Seed(
        GameDbContext data,
        CancellationToken cancellationToken = default)
    {
        var hasAnyData = await HasAnyData(
            data,
            cancellationToken);

        if (hasAnyData)
        {
            return;
        }

        await SeedGames(
            data,
            cancellationToken);
    }

    private static async Task SeedGames(
        GameDbContext data,
        CancellationToken cancellationToken = default)
    {
        var games = new List<GameDataModel>
        {
            new()
            {
                Title = "The Witcher 3",
                Genre = "RPG",
                Price = 29.99m,
                ReleaseYear = 2_015
            },
            new()
            {
                Title = "Hollow Knight",
                Genre = "Metroidvania",
                Price = 14.99m,
                ReleaseYear = 2_017
            },
            new()
            {
                Title = "Celeste",
                Genre = "Platformer",
                Price = 19.99m,
                ReleaseYear = 2_018
            },
            new()
            {
                Title = "Hades",
                Genre = "Roguelike",
                Price = 24.99m,
                ReleaseYear = 2_020
            }
        };

        data.Games.AddRange(games);
        await data.SaveChangesAsync(cancellationToken);
    }

    private static async Task<bool> HasAnyData(
        GameDbContext data,
        CancellationToken cancellationToken = default)
        => await data.Games.AnyAsync(cancellationToken);
}
