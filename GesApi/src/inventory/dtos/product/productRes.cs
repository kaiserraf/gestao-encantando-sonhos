namespace GesApi.src.inventory.dtos.product {
    public class productRes {
        public string Name { get; set; }
        public string UnitType { get; set; }
        public int Quantity { get; set; }
        public float SaleValue { get; set; }

        public productRes() { }

        public productRes(string name, string unitType, int quantity, float saleValue) {
            Name = name;
            UnitType = unitType;
            Quantity = quantity;
            SaleValue = saleValue;
        }
    }
}