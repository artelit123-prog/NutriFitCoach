using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>Головна панель: картки з кількостями та дві таблиці. Усе завантажується з MySQL.</summary>
    public partial class DashboardPage : UserControl
    {
        private readonly DashboardRepository _repo = new();

        public DashboardPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvLastProgress);
            AppTheme.StyleGrid(dgvUpcoming);
            AppTheme.RoundAllButtons(this);
            foreach (var card in new[] { panelClients, panelActive, panelMeals, panelWorkouts })
                AppTheme.MakeRounded(card, 14);
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var stats = await _repo.GetStatsAsync(Session.UserId);
                var lastProgress = await _repo.GetLastProgressAsync(Session.UserId);
                var upcoming = await _repo.GetUpcomingWorkoutsAsync(Session.UserId);

                // Поки йшов запит, користувач міг перейти в інший розділ — тоді сторінки вже немає
                if (IsDisposed) return;

                lblClientsValue.Text = stats.TotalClients.ToString();
                lblActiveValue.Text = stats.ActiveClients.ToString();
                lblMealsValue.Text = stats.MealPlans.ToString();
                lblWorkoutsValue.Text = stats.Workouts.ToString();
                dgvLastProgress.DataSource = lastProgress;
                dgvUpcoming.DataSource = upcoming;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}
