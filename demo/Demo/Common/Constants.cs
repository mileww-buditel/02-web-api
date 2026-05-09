namespace Demo.Common;

public static class Constants
{
    public static class ValidationConstants
    {
        public const int ProductNameMinLength = 2;

        public const int ProductNameMaxLength = 200;

        public const int ProductDescriptionMinLength = 10;

        public const int ProductDescriptionMaxLength = 1_000;

        public const double ProductPriceMinValue = 0.01;

        public const double ProductPriceMaxValue = 1_000_000;

        public const int ProductStockMinValue = 0;

        public const int ProductStockMaxValue = 100_000;

        public const int CategoryNameMinLength = 2;

        public const int CategoryNameMaxLength = 100;
    }
}
