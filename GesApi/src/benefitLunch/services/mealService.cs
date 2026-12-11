using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using gesApi.src.benefitLunch.dtos.meal;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;

namespace gesApi.src.benefitLunch.services {
    public class MealService : IMealService {
        private readonly IMealData _mealData;

        public MealService(IMealData mealData) {
            _mealData = mealData;
        }

        public async Task<List<MealRes>> ReadAllMeals() {
            List<Meal> meals = await _mealData.ReadAllMeals();
            return meals.Select(TransformToResponse).ToList();
        }

        public async Task<MealRes> ReadMealById(int id) {
            Meal meal = await _mealData.ReadMealById(id);
            if (meal is null) throw new KeyNotFoundException("REFEIÇÃO NÃO ENCONTRADA");
            return TransformToResponse(meal);
        }

        public static MealRes TransformToResponse(Meal meal) {
            return new MealRes(
                meal.Id,
                meal.MealName,
                meal.Items,
                meal.Price
            );
        }
    }
}
