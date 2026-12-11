namespace NutriFitCoach.Models
{
    /// <summary>
    /// Фотографія клієнта «До» або «Після». У БД зберігається лише ШЛЯХ до файлу,
    /// сам файл лежить у папці програми. Таблиця ClientPhotos.
    /// </summary>
    public class ClientPhoto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string PhotoType { get; set; }      // "До" або "Після"
        public DateTime PhotoDate { get; set; }
        public string FilePath { get; set; }
    }
}
