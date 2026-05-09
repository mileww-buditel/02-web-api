namespace Demo.Models.Web;

using System.ComponentModel.DataAnnotations;

public sealed class CreateProductRequestModel : UpdateProductRequestModel
{
    [Range(
        1,
        int.MaxValue)]
    public int CategoryId { get; init; }
}
