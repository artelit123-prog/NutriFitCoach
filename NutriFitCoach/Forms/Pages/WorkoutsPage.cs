using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms.Pages
{
    /// <summary>
    /// Планування тренувань: клієнт + дата (будь-який день тижня) → список вправ
    /// з підходами, повтореннями, тривалістю й примітками. Можна поповнювати каталог вправ.
    /// </summary>
    public partial class WorkoutsPage : UserControl
    {
        private readonly WorkoutRepository _workouts = new();
        private readonly ExerciseRepository _exercises = new();
        private List<WorkoutItem> _items = new();
        private bool _ready;

        public WorkoutsPage()
        {
            InitializeComponent();
            AppTheme.StyleGrid(dgvWorkout);
            AppTheme.RoundAllButtons(this);
            cmbMuscleGroup.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
        }

        private async void Page_Load(object sender, EventArgs e)
        {
            try
            {
                await UiHelper.LoadClientsAsync(cmbClient);
                await LoadExercisesAsync();
                _ready = true;
                await LoadWorkoutAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private Client SelectedClient => cmbClient.SelectedItem as Client;
        private WorkoutItem SelectedItem => dgvWorkout.CurrentRow?.DataBoundItem as WorkoutItem;
        private string SelectedGroup => cmbMuscleGroup.SelectedIndex > 0 ? cmbMuscleGroup.Text : null;

        private async Task LoadExercisesAsync(int? selectId = null)
        {
            var list = await _exercises.GetAllAsync(SelectedGroup);
            if (IsDisposed) return;
            cmbExercise.DataSource = list;
            cmbExercise.DisplayMember = nameof(Exercise.Name);
            if (selectId != null)
                cmbExercise.SelectedItem = list.FirstOrDefault(x => x.Id == selectId);
        }

        private async void cmbMuscleGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_ready) return;
            try { await LoadExercisesAsync(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }

        private void cmbExercise_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDescription.Text = cmbExercise.SelectedItem is Exercise ex
                ? $"«{ex.Name}» ({ex.MuscleGroup}): {ex.Description ?? "опис відсутній"}"
                : "Опис вправи: —";
        }

        private async void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready) await LoadWorkoutAsync();
        }

        private async void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (_ready) await LoadWorkoutAsync();
        }

        private async Task LoadWorkoutAsync()
        {
            lblDayName.Text = WeeklyPlanBuilder.DayName(dtpDate.Value);
            var client = SelectedClient;
            if (client == null) return;

            try
            {
                _items = await _workouts.GetByDateAsync(client.Id, dtpDate.Value);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
                return;
            }
            if (IsDisposed) return;

            dgvWorkout.DataSource = _items;
            UiHelper.SetColumns(dgvWorkout,
                ("ExerciseName", "Вправа", null), ("MuscleGroup", "Група м'язів", null), ("Sets", "Підходи", null),
                ("Reps", "Повторення", null), ("DurationMin", "Хв", null), ("Notes", "Примітки тренера", null));
        }

        /// <summary>При виборі рядка переносимо значення у поля для редагування.</summary>
        private async void dgvWorkout_SelectionChanged(object sender, EventArgs e)
        {
            var item = SelectedItem;
            if (item == null || !_ready) return;

            UiHelper.SetNumeric(nudSets, item.Sets);
            UiHelper.SetNumeric(nudReps, item.Reps);
            UiHelper.SetNumeric(nudDuration, item.DurationMin);
            txtNotes.Text = item.Notes;

            // Якщо вправи немає у відфільтрованому списку — показуємо всі групи
            if (cmbExercise.Items.Cast<Exercise>().All(x => x.Id != item.ExerciseId))
            {
                _ready = false;
                cmbMuscleGroup.SelectedIndex = 0;
                await LoadExercisesAsync(item.ExerciseId);
                _ready = true;
            }
            else
            {
                cmbExercise.SelectedItem = cmbExercise.Items.Cast<Exercise>().First(x => x.Id == item.ExerciseId);
            }
        }

        /// <summary>Зчитує поля в WorkoutItem. null — якщо дані неповні (помилки показує ErrorProvider).</summary>
        private WorkoutItem ReadForm()
        {
            errorProvider1.Clear();
            var client = SelectedClient;
            if (client == null) { UiHelper.ShowInfo("Оберіть клієнта."); return null; }

            if (cmbExercise.SelectedItem is not Exercise exercise)
            {
                errorProvider1.SetError(cmbExercise, "Оберіть вправу");
                return null;
            }
            bool hasSetsReps = nudSets.Value > 0 && nudReps.Value > 0;
            if (!hasSetsReps && nudDuration.Value == 0)
            {
                errorProvider1.SetError(nudDuration, "Вкажіть підходи й повторення або тривалість");
                return null;
            }

            return new WorkoutItem
            {
                ClientId = client.Id,
                WorkoutDate = dtpDate.Value.Date,
                ExerciseId = exercise.Id,
                Sets = (int)nudSets.Value,
                Reps = (int)nudReps.Value,
                DurationMin = (int)nudDuration.Value,
                Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim()
            };
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var item = ReadForm();
            if (item == null) return;
            try
            {
                await _workouts.AddAsync(item);
                await LoadWorkoutAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            var selected = SelectedItem;
            if (selected == null) { UiHelper.ShowInfo("Виділіть вправу в таблиці."); return; }
            var item = ReadForm();
            if (item == null) return;
            item.Id = selected.Id;
            try
            {
                await _workouts.UpdateAsync(item);
                await LoadWorkoutAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = SelectedItem;
            if (selected == null) { UiHelper.ShowInfo("Виділіть вправу в таблиці."); return; }
            if (!UiHelper.Confirm($"Видалити «{selected.ExerciseName}» з тренування?")) return;
            try
            {
                await _workouts.DeleteAsync(selected.Id);
                await LoadWorkoutAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        /// <summary>Додає нову вправу в каталог (група — з поля «Група м'язів»).</summary>
        private async void btnAddExercise_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string name = txtNewExerciseName.Text.Trim();
            if (SelectedGroup == null)
            {
                errorProvider1.SetError(cmbMuscleGroup, "Оберіть групу м'язів для нової вправи");
                return;
            }
            if (name.Length < 3)
            {
                errorProvider1.SetError(txtNewExerciseName, "Назва — щонайменше 3 символи");
                return;
            }

            try
            {
                await _exercises.AddAsync(new Exercise
                {
                    Name = name,
                    MuscleGroup = SelectedGroup,
                    Description = string.IsNullOrWhiteSpace(txtNewExerciseDesc.Text) ? null : txtNewExerciseDesc.Text.Trim()
                });
                await LoadExercisesAsync();
                cmbExercise.SelectedItem = cmbExercise.Items.Cast<Exercise>().FirstOrDefault(x => x.Name == name);
                txtNewExerciseName.Clear();
                txtNewExerciseDesc.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex); // напр. така назва вже є (UNIQUE)
            }
        }
    }
}
