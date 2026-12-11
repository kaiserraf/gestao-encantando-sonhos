using System.ComponentModel.DataAnnotations.Schema;

namespace gesApi.src.shared.data.modelsEFCore {
    public class Buyer {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public long EmployeeId { get; set; }

        public long? LeadBuyerId { get; set; }
        

        [ForeignKey(nameof(LeadBuyerId))]
        public Buyer LeadBuyer { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }

        public Buyer(string name, string phone, long employeeId, long? leadBuyerId = null) {
            Name = name;
            Phone = phone;
            EmployeeId = employeeId;
            LeadBuyerId = leadBuyerId;
        }
    }
}