#nullable enable
namespace gesApi.src.benefitLunch.dtos.buyer {
    public class BuyerFilter {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public long? EmployeeId { get; set; }
        public long? LeadBuyerId { get; set; }
    }
}