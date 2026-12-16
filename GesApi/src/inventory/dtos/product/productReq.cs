namespace gesApi.src.inventory.dtos.product {
    public class productReq {
        public string Name { get; set; }
        public string[] Categories { get; set; }
        public string UnitType { get; set; }
        public string UnitExibe { get; set; }
        public float? ConversionFactor { get; set; }
        public float? SaleValue { get; set; }

        public productReq() { }

        public productReq(string name, string[] categories, string unitType, string unitExibe, float conversionFactor, float saleValue) {
            Name = name;
            Categories = categories;
            UnitType = unitType;
            UnitExibe = unitExibe;
            ConversionFactor = conversionFactor;
            SaleValue = saleValue;
        }
    }
}