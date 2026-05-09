namespace Exercise.Models.Web;

using System.ComponentModel.DataAnnotations;

using static Common.Constants.ValidationConstants;

public sealed class CreateGameRequestModel
{
    [Required]
    [StringLength(
        GameTitleMaxLength,
        MinimumLength = GameTitleMinLength)]
    public string Title { get; init; } = default!;

    [Required]
    [StringLength(
        GameGenreMaxLength,
        MinimumLength = GameGenreMinLength)]
    public string Genre { get; init; } = default!;

    [Range(
        GamePriceMinValue,
        GamePriceMaxValue)]
    public decimal Price { get; init; }

    [Range(
        GameReleaseYearMinValue,
        GameReleaseYearMaxValue)]
    public int ReleaseYear { get; init; }
}
