using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace GesApi.src.shared.data.modelsEFCore {
    public class ProductSales {
        public long Id { get; set; }
        public long ClientId { get; set; }
        public long EmployeeId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public float TotalValue { get; set; }
        public long OrderTicketId { get; set; }

        [ForeignKey(nameof(OrderTicketId))]
        public OrderTicket OrderTicket { get; set; }
    }
}