using NutriFitCoach.Models;

namespace NutriFitCoach.Helpers
{
    /// <summary>Хто зараз увійшов у програму. Заповнюється у LoginForm.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static int UserId => CurrentUser?.Id ?? 0;
    }
}
