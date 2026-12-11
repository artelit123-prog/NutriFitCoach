using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Робота з таблицею Users (облікові записи тренерів).</summary>
    public class UserRepository
    {
        public async Task<User> GetByUsernameAsync(string username)
        {
            var list = await QueryAsync(
                "SELECT Id, Username, FullName, PasswordHash, PasswordSalt FROM Users WHERE Username = @u",
                r => new User
                {
                    Id = r.GetInt32("Id"),
                    Username = r.GetString("Username"),
                    FullName = r.GetString("FullName"),
                    PasswordHash = r.GetString("PasswordHash"),
                    PasswordSalt = r.GetString("PasswordSalt")
                },
                P("@u", username));

            return list.FirstOrDefault(); // null, якщо такого користувача немає
        }

        public async Task<int> AddAsync(User user)
        {
            var id = await ScalarAsync(
                @"INSERT INTO Users (Username, FullName, PasswordHash, PasswordSalt)
                  VALUES (@u, @n, @h, @s);
                  SELECT LAST_INSERT_ID();",
                P("@u", user.Username), P("@n", user.FullName),
                P("@h", user.PasswordHash), P("@s", user.PasswordSalt));

            return Convert.ToInt32(id);
        }
    }
}
