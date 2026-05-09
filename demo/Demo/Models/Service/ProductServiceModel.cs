namespace Demo.Models.Service;

public sealed record ProductServiceModel(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsAvailable,
    string CategoryName);
