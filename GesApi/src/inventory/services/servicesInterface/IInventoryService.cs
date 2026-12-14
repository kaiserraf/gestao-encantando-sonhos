using gesApi.src.inventory.dtos.product;
using GesApi.src.inventory.dtos.product;

namespace GesApi.src.inventory.services.servicesInterface {
    public interface IInventoryService {
        public Task<productRes> CreateProduct(productReq product);
        public Task<List<productRes>> ReadAllProducts();
        public Task<productRes> ReadProductById(long id);
        public Task<productRes> UpdateProductById(long id, ProductFilter product);
        public Task<bool> DeleteProductById(long id);
    }
}