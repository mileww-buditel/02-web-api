namespace Exercise.Models.Data;

public sealed class GameDataModel
{
    public int Id { get; init; }

    public string Title { get; init; } = default!;

    public string Genre { get; init; } = default!;

    public decimal Price { get; init; }

    public int ReleaseYear { get; init; }

    public bool IsAvailable { get; init; }
}
