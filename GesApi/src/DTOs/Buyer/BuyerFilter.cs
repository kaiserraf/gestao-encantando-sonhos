#nullable enable
namespace GesApi.src.DTOs.Buyer {
    public class BuyerFilter {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public long? EmployeeId { get; set; }
        public long? LeadBuyerId { get; set; }
    }
}