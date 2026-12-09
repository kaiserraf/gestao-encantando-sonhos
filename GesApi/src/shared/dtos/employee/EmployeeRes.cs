namespace GesApi.src.DTOs.Employee {
    public class EmployeeRes {
        public long Id { get; set; }
        public string Name { get; set; }

        public EmployeeRes() { }

        public EmployeeRes(long id, string name) {
            Id = id;
            Name = name;
        }
    }
}
