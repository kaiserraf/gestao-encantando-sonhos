namespace gesApi.src.benefitLunch.dtos.meal {
    public class MealRes {
        public int Id { get; set; }
        public string MealName { get; set; }
        public string[] Items { get; set; }
        public decimal Price { get; set; }

        public MealRes() { }

        public MealRes(int id, string mealName, string[] items, decimal price) {
            Id = id;
            MealName = mealName;
            Items = items;
            Price = price;
        }
    }
}
