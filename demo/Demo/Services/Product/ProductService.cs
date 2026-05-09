namespace Demo.Services.Product;

using System.Linq.Expressions;
using Data;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Service;

public sealed class ProductService(
    StoreDbContext data) : IProductService
{
    public async Task<IEnumerable<ProductServiceModel>> GetAll(
        CancellationToken cancellationToken = default)
        => await data
            .Products
            .Select(ToServiceModels())
            .ToListAsync(cancellationToken);

    public async Task<ProductServiceModel?> GetById(
        int id,
        CancellationToken cancellationToken = default)
        => await data
            .Products
            .Select(ToServiceModels())
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

    public async Task<ProductServiceModel> Create(
        int categoryId,
        string name,
        string description,
        decimal price,
        int stock,
        CancellationToken cancellationToken = default)
    {
        var categoryExists = await data
            .Categories
            .AnyAsync(
                c => c.Id == categoryId,
                cancellationToken);

        if (!categoryExists)
        {
            throw new InvalidOperationException(
                $"Category with id {categoryId} was not found.");
        }

        var product = new ProductDataModel
        {
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            IsAvailable = true,
            CategoryId = categoryId
        };

        data.Products.Add(product);
        await data.SaveChangesAsync(cancellationToken);

        return await data
            .Products
            .Select(ToServiceModels())
            .FirstAsync(
                p => p.Id == product.Id,
                cancellationToken);
    }

    public async Task<bool> Update(
        int id,
        string name,
        string description,
        decimal price,
        int stock,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
            .Products
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(p => p.Name, name)
                    .SetProperty(p => p.Description, description)
                    .SetProperty(p => p.Price, price)
                    .SetProperty(p => p.Stock, stock),
                cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> SetProductAsAvailable(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
           .Products
           .Where(p => p.Id == id)
           .ExecuteUpdateAsync(
               setters => setters
                   .SetProperty(p => p.IsAvailable, true),
               cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> SetProductAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rowsUpdated = await data
           .Products
           .Where(p => p.Id == id)
           .ExecuteUpdateAsync(
               setters => setters
                   .SetProperty(p => p.IsAvailable, false),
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
            .Products
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (rowsUpdated == 0)
        {
            return false;
        }

        return true;
    }

    private static Expression<Func<ProductDataModel, ProductServiceModel>> ToServiceModels()
        => dbModel => new(
            Id: dbModel.Id,
            Name: dbModel.Name,
            Description: dbModel.Description,
            Price: dbModel.Price,
            Stock: dbModel.Stock,
            IsAvailable: dbModel.IsAvailable,
            CategoryName: dbModel.Category.Name);
}
