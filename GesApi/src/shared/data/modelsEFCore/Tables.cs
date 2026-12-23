using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace GesApi.src.shared.data.modelsEFCore {
    public class Tables {
        public long Id { get; set; }
        public long OrderTicketId { get; set; }
        public int Status { get; set; }

        [ForeignKey(nameof(OrderTicketId))]
        public OrderTicket OrderTicket { get; set; }
    }
}