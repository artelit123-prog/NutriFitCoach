using NutriFitCoach.Models;

namespace NutriFitCoach.BLL
{
    /// <summary>Статистика щоденника прогресу клієнта.</summary>
    public static class ProgressStatistics
    {
        public record Stats(decimal StartWeight, decimal CurrentWeight, decimal Change, int GoalPercent);

        /// <summary>
        /// GoalPercent — яку частину шляху від стартової ваги до цільової вже пройдено (0–100).
        /// Працює і для набору, і для зниження ваги, бо рахується за модулем різниці.
        /// </summary>
        public static Stats Calculate(IList<ProgressRecord> records, decimal targetWeight)
        {
            if (records == null || records.Count == 0) return null;

            var ordered = records.OrderBy(r => r.RecordDate).ToList();
            decimal start = ordered.First().Weight;
            decimal current = ordered.Last().Weight;
            decimal change = current - start;

            int percent = 0;
            decimal totalWay = targetWeight - start;
            if (totalWay != 0)
            {
                decimal done = (current - start) / totalWay * 100;
                percent = (int)Math.Clamp(done, 0, 100);
            }
            else
            {
                percent = 100; // ціль = стартова вага
            }

            return new Stats(start, current, change, percent);
        }

        /// <summary>Записи за останні N днів (null — увесь період) — для графіка.</summary>
        public static List<ProgressRecord> ForPeriod(IEnumerable<ProgressRecord> records, int? days)
        {
            if (days == null) return records.OrderBy(r => r.RecordDate).ToList();
            var from = DateTime.Today.AddDays(-days.Value);
            return records.Where(r => r.RecordDate >= from).OrderBy(r => r.RecordDate).ToList();
        }
    }
}
