using gesApi.src.Config;
using gesApi.src.Data.ModelsEFCore;
using GesApi.src.Data.DataInterface;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.Data {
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
