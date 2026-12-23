using gesApi.src.inventory.dtos.product;
using GesApi.src.inventory.dtos.product;

namespace GesApi.src.inventory.services.servicesInterface {
    public interface IInventoryService {
        public Task<ProductRes> CreateProduct(ProductReq product);
        public Task<List<ProductRes>> ReadAllProducts();
        public Task<ProductRes> ReadProductById(long id);
        public Task<ProductRes> UpdateProductById(long id, ProductFilter product);
        public Task<bool> DeleteProductById(long id);
    }
}