using MySqlConnector;
using NutriFitCoach.Models;
using static NutriFitCoach.DAL.DbHelper;

namespace NutriFitCoach.DAL
{
    /// <summary>Щоденник прогресу (ProgressRecords) і фото «До/Після» (ClientPhotos).</summary>
    public class ProgressRepository
    {
        // ---------- Записи прогресу ----------

        public Task<List<ProgressRecord>> GetAllAsync(int clientId)
        {
            return QueryAsync(
                @"SELECT Id, ClientId, RecordDate, Weight, Waist, Chest, Hips, Arm, Notes
                  FROM ProgressRecords WHERE ClientId = @cid ORDER BY RecordDate",
                r => new ProgressRecord
                {
                    Id = r.GetInt32("Id"),
                    ClientId = r.GetInt32("ClientId"),
                    RecordDate = r.GetDateTime("RecordDate"),
                    Weight = r.GetDecimal("Weight"),
                    Waist = GetDecimalOrNull(r, "Waist"),
                    Chest = GetDecimalOrNull(r, "Chest"),
                    Hips = GetDecimalOrNull(r, "Hips"),
                    Arm = GetDecimalOrNull(r, "Arm"),
                    Notes = GetStringOrNull(r, "Notes")
                },
                P("@cid", clientId));
        }

        public Task<int> AddAsync(ProgressRecord p)
        {
            return ExecuteAsync(
                @"INSERT INTO ProgressRecords (ClientId, RecordDate, Weight, Waist, Chest, Hips, Arm, Notes)
                  VALUES (@cid, @d, @w, @waist, @chest, @hips, @arm, @n)",
                Params(p));
        }

        public Task<int> UpdateAsync(ProgressRecord p)
        {
            return ExecuteAsync(
                @"UPDATE ProgressRecords SET RecordDate = @d, Weight = @w, Waist = @waist, Chest = @chest,
                         Hips = @hips, Arm = @arm, Notes = @n
                  WHERE Id = @id",
                Params(p));
        }

        public Task<int> DeleteAsync(int id)
        {
            return ExecuteAsync("DELETE FROM ProgressRecords WHERE Id = @id", P("@id", id));
        }

        private static MySqlParameter[] Params(ProgressRecord p) => new[]
        {
            P("@id", p.Id), P("@cid", p.ClientId), P("@d", p.RecordDate.Date), P("@w", p.Weight),
            P("@waist", p.Waist), P("@chest", p.Chest), P("@hips", p.Hips), P("@arm", p.Arm), P("@n", p.Notes)
        };

        // ---------- Фотографії ----------

        public Task<List<ClientPhoto>> GetPhotosAsync(int clientId)
        {
            return QueryAsync(
                "SELECT Id, ClientId, PhotoType, PhotoDate, FilePath FROM ClientPhotos WHERE ClientId = @cid",
                r => new ClientPhoto
                {
                    Id = r.GetInt32("Id"),
                    ClientId = r.GetInt32("ClientId"),
                    PhotoType = r.GetString("PhotoType"),
                    PhotoDate = r.GetDateTime("PhotoDate"),
                    FilePath = r.GetString("FilePath")
                },
                P("@cid", clientId));
        }

        /// <summary>
        /// У клієнта одне фото «До» і одне «Після» (UNIQUE(ClientId, PhotoType)).
        /// ON DUPLICATE KEY UPDATE: якщо фото вже є — замінюємо, якщо немає — додаємо.
        /// </summary>
        public Task<int> SavePhotoAsync(ClientPhoto photo)
        {
            return ExecuteAsync(
                @"INSERT INTO ClientPhotos (ClientId, PhotoType, PhotoDate, FilePath)
                  VALUES (@cid, @t, @d, @path)
                  ON DUPLICATE KEY UPDATE PhotoDate = @d, FilePath = @path",
                P("@cid", photo.ClientId), P("@t", photo.PhotoType),
                P("@d", photo.PhotoDate.Date), P("@path", photo.FilePath));
        }
    }
}
