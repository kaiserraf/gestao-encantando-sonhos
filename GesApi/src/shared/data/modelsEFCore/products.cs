namespace gesApi.src.shared.data.modelsEFCore {
    public class Products {
        public long Id { get; set; }
        public string Name { get; set; }
        public string[] Categories { get; set; }
        public string UnitType { get; set; }
        public string UnitExibe { get; set; }
        public float ConversionFactor { get; set; }
        public int Quantity { get; set; }
        public float SaleValue { get; set; }
        public DateTime CreateDate { get; set; }

        public Products() { }
        public Products(string name, string[] categories, string unitType, string unitExibe, float conversionFactor, int quantity, float saleValue, DateTime createDate) {
            Name = name;
            Categories = categories;
            UnitType = unitType;
            UnitExibe = unitExibe;
            ConversionFactor = conversionFactor;
            Quantity = quantity;
            SaleValue = saleValue;
            CreateDate = createDate;
        }
    }
}