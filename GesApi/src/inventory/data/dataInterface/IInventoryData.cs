using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.dtos.product;

namespace GesApi.src.inventory.data.dataInterface {
    public interface IInventoryData {
        public Task<Products> CreateNewProduct(Products product);
        public Task<List<Products>> ListAllProducts();
        public Task<Products> ListProductById(long id);
        public Task<Products> UpdateProductById(long id, ProductFilter product);
        public Task<bool> DeleteProductById(long id);
    }
}