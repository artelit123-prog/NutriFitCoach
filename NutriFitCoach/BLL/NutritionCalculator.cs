using NutriFitCoach.Models;

namespace NutriFitCoach.BLL
{
    /// <summary>Стан показника відносно норми — визначає колір у конструкторі раціону.</summary>
    public enum NormStatus { Neutral, InRange, OutOfRange }

    /// <summary>Підсумки раціону за день і порівняння з нормою клієнта.</summary>
    public static class NutritionCalculator
    {
        /// <summary>Допустиме відхилення від норми (±10%), у межах якого показник "зелений".</summary>
        public const double Tolerance = 0.10;

        public static (decimal Calories, decimal Protein, decimal Fat, decimal Carbs) Totals(IEnumerable<MealItem> items)
        {
            var list = items.ToList();
            return (list.Sum(i => i.Calories), list.Sum(i => i.Protein),
                    list.Sum(i => i.Fat), list.Sum(i => i.Carbs));
        }

        /// <summary>
        /// Neutral — норма не задана; InRange — у межах ±10%; OutOfRange — відхилення від ПЛАНУ
        /// (це не оцінка харчування людини, а лише сигнал для тренера).
        /// </summary>
        public static NormStatus Compare(decimal actual, int? norm)
        {
            if (norm == null || norm <= 0) return NormStatus.Neutral;
            double ratio = (double)actual / norm.Value;
            return Math.Abs(ratio - 1) <= Tolerance ? NormStatus.InRange : NormStatus.OutOfRange;
        }

        /// <summary>Відсоток заповнення норми (для ProgressBar), 0 якщо норми немає.</summary>
        public static int Percent(decimal actual, int? norm)
        {
            if (norm == null || norm <= 0) return 0;
            return (int)Math.Round((double)actual / norm.Value * 100);
        }
    }
}
