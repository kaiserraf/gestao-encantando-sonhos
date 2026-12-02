using gesApi.src.Data.ModelsEFCore;
using GesApi.src.Data.DataInterface;
using GesApi.src.DTOs.Employee;
using GesApi.src.Services.ServicesInterface;

namespace GesApi.src.Services {
    public class EmployeeService : IEmployeeService {
        private readonly IEmployeeData _employeeData;

        public EmployeeService(IEmployeeData employeeData) {
            _employeeData = employeeData;
        }

        public async Task<List<EmployeeRes>> ReadAllEmployees() {
            List<Employee> employees = await _employeeData.ReadAllEmployees();
            return employees.Select(TransformToResponse).ToList();
        }

        public static EmployeeRes TransformToResponse(Employee employee) {
            return new EmployeeRes(
                employee.Id,
                employee.Name
            );
        }
    }
}
