using gesApi.src.inventory.dtos.product;
using GesApi.src.inventory.dtos.product;

namespace GesApi.src.inventory.services.servicesInterface {
    public interface IInventoryService {
        public Task<productRes> CreateNewProduct(productReq product);
        public Task<List<productRes>> ListAllProducts();
        public Task<productRes> ListProductById(long id);
        public Task<productRes> UpdateProductById(long id, ProductFilter product);
        public Task<bool> DeleteProductById(long id);
    }
}