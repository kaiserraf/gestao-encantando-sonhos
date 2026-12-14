namespace GesApi.src.inventory.dtos.product {
    public class ProductFilter {
        public string? Name { get; set; }
        public string[]? Categories { get; set; }
        public string? UnitType { get; set; }
        public string? UnitExibe { get; set; }
        public float? ConversionFactor { get; set; }
        public float? SaleValue { get; set; }

        public ProductFilter() { }

        public ProductFilter(string? name = null, string[]? categories = null, string? unitType = null, string? unitExibe = null, float? conversionFactor = null, float? saleValue = null) {
            Name = name;
            Categories = categories;
            UnitType = unitType;
            UnitExibe = unitExibe;
            ConversionFactor = conversionFactor;
            SaleValue = saleValue;
        }
    }
}