using System.Diagnostics;
using System.Text;
using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;
using NutriFitCoach.Services;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Тижневий план (Пн–Нд): збирається з раціонів і тренувань клієнта
    /// (WeeklyPlanBuilder) і експортується в Excel (ExcelExportService).
    /// </summary>
    public partial class WeeklyPlanPage : UserControl
    {
        private List<DayPlan> _days = new();
        private bool _ready;

        public WeeklyPlanPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvWeek);
            AppTheme.RoundAllButtons(this);
            dtpWeekStart.Value = WeeklyPlanBuilder.GetMonday(DateTime.Today);
            rtbDayDetails.ReadOnly = true;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            try
            {
                await UiHelper.LoadClientsAsync(cmbClient);
                _ready = true;
                await LoadWeekAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private Client SelectedClient => cmbClient.SelectedItem as Client;

        /// <summary>Зміна клієнта або дати. Будь-яку дату "притягуємо" до понеділка її тижня.</summary>
        private async void Selection_Changed(object sender, EventArgs e)
        {
            if (!_ready) return;
            var monday = WeeklyPlanBuilder.GetMonday(dtpWeekStart.Value);
            if (dtpWeekStart.Value.Date != monday)
            {
                dtpWeekStart.Value = monday; // знову викличе цей обробник уже з понеділком
                return;
            }
            await LoadWeekAsync();
        }

        private async Task LoadWeekAsync()
        {
            var client = SelectedClient;
            if (client == null)
            {
                lblWeekTotals.Text = "Спочатку додайте клієнта в розділі «Клієнти».";
                return;
            }

            DateTime monday = dtpWeekStart.Value.Date;
            DateTime sunday = monday.AddDays(6);
            try
            {
                var meals = await new MealRepository().GetByPeriodAsync(client.Id, monday, sunday);
                var workouts = await new WorkoutRepository().GetByPeriodAsync(client.Id, monday, sunday);
                if (IsDisposed) return;
                _days = WeeklyPlanBuilder.Build(monday, meals, workouts);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }

            dgvWeek.DataSource = _days;
            UiHelper.SetColumns(dgvWeek,
                ("DayName", "День", null), ("Date", "Дата", "dd.MM.yyyy"), ("Calories", "Ккал", "0"),
                ("Protein", "Б, г", "0"), ("Fat", "Ж, г", "0"), ("Carbs", "В, г", "0"),
                ("Workout", "Тренування", null), ("Notes", "Примітки тренера", null));
            dgvWeek.Columns["Workout"].FillWeight = 220;

            decimal total = _days.Sum(d => d.Calories);
            int trainingDays = _days.Count(d => d.Exercises.Count > 0);
            lblWeekTotals.Text = $"{monday:dd.MM} – {sunday:dd.MM.yyyy}:  разом {total:0} ккал, " +
                                 $"у середньому {total / 7:0} ккал/день, тренувальних днів: {trainingDays}";
        }

        /// <summary>Деталі виділеного дня: меню з грамами й КБЖВ, список вправ.</summary>
        private void dgvWeek_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvWeek.CurrentRow?.DataBoundItem is not DayPlan day) return;

            var sb = new StringBuilder();
            sb.AppendLine($"{day.DayName}, {day.Date:dd.MM.yyyy}");
            sb.Append("Меню: ");
            sb.AppendLine(day.Meals.Count == 0
                ? "не складено"
                : string.Join("; ", day.Meals.Select(m =>
                    $"{m.MealType} — {m.FoodName} {m.Grams:0} г ({m.Calories:0} ккал, Б {m.Protein:0.#} / Ж {m.Fat:0.#} / В {m.Carbs:0.#})")));
            sb.Append("Тренування: ");
            sb.AppendLine(day.Exercises.Count == 0
                ? "відпочинок"
                : string.Join("; ", day.Exercises.Select(w =>
                    w.DurationMin > 0 && w.Sets == 0
                        ? $"{w.ExerciseName} — {w.DurationMin} хв"
                        : $"{w.ExerciseName} — {w.Sets}×{w.Reps}" + (w.DurationMin > 0 ? $", {w.DurationMin} хв" : ""))));
            rtbDayDetails.Text = sb.ToString();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            var client = SelectedClient;
            if (client == null || _days.Count == 0)
            {
                UiHelper.ShowInfo("Оберіть клієнта й тиждень.");
                return;
            }

            saveFileDialog1.InitialDirectory = AppSettings.ExportFolder;
            saveFileDialog1.FileName = $"План_{client.LastName}_{_days[0].Date:yyyy-MM-dd}.xlsx";
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            string path = saveFileDialog1.FileName;
            btnExport.Enabled = false;
            try
            {
                // Створення файлу — у фоновому потоці, щоб вікно не "зависало"
                await Task.Run(() => ExcelExportService.ExportWeeklyPlan(path, client, _days));

                if (chkOpenAfterExport.Checked)
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                else
                    UiHelper.ShowInfo("Файл збережено:\n" + path);
            }
            catch (IOException)
            {
                UiHelper.ShowInfo("Не вдалося записати файл. Можливо, він відкритий в Excel — закрийте його й повторіть.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
            finally
            {
                btnExport.Enabled = true;
            }
        }
    }
}
