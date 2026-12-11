namespace gesApi.src.shared.data.modelsEFCore {
    public class Products {
        public long Id { get; set; }
        public string Name { get; set; }
        public string[] Categories { get; set; }
        public string UnitType { get; set; }
        public string UnitExibe { get; set; }
        public float ConversionFactor { get; set; }
        public int Quantity { get; set; }
        public float BuyValue { get; set; }
        public float SaleValue { get; set; }
    }
}

/// CATEGORIAS DE PRODUTOS
/// - Bebidas
/// - Não pereciveis
/// - Sobremesas
/// - Doces 
/// - Alcoolicos