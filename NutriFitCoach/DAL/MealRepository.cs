using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Раціон клієнта: продукти по датах і прийомах їжі (таблиця MealItems + JOIN Foods).</summary>
    public class MealRepository
    {
        private const string SelectSql =
            @"SELECT m.Id, m.ClientId, m.MealDate, m.MealType, m.FoodId, m.Grams,
                     f.Name AS FoodName, f.Calories, f.Protein, f.Fat, f.Carbs
              FROM MealItems m
              JOIN Foods f ON f.Id = m.FoodId ";

        // Порядок прийомів їжі протягом дня (для сортування)
        private const string OrderSql =
            " ORDER BY m.MealDate, FIELD(m.MealType, 'Сніданок', 'Другий сніданок', 'Обід', 'Полуденок', 'Вечеря'), m.Id";

        private static MealItem Map(MySqlDataReader r) => new MealItem
        {
            Id = r.GetInt32("Id"),
            ClientId = r.GetInt32("ClientId"),
            MealDate = r.GetDateTime("MealDate"),
            MealType = r.GetString("MealType"),
            FoodId = r.GetInt32("FoodId"),
            Grams = r.GetDecimal("Grams"),
            FoodName = r.GetString("FoodName"),
            FoodCalories = r.GetDecimal("Calories"),
            FoodProtein = r.GetDecimal("Protein"),
            FoodFat = r.GetDecimal("Fat"),
            FoodCarbs = r.GetDecimal("Carbs")
        };

        public Task<List<MealItem>> GetByDateAsync(int clientId, DateTime date)
        {
            return QueryAsync(SelectSql + "WHERE m.ClientId = @cid AND m.MealDate = @d" + OrderSql,
                Map, P("@cid", clientId), P("@d", date.Date));
        }

        public Task<List<MealItem>> GetByPeriodAsync(int clientId, DateTime from, DateTime to)
        {
            return QueryAsync(SelectSql + "WHERE m.ClientId = @cid AND m.MealDate BETWEEN @from AND @to" + OrderSql,
                Map, P("@cid", clientId), P("@from", from.Date), P("@to", to.Date));
        }

        public Task<int> AddAsync(MealItem item)
        {
            return ExecuteAsync(
                "INSERT INTO MealItems (ClientId, MealDate, MealType, FoodId, Grams) VALUES (@cid, @d, @t, @fid, @g)",
                P("@cid", item.ClientId), P("@d", item.MealDate.Date), P("@t", item.MealType),
                P("@fid", item.FoodId), P("@g", item.Grams));
        }

        public Task<int> UpdateGramsAsync(int id, decimal grams)
        {
            return ExecuteAsync("UPDATE MealItems SET Grams = @g WHERE Id = @id", P("@g", grams), P("@id", id));
        }

        public Task<int> DeleteAsync(int id)
        {
            return ExecuteAsync("DELETE FROM MealItems WHERE Id = @id", P("@id", id));
        }
    }
}
