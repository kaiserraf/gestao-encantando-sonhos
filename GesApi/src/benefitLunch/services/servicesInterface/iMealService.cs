using gesApi.src.benefitLunch.dtos.meal;

namespace gesApi.src.benefitLunch.services.servicesInterface {
    public interface IMealService {
        public Task<List<MealRes>> ReadAllMeals();
        public Task<MealRes> ReadMealById(int id);
    }
}
