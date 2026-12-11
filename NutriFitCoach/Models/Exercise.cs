namespace NutriFitCoach.Models
{
    /// <summary>Вправа з каталогу. Таблиця Exercises.</summary>
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MuscleGroup { get; set; }    // Груди, Спина, Ноги ...
        public string Description { get; set; }

        public override string ToString() => Name;
    }
}
