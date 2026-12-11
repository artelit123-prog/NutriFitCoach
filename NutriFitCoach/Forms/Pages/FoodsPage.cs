using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>Каталог продуктів: пошук, фільтр за категорією, сортування та CRUD.</summary>
    public partial class FoodsPage : UserControl
    {
        private readonly FoodRepository _repo = new();
        private bool _ready;
        private bool _binding;

        public FoodsPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvFoods);
            AppTheme.RoundAllButtons(this);
            cmbCategoryFilter.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            _ready = true;
            await LoadFoodsAsync();
        }

        private async void Filter_Changed(object sender, EventArgs e)
        {
            if (_ready) await LoadFoodsAsync();
        }

        private Food SelectedFood => dgvFoods.CurrentRow?.DataBoundItem as Food;

        private async Task LoadFoodsAsync(int? selectId = null)
        {
            string category = cmbCategoryFilter.SelectedIndex > 0 ? cmbCategoryFilter.Text : null;
            List<Food> foods;
            try
            {
                foods = await _repo.GetAllAsync(txtSearch.Text.Trim(), category);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }
            if (IsDisposed) return;

            // Сортування за вибором користувача (LINQ)
            foods = cmbSort.SelectedIndex switch
            {
                1 => foods.OrderBy(f => f.Calories).ToList(),
                2 => foods.OrderByDescending(f => f.Calories).ToList(),
                3 => foods.OrderByDescending(f => f.Protein).ToList(),
                _ => foods // уже відсортовано за назвою в SQL
            };

            _binding = true;
            dgvFoods.DataSource = foods;
            UiHelper.SetColumns(dgvFoods,
                ("Name", "Назва", null), ("Category", "Категорія", null), ("Calories", "Ккал", "0.#"),
                ("Protein", "Білки, г", "0.#"), ("Fat", "Жири, г", "0.#"), ("Carbs", "Вуглеводи, г", "0.#"));
            dgvFoods.Columns["Name"].FillWeight = 180;
            if (selectId != null)
                UiHelper.SelectRow<Food>(dgvFoods, f => f.Id == selectId);
            _binding = false;
            ShowSelected();
        }

        private void dgvFoods_SelectionChanged(object sender, EventArgs e)
        {
            if (!_binding) ShowSelected();
        }

        private void ShowSelected()
        {
            var f = SelectedFood;
            errorProvider1.Clear();
            if (f == null)
            {
                ClearForm();
                return;
            }

            txtName.Text = f.Name;
            cmbCategory.SelectedItem = f.Category;
            UiHelper.SetNumeric(nudCalories, f.Calories);
            UiHelper.SetNumeric(nudProtein, f.Protein);
            UiHelper.SetNumeric(nudFat, f.Fat);
            UiHelper.SetNumeric(nudCarbs, f.Carbs);
            lblNutrition.Text = NutritionText(f);
        }

        /// <summary>Харчова цінність: частка калорій з білків, жирів і вуглеводів.</summary>
        private static string NutritionText(Food f)
        {
            double p = (double)f.Protein * CalorieCalculator.KcalPerGramProtein;
            double fat = (double)f.Fat * CalorieCalculator.KcalPerGramFat;
            double c = (double)f.Carbs * CalorieCalculator.KcalPerGramCarbs;
            double total = p + fat + c;
            if (total == 0) return $"{f.Name}: {f.Calories:0.#} ккал на 100 г.";

            return $"{f.Name} — {f.Calories:0.#} ккал на 100 г.\n" +
                   $"Частка енергії: білки {p / total:P0}, жири {fat / total:P0}, вуглеводи {c / total:P0}.";
        }

        private void ClearForm()
        {
            txtName.Clear();
            cmbCategory.SelectedIndex = 0;
            nudCalories.Value = 0;
            nudProtein.Value = 0;
            nudFat.Value = 0;
            nudCarbs.Value = 0;
            lblNutrition.Text = "Оберіть продукт у таблиці, щоб побачити його харчову цінність.";
            errorProvider1.Clear();
        }

        private Food ReadForm(int id = 0) => new Food
        {
            Id = id,
            Name = txtName.Text.Trim(),
            Category = cmbCategory.Text,
            Calories = nudCalories.Value,
            Protein = nudProtein.Value,
            Fat = nudFat.Value,
            Carbs = nudCarbs.Value
        };

        private bool IsValid(Food f)
        {
            return UiHelper.ShowValidation(errorProvider1, Validator.ValidateFood(f), new Dictionary<string, Control>
            {
                ["Name"] = txtName, ["Category"] = cmbCategory, ["Calories"] = nudCalories, ["Protein"] = nudProtein
            });
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var food = ReadForm();
            if (!IsValid(food)) return;
            try
            {
                await _repo.AddAsync(food);
                txtSearch.Clear();                    // щоб новий продукт точно було видно
                cmbCategoryFilter.SelectedIndex = 0;
                await LoadFoodsAsync();
                UiHelper.SelectRow<Food>(dgvFoods, f => f.Name == food.Name);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var selected = SelectedFood;
            if (selected == null)
            {
                UiHelper.ShowInfo("Спочатку виберіть продукт у таблиці.");
                return;
            }
            var food = ReadForm(selected.Id);
            if (!IsValid(food)) return;
            try
            {
                await _repo.UpdateAsync(food);
                await LoadFoodsAsync(food.Id);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = SelectedFood;
            if (selected == null) return;
            if (!UiHelper.Confirm($"Видалити продукт «{selected.Name}»?")) return;
            try
            {
                await _repo.DeleteAsync(selected.Id);
                await LoadFoodsAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex); // напр. продукт уже є в чиємусь раціоні
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvFoods.ClearSelection();
            ClearForm();
            txtName.Focus();
        }
    }
}
