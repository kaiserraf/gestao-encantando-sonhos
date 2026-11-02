namespace GesApi.src.DTOs.Employee {
    public class BuyerReqRes {
        public string Name { get; set; }
        public string Phone { get; set; }
        public long EmployeeId { get; set; }
        public long? LeadBuyerId { get; set; }

        public BuyerReqRes(string name, string phone, long employeeId, long? leadBuyerId = null) {
            Name = name;
            Phone = phone;
            EmployeeId = employeeId;
            LeadBuyerId = leadBuyerId;
        }
    }
}