using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.shared.data.modelsEFCore {
    public class TablesTime {
        public long Id { get; set; }
        public long TableId { get; set; }
        public long BuyerId { get; set; }
        public DateTime InitialTime { get; set; }
        public DateTime FinalTime { get; set; }

        [ForeignKey(nameof(TableId))]
        public Tables Tables { get; set; }

        [ForeignKey(nameof(BuyerId))]
        public Buyer Buyer { get; set; }
    }
}