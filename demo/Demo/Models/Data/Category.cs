namespace Demo.Models.Data;

public sealed class Category
{
    public int Id { get; init; }

    public string Name { get; init; } = default!;

    public ICollection<ProductDataModel> Products { get; init; } = [];
}
