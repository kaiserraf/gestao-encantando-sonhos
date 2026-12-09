using gesApi.src.Data.ModelsEFCore;

namespace GesApi.src.Data.DataInterface {
    public interface IEmployeeData {
        public Task<List<Employee>> ReadAllEmployees();
    }
}
