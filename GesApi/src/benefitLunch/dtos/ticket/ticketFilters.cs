namespace gesApi.src.benefitLunch.dtos.ticket {
    public class TicketFilters {
        public bool? Cleared { get; set; }
        public int? MealId { get; set; }
        public long? BuyerId { get; set; }
        public DateTime? BuyDateStart { get; set; } // data da compra maior ou igual que
        public DateTime? BuyDateEnd { get; set; } // data da compra menor ou igual que

        public TicketFilters() { }

        public TicketFilters(bool? cleared = null, int? mealId = null, long? buyerId = null, DateTime? buyDateStart = null, DateTime? buyDateEnd = null) {
            Cleared = cleared;
            MealId = mealId;
            BuyerId = buyerId;
            BuyDateStart = buyDateStart;
            BuyDateEnd = buyDateEnd;
        }
    }
}