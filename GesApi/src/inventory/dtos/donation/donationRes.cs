using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GesApi.src.inventory.dtos.donation {
    public class DonationRes {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public int QuantityAdded { get; set; }
        public float BuyValue { get; set; }
        public string Origin { get; set; }

        public DonationRes() { }

        public DonationRes(long id, long productId, int quantityAdded, float buyValue, string origin) {
            Id = id;
            ProductId = productId;
            QuantityAdded = quantityAdded;
            BuyValue = buyValue;
            Origin = origin;
        }
    }
}