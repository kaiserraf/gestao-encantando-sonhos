using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using gesApi.src.shared.dtos.employee;
using gesApi.src.benefitLunch.dtos.buyer;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;

namespace gesApi.src.shared.services {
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
