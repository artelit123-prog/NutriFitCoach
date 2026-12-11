using System.Globalization;
using NutriFitCoach.Forms.Pages;
using NutriFitCoach.Helpers;

namespace NutriFitCoach.Forms
{
    /// <summary>
    /// Головне вікно: бічне меню + верхня панель + робоча область (panelContent).
    /// Кожен розділ — окремий UserControl з папки Forms/Pages.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>true — користувач натиснув «Вийти», треба повернутися до вікна входу.</summary>
        public bool LoggedOut { get; private set; }

        // Кнопка меню → (заголовок, функція, що створює сторінку)
        private readonly Dictionary<Button, (string Title, Func<UserControl> Create)> _pages;
        private Button _activeButton;
        private static readonly CultureInfo Uk = new("uk-UA");

        public MainForm()
        {
            InitializeComponent();

            _pages = new()
            {
                [btnDashboard] = ("Головна панель", () => new DashboardPage()),
                [btnClients] = ("Клієнти", () => new ClientsPage()),
                [btnCalculator] = ("Калькулятор БОБ та БЖВ", () => new CalculatorPage()),
                [btnFoods] = ("База продуктів", () => new FoodsPage()),
                [btnMealPlan] = ("Конструктор раціону", () => new MealPlanPage()),
                [btnWorkouts] = ("Тренування", () => new WorkoutsPage()),
                [btnProgress] = ("Щоденник прогресу", () => new ProgressPage()),
                [btnWeeklyPlan] = ("Тижневий план і експорт Excel", () => new WeeklyPlanPage()),
                [btnSettings] = ("Налаштування", () => new SettingsPage()),
            };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = "Тренер: " + Session.CurrentUser?.FullName;
            UpdateClock();
            timerClock.Start();
            NavigateTo(btnDashboard);
        }

        /// <summary>Один обробник для всіх кнопок меню (підключено в Designer).</summary>
        private void NavButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button) NavigateTo(button);
        }

        private void NavigateTo(Button button)
        {
            if (!_pages.TryGetValue(button, out var page)) return;

            // Підсвічування активного пункту меню
            if (_activeButton != null)
            {
                _activeButton.BackColor = AppTheme.Panel;
                _activeButton.ForeColor = AppTheme.TextSecondary;
            }
            button.BackColor = AppTheme.PanelLight;
            button.ForeColor = AppTheme.TextPrimary;
            panelIndicator.Top = button.Top;
            panelIndicator.BringToFront();
            _activeButton = button;

            lblPageTitle.Text = page.Title;

            // Старі сторінки видаляємо й звільняємо (Controls.Clear сам не викликає Dispose)
            foreach (Control old in panelContent.Controls.Cast<Control>().ToList())
            {
                panelContent.Controls.Remove(old);
                old.Dispose();
            }

            // Кожного разу створюємо сторінку заново — дані завжди свіжі з БД
            var newPage = page.Create();
            newPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(newPage);
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("dddd, d MMMM yyyy   HH:mm", Uk);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Вийти з облікового запису?")) return;
            LoggedOut = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerClock.Stop();
            base.OnFormClosed(e);
        }
    }
}
