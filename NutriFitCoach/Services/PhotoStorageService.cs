using NutriFitCoach.Helpers;

namespace NutriFitCoach.Services
{
    /// <summary>
    /// Копіює вибрану фотографію в папку програми, щоб фото не "зникло",
    /// якщо користувач перемістить оригінал. У БД потім записується новий шлях.
    /// </summary>
    public static class PhotoStorageService
    {
        public static string SavePhoto(string sourcePath, int clientId, string photoType)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Файл фотографії не знайдено.", sourcePath);

            string folder = Path.Combine(AppSettings.PhotosFolder, $"client_{clientId}");
            Directory.CreateDirectory(folder);

            string prefix = photoType == "До" ? "before" : "after";
            string fileName = $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(sourcePath)}";
            string destination = Path.Combine(folder, fileName);

            File.Copy(sourcePath, destination, overwrite: true);
            return destination;
        }

        /// <summary>
        /// Завантажує зображення без блокування файлу на диску
        /// (Image.FromFile тримає файл відкритим, поки картинка показана).
        /// </summary>
        public static Image LoadImage(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            byte[] bytes = File.ReadAllBytes(path);
            using var ms = new MemoryStream(bytes);
            using var original = Image.FromStream(ms);
            return new Bitmap(original); // копія в пам'яті, файл на диску вільний
        }
    }
}
