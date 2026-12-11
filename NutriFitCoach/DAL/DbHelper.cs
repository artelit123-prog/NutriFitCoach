using MySqlConnector;

namespace NutriFitCoach.DAL
{
    /// <summary>
    /// Допоміжні методи, щоб у репозиторіях не повторювати одне й те саме:
    /// відкрити з'єднання → створити команду → додати параметри → виконати.
    /// УСІ запити параметризовані (@назва), тому SQL-ін'єкції неможливі.
    /// </summary>
    public static class DbHelper
    {
        /// <summary>Створює параметр; null автоматично перетворюється на NULL у БД.</summary>
        public static MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>SELECT, що повертає список об'єктів. map — як перетворити рядок у об'єкт.</summary>
        public static async Task<List<T>> QueryAsync<T>(string sql, Func<MySqlDataReader, T> map,
                                                         params MySqlParameter[] parameters)
        {
            var result = new List<T>();
            using var conn = await DatabaseConnection.OpenConnectionAsync();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                result.Add(map(reader));

            return result;
        }

        /// <summary>INSERT / UPDATE / DELETE. Повертає кількість змінених рядків.</summary>
        public static async Task<int> ExecuteAsync(string sql, params MySqlParameter[] parameters)
        {
            using var conn = await DatabaseConnection.OpenConnectionAsync();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return await cmd.ExecuteNonQueryAsync();
        }

        /// <summary>Запит, що повертає одне значення (COUNT, LAST_INSERT_ID тощо).</summary>
        public static async Task<object> ScalarAsync(string sql, params MySqlParameter[] parameters)
        {
            using var conn = await DatabaseConnection.OpenConnectionAsync();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return await cmd.ExecuteScalarAsync();
        }

        // ----- Читання значень, які в БД можуть бути NULL -----

        public static string GetStringOrNull(MySqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static decimal? GetDecimalOrNull(MySqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : r.GetDecimal(i);
        }

        public static int? GetIntOrNull(MySqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : r.GetInt32(i);
        }
    }
}
