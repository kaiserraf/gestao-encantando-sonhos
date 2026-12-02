using GesApi.src.DTOs.Meal;

namespace GesApi.src.Services.ServicesInterface {
    public interface IMealService {
        public Task<List<MealRes>> ReadAllMeals();
        public Task<MealRes> ReadMealById(int id);
    }
}
