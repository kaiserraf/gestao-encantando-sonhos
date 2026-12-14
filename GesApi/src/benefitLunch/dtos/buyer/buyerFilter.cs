#nullable enable
namespace gesApi.src.benefitLunch.dtos.buyer {
    public class BuyerFilter {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public long? EmployeeId { get; set; }
        public long? LeadBuyerId { get; set; }

        public BuyerFilter() { }

        public BuyerFilter(string? name = null, string? phone = null, long? employeeId = null, long? leadBuyerId = null) {
            Name = name;
            Phone = phone;
            EmployeeId = employeeId;
            LeadBuyerId = leadBuyerId;
        }
    }
}