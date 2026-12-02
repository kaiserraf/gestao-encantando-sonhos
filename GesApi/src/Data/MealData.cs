using gesApi.src.Config;
using gesApi.src.Data.ModelsEFCore;
using GesApi.src.Data.DataInterface;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.Data {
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
