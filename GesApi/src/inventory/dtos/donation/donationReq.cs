namespace GesApi.src.inventory.dtos.donation {
    public class DonationReq {
        public long ProductId { get; set; }
        public int QuantityAdded { get; set; }
        public float BuyValue { get; set; }
        public string Origin { get; set; }
    }
}