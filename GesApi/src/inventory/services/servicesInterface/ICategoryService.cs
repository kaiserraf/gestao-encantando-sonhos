using gesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.inventory.services.servicesInterface {
    public interface ICategoryService {
        public Task<List<Categories>> ListAllCategoriesService();
    }
}