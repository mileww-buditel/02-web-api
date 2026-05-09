namespace Demo.Data;

using Microsoft.EntityFrameworkCore;
using Models.Data;

public static class DbSeeder
{
    public static async Task Seed(
        StoreDbContext data,
        CancellationToken cancellationToken = default)
    {
        var hasAnyData = await HasAnyData(
            data,
            cancellationToken);

        if (hasAnyData)
        {
            return;
        }

        var categories = await SeedCategories(
            data,
            cancellationToken);

        await SeedProducts(
            data,
            categories,
            cancellationToken);
    }

    private static async Task<List<Category>> SeedCategories(
        StoreDbContext data,
        CancellationToken cancellationToken = default)
    {
        var categories = new List<Category>
        {
            new() { Name = "Electronics" },
            new() { Name = "Books" },
            new() { Name = "Home & Garden" }
        };

        data.Categories.AddRange(categories);
        await data.SaveChangesAsync(cancellationToken);

        return categories;
    }

    private static async Task SeedProducts(
        StoreDbContext data,
        List<Category> categories,
        CancellationToken cancellationToken = default)
    {
        var electronics = categories[0];
        var books = categories[1];
        var homeGarden = categories[2];

        var products = new List<ProductDataModel>
        {
            new()
            {
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with a 15-inch display and the latest processor.",
                Price = 1_299.99m,
                Stock = 25,
                CategoryId = electronics.Id
            },
            new()
            {
                Name = "Wireless Headphones",
                Description = "Premium wireless headphones with active noise cancellation technology.",
                Price = 89.99m,
                Stock = 150,
                CategoryId = electronics.Id
            },
            new()
            {
                Name = "Clean Code",
                Description = "A guide to writing clean, readable, and maintainable software.",
                Price = 34.99m,
                Stock = 80,
                CategoryId = books.Id
            },
            new()
            {
                Name = "The Pragmatic Programmer",
                Description = "A comprehensive guide to software development best practices and craftsmanship.",
                Price = 39.99m,
                Stock = 60,
                CategoryId = books.Id
            },
            new()
            {
                Name = "Smart LED Bulb",
                Description = "Energy-efficient smart LED bulb controllable via a smartphone app.",
                Price = 19.99m,
                Stock = 200,
                CategoryId = homeGarden.Id
            }
        };

        data.Products.AddRange(products);
        await data.SaveChangesAsync(cancellationToken);
    }

    private static async Task<bool> HasAnyData(
        StoreDbContext data,
        CancellationToken cancellationToken = default)
        => await data.Categories.AnyAsync(cancellationToken) ||
           await data.Products.AnyAsync(cancellationToken);
}
