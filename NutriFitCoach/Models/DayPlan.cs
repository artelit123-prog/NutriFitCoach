namespace NutriFitCoach.Models
{
    /// <summary>
    /// Підсумок одного дня тижневого плану (не зберігається в БД окремо —
    /// збирається з MealItems і WorkoutItems у класі WeeklyPlanBuilder).
    /// </summary>
    public class DayPlan
    {
        public DateTime Date { get; set; }
        public string DayName { get; set; }
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Fat { get; set; }
        public decimal Carbs { get; set; }
        public string Workout { get; set; }        // список вправ через кому
        public string Notes { get; set; }          // примітки тренера

        public List<MealItem> Meals { get; set; } = new();
        public List<WorkoutItem> Exercises { get; set; } = new();
    }
}
