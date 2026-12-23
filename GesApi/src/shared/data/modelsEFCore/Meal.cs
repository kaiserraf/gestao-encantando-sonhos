namespace gesApi.src.shared.data.modelsEFCore {
    public class Meal {
        public int Id { get; set; }
        public string MealName { get; set; }
        public string[] Items { get; set; }
        public decimal Price { get; set; }

        public Meal() { }

        public Meal(string mealName, string[] items, decimal price) {
            MealName = mealName;
            Items = items;
            Price = price;
        }
    }
} 