using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Клієнти: таблиця з пошуком і фільтром (ліворуч) + картка клієнта для
    /// додавання, редагування та видалення (праворуч).
    /// </summary>
    public partial class ClientsPage : UserControl
    {
        private readonly ClientRepository _repo = new();
        private bool _ready;      // true після першого завантаження (щоб події з конструктора не робили запитів)
        private bool _binding;    // true, поки таблиця перезаповнюється

        public ClientsPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvClients);
            AppTheme.RoundAllButtons(this);
            cmbGenderFilter.SelectedIndex = 0;
            cmbGender.SelectedIndex = 0;
            dtpStartDate.MaxDate = DateTime.Today;
            dtpStartDate.Value = DateTime.Today;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            _ready = true;
            await LoadClientsAsync();
        }

        /// <summary>Пошук (TextBox) і фільтр статі (ComboBox) мають один обробник.</summary>
        private async void Filter_Changed(object sender, EventArgs e)
        {
            if (_ready) await LoadClientsAsync();
        }

        private Client SelectedClient => dgvClients.CurrentRow?.DataBoundItem as Client;

        private async Task LoadClientsAsync(int? selectId = null)
        {
            string gender = cmbGenderFilter.SelectedIndex > 0 ? cmbGenderFilter.Text : null;
            List<Client> clients;
            try
            {
                clients = await _repo.GetAllAsync(Session.UserId, txtSearch.Text.Trim(), gender);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }
            if (IsDisposed) return;

            _binding = true;
            dgvClients.DataSource = clients;
            UiHelper.SetColumns(dgvClients,
                ("LastName", "Прізвище", null), ("FirstName", "Ім'я", null), ("Age", "Вік", null),
                ("Gender", "Стать", null), ("CurrentWeight", "Вага, кг", "0.0"),
                ("TargetWeight", "Ціль, кг", "0.0"), ("StartDate", "Початок", "dd.MM.yyyy"));
            if (selectId != null)
                UiHelper.SelectRow<Client>(dgvClients, c => c.Id == selectId);
            _binding = false;

            lblCount.Text = $"Клієнтів: {clients.Count}";
            ShowSelected();
        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            if (!_binding) ShowSelected();
        }

        /// <summary>Переносить дані виділеного клієнта у картку.</summary>
        private void ShowSelected()
        {
            var c = SelectedClient;
            errorProvider1.Clear();
            if (c == null)
            {
                ClearForm();
                return;
            }

            txtFirstName.Text = c.FirstName;
            txtLastName.Text = c.LastName;
            UiHelper.SetNumeric(nudAge, c.Age);
            cmbGender.SelectedItem = c.Gender;
            UiHelper.SetNumeric(nudHeight, c.HeightCm);
            UiHelper.SetNumeric(nudWeight, c.CurrentWeight);
            UiHelper.SetNumeric(nudTargetWeight, c.TargetWeight);
            dtpStartDate.Value = c.StartDate > dtpStartDate.MaxDate ? dtpStartDate.MaxDate : c.StartDate;
            txtPhone.Text = c.Phone;
            txtEmail.Text = c.Email;
            rtbNotes.Text = c.Notes;
            lblNorm.Text = c.DailyCalories.HasValue
                ? $"Норма: {c.DailyCalories} ккал · Б {c.ProteinG} г · Ж {c.FatG} г · В {c.CarbsG} г"
                : "Норма: не розрахована (розділ «Калькулятор БОБ»)";
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            nudAge.Value = 30;
            cmbGender.SelectedIndex = 0;
            nudHeight.Value = 170;
            nudWeight.Value = 70;
            nudTargetWeight.Value = 70;
            dtpStartDate.Value = DateTime.Today;
            txtPhone.Clear();
            txtEmail.Clear();
            rtbNotes.Clear();
            lblNorm.Text = "Норма: не розрахована";
            errorProvider1.Clear();
        }

        /// <summary>Зчитує поля картки в об'єкт Client.</summary>
        private void ReadForm(Client c)
        {
            c.FirstName = txtFirstName.Text.Trim();
            c.LastName = txtLastName.Text.Trim();
            c.Age = (int)nudAge.Value;
            c.Gender = cmbGender.Text;
            c.HeightCm = nudHeight.Value;
            c.CurrentWeight = nudWeight.Value;
            c.TargetWeight = nudTargetWeight.Value;
            c.StartDate = dtpStartDate.Value.Date;
            c.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            c.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            c.Notes = rtbNotes.Text.Trim();
        }

        /// <summary>Перевірка в BLL (Validator) + показ помилок біля полів через ErrorProvider.</summary>
        private bool IsValid(Client c)
        {
            return UiHelper.ShowValidation(errorProvider1, Validator.ValidateClient(c), new Dictionary<string, Control>
            {
                ["FirstName"] = txtFirstName, ["LastName"] = txtLastName, ["Age"] = nudAge,
                ["Gender"] = cmbGender, ["HeightCm"] = nudHeight, ["CurrentWeight"] = nudWeight,
                ["TargetWeight"] = nudTargetWeight, ["StartDate"] = dtpStartDate,
                ["Phone"] = txtPhone, ["Email"] = txtEmail
            });
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var client = new Client { UserId = Session.UserId };
            ReadForm(client);
            if (!IsValid(client)) return;

            try
            {
                int newId = await _repo.AddAsync(client);
                await LoadClientsAsync(newId);
                UiHelper.ShowInfo($"Клієнта «{client.FullName}» додано.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var selected = SelectedClient;
            if (selected == null)
            {
                UiHelper.ShowInfo("Спочатку виберіть клієнта в таблиці.");
                return;
            }

            var client = new Client { Id = selected.Id, UserId = Session.UserId };
            ReadForm(client);
            if (!IsValid(client)) return;

            try
            {
                await _repo.UpdateAsync(client);
                await LoadClientsAsync(client.Id);
                UiHelper.ShowInfo("Зміни збережено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = SelectedClient;
            if (selected == null)
            {
                UiHelper.ShowInfo("Спочатку виберіть клієнта в таблиці.");
                return;
            }
            if (!UiHelper.Confirm($"Видалити клієнта «{selected.FullName}»?\n" +
                                  "Разом з ним будуть видалені його раціони, тренування, прогрес і фото.")) return;

            try
            {
                await _repo.DeleteAsync(selected.Id, Session.UserId);
                await LoadClientsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvClients.ClearSelection();
            ClearForm();
            txtFirstName.Focus();
        }
    }
}
