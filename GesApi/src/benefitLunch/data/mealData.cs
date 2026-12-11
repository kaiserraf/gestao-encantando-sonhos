using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.benefitLunch.data {
    public class MealData : IMealData {
        private readonly GesContext _context;

        public MealData(GesContext context) {
            _context = context;
        }

        public async Task<List<Meal>> ReadAllMeals() {
            return await _context.Meals
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<Meal> ReadMealById(int id) {
            return await _context.Meals
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
