namespace NutriFitCoach.Models
{
    /// <summary>Продукт з каталогу. Усі значення — на 100 г. Таблиця Foods.</summary>
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Fat { get; set; }
        public decimal Carbs { get; set; }

        public override string ToString() => Name;
    }
}
