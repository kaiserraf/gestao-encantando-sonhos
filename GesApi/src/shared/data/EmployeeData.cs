using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.shared.data {
    public class EmployeeData : IEmployeeData {
        private readonly GesContext _context;

        public EmployeeData(GesContext context) {
            _context = context;
        }

        public async Task<List<Employee>> ReadAllEmployees() {
            return await _context.Employees
                .AsNoTracking()
                .OrderBy(e => e.Name)
                .ToListAsync();
        }
    }
}
