namespace NutriFitCoach.Helpers
{
    /// <summary>
    /// Налаштування програми, які зберігаються у текстовому файлі
    /// %AppData%\NutriFitCoach\settings.txt (зараз — лише папка для експорту Excel).
    /// </summary>
    public static class AppSettings
    {
        public static string DataFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NutriFitCoach");

        public static string PhotosFolder => Path.Combine(DataFolder, "Photos");

        private static string SettingsFile => Path.Combine(DataFolder, "settings.txt");

        public static string ExportFolder
        {
            get
            {
                try
                {
                    if (File.Exists(SettingsFile))
                    {
                        string saved = File.ReadAllText(SettingsFile).Trim();
                        if (Directory.Exists(saved)) return saved;
                    }
                }
                catch (IOException) { /* файл недоступний — повертаємо стандартну папку */ }

                return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
            set
            {
                Directory.CreateDirectory(DataFolder);
                File.WriteAllText(SettingsFile, value);
            }
        }
    }
}
