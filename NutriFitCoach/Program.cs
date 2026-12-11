using NutriFitCoach.Forms;

namespace NutriFitCoach
{
    internal static class Program
    {
        /// <summary>Точка входу: спочатку відкривається вікно входу.</summary>
        [STAThread]
        static void Main()
        {
            // Налаштування High DPI, шрифтів і візуальних стилів (.NET 6+)
            ApplicationConfiguration.Initialize();

            // Необроблені помилки показуємо повідомленням, а не "тихим" падінням програми
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Сталася помилка:\n" + e.Exception.Message, "NutriFit Coach",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new LoginForm());
        }
    }
}
