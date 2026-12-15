using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.shared.data.modelsEFCore {
    public class Donation {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public DateTime DonationDate { get; set; }
        public float BuyValue { get; set; }
        public string Origin { get; set; }
        public int QuantityAdded { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Products Products { get; set; }

        public Donation() { }

        public Donation(long productId, DateTime donationDate, float buyValue, string origin, int quantityAdded) {
            ProductId = productId;
            DonationDate = donationDate;
            BuyValue = buyValue;
            Origin = origin;
            QuantityAdded = quantityAdded;
        }
    }
}