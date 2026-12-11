using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.inventory.services.servicesInterface;

namespace GesApi.src.inventory.services {
    public class CategoryService : ICategoryService {
        private readonly ICategoryData _categoryData;
        public CategoryService(ICategoryData categoryData) {
            _categoryData = categoryData;
        }

        public async Task<List<Categories>> ListAllCategoriesService() {
            return await _categoryData.ListAllCategoriesData();
        }
    }
}