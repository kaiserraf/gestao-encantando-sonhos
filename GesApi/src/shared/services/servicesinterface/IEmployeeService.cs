using GesApi.src.DTOs.Employee;

namespace GesApi.src.Services.ServicesInterface {
    public interface IEmployeeService {
        public Task<List<EmployeeRes>> ReadAllEmployees();
    }
}
