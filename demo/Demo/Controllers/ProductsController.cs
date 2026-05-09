namespace Demo.Controllers;

using Microsoft.AspNetCore.Mvc;
using Models.Service;
using Models.Web;
using Services.Product;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductService service) : ControllerBase
{
    /// <summary>
    /// Retrieves all products.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>A list of all products.</returns>
    /// <response code="200">Returns the list of products.</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductServiceModel>>> GetAll(
        CancellationToken cancellationToken = default)
    {
        var products = await service.GetAll(cancellationToken);
        return this.Ok(products);
    }

    /// <summary>
    /// Retrieves a product by its ID.
    /// </summary>
    /// <param name="id">The ID of the product to retrieve.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The product with the specified ID.</returns>
    /// <response code="200">Returns the requested product.</response>
    /// <response code="404">If the product was not found.</response>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductServiceModel>> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product = await service.GetById(
            id,
            cancellationToken);

        if (product is null)
        {
            return this.NotFound();
        }

        return this.Ok(product);
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="requestModel">The data required to create the product.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The newly created product.</returns>
    /// <response code="201">Returns the newly created product.</response>
    /// <response code="404">If the specified category was not found.</response>
    [HttpPost]
    public async Task<ActionResult<ProductServiceModel>> Create(
        CreateProductRequestModel requestModel,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var createdProduct = await service.Create(
                requestModel.CategoryId,
                requestModel.Name,
                requestModel.Description,
                requestModel.Price,
                requestModel.Stock,
                cancellationToken);

            return this.CreatedAtAction(
                nameof(this.GetById),
                new { id = createdProduct.Id },
                createdProduct);
        }
        catch (InvalidOperationException)
        {
            return this.NotFound();
        }
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">The ID of the product to update.</param>
    /// <param name="requestModel">The updated product data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>No content if the update was successful.</returns>
    /// <response code="204">If the product was successfully updated.</response>
    /// <response code="404">If the product was not found.</response>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductRequestModel requestModel,
        CancellationToken cancellationToken = default)
    {
        var success = await service.Update(
            id,
            requestModel.Name,
            requestModel.Description,
            requestModel.Price,
            requestModel.Stock,
            cancellationToken);

        if (success)
        {
            return this.NoContent();

        }

        return this.NotFound();
    }

    /// <summary>
    /// Marks a product as available.
    /// </summary>
    /// <param name="id">The ID of the product to mark as available.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>No content if the update was successful.</returns>
    /// <response code="204">If the product was successfully marked as available.</response>
    /// <response code="404">If the product was not found.</response>
    [HttpPatch("{id:int}/available")]
    public async Task<IActionResult> SetProductAsAvailable(
        int id,
        CancellationToken cancellationToken = default)
    {
        var success = await service.SetProductAsAvailable(
            id,
            cancellationToken);

        if (success)
        {
            return this.NoContent();
        }

        return this.NotFound();
    }

    /// <summary>
    /// Marks a product as not available.
    /// </summary>
    /// <param name="id">The ID of the product to mark as not available.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>No content if the update was successful.</returns>
    /// <response code="204">If the product was successfully marked as not available.</response>
    /// <response code="404">If the product was not found.</response>
    [HttpPatch("{id:int}/not-available")]
    public async Task<IActionResult> SetProductAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default)
    {
        var success = await service.SetProductAsNotAvailable(
            id,
            cancellationToken);

        if (success)
        {
            return this.NoContent();
        }

        return this.NotFound();
    }

    /// <summary>
    /// Deletes a product by its ID.
    /// </summary>
    /// <param name="id">The ID of the product to delete.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>No content if the deletion was successful.</returns>
    /// <response code="204">If the product was successfully deleted.</response>
    /// <response code="404">If the product was not found.</response>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var success = await service.Delete(
            id,
            cancellationToken);

        if (success)
        {
            return this.NoContent();
        }

        return this.NotFound();
    }
}
