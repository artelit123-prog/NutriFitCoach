using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Тренування клієнта: вправи по датах (таблиця WorkoutItems + JOIN Exercises).</summary>
    public class WorkoutRepository
    {
        private const string SelectSql =
            @"SELECT w.Id, w.ClientId, w.WorkoutDate, w.ExerciseId, w.Sets, w.Reps, w.DurationMin, w.Notes,
                     e.Name AS ExerciseName, e.MuscleGroup
              FROM WorkoutItems w
              JOIN Exercises e ON e.Id = w.ExerciseId ";

        private static WorkoutItem Map(MySqlDataReader r) => new WorkoutItem
        {
            Id = r.GetInt32("Id"),
            ClientId = r.GetInt32("ClientId"),
            WorkoutDate = r.GetDateTime("WorkoutDate"),
            ExerciseId = r.GetInt32("ExerciseId"),
            Sets = r.GetInt32("Sets"),
            Reps = r.GetInt32("Reps"),
            DurationMin = r.GetInt32("DurationMin"),
            Notes = GetStringOrNull(r, "Notes"),
            ExerciseName = r.GetString("ExerciseName"),
            MuscleGroup = r.GetString("MuscleGroup")
        };

        public Task<List<WorkoutItem>> GetByDateAsync(int clientId, DateTime date)
        {
            return QueryAsync(SelectSql + "WHERE w.ClientId = @cid AND w.WorkoutDate = @d ORDER BY w.Id",
                Map, P("@cid", clientId), P("@d", date.Date));
        }

        public Task<List<WorkoutItem>> GetByPeriodAsync(int clientId, DateTime from, DateTime to)
        {
            return QueryAsync(
                SelectSql + "WHERE w.ClientId = @cid AND w.WorkoutDate BETWEEN @from AND @to ORDER BY w.WorkoutDate, w.Id",
                Map, P("@cid", clientId), P("@from", from.Date), P("@to", to.Date));
        }

        public Task<int> AddAsync(WorkoutItem w)
        {
            return ExecuteAsync(
                @"INSERT INTO WorkoutItems (ClientId, WorkoutDate, ExerciseId, Sets, Reps, DurationMin, Notes)
                  VALUES (@cid, @d, @eid, @s, @r, @dur, @n)",
                P("@cid", w.ClientId), P("@d", w.WorkoutDate.Date), P("@eid", w.ExerciseId),
                P("@s", w.Sets), P("@r", w.Reps), P("@dur", w.DurationMin), P("@n", w.Notes));
        }

        public Task<int> UpdateAsync(WorkoutItem w)
        {
            return ExecuteAsync(
                @"UPDATE WorkoutItems SET ExerciseId = @eid, Sets = @s, Reps = @r, DurationMin = @dur, Notes = @n
                  WHERE Id = @id",
                P("@eid", w.ExerciseId), P("@s", w.Sets), P("@r", w.Reps),
                P("@dur", w.DurationMin), P("@n", w.Notes), P("@id", w.Id));
        }

        public Task<int> DeleteAsync(int id)
        {
            return ExecuteAsync("DELETE FROM WorkoutItems WHERE Id = @id", P("@id", id));
        }
    }
}
