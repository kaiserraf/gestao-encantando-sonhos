namespace gesApi.src.shared.data.modelsEFCore {
    public class Categories {
        public int Id { get; set; }
        public string Name { get; set; }

        public Categories() { }

        public Categories(string name) {
            Name = name;
        }
    }
}

/// CATEGORIAS DE PRODUTOS
/// - Bebidas
/// - Não pereciveis
/// - Sobremesas
/// - Doces 
/// - Alcoolicos