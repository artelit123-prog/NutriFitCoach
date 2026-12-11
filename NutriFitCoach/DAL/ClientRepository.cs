using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>CRUD для таблиці Clients. Тренер бачить лише СВОЇХ клієнтів (WHERE UserId = ...).</summary>
    public class ClientRepository
    {
        private const string SelectSql =
            @"SELECT Id, UserId, FirstName, LastName, Age, Gender, HeightCm, CurrentWeight, TargetWeight,
                     StartDate, Phone, Email, Notes, DailyCalories, ProteinG, FatG, CarbsG
              FROM Clients ";

        private static Client Map(MySqlDataReader r) => new Client
        {
            Id = r.GetInt32("Id"),
            UserId = r.GetInt32("UserId"),
            FirstName = r.GetString("FirstName"),
            LastName = r.GetString("LastName"),
            Age = r.GetInt32("Age"),
            Gender = r.GetString("Gender"),
            HeightCm = r.GetDecimal("HeightCm"),
            CurrentWeight = r.GetDecimal("CurrentWeight"),
            TargetWeight = r.GetDecimal("TargetWeight"),
            StartDate = r.GetDateTime("StartDate"),
            Phone = GetStringOrNull(r, "Phone"),
            Email = GetStringOrNull(r, "Email"),
            Notes = GetStringOrNull(r, "Notes"),
            DailyCalories = GetIntOrNull(r, "DailyCalories"),
            ProteinG = GetIntOrNull(r, "ProteinG"),
            FatG = GetIntOrNull(r, "FatG"),
            CarbsG = GetIntOrNull(r, "CarbsG")
        };

        /// <summary>Список клієнтів тренера з пошуком за ім'ям і фільтром за статтю.</summary>
        public Task<List<Client>> GetAllAsync(int userId, string search = "", string gender = null)
        {
            return QueryAsync(
                SelectSql +
                @"WHERE UserId = @uid
                    AND CONCAT(FirstName, ' ', LastName) LIKE @search
                    AND (@gender IS NULL OR Gender = @gender)
                  ORDER BY LastName, FirstName",
                Map,
                P("@uid", userId), P("@search", "%" + (search ?? "") + "%"), P("@gender", gender));
        }

        public async Task<Client> GetByIdAsync(int id)
        {
            var list = await QueryAsync(SelectSql + "WHERE Id = @id", Map, P("@id", id));
            return list.FirstOrDefault();
        }

        public async Task<int> AddAsync(Client c)
        {
            var id = await ScalarAsync(
                @"INSERT INTO Clients (UserId, FirstName, LastName, Age, Gender, HeightCm, CurrentWeight,
                                       TargetWeight, StartDate, Phone, Email, Notes)
                  VALUES (@uid, @fn, @ln, @age, @g, @h, @w, @tw, @sd, @ph, @em, @notes);
                  SELECT LAST_INSERT_ID();",
                ClientParams(c));
            return Convert.ToInt32(id);
        }

        public Task<int> UpdateAsync(Client c)
        {
            return ExecuteAsync(
                @"UPDATE Clients SET FirstName = @fn, LastName = @ln, Age = @age, Gender = @g, HeightCm = @h,
                         CurrentWeight = @w, TargetWeight = @tw, StartDate = @sd, Phone = @ph,
                         Email = @em, Notes = @notes
                  WHERE Id = @id AND UserId = @uid",
                ClientParams(c));
        }

        /// <summary>Зберігає норму, розраховану в калькуляторі.</summary>
        public Task<int> UpdateNormAsync(int clientId, int calories, int protein, int fat, int carbs)
        {
            return ExecuteAsync(
                "UPDATE Clients SET DailyCalories = @cal, ProteinG = @p, FatG = @f, CarbsG = @c WHERE Id = @id",
                P("@cal", calories), P("@p", protein), P("@f", fat), P("@c", carbs), P("@id", clientId));
        }

        /// <summary>
        /// Видалення клієнта. Його раціони, тренування, прогрес і фото видаляються
        /// автоматично завдяки ON DELETE CASCADE у зовнішніх ключах.
        /// </summary>
        public Task<int> DeleteAsync(int id, int userId)
        {
            return ExecuteAsync("DELETE FROM Clients WHERE Id = @id AND UserId = @uid",
                P("@id", id), P("@uid", userId));
        }

        private static MySqlParameter[] ClientParams(Client c) => new[]
        {
            P("@id", c.Id), P("@uid", c.UserId), P("@fn", c.FirstName), P("@ln", c.LastName),
            P("@age", c.Age), P("@g", c.Gender), P("@h", c.HeightCm), P("@w", c.CurrentWeight),
            P("@tw", c.TargetWeight), P("@sd", c.StartDate.Date), P("@ph", c.Phone),
            P("@em", c.Email), P("@notes", c.Notes)
        };
    }
}
