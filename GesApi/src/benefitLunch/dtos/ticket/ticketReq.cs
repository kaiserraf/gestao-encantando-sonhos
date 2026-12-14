namespace gesApi.src.benefitLunch.dtos.ticket {
    public class TicketReq {
        public bool Cleared { get; set; }
        public int MealId { get; set; }
        public long BuyerId { get; set; }

        public TicketReq() { }

        public TicketReq(bool cleared, int mealId, long buyerId) {
            Cleared = cleared;
            MealId = mealId;
            BuyerId = buyerId;
        }
    }
}