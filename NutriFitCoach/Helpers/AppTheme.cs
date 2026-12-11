using System.Drawing.Drawing2D;

namespace NutriFitCoach.Helpers
{
    /// <summary>Кольори темної теми та оформлення таблиць і кнопок.</summary>
    public static class AppTheme
    {
        public static readonly Color Background = Color.FromArgb(30, 32, 36);   // графітовий
        public static readonly Color Panel = Color.FromArgb(42, 45, 50);        // темно-сірий
        public static readonly Color PanelLight = Color.FromArgb(55, 59, 66);
        public static readonly Color Accent = Color.FromArgb(46, 204, 113);     // зелений
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);      // відхилення від плану
        public static readonly Color Neutral = Color.FromArgb(149, 165, 166);   // ціль не задана
        public static readonly Color TextPrimary = Color.White;
        public static readonly Color TextSecondary = Color.FromArgb(180, 185, 190);

        /// <summary>Темне оформлення DataGridView (викликається з конструктора сторінки).</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Panel;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = PanelLight;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 30;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PanelLight;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Panel;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(39, 174, 96);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(47, 50, 56);
        }

        /// <summary>Заокруглює кути кнопки чи панелі.</summary>
        public static void MakeRounded(Control control, int radius = 10)
        {
            void Apply()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                using var path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(control.Width - d, 0, d, d, 270, 90);
                path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
                path.AddArc(0, control.Height - d, d, d, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }

            Apply();
            control.Resize += (s, e) => Apply();
        }

        /// <summary>Заокруглює всі кнопки всередині контейнера (сторінки).</summary>
        public static void RoundAllButtons(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is Button) MakeRounded(c, 8);
                else if (c.HasChildren) RoundAllButtons(c);
            }
        }
    }
}
