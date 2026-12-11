using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.benefitLunch.data.dataInterface {
    public interface IMealData {
        public Task<List<Meal>> ReadAllMeals();
        public Task<Meal> ReadMealById(int id);
    }
}
