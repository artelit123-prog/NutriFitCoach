namespace NutriFitCoach.BLL
{
    public enum Formula { MifflinStJeor, HarrisBenedict }
    public enum Goal { Maintain, GainMass, NoWeightGoal }

    /// <summary>Результат розрахунку, який показується в картках.</summary>
    public record CalorieResult(double Bmr, double Tdee, double TargetCalories,
                                double ProteinG, double FatG, double CarbsG);

    /// <summary>
    /// Розрахунок базового обміну речовин (БОО), добової енерговитрати та БЖВ.
    /// Результати — орієнтовні навчальні оцінки, а не медичні призначення.
    /// </summary>
    public static class CalorieCalculator
    {
        // Енергетична цінність 1 г поживних речовин
        public const double KcalPerGramProtein = 4;
        public const double KcalPerGramCarbs = 4;
        public const double KcalPerGramFat = 9;

        /// <summary>Коефіцієнти активності — індекс відповідає пункту ComboBox.</summary>
        public static readonly (string Name, double Factor)[] ActivityLevels =
        {
            ("Мінімальна (1.2)", 1.2),
            ("Легка (1.375)", 1.375),
            ("Помірна (1.55)", 1.55),
            ("Висока (1.725)", 1.725),
            ("Дуже висока (1.9)", 1.9)
        };

        /// <summary>
        /// Базовий обмін речовин (ккал/добу).
        /// Міффлін — Сан Жеор: 10×вага + 6.25×зріст − 5×вік + 5 (чол.) / − 161 (жін.)
        /// Харріс — Бенедикт (переглянута, 1984):
        ///   чол.: 88.362 + 13.397×вага + 4.799×зріст − 5.677×вік
        ///   жін.: 447.593 + 9.247×вага + 3.098×зріст − 4.330×вік
        /// </summary>
        public static double CalculateBmr(bool isMale, double weightKg, double heightCm, int age, Formula formula)
        {
            if (weightKg <= 0 || heightCm <= 0 || age <= 0)
                throw new ArgumentException("Вага, зріст і вік мають бути більшими за нуль.");

            if (formula == Formula.MifflinStJeor)
            {
                double baseValue = 10 * weightKg + 6.25 * heightCm - 5 * age;
                return isMale ? baseValue + 5 : baseValue - 161;
            }

            return isMale
                ? 88.362 + 13.397 * weightKg + 4.799 * heightCm - 5.677 * age
                : 447.593 + 9.247 * weightKg + 3.098 * heightCm - 4.330 * age;
        }

        /// <summary>Добова енерговитрата = БОО × коефіцієнт активності.</summary>
        public static double CalculateTdee(double bmr, double activityFactor)
        {
            return bmr * activityFactor;
        }

        /// <summary>
        /// Орієнтовна норма з урахуванням цілі. Програма свідомо НЕ пропонує
        /// дефіцит калорій — лише підтримання або помірний профіцит +10% для набору маси.
        /// </summary>
        public static double CalculateTarget(double tdee, Goal goal)
        {
            return goal == Goal.GainMass ? tdee * 1.10 : tdee;
        }

        /// <summary>Переводить відсотки БЖВ у грами. Сума відсотків має дорівнювати 100.</summary>
        public static (double ProteinG, double FatG, double CarbsG) CalculateMacros(
            double calories, int proteinPercent, int fatPercent, int carbsPercent)
        {
            if (proteinPercent + fatPercent + carbsPercent != 100)
                throw new ArgumentException("Сума відсотків білків, жирів і вуглеводів має дорівнювати 100%.");

            double protein = calories * proteinPercent / 100.0 / KcalPerGramProtein;
            double fat = calories * fatPercent / 100.0 / KcalPerGramFat;
            double carbs = calories * carbsPercent / 100.0 / KcalPerGramCarbs;
            return (protein, fat, carbs);
        }

        /// <summary>Повний розрахунок за один виклик.</summary>
        public static CalorieResult Calculate(bool isMale, double weightKg, double heightCm, int age,
            Formula formula, double activityFactor, Goal goal, int proteinPct, int fatPct, int carbsPct)
        {
            double bmr = CalculateBmr(isMale, weightKg, heightCm, age, formula);
            double tdee = CalculateTdee(bmr, activityFactor);
            double target = CalculateTarget(tdee, goal);
            var (p, f, c) = CalculateMacros(target, proteinPct, fatPct, carbsPct);
            return new CalorieResult(bmr, tdee, target, p, f, c);
        }
    }
}
