namespace Exercise.Services.Game;

using Models.Service;

public interface IGameService
{
    Task<IEnumerable<GameServiceModel>> GetAll(
        CancellationToken cancellationToken = default);

    Task<GameServiceModel?> GetById(
        int id,
        CancellationToken cancellationToken = default);

    Task<GameServiceModel> Create(
        string title,
        string genre,
        decimal price,
        int releaseYear,
        CancellationToken cancellationToken = default);

    Task<bool> Update(
        int id,
        string title,
        string genre,
        decimal price,
        int releaseYear,
        CancellationToken cancellationToken = default);

    Task<bool> SetGameAsAvailable(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> SetGameAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> Delete(
        int id,
        CancellationToken cancellationToken = default);
}
