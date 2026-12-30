using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.data.dataInterface;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.inventory.data {
    public class CategoryData : ICategoryData {
        private readonly GesContext _context;
        public CategoryData(GesContext context) {
            _context = context;
        }

        public async Task<List<Categories>> ReadAllCategories() {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }
    }
}