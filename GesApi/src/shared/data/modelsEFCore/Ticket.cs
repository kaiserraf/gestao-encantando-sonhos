using System.ComponentModel.DataAnnotations.Schema;

namespace gesApi.src.shared.data.modelsEFCore {
    public class Ticket {
        public long Id { get; set; }
        public DateTime BuyDate { get; set; }
        public bool Cleared { get; set; }
        public DateTime? ClearedDate { get; set; }
        public int MealId { get; set; }
        public long BuyerId { get; set; }

        [ForeignKey(nameof(MealId))]
        public Meal Meal { get; set; }
        
        [ForeignKey(nameof(BuyerId))]
        public Buyer Buyer { get; set; }

        public Ticket(){}
        public Ticket(DateTime buyDate, bool cleared, int mealId, long buyerId) {
            BuyDate = buyDate;
            Cleared = cleared;
            MealId = mealId;
            BuyerId = buyerId;
        }
    }
}