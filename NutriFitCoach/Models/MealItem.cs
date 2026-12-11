namespace NutriFitCoach.Models
{
    /// <summary>
    /// Один продукт у раціоні клієнта на певну дату та прийом їжі. Таблиця MealItems.
    /// Поля Food* підтягуються з таблиці Foods через JOIN, щоб рахувати калорії.
    /// </summary>
    public class MealItem
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime MealDate { get; set; }
        public string MealType { get; set; }       // Сніданок, Обід ...
        public int FoodId { get; set; }
        public decimal Grams { get; set; }

        // Дані продукту на 100 г (з JOIN)
        public string FoodName { get; set; }
        public decimal FoodCalories { get; set; }
        public decimal FoodProtein { get; set; }
        public decimal FoodFat { get; set; }
        public decimal FoodCarbs { get; set; }

        // Розраховані значення для вказаної кількості грамів
        public decimal Calories => Math.Round(FoodCalories * Grams / 100m, 1);
        public decimal Protein => Math.Round(FoodProtein * Grams / 100m, 1);
        public decimal Fat => Math.Round(FoodFat * Grams / 100m, 1);
        public decimal Carbs => Math.Round(FoodCarbs * Grams / 100m, 1);
    }
}
