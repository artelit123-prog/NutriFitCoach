using MySqlConnector;
using NutriFitCoach.DAL;
using NutriFitCoach.Models;

namespace NutriFitCoach.Helpers
{
    /// <summary>Невеликі методи для форм, які повторюються на багатьох сторінках.</summary>
    public static class UiHelper
    {
        /// <summary>Заповнює ComboBox клієнтами поточного тренера.</summary>
        public static async Task LoadClientsAsync(ComboBox combo)
        {
            var clients = await new ClientRepository().GetAllAsync(Session.UserId);
            combo.DataSource = clients;
            combo.DisplayMember = nameof(Client.FullName);
            combo.ValueMember = nameof(Client.Id);
        }

        /// <summary>
        /// Показує в DataGridView лише потрібні колонки з українськими заголовками.
        /// columns: (назва властивості моделі, заголовок, формат) — формат може бути null.
        /// </summary>
        public static void SetColumns(DataGridView grid, params (string Property, string Header, string Format)[] columns)
        {
            foreach (DataGridViewColumn col in grid.Columns)
                col.Visible = false;

            int order = 0;
            foreach (var (property, header, format) in columns)
            {
                var col = grid.Columns[property];
                if (col == null) continue;
                col.Visible = true;
                col.HeaderText = header;
                col.DisplayIndex = order++;
                if (format != null) col.DefaultCellStyle.Format = format;
            }
        }

        /// <summary>
        /// Безпечно записує значення в NumericUpDown: якщо воно поза Minimum..Maximum,
        /// обрізається до меж (інакше NumericUpDown кидає виняток).
        /// </summary>
        public static void SetNumeric(NumericUpDown nud, decimal value)
        {
            nud.Value = Math.Clamp(value, nud.Minimum, nud.Maximum);
        }

        /// <summary>Виділяє в таблиці рядок, для якого умова повертає true.</summary>
        public static void SelectRow<T>(DataGridView grid, Func<T, bool> condition) where T : class
        {
            var firstVisible = grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            if (firstVisible == null) return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.DataBoundItem is T item && condition(item))
                {
                    grid.CurrentCell = row.Cells[firstVisible.Index];
                    return;
                }
            }
        }

        /// <summary>Зрозуміле повідомлення про помилку замість технічного тексту.</summary>
        public static void ShowError(Exception ex)
        {
            string text = ex switch
            {
                MySqlException { ErrorCode: MySqlErrorCode.RowIsReferenced2 } =>
                    "Запис використовується в інших даних, тому його не можна видалити.",
                MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry } =>
                    "Такий запис уже існує.",
                MySqlException mex =>
                    "Помилка бази даних. Перевірте, що MySQL запущено в XAMPP.\n\n" + mex.Message,
                ArgumentException aex => aex.Message,
                _ => "Сталася помилка: " + ex.Message
            };
            MessageBox.Show(text, "NutriFit Coach", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "NutriFit Coach", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "Підтвердження", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// Показує помилки валідації біля полів. fields: назва поля → елемент форми.
        /// Повертає true, якщо помилок немає.
        /// </summary>
        public static bool ShowValidation(ErrorProvider provider, Dictionary<string, string> errors,
                                          Dictionary<string, Control> fields)
        {
            provider.Clear();
            foreach (var (field, message) in errors)
                if (fields.TryGetValue(field, out var control))
                    provider.SetError(control, message);

            return errors.Count == 0;
        }
    }
}
