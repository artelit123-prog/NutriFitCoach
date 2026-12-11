using System.Text.RegularExpressions;
using NutriFitCoach.Models;

namespace NutriFitCoach.BLL
{
    /// <summary>
    /// Перевірка даних перед збереженням. Кожен метод повертає список помилок:
    /// ключ — назва поля, значення — текст помилки. Порожній список = усе гаразд.
    /// Форма показує ці помилки через ErrorProvider біля відповідних полів.
    /// </summary>
    public static class Validator
    {
        public static Dictionary<string, string> ValidateClient(Client c)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(c.FirstName)) errors["FirstName"] = "Вкажіть ім'я";
            if (string.IsNullOrWhiteSpace(c.LastName)) errors["LastName"] = "Вкажіть прізвище";
            if (c.Age < 14 || c.Age > 100) errors["Age"] = "Вік — від 14 до 100 років";
            if (c.Gender != "Чоловіча" && c.Gender != "Жіноча") errors["Gender"] = "Оберіть стать";
            if (c.HeightCm < 100 || c.HeightCm > 250) errors["HeightCm"] = "Зріст — від 100 до 250 см";
            if (c.CurrentWeight < 30 || c.CurrentWeight > 300) errors["CurrentWeight"] = "Вага — від 30 до 300 кг";
            if (c.TargetWeight < 30 || c.TargetWeight > 300) errors["TargetWeight"] = "Вага — від 30 до 300 кг";
            if (c.StartDate > DateTime.Today) errors["StartDate"] = "Дата не може бути в майбутньому";

            // Телефон і пошта необов'язкові, але якщо введені — мають бути правильними
            if (!string.IsNullOrWhiteSpace(c.Phone) && !Regex.IsMatch(c.Phone, @"^\+?[0-9\s\-()]{10,18}$"))
                errors["Phone"] = "Формат: +380 XX XXX XX XX";
            if (!string.IsNullOrWhiteSpace(c.Email) && !Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors["Email"] = "Неправильна адреса пошти";

            return errors;
        }

        public static Dictionary<string, string> ValidateFood(Food f)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(f.Name)) errors["Name"] = "Вкажіть назву";
            if (string.IsNullOrWhiteSpace(f.Category)) errors["Category"] = "Оберіть категорію";
            if (f.Calories < 0 || f.Calories > 900) errors["Calories"] = "Від 0 до 900 ккал на 100 г";
            // У 100 г продукту не може бути більше 100 г білків + жирів + вуглеводів
            if (f.Protein + f.Fat + f.Carbs > 100) errors["Protein"] = "Сума Б+Ж+В не може перевищувати 100 г";

            return errors;
        }

        public static Dictionary<string, string> ValidateRegistration(string fullName, string username, string password)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(fullName)) errors["FullName"] = "Вкажіть ім'я та прізвище";
            errors = errors.Concat(ValidateLogin(username, password)).ToDictionary(e => e.Key, e => e.Value);
            if (password != null && password.Length >= 6 && !Regex.IsMatch(password, @"\d"))
                errors["Password"] = "Пароль має містити хоча б одну цифру";

            return errors;
        }

        public static Dictionary<string, string> ValidateLogin(string username, string password)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 3)
                errors["Username"] = "Логін — щонайменше 3 символи";
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                errors["Password"] = "Пароль — щонайменше 6 символів";

            return errors;
        }
    }
}
