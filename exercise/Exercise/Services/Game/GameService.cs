namespace Exercise.Services.Game;

using System.Linq.Expressions;
using Data;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Service;

public sealed class GameService(
    GameDbContext data) : IGameService
{
    public async Task<IEnumerable<GameServiceModel>> GetAll(
        CancellationToken cancellationToken = default)
        => await data
            .Games
            .Select(ToServiceModels())
            .ToListAsync(cancellationToken);

    public async Task<GameServiceModel?> GetById(
        int id,
        CancellationToken cancellationToken = default)
        => await data
            .Games
            .Where(g => g.Id == id)
            .Select(ToServiceModels())
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<GameServiceModel> Create(
        string title,
        string genre,
        decimal price,
        int releaseYear,
        CancellationToken cancellationToken = default)
    {
        var game = new GameDataModel
        {
            Title = title,
            Genre = genre,
            Price = price,
            ReleaseYear = releaseYear,
            IsAvailable = true,
        };

        data.Games.Add(game);
        await data.SaveChangesAsync(cancellationToken);

        return await data
            .Games
            .Where(g => g.Id == game.Id)
            .Select(ToServiceModels())
            .FirstAsync(cancellationToken);
    }

    public async Task<bool> Update(
        int id,
        string title,
        string genre,
        decimal price,
        int releaseYear,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
            .Games
            .Where(g => g.Id == id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(g => g.Title, title)
                    .SetProperty(g => g.Genre, genre)
                    .SetProperty(g => g.Price, price)
                    .SetProperty(g => g.ReleaseYear, releaseYear),
                cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> SetGameAsAvailable(
          int id,
          CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
           .Games
           .Where(g => g.Id == id)
           .ExecuteUpdateAsync(
               setters => setters
                   .SetProperty(g => g.IsAvailable, true),
               cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> SetGameAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
           .Games
           .Where(g => g.Id == id)
           .ExecuteUpdateAsync(
               setters => setters
                   .SetProperty(g => g.IsAvailable, false),
               cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
            .Games
            .Where(g => g.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    private static Expression<Func<GameDataModel, GameServiceModel>> ToServiceModels()
        => dbModel => new(
            Id: dbModel.Id,
            Title: dbModel.Title,
            Genre: dbModel.Genre,
            Price: dbModel.Price,
            ReleaseYear: dbModel.ReleaseYear,
            IsAvailable: dbModel.IsAvailable);
}
