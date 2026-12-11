using System.Globalization;
using NutriFitCoach.Models;

namespace NutriFitCoach.BLL
{
    /// <summary>Збирає план на 7 днів (Пн–Нд) з раціонів і тренувань клієнта.</summary>
    public static class WeeklyPlanBuilder
    {
        private static readonly CultureInfo Uk = new("uk-UA");

        /// <summary>Понеділок того тижня, у який потрапляє дата.</summary>
        public static DateTime GetMonday(DateTime date)
        {
            int diff = ((int)date.DayOfWeek + 6) % 7; // Пн=0, Вт=1 ... Нд=6
            return date.Date.AddDays(-diff);
        }

        public static string DayName(DateTime date)
        {
            return Uk.TextInfo.ToTitleCase(date.ToString("dddd", Uk));
        }

        public static List<DayPlan> Build(DateTime monday, List<MealItem> meals, List<WorkoutItem> workouts)
        {
            var days = new List<DayPlan>();

            for (int i = 0; i < 7; i++)
            {
                DateTime date = monday.AddDays(i);
                var dayMeals = meals.Where(m => m.MealDate.Date == date).ToList();
                var dayWorkouts = workouts.Where(w => w.WorkoutDate.Date == date).ToList();
                var totals = NutritionCalculator.Totals(dayMeals);

                days.Add(new DayPlan
                {
                    Date = date,
                    DayName = DayName(date),
                    Calories = totals.Calories,
                    Protein = totals.Protein,
                    Fat = totals.Fat,
                    Carbs = totals.Carbs,
                    Workout = dayWorkouts.Count == 0
                        ? "Відпочинок"
                        : string.Join(", ", dayWorkouts.Select(w => w.ExerciseName)),
                    Notes = string.Join("; ", dayWorkouts.Where(w => !string.IsNullOrWhiteSpace(w.Notes))
                                                         .Select(w => w.Notes)),
                    Meals = dayMeals,
                    Exercises = dayWorkouts
                });
            }

            return days;
        }
    }
}
