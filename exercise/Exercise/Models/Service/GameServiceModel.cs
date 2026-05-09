namespace Exercise.Models.Service;

public sealed record GameServiceModel(
    int Id,
    string Title,
    string Genre,
    decimal Price,
    int ReleaseYear,
    bool IsAvailable);
