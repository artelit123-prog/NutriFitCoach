using System.Data;
using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Запити для головної панелі (лише читання, агрегати COUNT).</summary>
    public class DashboardRepository
    {
        public async Task<DashboardStats> GetStatsAsync(int userId)
        {
            var uid = P("@uid", userId);

            // Кожен запит рахує записи тільки клієнтів поточного тренера
            var total = await ScalarAsync("SELECT COUNT(*) FROM Clients WHERE UserId = @uid", uid);

            var active = await ScalarAsync(
                @"SELECT COUNT(*) FROM Clients c WHERE c.UserId = @uid AND (
                     EXISTS (SELECT 1 FROM ProgressRecords p WHERE p.ClientId = c.Id AND p.RecordDate >= CURDATE() - INTERVAL 30 DAY)
                  OR EXISTS (SELECT 1 FROM MealItems m WHERE m.ClientId = c.Id AND m.MealDate >= CURDATE() - INTERVAL 30 DAY)
                  OR EXISTS (SELECT 1 FROM WorkoutItems w WHERE w.ClientId = c.Id AND w.WorkoutDate >= CURDATE() - INTERVAL 30 DAY))",
                P("@uid", userId));

            var meals = await ScalarAsync(
                @"SELECT COUNT(DISTINCT m.ClientId, m.MealDate) FROM MealItems m
                  JOIN Clients c ON c.Id = m.ClientId WHERE c.UserId = @uid", P("@uid", userId));

            var workouts = await ScalarAsync(
                @"SELECT COUNT(DISTINCT w.ClientId, w.WorkoutDate) FROM WorkoutItems w
                  JOIN Clients c ON c.Id = w.ClientId WHERE c.UserId = @uid", P("@uid", userId));

            return new DashboardStats
            {
                TotalClients = Convert.ToInt32(total),
                ActiveClients = Convert.ToInt32(active),
                MealPlans = Convert.ToInt32(meals),
                Workouts = Convert.ToInt32(workouts)
            };
        }

        /// <summary>5 останніх записів ваги — одразу як DataTable для DataGridView.</summary>
        public Task<DataTable> GetLastProgressAsync(int userId)
        {
            return QueryTableAsync(
                @"SELECT CONCAT(c.FirstName, ' ', c.LastName) AS `Клієнт`,
                         DATE_FORMAT(p.RecordDate, '%d.%m.%Y') AS `Дата`,
                         p.Weight AS `Вага, кг`
                  FROM ProgressRecords p JOIN Clients c ON c.Id = p.ClientId
                  WHERE c.UserId = @uid
                  ORDER BY p.RecordDate DESC, p.Id DESC LIMIT 5", userId);
        }

        /// <summary>Найближчі тренування (від сьогодні) — клієнт, дата, кількість вправ.</summary>
        public Task<DataTable> GetUpcomingWorkoutsAsync(int userId)
        {
            return QueryTableAsync(
                @"SELECT CONCAT(c.FirstName, ' ', c.LastName) AS `Клієнт`,
                         DATE_FORMAT(w.WorkoutDate, '%d.%m.%Y') AS `Дата`,
                         COUNT(*) AS `Вправ`
                  FROM WorkoutItems w JOIN Clients c ON c.Id = w.ClientId
                  WHERE c.UserId = @uid AND w.WorkoutDate >= CURDATE()
                  GROUP BY c.Id, c.FirstName, c.LastName, w.WorkoutDate
                  ORDER BY w.WorkoutDate LIMIT 5", userId);
        }

        private static async Task<DataTable> QueryTableAsync(string sql, int userId)
        {
            using var conn = await DatabaseConnection.OpenConnectionAsync();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            using var reader = await cmd.ExecuteReaderAsync();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
    }
}
