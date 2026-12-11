namespace NutriFitCoach.Models
{
    /// <summary>Одна вправа в тренуванні клієнта на певну дату. Таблиця WorkoutItems.</summary>
    public class WorkoutItem
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime WorkoutDate { get; set; }
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public int DurationMin { get; set; }       // 0 — тривалість не задана
        public string Notes { get; set; }

        // З таблиці Exercises (JOIN)
        public string ExerciseName { get; set; }
        public string MuscleGroup { get; set; }
    }
}
