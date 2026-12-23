using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.shared.data.dataInterface {
    public interface IEmployeeData {
        public Task<List<Employee>> ReadAllEmployees();
    }
}
