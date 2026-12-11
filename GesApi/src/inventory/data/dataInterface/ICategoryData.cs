using gesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.inventory.data.dataInterface {
    public interface ICategoryData {
        public Task<List<Categories>> ListAllCategoriesData();
    }
}