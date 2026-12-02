using gesApi.src.Data.ModelsEFCore;

namespace GesApi.src.Data.DataInterface {
    public interface IMealData {
        public Task<List<Meal>> ReadAllMeals();
        public Task<Meal> ReadMealById(int id);
    }
}
