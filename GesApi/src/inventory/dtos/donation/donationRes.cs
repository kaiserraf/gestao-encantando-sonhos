using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GesApi.src.inventory.dtos.donation {
    public class DonationRes {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public int QuantityAdded { get; set; }
        public DateTime DonationDate { get; set; }

        public DonationRes() { }

        public DonationRes(long id, long productId, int quantityAdded, DateTime donationDate) {
            Id = id;
            ProductId = productId;
            QuantityAdded = quantityAdded;
            DonationDate = donationDate;
        }
    }
}