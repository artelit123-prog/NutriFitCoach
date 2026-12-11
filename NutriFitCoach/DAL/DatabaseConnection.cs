using System.Configuration;
using MySqlConnector;

namespace NutriFitCoach.DAL
{
    /// <summary>
    /// Єдине місце, де зберігається рядок підключення до MySQL.
    /// Усі класи DAL отримують з'єднання тільки через цей клас.
    /// </summary>
    public static class DatabaseConnection
    {
        private const string ConnectionName = "NutriFitDB";

        /// <summary>
        /// Рядок підключення з App.config.
        /// Якщо в App.config його немає — використовується стандартний для XAMPP.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                var fromConfig = ConfigurationManager.ConnectionStrings[ConnectionName]?.ConnectionString;
                return string.IsNullOrWhiteSpace(fromConfig)
                    ? "Server=localhost;Port=3306;Database=NutriFitDB;User ID=root;Password=;CharSet=utf8mb4;SslMode=None;"
                    : fromConfig;
            }
        }

        /// <summary>
        /// Створює НОВЕ (ще не відкрите) з'єднання.
        /// Використовуйте разом з using, щоб з'єднання закривалось автоматично:
        ///   using var conn = DatabaseConnection.CreateConnection();
        ///   await conn.OpenAsync();
        /// </summary>
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        /// <summary>
        /// Створює й одразу відкриває з'єднання (асинхронно).
        /// </summary>
        public static async Task<MySqlConnection> OpenConnectionAsync()
        {
            var conn = CreateConnection();
            await conn.OpenAsync();
            return conn;
        }

        /// <summary>
        /// Перевіряє, чи доступний сервер MySQL і чи існує база NutriFitDB.
        /// Повертає (успіх, текст повідомлення для користувача).
        /// </summary>
        public static async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                using var conn = CreateConnection();
                await conn.OpenAsync();

                using var cmd = new MySqlCommand("SELECT VERSION();", conn);
                var version = (await cmd.ExecuteScalarAsync())?.ToString();

                return (true, $"Підключено до бази NutriFitDB.\nВерсія сервера: {version}");
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.UnknownDatabase)
            {
                return (false, "Сервер MySQL працює, але бази NutriFitDB ще немає.\n" +
                               "Імпортуйте файл Database\\NutriFitDB.sql через phpMyAdmin.");
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.AccessDenied)
            {
                return (false, "Невірний користувач або пароль MySQL.\n" +
                               "Перевірте рядок підключення в App.config.");
            }
            catch (MySqlException ex)
            {
                return (false, "Не вдалося підключитися до MySQL.\n" +
                               "Перевірте, що MySQL запущено в XAMPP Control Panel.\n\n" +
                               "Деталі: " + ex.Message);
            }
            catch (Exception ex)
            {
                return (false, "Неочікувана помилка: " + ex.Message);
            }
        }
    }
}
