namespace NutriFitCoach.Models
{
    /// <summary>Показники для головної панелі.</summary>
    public class DashboardStats
    {
        public int TotalClients { get; set; }
        public int ActiveClients { get; set; }     // мали записи за останні 30 днів
        public int MealPlans { get; set; }         // кількість днів з раціоном
        public int Workouts { get; set; }          // кількість днів з тренуванням
    }
}
