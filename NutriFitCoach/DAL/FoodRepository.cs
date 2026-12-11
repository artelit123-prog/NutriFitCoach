using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>CRUD для каталогу продуктів (таблиця Foods).</summary>
    public class FoodRepository
    {
        private static Food Map(MySqlDataReader r) => new Food
        {
            Id = r.GetInt32("Id"),
            Name = r.GetString("Name"),
            Category = r.GetString("Category"),
            Calories = r.GetDecimal("Calories"),
            Protein = r.GetDecimal("Protein"),
            Fat = r.GetDecimal("Fat"),
            Carbs = r.GetDecimal("Carbs")
        };

        /// <summary>Пошук за назвою + фільтр за категорією (null — усі категорії).</summary>
        public Task<List<Food>> GetAllAsync(string search = "", string category = null)
        {
            return QueryAsync(
                @"SELECT Id, Name, Category, Calories, Protein, Fat, Carbs FROM Foods
                  WHERE Name LIKE @s AND (@cat IS NULL OR Category = @cat)
                  ORDER BY Name",
                Map, P("@s", "%" + (search ?? "") + "%"), P("@cat", category));
        }

        public Task<int> AddAsync(Food f)
        {
            return ExecuteAsync(
                "INSERT INTO Foods (Name, Category, Calories, Protein, Fat, Carbs) VALUES (@n, @c, @k, @p, @f, @u)",
                Params(f));
        }

        public Task<int> UpdateAsync(Food f)
        {
            return ExecuteAsync(
                @"UPDATE Foods SET Name = @n, Category = @c, Calories = @k, Protein = @p, Fat = @f, Carbs = @u
                  WHERE Id = @id",
                Params(f));
        }

        public Task<int> DeleteAsync(int id)
        {
            // Якщо продукт уже використано в раціоні, MySQL не дасть його видалити
            // (ON DELETE RESTRICT) — форма покаже зрозуміле повідомлення.
            return ExecuteAsync("DELETE FROM Foods WHERE Id = @id", P("@id", id));
        }

        private static MySqlParameter[] Params(Food f) => new[]
        {
            P("@id", f.Id), P("@n", f.Name), P("@c", f.Category), P("@k", f.Calories),
            P("@p", f.Protein), P("@f", f.Fat), P("@u", f.Carbs)
        };
    }
}
