namespace Demo.Services.Product;

using Models.Service;

public interface IProductService
{
    Task<IEnumerable<ProductServiceModel>> GetAll(
        CancellationToken cancellationToken = default);

    Task<ProductServiceModel?> GetById(
        int id,
        CancellationToken cancellationToken = default);

    Task<ProductServiceModel> Create(
        int categoryId,
        string name,
        string description,
        decimal price,
        int stock,
        CancellationToken cancellationToken = default);

    Task<bool> Update(
        int id,
        string name,
        string description,
        decimal price,
        int stock,
        CancellationToken cancellationToken = default);

    Task<bool> SetProductAsAvailable(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> SetProductAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> Delete(
        int id,
        CancellationToken cancellationToken = default);
}
