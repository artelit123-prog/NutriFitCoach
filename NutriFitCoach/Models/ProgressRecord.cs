namespace NutriFitCoach.Models
{
    /// <summary>
    /// Запис щоденника прогресу: вага та заміри тіла на дату. Таблиця ProgressRecords.
    /// Заміри необов'язкові, тому мають тип decimal? (може бути null).
    /// </summary>
    public class ProgressRecord
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime RecordDate { get; set; } = DateTime.Today;
        public decimal Weight { get; set; }
        public decimal? Waist { get; set; }        // талія
        public decimal? Chest { get; set; }        // груди
        public decimal? Hips { get; set; }         // стегна
        public decimal? Arm { get; set; }          // рука
        public string Notes { get; set; }          // інші параметри / примітки
    }
}
