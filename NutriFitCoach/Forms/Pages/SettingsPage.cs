using System.Diagnostics;
using MySqlConnector;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>Налаштування: обліковий запис, перевірка БД, папки для Excel і фото.</summary>
    public partial class SettingsPage : UserControl
    {
        public SettingsPage()
        {
            InitializeComponent();
            AppTheme.RoundAllButtons(this);
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            lblUserName.Text = "Тренер: " + Session.CurrentUser?.FullName;
            lblUserLogin.Text = "Логін: " + Session.CurrentUser?.Username;

            // Показуємо параметри підключення без пароля
            var b = new MySqlConnectionStringBuilder(DatabaseConnection.ConnectionString);
            lblConnection.Text = $"Сервер: {b.Server}:{b.Port} · База: {b.Database} · Користувач: {b.UserID}\n" +
                                 "Змінити можна у файлі App.config";

            txtExportFolder.Text = AppSettings.ExportFolder;
            txtPhotosFolder.Text = AppSettings.PhotosFolder;
            await TestConnectionAsync();
        }

        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            await TestConnectionAsync();
        }

        private async Task TestConnectionAsync()
        {
            lblDbStatus.ForeColor = AppTheme.Neutral;
            lblDbStatus.Text = "Перевірка...";
            var (success, message) = await DatabaseConnection.TestConnectionAsync();
            if (IsDisposed) return;
            lblDbStatus.ForeColor = success ? AppTheme.Accent : AppTheme.Danger;
            lblDbStatus.Text = success ? "Стан: підключено" : "Стан: немає підключення";
            toolTip1.SetToolTip(lblDbStatus, message);
        }

        private void btnPhpMyAdmin_Click(object sender, EventArgs e)
        {
            OpenInShell("http://localhost/phpmyadmin");
        }

        private void btnBrowseExport_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.SelectedPath = AppSettings.ExportFolder;
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                AppSettings.ExportFolder = folderBrowserDialog1.SelectedPath;
                txtExportFolder.Text = AppSettings.ExportFolder;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void btnOpenPhotos_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(AppSettings.PhotosFolder);
            OpenInShell(AppSettings.PhotosFolder);
        }

        private static void OpenInShell(string target)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}
