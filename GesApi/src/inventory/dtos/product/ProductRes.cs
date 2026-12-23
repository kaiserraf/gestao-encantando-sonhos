namespace GesApi.src.inventory.dtos.product {
    public class ProductRes {
        public long Id { get; set; }
        public string Name { get; set; }
        public string UnitType { get; set; }
        public int Quantity { get; set; }
        public float SaleValue { get; set; }

        public ProductRes() { }

        public ProductRes(long id, string name, string unitType, int quantity, float saleValue) {
            Id = id;
            Name = name;
            UnitType = unitType;
            Quantity = quantity;
            SaleValue = saleValue;
        }
    }
}