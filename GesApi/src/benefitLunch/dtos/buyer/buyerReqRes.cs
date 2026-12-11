namespace gesApi.src.benefitLunch.dtos.buyer {
    public class BuyerReqRes {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public long EmployeeId { get; set; }
        public long? LeadBuyerId { get; set; }

        public BuyerReqRes() { }

        public BuyerReqRes(string name, string phone, long employeeId, long? leadBuyerId = null, long? id = null) {
            Id = id;
            Name = name;
            Phone = phone;
            EmployeeId = employeeId;
            LeadBuyerId = leadBuyerId;
        }
    }
}