namespace Demo.Models.Data;

public sealed class ProductDataModel
{
    public int Id { get; init; }

    public string Name { get; init; } = default!;

    public string Description { get; init; } = default!;

    public decimal Price { get; init; }

    public int Stock { get; init; }

    public bool IsAvailable { get; init; }

    public int CategoryId { get; init; }

    public Category Category { get; init; } = default!;
}
