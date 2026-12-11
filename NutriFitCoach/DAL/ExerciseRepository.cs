using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Каталог вправ (таблиця Exercises).</summary>
    public class ExerciseRepository
    {
        public Task<List<Exercise>> GetAllAsync(string muscleGroup = null)
        {
            return QueryAsync(
                @"SELECT Id, Name, MuscleGroup, Description FROM Exercises
                  WHERE (@g IS NULL OR MuscleGroup = @g) ORDER BY Name",
                r => new Exercise
                {
                    Id = r.GetInt32("Id"),
                    Name = r.GetString("Name"),
                    MuscleGroup = r.GetString("MuscleGroup"),
                    Description = GetStringOrNull(r, "Description")
                },
                P("@g", muscleGroup));
        }

        public Task<int> AddAsync(Exercise e)
        {
            return ExecuteAsync("INSERT INTO Exercises (Name, MuscleGroup, Description) VALUES (@n, @g, @d)",
                P("@n", e.Name), P("@g", e.MuscleGroup), P("@d", e.Description));
        }
    }
}
