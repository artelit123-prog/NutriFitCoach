namespace NutriFitCoach.Models
{
    /// <summary>Клієнт тренера. Таблиця Clients.</summary>
    public class Client
    {
        public int Id { get; set; }
        public int UserId { get; set; }            // якому тренеру належить клієнт
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }         // "Чоловіча" або "Жіноча"
        public decimal HeightCm { get; set; }
        public decimal CurrentWeight { get; set; }
        public decimal TargetWeight { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public string Phone { get; set; }          // необов'язково
        public string Email { get; set; }          // необов'язково
        public string Notes { get; set; }          // коментар тренера

        // Орієнтовна норма, збережена з калькулятора (може бути порожньою)
        public int? DailyCalories { get; set; }
        public int? ProteinG { get; set; }
        public int? FatG { get; set; }
        public int? CarbsG { get; set; }

        /// <summary>Ім'я + прізвище — для ComboBox і таблиць.</summary>
        public string FullName => $"{FirstName} {LastName}".Trim();

        public override string ToString() => FullName;
    }
}
