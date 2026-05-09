namespace Demo.Models.Web;

using System.ComponentModel.DataAnnotations;

using static Common.Constants.ValidationConstants;

public class UpdateProductRequestModel
{
    [Required]
    [StringLength(
        ProductNameMaxLength,
        MinimumLength = ProductNameMinLength)]
    public string Name { get; init; } = default!;

    [Required]
    [StringLength(
        ProductDescriptionMaxLength,
        MinimumLength = ProductDescriptionMinLength)]
    public string Description { get; init; } = default!;

    [Range(
        ProductPriceMinValue,
        ProductPriceMaxValue)]
    public decimal Price { get; init; }

    [Range(
        ProductStockMinValue,
        ProductStockMaxValue)]
    public int Stock { get; init; }
}
