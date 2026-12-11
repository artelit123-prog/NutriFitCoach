using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Конструктор раціону: клієнт + дата → продукти по прийомах їжі.
    /// Підсумки КБЖВ рахує NutritionCalculator і порівнює з нормою клієнта.
    /// </summary>
    public partial class MealPlanPage : UserControl
    {
        private readonly MealRepository _meals = new();
        private List<Food> _allFoods = new();
        private List<MealItem> _items = new();
        private bool _ready;

        public MealPlanPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvItems);
            AppTheme.RoundAllButtons(this);
            AppTheme.MakeRounded(panelTotals, 14);
            cmbMealType.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            try
            {
                await UiHelper.LoadClientsAsync(cmbClient);
                _allFoods = await new FoodRepository().GetAllAsync();
                if (IsDisposed) return;
                FilterFoods();
                _ready = true;
                await LoadItemsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private Client SelectedClient => cmbClient.SelectedItem as Client;
        private MealItem SelectedItem => dgvItems.CurrentRow?.DataBoundItem as MealItem;

        private async void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready) await LoadItemsAsync();
        }

        private async void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (_ready) await LoadItemsAsync();
        }

        private async Task LoadItemsAsync()
        {
            lblDayName.Text = WeeklyPlanBuilder.DayName(dtpDate.Value);
            var client = SelectedClient;
            if (client == null)
            {
                lblNorm.Text = "Спочатку додайте клієнта в розділі «Клієнти».";
                return;
            }

            try
            {
                _items = await _meals.GetByDateAsync(client.Id, dtpDate.Value);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }
            if (IsDisposed) return;

            dgvItems.DataSource = _items;
            UiHelper.SetColumns(dgvItems,
                ("MealType", "Прийом їжі", null), ("FoodName", "Продукт", null), ("Grams", "Грами", "0"),
                ("Calories", "Ккал", "0"), ("Protein", "Б, г", "0.#"), ("Fat", "Ж, г", "0.#"), ("Carbs", "В, г", "0.#"));

            lblNorm.Text = client.DailyCalories.HasValue
                ? $"Норма для {client.FullName}: {client.DailyCalories} ккал · Б {client.ProteinG} г · Ж {client.FatG} г · В {client.CarbsG} г"
                : $"Для {client.FullName} норму не розраховано — збережіть її в «Калькуляторі БОБ».";
            UpdateTotals(client);
        }

        /// <summary>Підсумки за день: текст, колір і ProgressBar для кожного показника.</summary>
        private void UpdateTotals(Client c)
        {
            var t = NutritionCalculator.Totals(_items);
            ShowTotal(lblCalories, progressCalories, "Калорії", t.Calories, c.DailyCalories, "ккал");
            ShowTotal(lblProtein, progressProtein, "Білки", t.Protein, c.ProteinG, "г");
            ShowTotal(lblFat, progressFat, "Жири", t.Fat, c.FatG, "г");
            ShowTotal(lblCarbs, progressCarbs, "Вуглеводи", t.Carbs, c.CarbsG, "г");
        }

        private static void ShowTotal(Label label, ProgressBar bar, string name, decimal actual, int? norm, string unit)
        {
            int percent = NutritionCalculator.Percent(actual, norm);
            label.Text = norm.HasValue
                ? $"{name}: {actual:0} / {norm} {unit} ({percent}%)"
                : $"{name}: {actual:0} {unit}";

            // Колір — лише індикатор відхилення від плану, а не оцінка харчування
            label.ForeColor = NutritionCalculator.Compare(actual, norm) switch
            {
                NormStatus.InRange => AppTheme.Accent,
                NormStatus.OutOfRange => AppTheme.Danger,
                _ => AppTheme.Neutral
            };
            bar.Value = Math.Min(percent, bar.Maximum);
        }

        private void txtFoodSearch_TextChanged(object sender, EventArgs e)
        {
            FilterFoods();
        }

        /// <summary>Фільтрує список продуктів у ComboBox за введеним текстом.</summary>
        private void FilterFoods()
        {
            string text = txtFoodSearch.Text.Trim();
            cmbFood.DataSource = _allFoods
                .Where(f => f.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
                .ToList();
            cmbFood.DisplayMember = nameof(Food.Name);
        }

        private void dgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (SelectedItem != null) UiHelper.SetNumeric(nudGrams, SelectedItem.Grams);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var client = SelectedClient;
            if (client == null) { UiHelper.ShowInfo("Оберіть клієнта."); return; }
            if (cmbFood.SelectedItem is not Food food) { UiHelper.ShowInfo("Оберіть продукт зі списку."); return; }

            try
            {
                await _meals.AddAsync(new MealItem
                {
                    ClientId = client.Id,
                    MealDate = dtpDate.Value.Date,
                    MealType = cmbMealType.Text,
                    FoodId = food.Id,
                    Grams = nudGrams.Value
                });
                await LoadItemsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnUpdateGrams_Click(object sender, EventArgs e)
        {
            var item = SelectedItem;
            if (item == null) { UiHelper.ShowInfo("Виділіть продукт у таблиці."); return; }
            try
            {
                await _meals.UpdateGramsAsync(item.Id, nudGrams.Value);
                await LoadItemsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var item = SelectedItem;
            if (item == null) { UiHelper.ShowInfo("Виділіть продукт у таблиці."); return; }
            if (!UiHelper.Confirm($"Видалити «{item.FoodName}» з раціону?")) return;
            try
            {
                await _meals.DeleteAsync(item.Id);
                await LoadItemsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}
