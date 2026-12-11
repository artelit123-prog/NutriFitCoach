using System.Windows.Forms.DataVisualization.Charting;
using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;
using NutriFitCoach.Services;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Щоденник прогресу. Три вкладки (TabControl):
    /// «Заміри» — CRUD записів; «Графік ваги» — Chart з вибором періоду;
    /// «Фото» — два PictureBox «До» і «Після».
    /// </summary>
    public partial class ProgressPage : UserControl
    {
        private readonly ProgressRepository _repo = new();
        private List<ProgressRecord> _records = new();
        private List<ClientPhoto> _photos = new();
        private bool _ready;

        public ProgressPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvRecords);
            AppTheme.RoundAllButtons(this);
            SetupChart();
            cmbPeriod.SelectedIndex = 1; // 30 днів
            dtpRecordDate.MaxDate = DateTime.Today;
            dtpRecordDate.Value = DateTime.Today;
            dtpBefore.MaxDate = DateTime.Today;
            dtpAfter.MaxDate = DateTime.Today;
            dtpAfter.Value = DateTime.Today;
        }

        /// <summary>Налаштування графіка: область, дві серії (вага і цільова вага), темні кольори.</summary>
        private void SetupChart()
        {
            var area = new ChartArea("Main") { BackColor = AppTheme.Panel };
            foreach (var axis in new[] { area.AxisX, area.AxisY })
            {
                axis.LabelStyle.ForeColor = AppTheme.TextSecondary;
                axis.LineColor = AppTheme.PanelLight;
                axis.MajorGrid.LineColor = AppTheme.PanelLight;
            }
            area.AxisX.LabelStyle.Format = "dd.MM";
            area.AxisY.IsStartedFromZero = false;   // інакше зміна в 2 кг не буде помітна
            area.AxisY.Title = "кг";
            area.AxisY.TitleForeColor = AppTheme.TextSecondary;
            chartWeight.ChartAreas.Add(area);

            chartWeight.Series.Add(new Series("Вага")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date,
                Color = AppTheme.Accent,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8
            });
            chartWeight.Series.Add(new Series("Цільова вага")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date,
                Color = AppTheme.Neutral,
                BorderDashStyle = ChartDashStyle.Dash,
                BorderWidth = 2
            });

            chartWeight.Legends.Add(new Legend { BackColor = AppTheme.Panel, ForeColor = AppTheme.TextPrimary,
                                                 Docking = Docking.Top });
            chartWeight.Titles.Add(new Title { ForeColor = AppTheme.TextSecondary });
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            try
            {
                await UiHelper.LoadClientsAsync(cmbClient);
                _ready = true;
                await LoadClientDataAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private Client SelectedClient => cmbClient.SelectedItem as Client;
        private ProgressRecord SelectedRecord => dgvRecords.CurrentRow?.DataBoundItem as ProgressRecord;

        private async void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready) await LoadClientDataAsync();
        }

        private async Task LoadClientDataAsync()
        {
            var client = SelectedClient;
            if (client == null)
            {
                lblStats.Text = "Спочатку додайте клієнта в розділі «Клієнти».";
                return;
            }

            try
            {
                _records = await _repo.GetAllAsync(client.Id);
                _photos = await _repo.GetPhotosAsync(client.Id);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }
            if (IsDisposed) return;

            // У таблиці — новіші записи зверху
            dgvRecords.DataSource = _records.OrderByDescending(r => r.RecordDate).ToList();
            UiHelper.SetColumns(dgvRecords,
                ("RecordDate", "Дата", "dd.MM.yyyy"), ("Weight", "Вага", "0.0"), ("Waist", "Талія", "0.#"),
                ("Chest", "Груди", "0.#"), ("Hips", "Стегна", "0.#"), ("Arm", "Рука", "0.#"), ("Notes", "Примітки", null));

            UpdateStats(client);
            DrawChart(client);
            ShowPhotos();
        }

        /// <summary>Статистика рахується в BLL (ProgressStatistics).</summary>
        private void UpdateStats(Client client)
        {
            var stats = ProgressStatistics.Calculate(_records, client.TargetWeight);
            if (stats == null)
            {
                lblStats.Text = $"Записів ще немає. Цільова вага: {client.TargetWeight:0.0} кг";
                lblGoal.Text = "Шлях до цільової ваги: —";
                progressGoal.Value = 0;
                return;
            }

            lblStats.Text = $"Старт: {stats.StartWeight:0.0} кг · Зараз: {stats.CurrentWeight:0.0} кг · " +
                            $"Зміна: {stats.Change:+0.0;-0.0;0} кг · Ціль: {client.TargetWeight:0.0} кг";
            lblGoal.Text = $"Шлях до цільової ваги: {stats.GoalPercent}%";
            progressGoal.Value = stats.GoalPercent;
        }

        private void cmbPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready && SelectedClient != null) DrawChart(SelectedClient);
        }

        private void DrawChart(Client client)
        {
            int? days = cmbPeriod.SelectedIndex switch { 0 => 7, 1 => 30, 2 => 90, _ => null };
            var data = ProgressStatistics.ForPeriod(_records, days);

            var weight = chartWeight.Series["Вага"];
            var target = chartWeight.Series["Цільова вага"];
            weight.Points.Clear();
            target.Points.Clear();

            foreach (var r in data)
                weight.Points.AddXY(r.RecordDate, (double)r.Weight);

            if (data.Count > 0)
            {
                // Горизонтальна пунктирна лінія цілі від першої до останньої дати
                target.Points.AddXY(data.First().RecordDate, (double)client.TargetWeight);
                target.Points.AddXY(data.Last().RecordDate, (double)client.TargetWeight);
            }

            chartWeight.Titles[0].Text = data.Count == 0 ? "Немає записів за обраний період" : "";
        }

        // ================= Записи прогресу (CRUD) =================

        private void dgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            var r = SelectedRecord;
            if (r == null) return;
            dtpRecordDate.Value = r.RecordDate;
            UiHelper.SetNumeric(nudWeight, r.Weight);
            UiHelper.SetNumeric(nudWaist, r.Waist ?? 0);
            UiHelper.SetNumeric(nudChest, r.Chest ?? 0);
            UiHelper.SetNumeric(nudHips, r.Hips ?? 0);
            UiHelper.SetNumeric(nudArm, r.Arm ?? 0);
            txtNotes.Text = r.Notes;
        }

        /// <summary>0 у полі заміру означає "не вимірювали" → у БД пишемо NULL.</summary>
        private static decimal? ValueOrNull(NumericUpDown nud) => nud.Value == 0 ? null : nud.Value;

        private ProgressRecord ReadForm()
        {
            var client = SelectedClient;
            if (client == null) { UiHelper.ShowInfo("Оберіть клієнта."); return null; }

            return new ProgressRecord
            {
                ClientId = client.Id,
                RecordDate = dtpRecordDate.Value.Date,
                Weight = nudWeight.Value,
                Waist = ValueOrNull(nudWaist),
                Chest = ValueOrNull(nudChest),
                Hips = ValueOrNull(nudHips),
                Arm = ValueOrNull(nudArm),
                Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim()
            };
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var record = ReadForm();
            if (record == null) return;
            try
            {
                await _repo.AddAsync(record);   // дублікат дати відхилить UNIQUE(ClientId, RecordDate)
                await LoadClientDataAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            var selected = SelectedRecord;
            if (selected == null) { UiHelper.ShowInfo("Виділіть запис у таблиці."); return; }
            var record = ReadForm();
            if (record == null) return;
            record.Id = selected.Id;
            try
            {
                await _repo.UpdateAsync(record);
                await LoadClientDataAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = SelectedRecord;
            if (selected == null) { UiHelper.ShowInfo("Виділіть запис у таблиці."); return; }
            if (!UiHelper.Confirm($"Видалити запис за {selected.RecordDate:dd.MM.yyyy}?")) return;
            try
            {
                await _repo.DeleteAsync(selected.Id);
                await LoadClientDataAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        // ================= Фото «До» / «Після» =================

        private void ShowPhotos()
        {
            ShowPhoto("До", picBefore, lblBeforeDate, dtpBefore);
            ShowPhoto("Після", picAfter, lblAfterDate, dtpAfter);
        }

        private void ShowPhoto(string type, PictureBox box, Label caption, DateTimePicker picker)
        {
            var photo = _photos.FirstOrDefault(p => p.PhotoType == type);
            box.Image?.Dispose();
            box.Image = PhotoStorageService.LoadImage(photo?.FilePath);

            if (photo == null)
                caption.Text = "Фото не завантажено";
            else if (box.Image == null)
                caption.Text = "Файл не знайдено: " + photo.FilePath;
            else
            {
                caption.Text = $"«{type}» — {photo.PhotoDate:dd.MM.yyyy}";
                picker.Value = photo.PhotoDate;
            }
        }

        private async void btnLoadBefore_Click(object sender, EventArgs e)
        {
            await LoadPhotoAsync("До", dtpBefore.Value);
        }

        private async void btnLoadAfter_Click(object sender, EventArgs e)
        {
            await LoadPhotoAsync("Після", dtpAfter.Value);
        }

        /// <summary>OpenFileDialog → копія файлу в папку програми → шлях у MySQL → показ.</summary>
        private async Task LoadPhotoAsync(string type, DateTime date)
        {
            var client = SelectedClient;
            if (client == null) { UiHelper.ShowInfo("Оберіть клієнта."); return; }
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                string savedPath = PhotoStorageService.SavePhoto(openFileDialog1.FileName, client.Id, type);
                await _repo.SavePhotoAsync(new ClientPhoto
                {
                    ClientId = client.Id,
                    PhotoType = type,
                    PhotoDate = date.Date,
                    FilePath = savedPath
                });
                _photos = await _repo.GetPhotosAsync(client.Id);
                ShowPhotos();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}
