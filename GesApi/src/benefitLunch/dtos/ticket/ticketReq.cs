namespace gesApi.src.benefitLunch.dtos.ticket {
    public class TicketReq {
        public bool Cleared { get; set; }
        public int MealId { get; set; }
        public long BuyerId { get; set; }
    }
}