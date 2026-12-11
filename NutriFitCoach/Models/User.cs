namespace NutriFitCoach.Models
{
    /// <summary>Обліковий запис фахівця (тренера). Таблиця Users.</summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }   // хеш пароля (PBKDF2), не сам пароль
        public string PasswordSalt { get; set; }   // випадкова "сіль" для хешу
    }
}
