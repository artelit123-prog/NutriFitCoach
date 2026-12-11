using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Калькулятор: форма лише збирає дані й показує результат,
    /// усі формули — у класі BLL/CalorieCalculator.
    /// </summary>
    public partial class CalculatorPage : UserControl
    {
        private readonly ClientRepository _repo = new();

        public CalculatorPage()
        {
            InitializeComponent();
            AppTheme.RoundAllButtons(this);
            foreach (var card in new[] { panelBmr, panelTdee, panelTarget, panelProtein, panelFat, panelCarbs })
                AppTheme.MakeRounded(card, 14);

            foreach (var level in CalorieCalculator.ActivityLevels)
                cmbActivity.Items.Add(level.Name);

            cmbGender.SelectedIndex = 0;
            cmbFormula.SelectedIndex = 0;
            cmbActivity.SelectedIndex = 2;   // помірна
            cmbGoal.SelectedIndex = 0;
            btnSaveNorm.Enabled = false;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            try
            {
                var clients = await _repo.GetAllAsync(Session.UserId);
                if (IsDisposed) return;

                // Перший пункт — розрахунок без прив'язки до клієнта
                clients.Insert(0, new Client { Id = 0, FirstName = "— без клієнта (ввести вручну) —" });
                cmbClient.DataSource = clients;
                cmbClient.DisplayMember = nameof(Client.FullName);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private Client SelectedClient => cmbClient.SelectedItem as Client;

        /// <summary>Вибір клієнта підставляє його стать, вік, зріст і вагу.</summary>
        private void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            var c = SelectedClient;
            btnSaveNorm.Enabled = c != null && c.Id > 0;
            if (c == null || c.Id == 0) return;

            cmbGender.SelectedItem = c.Gender;
            UiHelper.SetNumeric(nudAge, c.Age);
            UiHelper.SetNumeric(nudHeight, c.HeightCm);
            UiHelper.SetNumeric(nudWeight, c.CurrentWeight);
        }

        /// <summary>Показує суму відсотків БЖВ: зелена — 100%, червона — ні.</summary>
        private void nudMacro_ValueChanged(object sender, EventArgs e)
        {
            int sum = (int)(nudProteinPct.Value + nudFatPct.Value + nudCarbsPct.Value);
            lblMacroSum.Text = $"Сума: {sum}%";
            lblMacroSum.ForeColor = sum == 100 ? AppTheme.Accent : AppTheme.Danger;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            var result = CalculateNow();
            if (result == null) return;

            lblBmrValue.Text = $"{result.Bmr:0}";
            lblTdeeValue.Text = $"{result.Tdee:0}";
            lblTargetValue.Text = $"{result.TargetCalories:0}";
            lblProteinValue.Text = $"{result.ProteinG:0}";
            lblFatValue.Text = $"{result.FatG:0}";
            lblCarbsValue.Text = $"{result.CarbsG:0}";
        }

        /// <summary>Збирає дані з форми й викликає CalorieCalculator. null — дані неправильні.</summary>
        private CalorieResult CalculateNow()
        {
            errorProvider1.Clear();
            int sum = (int)(nudProteinPct.Value + nudFatPct.Value + nudCarbsPct.Value);
            if (sum != 100)
            {
                errorProvider1.SetError(nudCarbsPct, $"Сума відсотків має бути 100% (зараз {sum}%)");
                return null;
            }

            try
            {
                return CalorieCalculator.Calculate(
                    isMale: cmbGender.SelectedIndex == 0,
                    weightKg: (double)nudWeight.Value,
                    heightCm: (double)nudHeight.Value,
                    age: (int)nudAge.Value,
                    formula: cmbFormula.SelectedIndex == 0 ? Formula.MifflinStJeor : Formula.HarrisBenedict,
                    activityFactor: CalorieCalculator.ActivityLevels[cmbActivity.SelectedIndex].Factor,
                    goal: (Goal)cmbGoal.SelectedIndex,   // порядок пунктів = порядок у enum Goal
                    proteinPct: (int)nudProteinPct.Value,
                    fatPct: (int)nudFatPct.Value,
                    carbsPct: (int)nudCarbsPct.Value);
            }
            catch (ArgumentException ex)
            {
                UiHelper.ShowError(ex);
                return null;
            }
        }

        /// <summary>Зберігає норму в картку клієнта (таблиця Clients) — її використовує конструктор раціону.</summary>
        private async void btnSaveNorm_Click(object sender, EventArgs e)
        {
            var client = SelectedClient;
            if (client == null || client.Id == 0) return;

            var result = CalculateNow(); // рахуємо заново, щоб зберегти саме те, що зараз у полях
            if (result == null) return;
            btnCalculate_Click(sender, e);

            try
            {
                await new ClientRepository().UpdateNormAsync(client.Id,
                    (int)Math.Round(result.TargetCalories), (int)Math.Round(result.ProteinG),
                    (int)Math.Round(result.FatG), (int)Math.Round(result.CarbsG));
                UiHelper.ShowInfo($"Норму {result.TargetCalories:0} ккал збережено для клієнта «{client.FullName}».");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}
