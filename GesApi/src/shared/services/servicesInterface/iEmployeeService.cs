using gesApi.src.shared.dtos.employee;
using gesApi.src.benefitLunch.dtos.buyer;

namespace gesApi.src.shared.services.servicesInterface {
    public interface IEmployeeService {
        public Task<List<EmployeeRes>> ReadAllEmployees();
    }
}
